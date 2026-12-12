using Nijo.Parts.JavaScript;
using Nijo.CodeGenerating;
using Nijo.DataStructures.IsStored;
using Nijo.DataStructures.Members;
using Nijo.Parts.CSharp;
using Nijo.Parts.Common;
using Nijo.SchemaParsing;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using System;
using Nijo.DataStructures.Aggregates;
using Nijo.DataStructures;

namespace Nijo.DataStructures.IsQueryable;

/// <summary>
/// データ構造が画面や帳票から検索・照会されることを表す属性
/// </summary>
internal sealed class IsQueryableOption : FeatureOption {
    internal const string ATTRIBUTE_NAME = "IsQueryable";

    public override string AttributeName => ATTRIBUTE_NAME;
    public override string DisplayName => "検索可能";
    public override E_NodeOptionType Type => E_NodeOptionType.Boolean;
    public override string HelpText => $$"""
        このデータ構造が画面や帳票から検索・照会されることを表します。
        検索条件、検索処理、画面で編集するためのオブジェクト（EditDto）などが生成されます。
        {{IsStoredOption.ATTRIBUTE_NAME}} が指定されていない場合、各項目をどのテーブルから取得するかを定義する処理は手動で実装する必要があります。
        {{IsStoredOption.ATTRIBUTE_NAME}} と同時に指定した場合の挙動は {{IsStoredOption.ATTRIBUTE_NAME}} の説明を参照してください。
        """;

    public override bool IsAvailable(NodeOptionTarget target) {
        return target.Section == E_Section.DataStructures && target.NodeType == E_NodeType.RootAggregate;
    }

    public override void ValidateRootAggregate(XElement rootAggregateElement, SchemaParseContext context, SchemaValidationErrors errors) {
        // IsStored 属性と同時に指定された場合、データ構造の形はデータベース上のテーブルと同じになるため、IsStored 属性の側の検証に従う
        if (rootAggregateElement.IsStored()) return;

        // ビューにマッピングされる場合のキーと ref-to のチェック。キーを指定できる場所は IsKey 属性の側で検証する
        var isView = rootAggregateElement.Attribute(MapToViewOption.ATTRIBUTE_NAME) != null;

        if (isView) {
            // ビューの場合でもChildrenがある場合はキーが必要
            var hasChildOrChildren = rootAggregateElement
                .Descendants()
                .Any(el => el.Attribute(SchemaParseContext.ATTR_NODE_TYPE)?.Value == SchemaParseContext.NODE_TYPE_CHILD
                        || el.Attribute(SchemaParseContext.ATTR_NODE_TYPE)?.Value == SchemaParseContext.NODE_TYPE_CHILDREN);

            if (hasChildOrChildren) {
                // ルートとChildrenはキー必須
                var rootAndChildren = rootAggregateElement
                    .DescendantsAndSelf()
                    .Where(el => el.Parent?.Parent == el.Document?.Root
                              || el.Attribute(SchemaParseContext.ATTR_NODE_TYPE)?.Value == SchemaParseContext.NODE_TYPE_CHILDREN);
                foreach (var el in rootAndChildren) {
                    var hasKey = el.Elements().Any(member => member.Attribute(IsKeyOption.ATTRIBUTE_NAME) != null);

                    if (!hasKey) {
                        errors.Add(el, "Child/Childrenがあるビューにマッピングされるデータ構造にはキーが必要です。");
                    }
                }
            }

            // キーなしのビューからのref-toを禁止
            var hasAnyKey = rootAggregateElement
                .DescendantsAndSelf()
                .Any(el => el.Elements().Any(member => member.Attribute(IsKeyOption.ATTRIBUTE_NAME) != null));

            if (!hasAnyKey) {
                // 自身と子孫のすべてにキーがない場合、ref-toをチェック
                var refToMembers = rootAggregateElement
                    .Descendants()
                    .Where(member => member.Attribute(SchemaParseContext.ATTR_NODE_TYPE)?.Value?.StartsWith(SchemaParseContext.NODE_TYPE_REFTO + ":") == true)
                    .ToList();

                foreach (var refToMember in refToMembers) {
                    errors.Add(refToMember, "キーが定義されていないビューからは他の集約を参照(ref-to)できません。EF Coreの制約により、キーレスエンティティからのナビゲーションプロパティはサポートされていません。");
                }
            }
        }

        // 外部参照のチェック
        ValidateRefTo(rootAggregateElement, context, errors);
    }

    public override void Render(CodeRenderingContext ctx, RootAggregate rootAggregate, SourceFileBySectionRoot aggregateFile) {
        // データ型: 検索条件クラス
        // - CS
        // - TS
        //   - export type 検索条件型
        //   - export type ソート可能メンバー型
        // - TS側オブジェクト作成関数
        var searchCondition = new SearchCondition.Entry(rootAggregate);
        aggregateFile.AddCSharpClass(SearchCondition.Entry.RenderCSharpRecursively(rootAggregate, ctx), "Class_SearchCondition");
        aggregateFile.AddTypeScriptTypeDef(SearchCondition.Entry.RenderTypeScriptRecursively(rootAggregate, ctx));
        aggregateFile.AddTypeScriptTypeDef(searchCondition.RenderTypeScriptSortableMemberType());
        aggregateFile.AddTypeScriptFunction(searchCondition.RenderNewObjectFunction());

        // データ型: 検索条件メッセージ
        var searchConditionMessages = new SearchConditionMessageContainer(rootAggregate);
        aggregateFile.AddCSharpClass(SearchConditionMessageContainer.RenderCSharpRecursively(rootAggregate), "Class_SearchConditionMessage");
        ctx.Use<MessageContainer.BaseClass>().Register(searchConditionMessages.CsClassName, searchConditionMessages.CsClassName);

        // データ型: 検索結果クラス
        // ※ ビューにマッピングされる場合はSearchResultのEFCoreエンティティも生成する
        var searchResult = new SearchResult(rootAggregate);
        aggregateFile.AddCSharpClass(searchResult.RenderTree(ctx), "Class_SearchResult");
        if (rootAggregate.IsView) {
            ctx.Use<DbContextClass>().AddEntities(searchResult.EnumerateThisAndChildren());
        }

        // データ型: 編集する形 EditDto
        // - 定義(CS, TS): 値 + 状態(existsInDB, willBeChanged, willBeDeleted)
        // - ディープイコール関数
        // - TS側オブジェクト作成関数
        // - 変換処理: SearchResult => EditDto
        // 一覧検索の結果として必要なので、どこから参照されているかに関係なく常に生成する
        var editDto = new QueryableEditDto(rootAggregate);
        aggregateFile.AddCSharpClass(QueryableEditDto.RenderCSharpRecursively(rootAggregate, ctx), "Class_EditDto");
        aggregateFile.AddTypeScriptTypeDef(QueryableEditDto.RenderTypeScriptRecursively(rootAggregate, ctx));
        aggregateFile.AddTypeScriptFunction(EditablePresentationObject.RenderTsNewObjectFunctionRecursively(editDto, ctx));
        aggregateFile.AddTypeScriptFunction(new DeepEqualFunction(editDto).Render(ctx));

        // データ型: EditDto, Dto に対するメッセージ
        var messages = new QueryableMessageContainer(rootAggregate);
        aggregateFile.AddCSharpClass(QueryableMessageContainer.RenderCSharpRecursively(rootAggregate), "Class_Messages");
        ctx.Use<MessageContainer.BaseClass>().Register(messages.CsClassName, messages.CsClassName);

        // 検索処理
        // - AppSrv
        //   - 検索条件の検証
        //   - CreateQuerySource
        //   - AppendWhereClause
        //   - Sort
        //   - Paging
        var searchProcessing = new SearchProcessing(rootAggregate);
        aggregateFile.AddAppSrvMethod(searchProcessing.RenderAppSrvMethods(ctx), "検索処理");

        // データ型: 編集しない形 Dto と、その参照検索処理
        // - データ型
        // - TS側オブジェクト作成関数
        // - 参照検索処理
        aggregateFile.AddCSharpClass(QueryableDto.RenderCSharpRecursively(rootAggregate, ctx), "Class_Dto");
        aggregateFile.AddTypeScriptTypeDef(QueryableDto.RenderTypeScriptRecursively(rootAggregate, ctx));
        aggregateFile.AddTypeScriptFunction(QueryableDto.RenderTypeScriptFunctionsRecursively(rootAggregate, ctx));
        aggregateFile.AddAppSrvMethod(SearchProcessingRefs.RenderAppSrvMethodRecursively(rootAggregate, ctx), "参照検索処理");

        // データ型: 構造体から子孫を EditDto で参照するときの、親のデータを加えた EditDto
        foreach (var editDtoWithParent in QueryableEditDtoWithParent.EnumerateReferred(rootAggregate)) {
            aggregateFile.AddCSharpClass(editDtoWithParent.RenderCSharp(ctx), "Class_EditDtoWithParent");
            aggregateFile.AddTypeScriptTypeDef(editDtoWithParent.RenderTypeScriptType());
            aggregateFile.AddTypeScriptFunction(editDtoWithParent.RenderTypeScriptObjectCreationFunction());
        }

        // 一覧検索と参照検索をクエリ・コマンドの一覧に登録
        ctx.Use<OperationCatalog>().Add(rootAggregate, [
            searchProcessing.ToCatalogDefinition(),
            .. SearchProcessingRefs.ToCatalogDefinitionsRecursively(rootAggregate),
        ]);

        // データ型: ほかの集約から参照されるときのキー
        if (rootAggregate.IsView) {
            aggregateFile.AddCSharpClass(KeyClass.KeyClassEntry.RenderClassDeclaringRecursively(rootAggregate, ctx), "Class_KeyClass");
        }

        // UI用モジュール
        // - EditDto等のマッピングオブジェクト
        // - React Router のURL定義
        // - ナビゲーション用関数
        // など
        ctx.Use<CommandQueryMappings>()
            .AddQueryModel(rootAggregate);

        // 定数: メタデータ
        aggregateFile.AddTypeScriptFunction(AggregateMetadata.RenderTsConstant(rootAggregate, editDto, searchCondition.FilterRoot, ctx));
    }

    public override void RenderCommon(CodeRenderingContext ctx) {
        ctx.Use<DeepEqualFunction.OptionType>();

        ctx.CoreLibrary(dir => {
            dir.Directory("Util", utilDir => {
                utilDir.Generate(SearchProcessingReturn.RenderCSharp(ctx)); // 一覧検索の戻り値の型
            });
        });
        ctx.ReactProject(dir => {
            dir.Generate(SearchCondition.Entry.RenderTsBaseType()); // 検索条件の基底型
            dir.Generate(SearchProcessingReturn.RenderTypeScript()); // 一覧検索の戻り値の型
        });
        ctx.Use<IndexTs>()
            .AddModule(SearchCondition.Entry.TS_BASE_TYPE_FILE_NAME)
            .AddModule(SearchProcessingReturn.TS_FILE_NAME);
    }

    /// <summary>
    /// IsQueryable 属性のみが指定されたデータ構造の外部参照をチェックします
    /// </summary>
    private static void ValidateRefTo(XElement rootAggregateElement, SchemaParseContext context, SchemaValidationErrors errors) {
        foreach (var (refElement, _, refToRoot) in context.EnumerateRefsToOtherTrees(rootAggregateElement)) {
            if (!refToRoot.IsQueryable()) {
                errors.Add(refElement, $"{ATTRIBUTE_NAME}属性が指定されたデータ構造からは、同じく{ATTRIBUTE_NAME}属性が指定されたデータ構造しか参照できません。");
            }
        }
    }
}
