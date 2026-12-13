
// このファイルは自動生成されました。このファイルの内容を直接書き換えても、次回の自動生成処理で上書きされるのでご注意ください。
// ※ このファイルを生成したクラス  : DataStructuresSection.cs
// ※ このファイルを生成したメソッド: Render
// ※ このファイルを生成した nijo のバージョン: 0.0.0-dev

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Logging;

namespace MyApp;


#region 検索条件エントリーポイント
/// <summary>
/// 措置評価の一覧検索条件
/// </summary>
[NijoAttr.DbName("ACTION_EVALUATION"), NijoAttr.LatinName("Action Evaluation"), NijoAttr.IsStored, NijoAttr.IsQueryable]
public partial class 措置評価SearchCondition {
    /// <summary>絞り込み条件</summary>
    [JsonPropertyName("filter")]
    public 措置評価SearchConditionFilter Filter { get; set; } = new();
    /// <summary>並び順</summary>
    [JsonPropertyName("sort")]
    public List<string> Sort { get; set; } = [];
    /// <summary>ページングに使用。検索結果のうち先頭から何件スキップするか。</summary>
    [JsonPropertyName("skip")]
    public int? Skip { get; set; }
    /// <summary>ページングに使用。検索結果のうち先頭から何件抽出するか。</summary>
    [JsonPropertyName("take")]
    public int? Take { get; set; }
}
#endregion 検索条件エントリーポイント

#region 検索条件フィルター
[NijoAttr.DbName("ACTION_EVALUATION"), NijoAttr.LatinName("Action Evaluation"), NijoAttr.IsStored, NijoAttr.IsQueryable]
public partial class 措置評価SearchConditionFilter {
    [NijoAttr.DbName("EVAL_DOCUMENT"), NijoAttr.IsKey]
    public 措置結果SearchConditionFilter 評価対象資料 { get; set; } = new();
    [NijoAttr.DbName("EVAL_DATE")]
    public FromTo<DateOnly?>? 評価日 { get; set; }
    [NijoAttr.DbName("EVAL_STAFF_ID")]
    public 医療従事者マスタSearchConditionFilter 評価者 { get; set; } = new();
    [NijoAttr.DbName("EVAL_DETAILS")]
    public 評価明細SearchConditionFilter 評価明細 { get; set; } = new();
}
[NijoAttr.DbName("EVAL_DETAILS")]
public partial class 評価明細SearchConditionFilter {
    [NijoAttr.DbName("DETAIL_NO"), NijoAttr.IsKey]
    public FromTo<int?>? 明細番号 { get; set; }
    [NijoAttr.DbName("REF_HISTORY")]
    public 医療機器マスタSearchConditionFilter 参照履歴 { get; set; } = new();
    [NijoAttr.DbName("SCORE")]
    public FromTo<int?>? 点数 { get; set; }
}
#endregion 検索条件フィルター
