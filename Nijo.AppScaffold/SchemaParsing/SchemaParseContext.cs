using Nijo.CodeGenerating;
using Nijo.Util.DotnetEx;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using Nijo.DataStructures.Aggregates;
using Nijo.DataStructures.ValueMemberTypes;
using Nijo.DataStructures;
using Nijo.Commands;
using Nijo.StaticEnums;
using System.Threading;

namespace Nijo.SchemaParsing;

/// <summary>
/// XML要素をこのアプリケーションのルールに従って解釈する
/// </summary>
public class SchemaParseContext {
    public SchemaParseContext(XDocument xDocument, SchemaParseRule rule, GeneratedProjectOptions projectOptions) {
        // ルールの検証
        rule.ThrowIfInvalid();

        Document = xDocument;
        ProjectOptions = projectOptions;

        _rule = rule;
        _nodeOptionsByName = new(() => rule.NodeOptions.ToDictionary(opt => opt.AttributeName));
        _customAttributes = new(() => NijoXmlCustomAttribute.FromXDocument(Document).ToArray());
        _customAttributesByUniqueId = new(() => CustomAttributes
            .Where(attr => !string.IsNullOrWhiteSpace(attr.UniqueId))
            .GroupBy(attr => attr.UniqueId!)
            .ToDictionary(group => group.Key, group => group.First()));
        _valueMemberTypes = rule.ValueMemberTypes.ToDictionary(m => m.SchemaTypeName);
        _staticEnumMembers = new(() => GetRootElements(E_Section.StaticEnums)
            .ToDictionary(GetTypePhysicalName, el => new StaticEnumMember(el, this)));
        _valueObjectMembers = new(() => GetRootElements(E_Section.ValueObjects)
            .ToDictionary(GetTypePhysicalName, el => new ValueObjectMember(el, this)));
        _elementCountByLocalName = new Lazy<IReadOnlyDictionary<string, int>>(() => Document
            .Descendants()
            .GroupBy(el => el.Name.LocalName)
            .ToDictionary(group => group.Key, group => group.Count()));
    }

    public XDocument Document { get; }
    public GeneratedProjectOptions ProjectOptions { get; }
    private readonly SchemaParseRule _rule;
    private readonly IReadOnlyDictionary<string, IValueMemberType> _valueMemberTypes;
    /// <summary>単語型など予め登録された値型の一覧。静的区分と値オブジェクトは含まない。</summary>
    public IEnumerable<IValueMemberType> PredefinedValueMemberTypes => _rule.ValueMemberTypes;
    /// <inheritdoc cref="SchemaParseRule.Sections"/>
    internal IEnumerable<Section> Sections => _rule.Sections;

    /// <summary>
    /// nijo.xml のルート要素直下の要素のうち、カスタム属性が格納されるXML要素の名前
    /// </summary>
    internal const string SECTION_CUSTOM_ATTRIBUTES = "CustomAttributes";
    /// <summary>
    /// nijo.xml のルート要素直下の要素のうち、汎用参照テーブルのカテゴリが格納されるXML要素の名前
    /// </summary>
    internal const string SECTION_GENERIC_LOOKUP_TABLES = "GenericLookupTableCategories";

    /// <summary>
    /// 要素を一意に識別するための属性名。
    /// GUI上で新たに作成されて以降決して変更されない前提。
    /// </summary>
    internal const string ATTR_UNIQUE_ID = "UniqueId";
    internal const string ATTR_NODE_TYPE = "Type";

    internal const string NODE_TYPE_CHILD = "child";
    internal const string NODE_TYPE_CHILDREN = "children";
    internal const string NODE_TYPE_REFTO = "ref-to";

    /// <summary>
    /// 型名に使う物理名。スキーマ全体で一意になるよう、名前が衝突する子集約には親の名前を前に付ける。
    /// 項目名（プロパティ名、JSONのキー、メッセージのパスなど）には使わない。項目名は要素名そのままである。
    /// </summary>
    internal string GetTypePhysicalName(XElement xElement) {
        return _physicalNameCache.GetOrAdd(xElement, el => {
            var nodeType = GetNodeType(el);

            // ルート集約の場合は単純に名前を返す。
            // ルート集約の物理名の衝突はスキーマの検証時にエラーになるため、ここでは考えなくてよい
            if (nodeType == E_NodeType.RootAggregate) {
                return el.Name.LocalName;
            }

            // Child型またはChildren型、かつ名前衝突がある場合、「（直近の親のPhysicalName）の（LocalName）」
            if (nodeType == E_NodeType.ChildAggregate || nodeType == E_NodeType.ChildrenAggregate) {
                var duplicates = _elementCountByLocalName.Value.TryGetValue(el.Name.LocalName, out var count)
                    && count > 1;
                if (duplicates) {
                    // 「（直近の親のPhysicalName）の（LocalName）」
                    return GetTypePhysicalName(el.Parent!) + "の" + el.Name.LocalName;
                }
            }

            // それ以外の場合は単純にLocalNameを返す
            return el.Name.LocalName;
        });
    }
    private readonly ConcurrentDictionary<XElement, string> _physicalNameCache = new();
    private readonly Lazy<IReadOnlyDictionary<string, int>> _elementCountByLocalName;


    /// <summary>
    /// XML要素の種類を判定する。
    /// 編集途中の不正な状態であっても入力内容検査等に使う必要があるため、
    /// XML要素が不正であっても例外を出さない。
    /// </summary>
    internal E_NodeType GetNodeType(XElement xElement) {
        return _nodeTypeCache.GetOrAdd(xElement, el => {
            // ルート集約, Child, Children
            if (el.TryGetAggregateNodeType(out var aggregateNodeType)) {
                return aggregateNodeType.Value;
            }

            // 親がenumセクションの直下にあるなら静的区分の値
            var xElementParent = el.Parent;
            if (xElementParent != null
                && xElementParent.Parent?.Parent == Document.Root
                && xElementParent.Parent?.Name.LocalName == E_Section.StaticEnums.ToXmlElementName()) {
                return E_NodeType.StaticEnumValue;
            }

            // 以降はType属性の値で区別
            var type = el.Attribute(ATTR_NODE_TYPE);
            if (type == null) {
                return E_NodeType.Unknown;
            }

            // RefTo
            if (type.Value.StartsWith(NODE_TYPE_REFTO)) {
                return E_NodeType.Ref;
            }
            // ValueMember
            if (TryResolveMemberType(el, out _)) {
                return E_NodeType.ValueMember;
            }
            return E_NodeType.Unknown;
        });
    }
    private readonly ConcurrentDictionary<XElement, E_NodeType> _nodeTypeCache = new();


    #region オプション属性
    /// <summary>
    /// XML要素に定義されているオプション属性を返します。
    /// </summary>
    public IEnumerable<NodeOption> GetOptions(XElement xElement) {
        var attrs = xElement.Attributes().Select(attr => attr.Name.LocalName).ToHashSet();
        return _rule.NodeOptions.Where(opt => attrs.Contains(opt.AttributeName));
    }
    /// <summary>
    /// このルールで定義されているすべてのオプション属性
    /// </summary>
    public IEnumerable<NodeOption> NodeOptions => _rule.NodeOptions;

    /// <summary>
    /// CustomAttributes セクションに定義されているカスタム属性の一覧
    /// </summary>
    internal IReadOnlyList<NijoXmlCustomAttribute> CustomAttributes => _customAttributes.Value;
    private readonly Lazy<NijoXmlCustomAttribute[]> _customAttributes;

    /// <summary>
    /// XML要素に定義されているカスタム属性を返します。
    /// </summary>
    public IEnumerable<NijoXmlCustomAttribute> GetCustomAttributes(XElement xElement) {
        var specifiedAttrCustomIds = xElement
            .Attributes()
            .Select(attr => attr.Name.LocalName)
            .ToHashSet();
        return CustomAttributes
            .Where(def => specifiedAttrCustomIds.Contains(def.UniqueId!));
    }
    #endregion オプション属性


    #region Aggregate
    /// <summary>
    /// ルート集約や子集約を表すXML要素を <see cref="AggregateBase"/> のインスタンスに変換します。
    /// XML要素が集約を表すもので無かった場合は例外を送出します。
    /// </summary>
    internal AggregateBase ToAggregateBase(XElement xElement, ISchemaPathNode? previous) {
        var nodeType = GetNodeType(xElement);
        if (nodeType == E_NodeType.RootAggregate) {
            return new RootAggregate(xElement, this, previous);
        }
        if (nodeType == E_NodeType.ChildAggregate) {
            return new ChildAggregate(xElement, this, previous);
        }
        if (nodeType == E_NodeType.ChildrenAggregate) {
            return new ChildrenAggregate(xElement, this, previous);
        }
        throw new InvalidOperationException($"集約ではありません: {xElement}");
    }
    #endregion Aggregate


    #region ValueMember
    /// <summary>
    /// このスキーマで定義されている静的区分の種類を返します。
    /// </summary>
    /// <returns></returns>
    internal IReadOnlyDictionary<string, StaticEnumMember> GetStaticEnumMembers() => _staticEnumMembers.Value;
    private readonly Lazy<Dictionary<string, StaticEnumMember>> _staticEnumMembers;

    /// <summary>
    /// このスキーマで定義されている値オブジェクト型を返します。
    /// </summary>
    /// <returns></returns>
    internal IReadOnlyDictionary<string, ValueObjectMember> GetValueObjectMembers() => _valueObjectMembers.Value;
    private readonly Lazy<Dictionary<string, ValueObjectMember>> _valueObjectMembers;

    /// <summary>
    /// スキーマ解釈ルールとしてあらかじめ定められた値種別および静的区分の種類の一覧を返します。
    /// </summary>
    public IEnumerable<IValueMemberType> GetValueMemberTypes() {
        // 単語型など予め登録された型
        foreach (var type in _valueMemberTypes.Values) {
            yield return type;
        }
        // 列挙体
        foreach (var type in GetStaticEnumMembers().Values) {
            yield return type;
        }
        // 値オブジェクト型
        foreach (var type in GetValueObjectMembers().Values) {
            yield return type;
        }
    }

    /// <summary>
    /// ValueMemberを表すXML要素の種別（日付, 数値, ...等）を判別して返します。
    /// </summary>
    internal bool TryResolveMemberType(XElement xElement, out IValueMemberType valueMemberType) {
        var type = xElement.Attribute(ATTR_NODE_TYPE);
        if (type == null) {
            valueMemberType = null!;
            return false;
        }
        return TryResolveMemberType(type.Value, out valueMemberType);
    }
    /// <summary>
    /// nijo.xml で型を指定するときの型名（Type 属性の値）から、値の種別を判別して返します。
    /// </summary>
    internal bool TryResolveMemberType(string schemaTypeName, out IValueMemberType valueMemberType) {
        // 単語型など予め登録された型
        if (_valueMemberTypes.TryGetValue(schemaTypeName, out var vmType)) {
            valueMemberType = vmType;
            return true;
        }

        // 列挙体
        if (GetStaticEnumMembers().TryGetValue(schemaTypeName, out var enumMember)) {
            valueMemberType = enumMember;
            return true;
        }

        // 値オブジェクト型
        if (GetValueObjectMembers().TryGetValue(schemaTypeName, out var valueObjectMember)) {
            valueMemberType = valueObjectMember;
            return true;
        }

        // 解決できなかった
        valueMemberType = null!;
        return false;
    }
    #endregion ValueMember


    #region RefTo
    /// <summary>
    /// 参照先のXML要素を返します。
    /// </summary>
    internal XElement? FindRefTo(XElement xElement) {
        var type = xElement.Attribute(ATTR_NODE_TYPE) ?? throw new InvalidOperationException();
        var splitted = type.Value.Split(':');
        if (splitted.Length < 2) return null;
        var xPath = $"//{E_Section.DataStructures.ToXmlElementName()}/{splitted[1]}";
        return _refToCache.GetOrAdd(xPath, path => {
            return Document.Root?.XPathSelectElement(path);
        });
    }
    /// <summary>
    /// 引数の集約を参照している集約を探して返します。
    /// </summary>
    internal IEnumerable<XElement> FindRefFrom(XElement xElement) {
        return _refFromCache.GetOrAdd(xElement, el => {
            var fullPath = string.Join("/", el.AncestorsAndSelf().Reverse().Skip(2).Select(e => e.Name.LocalName));
            return Document.XPathSelectElements($"//{E_Section.DataStructures.ToXmlElementName()}//*[@{ATTR_NODE_TYPE}='{NODE_TYPE_REFTO}:{fullPath}']")?.ToArray() ?? [];
        });
    }
    /// <summary>
    /// ルート集約とその子孫に定義された外部参照のうち、参照先が存在し、かつ自身のツリー以外を指しているものを列挙します。
    /// 参照先が存在しない外部参照や自身のツリーを指す外部参照は、それ自体が検証エラーになるため含めません。
    /// </summary>
    internal IEnumerable<(XElement RefElement, XElement RefTo, XElement RefToRoot)> EnumerateRefsToOtherTrees(XElement rootAggregateElement) {
        foreach (var refElement in rootAggregateElement.Descendants()) {
            if (GetNodeType(refElement) != E_NodeType.Ref) continue;
            var refTo = FindRefTo(refElement);
            if (refTo == null) continue;
            var refToRoot = refTo.GetRootAggregateElement();
            if (refToRoot == rootAggregateElement) continue;
            yield return (refElement, refTo, refToRoot);
        }
    }
    private readonly ConcurrentDictionary<string, XElement?> _refToCache = new();
    private readonly ConcurrentDictionary<XElement, IReadOnlyCollection<XElement>> _refFromCache = new();
    #endregion RefTo


    #region ルート要素
    /// <summary>
    /// データ構造（IsStored, IsQueryable 属性の有無を問わない）のルート集約を、スキーマ定義上の登場順に返します。
    /// </summary>
    public IEnumerable<RootAggregate> GetDataStructures() {
        return GetRootElements(E_Section.DataStructures).Select(el => (RootAggregate)ToAggregateBase(el, null));
    }
    /// <summary>
    /// コマンドを、スキーマ定義上の登場順に返します。
    /// </summary>
    public IEnumerable<CommandRoot> GetCommands() {
        return GetRootElements(E_Section.Commands).Select(el => new CommandRoot(el, this));
    }
    /// <summary>
    /// 静的区分の種類を、スキーマ定義上の登場順に返します。
    /// </summary>
    public IEnumerable<StaticEnumRoot> GetStaticEnums() {
        return GetRootElements(E_Section.StaticEnums).Select(el => new StaticEnumRoot(el, this));
    }
    /// <summary>
    /// 値オブジェクトを、スキーマ定義上の登場順に返します。
    /// </summary>
    public IEnumerable<SectionRoot> GetValueObjects() {
        return GetRootElements(E_Section.ValueObjects).Select(el => new SectionRoot(el, this));
    }
    /// <summary>
    /// 定数のグループを、スキーマ定義上の登場順に返します。
    /// </summary>
    public IEnumerable<SectionRoot> GetConstants() {
        return GetRootElements(E_Section.Constants).Select(el => new SectionRoot(el, this));
    }
    /// <summary>
    /// テンプレート文字列のグループを、スキーマ定義上の登場順に返します。
    /// </summary>
    public IEnumerable<SectionRoot> GetTemplates() {
        return GetRootElements(E_Section.Templates).Select(el => new SectionRoot(el, this));
    }

    /// <summary>
    /// セクションの直下に定義されたルート要素を、スキーマ定義上の登場順に返します。
    /// </summary>
    internal IEnumerable<XElement> GetRootElements(E_Section section) {
        return Document.GetRootElements(section);
    }

    private readonly Lock _orderByDfLock = new();
    /// <summary>
    /// このルート要素の、ref-toによる外部参照の関係性に従った、
    /// 参照される方を先、参照する方を後、としたときの順番。
    /// DBに保存するデータ構造、それ以外のデータ構造、コマンドの順に並ぶ。
    /// </summary>
    public int GetIndexOfDataFlow(ISectionRoot root) {
        lock (_orderByDfLock) {
            if (_rootAggregateOrderCache == null) {
                _rootAggregateOrderCache = new();
                var dataStructures = GetDataStructures().ToList();

                // 1) DBに保存するデータ構造（外部参照の依存関係に基づく順序）
                // 列挙するたびにこのリストから集約をクリアしていき、
                // このリストから全ての集約が無くなったら列挙完了
                var rest = dataStructures
                    .Where(root => root.IsStored)
                    .Select(root => new {
                        root,
                        refTargets = root
                            .EnumerateThisAndDescendants()
                            .SelectMany(agg => agg.GetMembers())
                            .OfType<RefToMember>()
                            .Select(refTo => refTo.RefTo.GetRoot())
                            .ToHashSet(),
                    })
                    .ToList();

                var indexForStoredDataStructures = 0;
                while (true) {
                    if (rest.Count == 0) break;

                    var next = rest[indexForStoredDataStructures];

                    // 参照先集約が未処理ならば後回し
                    var notEnumerated = rest.Where(agg => next.refTargets.Contains(agg.root));
                    if (notEnumerated.Any()) {
                        // 集約間の循環参照が存在するなどの場合は無限ループが発生するので例外。
                        // なお循環参照はスキーマの検証でエラーにしている（DataStructuresSection.ValidateNoCircularReferences）
                        if (indexForStoredDataStructures + 1 >= rest.Count) throw new InvalidOperationException("集約間のデータの流れを決定できません。");

                        indexForStoredDataStructures++;
                        continue;
                    }

                    // 参照先集約が無い == nextは現在のrestの中で最上流の集約
                    _rootAggregateOrderCache.Add(next.root.XElement, _rootAggregateOrderCache.Count);

                    rest.Remove(next);
                    indexForStoredDataStructures = 0;
                }

                // 2) DBに保存しないデータ構造、コマンドの順に、それぞれスキーマ定義上の登場順
                var notStoredRoots = dataStructures
                    .Where(root => !root.IsStored)
                    .Select(root => root.XElement)
                    .Concat(GetCommands().Select(command => command.XElement));
                foreach (var element in notStoredRoots) {
                    _rootAggregateOrderCache.Add(element, _rootAggregateOrderCache.Count);
                }
            }
            return _rootAggregateOrderCache[root.XElement];
        }
    }
    private Dictionary<XElement, int>? _rootAggregateOrderCache;
    #endregion ルート要素


    #region 検証
    /// <summary>
    /// XMLドキュメントがスキーマ定義として不正な状態を持たないかを検証します。
    /// ソースコードの生成は、検証に成功したスキーマ定義に対してのみ行えます。
    /// </summary>
    /// <param name="errors">エラー</param>
    /// <returns>検証に成功したかどうか</returns>
    public bool TryValidate(out ValidationError[] errors) {
        var validationErrors = new SchemaValidationErrors();

        ValidateCustomAttributeDefinitions(validationErrors);

        var rootsBySection = Enum.GetValues<E_Section>().ToDictionary(
            section => section,
            section => (IReadOnlyList<XElement>)GetRootElements(section).ToArray());

        // ルート集約の物理名はセクションをまたいで一意でなければならない
        var rootPhysicalNames = new HashSet<string>();
        foreach (var root in rootsBySection.Values.SelectMany(roots => roots)) {
            var rootName = GetTypePhysicalName(root);
            if (!rootPhysicalNames.Add(rootName)) {
                validationErrors.Add(root, $"ルート集約の物理名'{rootName}'が重複しています。セクションをまたいでの重複もできません。");
            }

            // ルート集約の種類は属するセクションと IsStored, IsQueryable 属性で決まるため、Type 属性は使わない
            if (root.Attribute(ATTR_NODE_TYPE) != null) {
                validationErrors.AddAttributeError(root, ATTR_NODE_TYPE, $"ルート集約には {ATTR_NODE_TYPE} 属性を指定できません。");
            }
        }

        // セクション固有の検証
        foreach (var section in _rule.Sections) {
            section.Validate(rootsBySection[section.Kind], this, validationErrors);
        }

        // 属性単位の検証
        foreach (var element in rootsBySection.Values.SelectMany(roots => roots).SelectMany(root => root.DescendantsAndSelf())) {
            ValidateAttributes(element, validationErrors);
        }

        // 必須のカスタム属性がルート要素に指定されているかの検証
        foreach (var root in rootsBySection.Values.SelectMany(roots => roots)) {
            if (!NodeOptionTarget.TryCreate(root, GetNodeType(root), out var target)) continue;
            foreach (var customAttribute in CustomAttributes) {
                var error = customAttribute.ValidateRequired(root, target);
                if (error != null) validationErrors.Add(root, error);
            }
        }

        errors = validationErrors.ToArray();
        return errors.Length == 0;
    }

    /// <summary>
    /// CustomAttributes セクションに定義されたカスタム属性の定義自体を検証します。
    /// </summary>
    private void ValidateCustomAttributeDefinitions(SchemaValidationErrors errors) {
        var customAttributeElements = Document.Root?.Element(SECTION_CUSTOM_ATTRIBUTES)?.Elements().ToArray() ?? [];
        var customAttributes = CustomAttributes;
        if (customAttributeElements.Length != customAttributes.Count) return;

        for (int i = 0; i < customAttributes.Count; i++) {
            foreach (var error in customAttributes[i].ValidateThis(this, _rule)) {
                errors.Add(customAttributeElements[i], error);
            }
        }

        foreach (var attr in customAttributes.Where(a => a.IsValidation)) {
            if (string.IsNullOrWhiteSpace(attr.PhysicalName)) continue;
            if (!attr.PhysicalName.IsCSharpSafe()) {
                var el = customAttributeElements.FirstOrDefault(e => e.Name.LocalName == attr.UniqueId) ?? Document.Root ?? new XElement("root");
                errors.Add(el, $"カスタム属性 '{attr.PhysicalName}' の {nameof(attr.PhysicalName)} はC#の識別子として不正です。英数字とアンダースコアのみを使用し、先頭は英字またはアンダースコアにしてください。");
            }
        }
    }

    /// <summary>
    /// XML要素に指定されている属性それぞれについて、その場所に指定可能か、値が妥当かを検証します。
    /// </summary>
    private void ValidateAttributes(XElement element, SchemaValidationErrors errors) {
        if (!NodeOptionTarget.TryCreate(element, GetNodeType(element), out var target)) return;

        foreach (var attr in element.Attributes()) {
            // 名前空間宣言はスキーマのルールで定義された属性ではないのでスキップ
            if (attr.IsNamespaceDeclaration) continue;

            var attrName = attr.Name.LocalName;
            if (attrName == ATTR_NODE_TYPE || attrName == ATTR_UNIQUE_ID) continue;

            if (_nodeOptionsByName.Value.TryGetValue(attrName, out var opt)) {
                if (!opt.IsAvailable(target)) {
                    errors.AddAttributeError(element, attrName, "この属性はこの要素には指定できません。");
                    continue;
                }
                if (opt.Type == E_NodeOptionType.EnumSelect && opt.TypeEnumValues?.Contains(attr.Value) != true) {
                    errors.AddAttributeError(element, attrName, $"{string.Join(", ", opt.TypeEnumValues ?? [])} のいずれかを指定してください。");
                    continue;
                }
                opt.Validate(new() {
                    Value = attr.Value,
                    XElement = element,
                    Target = target,
                    AddError = err => errors.AddAttributeError(element, attrName, err),
                    SchemaParseContext = this,
                });

            } else if (_customAttributesByUniqueId.Value.TryGetValue(attrName, out var customAttr)) {
                if (!customAttr.IsAvailableFor(target)) {
                    errors.AddAttributeError(element, attrName, $"カスタム属性 '{customAttr.PhysicalName}' はこの要素では使用できません。");
                    continue;
                }
                foreach (var error in customAttr.ValidateModelElement(element, this)) {
                    errors.AddAttributeError(element, attrName, error);
                }

            } else {
                errors.AddAttributeError(element, attrName, "この属性は定義されていません。");
            }
        }
    }
    private readonly Lazy<Dictionary<string, NodeOption>> _nodeOptionsByName;
    private readonly Lazy<Dictionary<string, NijoXmlCustomAttribute>> _customAttributesByUniqueId;

    public class ValidationError {
        public required XElement XElement { get; init; }
        /// <summary>
        /// XML要素自体に対するエラー
        /// </summary>
        public required string[] OwnErrors { get; init; }
        /// <summary>
        /// 属性に対するエラー
        /// </summary>
        public required IReadOnlyDictionary<string, string[]> AttributeErrors { get; init; }

        public override string ToString() {
            return $"{XElement.AncestorsAndSelf().Reverse().Select(el => el.Name.LocalName).Join("/")}: {OwnErrors.Join(", ")}";
        }
    }
    #endregion 検証
}
