using Nijo.DataStructures.Aggregates;
using Nijo.DataStructures.IsQueryable;
using Nijo.DataStructures.Structure;
using Nijo.SchemaParsing;
using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Nijo.DataStructures;

/// <summary>
/// データ構造から生成されるオブジェクトのうち、ほかの場所から型として指定できるものの種類。
/// コマンドの Parameter, ReturnValue 属性の「データ構造名:種類」の「種類」と、構造体の外部参照の RefToObject 属性の値に使う。
/// </summary>
/// <remarks>
/// 種類は、画面で編集するための状態を持つかどうかで分ける。
/// 書き換えられるかどうかではない（<see cref="DTO"/> もプログラムからは書き換えられる）。
///
/// 種類は省略できず、常に明示する。
/// スキーマは主に GUI から編集するので、省略時の推論は書く手間を減らさない一方で、
/// 「何も書かないと何になるか」という暗黙の決まりを利用者に覚えさせることになるため。
/// </remarks>
internal static class ObjectKind {
    /// <summary>
    /// 編集用の状態を持たない、データだけのオブジェクト。
    /// バッチ処理や外部システムとの連携のような画面以外での受け渡しと、既存データを選んで指すだけの外部参照に使う。
    /// </summary>
    internal const string DTO = "Dto";
    /// <summary>
    /// データに加えて、画面で編集するための状態（新規か既存か、変更・削除の予定など）を持つオブジェクト。
    /// </summary>
    internal const string EDIT_DTO = "EditDto";
    /// <summary>
    /// 画面から検索するデータ構造の検索条件。
    /// </summary>
    internal const string SEARCH_CONDITION = "SearchCondition";

    /// <summary>
    /// 引数のデータ構造をコマンドの引数・戻り値にするときに指定できる種類を返します。
    /// </summary>
    /// <remarks>
    /// 構造体にも画面から検索するデータ構造にも、DTOと編集用DTOの両方を用意する。
    /// 例えば外部システムから呼ぶコマンドならDTOを、画面のフォームから呼ぶコマンドなら編集用DTOを選ぶ。
    /// DBに保存するだけのデータ構造（IsStored のみ）は画面向けのオブジェクトを持たないので、指定できない。
    /// </remarks>
    internal static IReadOnlyList<string> GetAvailableForCommand(XElement rootAggregateElement) {
        if (rootAggregateElement.IsQueryable()) return [DTO, EDIT_DTO, SEARCH_CONDITION];
        if (rootAggregateElement.IsStructure()) return [DTO, EDIT_DTO];
        return [];
    }

    /// <summary>
    /// 構造体からの外部参照の RefToObject 属性に指定できる種類。
    /// </summary>
    /// <remarks>
    /// 検索条件は指定できない。構造体の中に検索条件を入れる用途がまだ無く、
    /// 構造体のメッセージやメタデータも、検索条件を入れ子にする形には対応していないため。
    /// </remarks>
    internal static IReadOnlyList<string> AvailableForRefTo { get; } = [DTO, EDIT_DTO];

    /// <summary>
    /// 構造体からの外部参照の、RefToObject 属性で指定された参照先のオブジェクトを返します。
    /// </summary>
    internal static ICreatablePresentationLayerStructure CreateRefToFromStructure(RefToMember refTo) {
        var kind = refTo.RefToObject
            ?? throw new InvalidOperationException($"構造体からの外部参照には {Members.RefToObjectOption.ATTRIBUTE_NAME} 属性の指定が必須: {refTo}");
        return Create(kind, refTo.RefTo);
    }

    /// <summary>
    /// 引数の集約から生成される、指定された種類のオブジェクトを返します。
    /// </summary>
    internal static ICreatablePresentationLayerStructure Create(string kind, AggregateBase aggregate) {
        var root = aggregate.GetRoot();
        if (!root.IsStored && !root.IsQueryable) {
            if (aggregate is not RootAggregate rootAggregate) {
                throw new InvalidOperationException($"構造体の子孫はオブジェクトの種類を指定して参照できません: {aggregate}");
            }
            return kind switch {
                DTO => new StructureDto(rootAggregate),
                EDIT_DTO => new StructureEditDto(rootAggregate),
                _ => throw new InvalidOperationException($"構造体から生成されないオブジェクトの種類: {kind}"),
            };
        }
        if (root.IsQueryable) {
            return kind switch {
                DTO => new QueryableDto.Entry(aggregate),
                // 子孫を取り出すときは、どの親に属するのかが分かるよう親のデータを加える
                EDIT_DTO => aggregate is RootAggregate
                    ? new QueryableEditDto(aggregate)
                    : new QueryableEditDtoWithParent(aggregate),
                SEARCH_CONDITION => new SearchCondition.Entry(root),
                _ => throw new InvalidOperationException($"画面から検索するデータ構造から生成されないオブジェクトの種類: {kind}"),
            };
        }
        throw new InvalidOperationException($"DBに保存するだけのデータ構造からは画面向けのオブジェクトが生成されません: {aggregate}");
    }
}
