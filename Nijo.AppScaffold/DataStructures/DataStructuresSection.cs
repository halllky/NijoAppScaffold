using Nijo.Util.DotnetEx;
using Nijo.CodeGenerating;
using Nijo.DataStructures.IsQueryable;
using Nijo.DataStructures.IsStored;
using Nijo.DataStructures.Members;
using Nijo.DataStructures.Structure;
using Nijo.Parts.Common;
using Nijo.SchemaParsing;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using System;
using Nijo.Commands;
using Nijo.DataStructures.Aggregates;
using Nijo.DataStructures.ValueMemberTypes;
using Nijo.Parts.JavaScript;

namespace Nijo.DataStructures;

/// <summary>
/// DataStructures セクション。
/// ルート集約に指定された <see cref="FeatureOption"/> ごとに検証とソースコード生成を行う。
/// いずれの <see cref="FeatureOption"/> も指定されていない（IsStored 属性も IsQueryable 属性も指定されていない）ルート集約は、
/// Webサーバーとクライアントの間で共有される構造体として扱う。
/// </summary>
internal sealed class DataStructuresSection : Section {
    /// <param name="features">ソースコードを生成する順番に並んだ <see cref="FeatureOption"/></param>
    internal DataStructuresSection(IEnumerable<FeatureOption> features) {
        _features = features.ToArray();
    }

    private readonly FeatureOption[] _features;

    public override E_Section Kind => E_Section.DataStructures;

    public override void Validate(IReadOnlyList<XElement> rootAggregateElements, SchemaParseContext context, SchemaValidationErrors errors) {
        ValidateTableNames(rootAggregateElements, context, errors);
        ValidateNoCircularReferences(rootAggregateElements, context, errors);

        foreach (var rootAggregateElement in rootAggregateElements) {
            foreach (var aggregate in rootAggregateElement.DescendantsAndSelf().Where(el => context.GetNodeType(el).HasFlag(E_NodeType.Aggregate))) {
                ValidateMemberNames(aggregate, context, errors);
            }
            foreach (var member in rootAggregateElement.Descendants()) {
                ValidateNodeType(member, context, errors);
            }

            foreach (var feature in GetFeaturesOf(rootAggregateElement)) {
                feature.ValidateRootAggregate(rootAggregateElement, context, errors);
            }
            if (rootAggregateElement.IsStructure()) {
                ValidateStructureRefTo(rootAggregateElement, context, errors);
            }
        }
    }

    /// <summary>
    /// DBに保存するデータ構造のテーブル名は、データ構造全体で一意でなければならない
    /// </summary>
    private static void ValidateTableNames(IEnumerable<XElement> rootAggregateElements, SchemaParseContext context, SchemaValidationErrors errors) {
        var tableNameGroups = rootAggregateElements
            .Where(root => root.IsStored())
            .SelectMany(root => root.DescendantsAndSelf())
            .Where(el => context.GetNodeType(el).HasFlag(E_NodeType.Aggregate))
            .GroupBy(el => DbNameOption.GetDbName(el));
        foreach (var group in tableNameGroups) {
            if (group.Count() == 1) continue;
            foreach (var el in group) {
                errors.Add(el, $"同じテーブル名'{group.Key}'を複数の集約で定義することはできません。");
            }
        }
    }

    /// <summary>
    /// 同じ集約の直下のメンバー同士で物理名が重複していてはならない
    /// </summary>
    private static void ValidateMemberNames(XElement aggregate, SchemaParseContext context, SchemaValidationErrors errors) {
        var appeared = new HashSet<string>();
        foreach (var member in aggregate.Elements()) {
            var physicalName = member.Name.LocalName;
            if (!appeared.Add(physicalName)) {
                errors.Add(member, $"同じ親の下で物理名'{physicalName}'が重複しています。");
            }
        }
    }

    /// <summary>
    /// ルート集約の子孫のXML要素が、集約・値メンバー・外部参照のいずれかとして解釈できるかを検証します。
    /// </summary>
    private static void ValidateNodeType(XElement member, SchemaParseContext context, SchemaValidationErrors errors) {
        switch (context.GetNodeType(member)) {
            case E_NodeType.ValueMember:
                if (context.TryResolveMemberType(member, out var vmType)) {
                    vmType.Validate(member, context, errors.Add);
                }
                break;

            case E_NodeType.Ref:
                var typeAttrValue = member.Attribute(SchemaParseContext.ATTR_NODE_TYPE)?.Value;
                var refTo = context.FindRefTo(member);
                if (refTo == null) {
                    errors.Add(member, $"参照先が見つかりません: {typeAttrValue}");
                } else if (refTo.GetRootAggregateElement() == member.GetRootAggregateElement()) {
                    errors.Add(member, "自身のツリーの集約を参照することはできません。");
                }
                break;

            case E_NodeType.Unknown:
                var typeName = member.Attribute(SchemaParseContext.ATTR_NODE_TYPE)?.Value;
                errors.AddAttributeError(member, SchemaParseContext.ATTR_NODE_TYPE, string.IsNullOrEmpty(typeName)
                    ? $"ノードの種類が不明です。{SchemaParseContext.ATTR_NODE_TYPE}属性が指定されているか確認してください。"
                    : $"ノードの種類 '{typeName}' は有効ではありません。");
                break;
        }
    }

    public override void Render(CodeRenderingContext ctx) {
        var rootAggregates = ctx.Schema.GetDataStructures().ToArray();

        RenderEach(ctx, rootAggregates, rootAggregate => {
            var aggregateFile = new SourceFileBySectionRoot(rootAggregate);
            foreach (var feature in GetFeaturesOf(rootAggregate.XElement)) {
                feature.Render(ctx, rootAggregate, aggregateFile);
            }
            if (rootAggregate.XElement.IsStructure()) {
                RenderStructure(ctx, rootAggregate, aggregateFile);
            }
            AddTypeScriptImports(rootAggregate, aggregateFile);
            aggregateFile.ExecuteRendering(ctx);
        });

        // ルート集約1個と対応しない、全ルート集約共通のソースコード
        foreach (var feature in _features) {
            if (rootAggregates.Any(root => GetFeaturesOf(root.XElement).Contains(feature))) {
                feature.RenderCommon(ctx);
            }
        }
        if (rootAggregates.Any(root => root.XElement.IsStructure())) {
            ctx.Use<DeepEqualFunction.OptionType>();
        }

        // データ構造が1個も無くても生成されるソースコード
        ctx.Use<AggregateMetadata>();
        ctx.Use<DbContextClass>();
        ctx.CoreLibrary(dir => {
            dir.Directory("Util", utilDir => {
                utilDir.Generate(NijoAttr.RenderDeclaration(ctx));
                utilDir.Generate(FromTo.Render(ctx));
            });
        });

        // 値メンバーの型ごとのソースコード
        foreach (var vmType in ctx.Schema.GetValueMemberTypes()) {
            vmType.RegisterDependencies(ctx);
            vmType.RenderStaticSources(ctx);
        }
    }

    /// <summary>
    /// 引数の属性が、データ構造のいずれかの場所に指定できるかどうかを返します。
    /// </summary>
    internal static bool IsAvailableInDataStructures(NodeOption option) {
        return NodeOptionTarget
            .EnumerateAll()
            .Any(target => target.Section == E_Section.DataStructures && option.IsAvailable(target));
    }

    /// <summary>
    /// ルート集約に指定されている <see cref="FeatureOption"/> を列挙します。
    /// その場所に指定できない属性は、属性単位の検証でエラーになるため、ここでは除外します。
    /// </summary>
    private IEnumerable<FeatureOption> GetFeaturesOf(XElement rootAggregateElement) {
        var target = new NodeOptionTarget(Kind, rootAggregateElement.IsStored(), rootAggregateElement.IsQueryable(), E_NodeType.RootAggregate);
        return _features.Where(feature => rootAggregateElement.Attribute(feature.AttributeName) != null && feature.IsAvailable(target));
    }

    /// <summary>
    /// ルート集約1個と対応する TypeScript のモジュールが、外部参照先の集約と値オブジェクトのモジュールを読み込むようにします。
    /// </summary>
    private static void AddTypeScriptImports(RootAggregate rootAggregate, SourceFileBySectionRoot aggregateFile) {
        var members = rootAggregate
            .EnumerateThisAndDescendants()
            .SelectMany(agg => agg.GetMembers())
            .ToArray();
        foreach (var @ref in members.OfType<RefToMember>()) {
            aggregateFile.AddTypeScriptImport(new TypeScriptSectionRootModule(@ref.RefTo.GetRoot()));
        }
        foreach (var vo in members.OfType<ValueMember>().Select(vm => vm.Type).OfType<ValueObjectMember>()) {
            aggregateFile.AddTypeScriptImport(vo.TsModule, typeOnly: true);
        }
    }

    /// <summary>
    /// IsStored 属性も IsQueryable 属性も指定されていないデータ構造のルート集約1個と対応するソースコードを生成します。
    /// サーバー(C#)とクライアント(TypeScript)の双方で共有するための入れ子可能なオブジェクトの定義が生成されます。
    /// </summary>
    /// <remarks>
    /// DTO・編集用DTO・メッセージは、どこから参照されているかに関係なく常に生成する。
    /// 「参照されているときだけ生成する」とすると、参照の有無の判定に漏れがあったときに生成物がビルドできなくなる
    /// （例えば、構造体Aが構造体Bを参照し、Aだけがコマンドの引数のとき、Bのメッセージが無くてビルドが失敗していた）。
    /// また、スキーマを書き換えるたびに生成されるクラスが増えたり減ったりして、利用者のコードが急にコンパイルできなくなる。
    /// </remarks>
    private static void RenderStructure(CodeRenderingContext ctx, RootAggregate rootAggregate, SourceFileBySectionRoot aggregateFile) {
        // DTO
        aggregateFile.AddCSharpClass(StructureDto.RenderCSharpRecursively(rootAggregate, ctx), "Class_Dto");
        aggregateFile.AddTypeScriptTypeDef(StructureDto.RenderTypeScriptRecursively(rootAggregate, ctx));
        aggregateFile.AddTypeScriptTypeDef(StructureDto.RenderTsNewObjectFunctionRecursively(rootAggregate, ctx));

        // 編集用DTO
        var editDto = new StructureEditDto(rootAggregate);
        aggregateFile.AddCSharpClass(StructureEditDto.RenderCSharpRecursively(rootAggregate, ctx), "Class_EditDto");
        aggregateFile.AddTypeScriptTypeDef(StructureEditDto.RenderTypeScriptRecursively(rootAggregate, ctx));
        aggregateFile.AddTypeScriptFunction(EditDto.RenderTsNewObjectFunctionRecursively(editDto, ctx));
        aggregateFile.AddTypeScriptFunction(new DeepEqualFunction(editDto).Render(ctx));

        // メッセージ
        var messageContainer = new StructureMessageContainer(rootAggregate);
        aggregateFile.AddCSharpClass(StructureMessageContainer.RenderCSharpRecursively(rootAggregate), "Class_Messages");
        ctx.Use<Parts.CSharp.MessageContainer.BaseClass>().Register(messageContainer.CsClassName, messageContainer.CsClassName);

        // TypeScriptのマッピングファイルへの登録
        ctx.Use<CommandQueryMappings>().AddStructureModel(rootAggregate);

        // 定数: メタデータ
        aggregateFile.AddTypeScriptFunction(AggregateMetadata.RenderTsConstant(rootAggregate, editDto, null, ctx));
    }

    /// <summary>
    /// IsStored 属性も IsQueryable 属性も指定されていないデータ構造（構造体）からの外部参照の制約を検証します。
    /// </summary>
    private static void ValidateStructureRefTo(XElement rootAggregateElement, SchemaParseContext context, SchemaValidationErrors errors) {
        foreach (var (refElement, refTo, refToRoot) in context.EnumerateRefsToOtherTrees(rootAggregateElement)) {
            var refToIsQueryable = refToRoot.IsQueryable();
            var refToRootName = context.GetTypePhysicalName(refToRoot);

            // 画面から検索するデータ構造または構造体しか参照できない。
            // DBに保存するだけのデータ構造は画面向けのオブジェクトを持たないため。
            if (refToRoot.IsStored() && !refToIsQueryable) {
                errors.Add(refElement, $"「{refToRootName}」からはDB用のコードしか自動生成されず、ここに埋め込むDTOが無いため参照できません。"
                    + $"「{refToRootName}」に{IsQueryableOption.ATTRIBUTE_NAME}属性を指定するか、{IsStoredOption.ATTRIBUTE_NAME}属性が指定されていないデータ構造を参照してください。");
                continue;
            }

            // 構造体の子孫は参照できず、参照できるのはルートだけ。
            // 子孫を参照すると、画面から検索するデータ構造の子孫と同じように、親をたどるための Parent を持たせることになる。
            // しかし構造体には既存のデータが無く、Parent に入れるべき親のデータが存在しないため、Parent に意味が無い。
            // 構造体の一部の形だけを使い回したいなら、その部分を別の構造体として定義し、それを参照すればよい。
            if (refToRoot.IsStructure() && refTo != refToRoot) {
                errors.Add(refElement, $"「{refToRootName}」の子孫の「{refTo.Name.LocalName}」は参照できません。"
                    + $"子孫を参照すると、どの親の子孫なのかを示すために親のデータも一緒に持たせます。"
                    + $"しかし{IsStoredOption.ATTRIBUTE_NAME}属性も{IsQueryableOption.ATTRIBUTE_NAME}属性も指定されていないデータ構造はDBに既存のデータが無いので、持たせる親のデータがありません。"
                    + $"「{refToRootName}」そのものを参照するか、使い回したい部分を別のデータ構造として定義して、そちらを参照してください。");
            }

            // 参照先が構造体でも画面から検索するデータ構造でも、どのオブジェクトを参照するかを明示する（理由は ObjectKind を参照）
            if (refElement.Attribute(RefToObjectOption.ATTRIBUTE_NAME) == null) {
                errors.Add(refElement, $"{RefToObjectOption.ATTRIBUTE_NAME}属性を指定してください。"
                    + $"参照先をDTO（{ObjectKind.DTO}）として埋め込むか、DBに存在するかや削除予定かなどの編集用の状態を持つ編集用DTO（{ObjectKind.EDIT_DTO}）として埋め込むかで、生成される型が変わります。"
                    + $"nijo が推測で決めると、生成されたソースを見るまでどちらの型になるか分からないため、明示が必要です。");
            }
        }
    }

    /// <summary>
    /// データ構造の間の外部参照が循環していないことを検証します。
    /// 循環している場合は、循環に含まれるルート集約それぞれに、そのルート集約から始まる循環の経路をエラーとして追加します。
    /// </summary>
    /// <remarks>
    /// データ構造の種類（IsStored, IsQueryable, 構造体）や、参照が必須かどうかに関係なく、すべての循環を禁止する。
    /// <list type="bullet">
    /// <item>生成されるクラスや検索処理は参照先のメンバーを型として展開するため、循環があると展開が終わらない。
    /// 必須でない参照でも、型の展開は値の有無と関係なく起きるので同じである。</item>
    /// <item>DBに保存するデータ構造の登録順など、データ構造の間のデータの流れも決められなくなる。</item>
    /// <item>何階層まで展開するかを指定させる方法もあるが、どの種類にも効く仕組みにすると生成処理全体が複雑になり、
    /// 利用者にとっても「どこで展開が打ち切られるか」という覚えることが増える。</item>
    /// </list>
    /// 循環が必要に見える場合は、循環の中のどこか1か所の参照をやめて、参照先のキーの値だけを持つ項目にする。
    /// </remarks>
    private static void ValidateNoCircularReferences(IReadOnlyList<XElement> rootAggregateElements, SchemaParseContext context, SchemaValidationErrors errors) {
        var graph = rootAggregateElements.ToDictionary(
            root => root,
            root => context.EnumerateRefsToOtherTrees(root).Select(r => r.RefToRoot).Distinct().ToArray());

        foreach (var start in rootAggregateElements) {
            var cycle = FindShortestCycle(start);
            if (cycle == null) continue;

            var path = cycle.Select(context.GetTypePhysicalName).Join(" -> ");
            errors.Add(start, $"外部参照が循環しています（{path}）。"
                + $"参照先の項目はDTOや検索結果のクラスの中に展開されるため、循環していると展開が終わらず、ソースを生成できません。"
                + $"必須でない参照でも、クラスの形は値の有無と関係なく決まるので同じです。"
                + $"また、データを登録する順番も決められなくなります。"
                + $"循環の中のどこか1か所の参照をやめて、参照先のキーの値だけを持つ項目にしてください。");
        }

        // start から出て start に戻る最短の経路を幅優先探索で探す。経路は start で始まり start で終わる。
        List<XElement>? FindShortestCycle(XElement start) {
            var previous = new Dictionary<XElement, XElement>();
            var queue = new Queue<XElement>();
            queue.Enqueue(start);
            while (queue.Count > 0) {
                var current = queue.Dequeue();
                foreach (var next in graph.GetValueOrDefault(current) ?? []) {
                    if (next == start) {
                        var cycle = new List<XElement> { start };
                        for (var node = current; node != start; node = previous[node]) cycle.Insert(1, node);
                        cycle.Add(start);
                        return cycle;
                    }
                    if (previous.ContainsKey(next)) continue;
                    previous[next] = current;
                    queue.Enqueue(next);
                }
            }
            return null;
        }
    }
}
