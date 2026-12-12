using Nijo.CodeGenerating;
using Nijo.Parts.JavaScript;
using Nijo.Util.DotnetEx;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nijo.DataStructures.Aggregates;
using Nijo.DataStructures;

namespace Nijo.DataStructures.IsQueryable {
    /// <summary>
    /// 検索可能なデータ構造の EditDto。画面で編集するための状態を持つ。
    /// </summary>
    internal class QueryableEditDto : EditablePresentationObject {

        internal QueryableEditDto(AggregateBase aggregate) : base(aggregate) { }

        /// <summary>C#クラス名</summary>
        internal override string CsClassName => $"{Aggregate.TypePhysicalName}EditDto";
        /// <summary>TypeScript型名</summary>
        internal override string TsTypeName => TypeScriptSectionRootModule.GetExportName(Aggregate, "EditDto");

        /// <summary>楽観排他制御用のバージョンを持つかどうか</summary>
        internal override bool HasVersion => Aggregate is RootAggregate rootAggregate
                                          && rootAggregate.IsStored
                                          && rootAggregate.IsQueryable;


        #region レンダリング
        internal static string RenderCSharpRecursively(RootAggregate rootAggregate, CodeRenderingContext ctx) {
            var tree = rootAggregate
                .EnumerateThisAndDescendants()
                .Select<AggregateBase, EditablePresentationObject>(agg => agg switch {
                    RootAggregate root => new QueryableEditDto(root),
                    ChildAggregate child => new EditablePresentationObjectChildDescendant(child),
                    ChildrenAggregate children => new EditablePresentationObjectChildrenDescendant(children),
                    _ => throw new InvalidOperationException(),
                });

            return $$"""
                #region EditDto
                {{tree.SelectTextTemplate(disp => $$"""
                {{disp.RenderCSharpDeclaring(ctx)}}
                """)}}
                #endregion EditDto
                """;
        }
        internal static string RenderTypeScriptRecursively(RootAggregate rootAggregate, CodeRenderingContext ctx) {
            var tree = rootAggregate
                .EnumerateThisAndDescendants()
                .Select<AggregateBase, EditablePresentationObject>(agg => agg switch {
                    RootAggregate root => new QueryableEditDto(root),
                    ChildAggregate child => new EditablePresentationObjectChildDescendant(child),
                    ChildrenAggregate children => new EditablePresentationObjectChildrenDescendant(children),
                    _ => throw new InvalidOperationException(),
                });

            return $$"""
                //#region EditDto
                {{tree.SelectTextTemplate(disp => $$"""
                {{disp.RenderTypeScriptType(ctx)}}
                """)}}
                //#endregion EditDto
                """;
        }
        #endregion レンダリング
    }
}
