using Nijo.CodeGenerating;
using Nijo.DataStructures.Aggregates;
using Nijo.Parts.JavaScript;
using Nijo.SchemaParsing;
using Nijo.Util.DotnetEx;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Nijo.DataStructures.IsQueryable;

/// <summary>
/// 検索可能なデータ構造の子孫の <see cref="QueryableEditDto"/> に、親のデータ（Parent）を加えたもの。
/// 構造体が検索可能なデータ構造の子孫を EditDto で参照するときの型。
/// </summary>
/// <remarks>
/// <para>
/// 子孫だけを取り出すと、それがどの親に属するのかが分からなくなる。
/// Dto の子孫が Parent を持つのと同じ理由で、EditDto にも Parent を持たせる。
/// </para>
/// <para>
/// ツリーの中に埋め込まれる子孫の EditDto（<see cref="EditablePresentationObject.EditablePresentationObjectDescendant"/>）は
/// 親がすぐ外側にあるので Parent を持たない。そのため型を分ける。
/// </para>
/// <para>
/// Parent は参照のためだけのデータで、読み取り専用とする。型は Dto の Parent と同じで、親の Children は含まない
/// （理由は <see cref="SchemaPathNodeExtensions.IsReachedFromChild"/> を参照）。
/// 親のデータの読み込みや、編集状態のフラグの扱いは利用者に任せる。フレームワークはこの型の値を解釈しない。
/// </para>
/// </remarks>
internal sealed class QueryableEditDtoWithParent : ICreatablePresentationLayerStructure, IInstancePropertyOwnerMetadata {
    internal QueryableEditDtoWithParent(AggregateBase descendant) {
        if (descendant is RootAggregate) {
            throw new ArgumentException($"ルート集約には親が無い: {descendant}");
        }
        Aggregate = descendant;
        _editDto = new QueryableEditDto(descendant);
        // 経路を保ったまま作る。同じ子孫が複数の経路から参照されたとき、経路ごとに別のメンバーとして扱う必要があるため
        _dto = new QueryableDto.Entry(descendant);
        _parent = _dto.GetMembers().OfType<QueryableDto.DtoParentMember>().Single();
    }
    private readonly QueryableEditDto _editDto;
    private readonly QueryableDto.Entry _dto;
    private readonly QueryableDto.DtoParentMember _parent;

    public AggregateBase Aggregate { get; }
    public string CsClassName => $"{Aggregate.TypePhysicalName}EditDtoWithParent";
    public string TsTypeName => TypeScriptSectionRootModule.GetExportName(Aggregate, "EditDtoWithParent");
    public string TsNewObjectFunction => $"createNew{TsTypeName}";

    IEnumerable<IInstancePropertyMetadata> IPresentationLayerStructure.GetMembers() => GetMembers();
    IEnumerable<IInstancePropertyMetadata> IInstancePropertyOwnerMetadata.GetMembers() => GetMembers();
    private IEnumerable<IInstancePropertyMetadata> GetMembers() {
        yield return _parent;
        foreach (var member in ((IInstancePropertyOwnerMetadata)_editDto).GetMembers()) {
            yield return member;
        }
    }

    public string RenderTsNewObjectFunctionBody() {
        return $$"""
            {
              ...{{_editDto.TsNewObjectFunction}}(),
              {{_parent.PhysicalName}}: {{_dto.TsNewObjectFunction}}().{{_parent.PhysicalName}},
            }
            """;
    }

    #region レンダリング
    /// <summary>
    /// 引数のツリーのうち、構造体から EditDto で参照されている子孫を列挙します。
    /// </summary>
    internal static IEnumerable<QueryableEditDtoWithParent> EnumerateReferred(RootAggregate rootAggregate) {
        return rootAggregate
            .EnumerateDescendants()
            .Where(agg => agg.GetRefFroms().Any(refFrom => refFrom.Owner.GetRoot().XElement.IsStructure()
                                                       && refFrom.RefToObject == ObjectKind.EDIT_DTO))
            // ツリーを下りてきた経路のままだと親から来たことになり Parent が作られないので、経路を切ってエントリーにする
            .Select(agg => new QueryableEditDtoWithParent(agg.AsEntry()));
    }

    internal string RenderCSharp(CodeRenderingContext ctx) {
        return $$"""
            /// <summary>
            /// {{Aggregate.DisplayName}}のEditDtoに、親のデータを加えたもの。
            /// </summary>
            public partial class {{CsClassName}} : {{_editDto.CsClassName}} {
                /// <summary>
                /// 親のデータ。参照のためだけに持たせる読み取り専用のデータで、フレームワークはこの値を解釈しない。
                /// </summary>
                public {{_parent.CsClassName}} {{_parent.PhysicalName}} { get; init; } = new();
            }
            """;
    }

    internal string RenderTypeScriptType() {
        return $$"""
            /** {{Aggregate.DisplayName}}のEditDtoに、親のデータを加えたもの。 */
            export type {{TsTypeName}} = {{_editDto.TsTypeName}} & {
              /** 親のデータ。参照のためだけに持たせる読み取り専用のデータで、フレームワークはこの値を解釈しない。 */
              readonly {{_parent.PhysicalName}}: {{_dto.TsTypeName}}['{{_parent.PhysicalName}}']
            }
            """;
    }

    internal string RenderTypeScriptObjectCreationFunction() {
        return $$"""
            /** {{CsClassName}}を新規作成します。 */
            export function {{TsNewObjectFunction}}(): {{TsTypeName}} {
              return {{WithIndent(RenderTsNewObjectFunctionBody(), "  ")}}
            }
            """;
    }
    #endregion レンダリング
}
