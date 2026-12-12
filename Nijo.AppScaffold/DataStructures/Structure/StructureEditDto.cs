using System;
using System.Linq;
using Nijo.CodeGenerating;
using Nijo.Parts.JavaScript;
using Nijo.DataStructures.IsQueryable;
using Nijo.DataStructures.Aggregates;
using Nijo.DataStructures;

namespace Nijo.DataStructures.Structure;

/// <summary>
/// 構造体がコマンドの引数になる場合の、画面上での編集用オブジェクト。
/// 単なるデータだけでなく、保存時に削除するかどうかのフラグなど、編集のための仕組みも持つ。
/// </summary>
internal class StructureEditDto : EditablePresentationObject {
    internal StructureEditDto(AggregateBase aggregate) : base(aggregate) { }

    internal override string CsClassName => $"{Aggregate.TypePhysicalName}EditDto";
    internal override string TsTypeName => TypeScriptSectionRootModule.GetExportName(Aggregate, "EditDto");

    internal override bool HasVersion => false;
    #region レンダリング
    internal static string RenderCSharpRecursively(RootAggregate rootAggregate, CodeRenderingContext ctx) {
        var tree = rootAggregate
            .EnumerateThisAndDescendants()
            .Select<AggregateBase, EditablePresentationObject>(agg => agg switch {
                RootAggregate root => new StructureEditDto(root),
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
                RootAggregate root => new StructureEditDto(root),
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
