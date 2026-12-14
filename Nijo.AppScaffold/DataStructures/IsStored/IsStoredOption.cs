using Nijo.CodeGenerating;
using Nijo.DataStructures.IsQueryable;
using Nijo.DataStructures.Members;
using Nijo.Parts.CSharp;
using Nijo.Parts.Common;
using Nijo.SchemaParsing;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using System;
using Nijo.DataStructures.Aggregates;

namespace Nijo.DataStructures.IsStored;

/// <summary>
/// データ構造をDBに保存することを表す属性
/// </summary>
internal sealed class IsStoredOption : FeatureOption {
    internal const string ATTRIBUTE_NAME = "IsStored";

    public override string AttributeName => ATTRIBUTE_NAME;
    public override string DisplayName => "DBに保存する";
    public override E_NodeOptionType Type => E_NodeOptionType.Boolean;
    public override string HelpText => $$"""
        このデータ構造をDBに保存することを表します。
        RDBMSのテーブル定義やEntity Framework Coreのエンティティ、新規登録・更新・削除に使うコマンドが生成されます。
        {{IsQueryableOption.ATTRIBUTE_NAME}} と同時に指定した場合、テーブルと全く同じ形の検索処理や編集用DTOも生成されます。
        これはきわめて単純なマスタデータなど、データベース上のデータ構造とそれを表示・編集する画面のデータ構造が完全一致する場合を想定しています。
        """;

    public override bool IsAvailable(NodeOptionTarget target) {
        return target.Section == E_Section.DataStructures && target.NodeType == E_NodeType.RootAggregate;
    }

    public override void ValidateRootAggregate(XElement rootAggregateElement, SchemaParseContext context, SchemaValidationErrors errors) {
        // ルートとChildrenはキー必須。子集約にキーを指定できないことは IsKey 属性の側で検証する
        var rootAndChildren = rootAggregateElement
            .DescendantsAndSelf()
            .Where(el => el == rootAggregateElement || context.GetNodeType(el) == E_NodeType.ChildrenAggregate);
        foreach (var el in rootAndChildren) {
            if (!el.Elements().Any(member => member.Attribute(IsKeyOption.ATTRIBUTE_NAME) != null)) {
                errors.Add(el, "キーが指定されていません。");
            }
        }

        ValidateRefTo(rootAggregateElement, context, errors);
    }

    /// <summary>
    /// DBに保存するデータ構造からの外部参照の制約を検証します。
    /// </summary>
    private static void ValidateRefTo(XElement rootAggregateElement, SchemaParseContext context, SchemaValidationErrors errors) {
        var isQueryable = rootAggregateElement.IsQueryable();
        foreach (var (refElement, _, refToRoot) in context.EnumerateRefsToOtherTrees(rootAggregateElement)) {
            var refToIsStored = refToRoot.IsStored();
            var refToIsQueryable = refToRoot.IsQueryable();
            var refToIsView = refToRoot.Attribute(MapToViewOption.ATTRIBUTE_NAME) != null;

            // DBに保存するデータ構造からは、DBに保存するデータ構造またはビューにマッピングされるデータ構造しか参照できない
            if (!refToIsStored && !(refToIsQueryable && refToIsView)) {
                errors.Add(refElement, $"{ATTRIBUTE_NAME}属性が指定されたデータ構造からは、{ATTRIBUTE_NAME}属性が指定されたデータ構造、またはビューにマッピングされるデータ構造しか参照できません。");
                continue;
            }

            // DBに保存し、画面からも検索するデータ構造から、画面から検索しない、DBに保存するデータ構造への参照を禁止。DTOなどが生成されないので
            if (isQueryable && refToIsStored && !refToIsQueryable) {
                errors.Add(refElement, $"{ATTRIBUTE_NAME}属性と{IsQueryableOption.ATTRIBUTE_NAME}属性が両方指定されたデータ構造からは、{ATTRIBUTE_NAME}属性のみが指定されたデータ構造を参照できません。");
            }
        }
    }

    public override void Render(CodeRenderingContext ctx, RootAggregate rootAggregate, SourceFileBySectionRoot aggregateFile) {
        // データ型: EFCore Entity
        var efCoreEntity = new EFCoreEntity(rootAggregate);
        aggregateFile.AddCSharpClass(EFCoreEntity.RenderClassDeclaring(efCoreEntity, ctx), "Class_EFCoreEntity");
        ctx.Use<DbContextClass>().AddEntities(efCoreEntity.EnumerateThisAndDescendants());

        // データ型: SaveCommand
        aggregateFile.AddCSharpClass(SaveCommand.RenderAll(rootAggregate, ctx), "Class_SaveCommand");

        // データ型: SaveCommandメッセージ
        var saveCommandMessage = new SaveCommandMessageContainer(rootAggregate);
        aggregateFile.AddCSharpClass(SaveCommandMessageContainer.RenderTree(rootAggregate), "Class_SaveCommandMessage");
        ctx.Use<MessageContainer.BaseClass>()
            .Register(saveCommandMessage.CsClassName, saveCommandMessage.CsClassName);

        // 処理: 更新開始時の読み込み処理
        aggregateFile.AddCSharpClass(LoadForEdit.Render(rootAggregate, ctx), "LoadForEdit");

        // データ型: コマンドの読み込みやほかの集約からの参照に使われるキー
        aggregateFile.AddCSharpClass(KeyClass.KeyClassEntry.RenderClassDeclaringRecursively(rootAggregate, ctx), "Class_KeyClass");

        // カスタムロジック用モジュール
        ctx.Use<CommandQueryMappings>().AddStoredDataStructure(rootAggregate);
    }

    public override void RenderCommon(CodeRenderingContext ctx) {
        // 更新開始時の読み込み処理
        ctx.CoreLibrary(dir => {
            dir.Directory("Util", utilDir => {
                utilDir.Generate(LoadForEdit.RenderPredicate(ctx));
            });
        });
    }
}
