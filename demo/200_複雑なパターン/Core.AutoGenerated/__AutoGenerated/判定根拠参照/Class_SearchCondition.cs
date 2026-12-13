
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
/// 判定根拠参照の一覧検索条件
/// </summary>
[NijoAttr.DbName("CRITERION_BASIS_REFERENCE"), NijoAttr.LatinName("Criterion Basis Reference"), NijoAttr.IsStored, NijoAttr.IsQueryable]
public partial class 判定根拠参照SearchCondition {
    /// <summary>絞り込み条件</summary>
    [JsonPropertyName("filter")]
    public 判定根拠参照SearchConditionFilter Filter { get; set; } = new();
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
[NijoAttr.DbName("CRITERION_BASIS_REFERENCE"), NijoAttr.LatinName("Criterion Basis Reference"), NijoAttr.IsStored, NijoAttr.IsQueryable]
public partial class 判定根拠参照SearchConditionFilter {
    [NijoAttr.DbName("BASIS"), NijoAttr.IsKey]
    public 保守計画SearchConditionFilter 参照先根拠 { get; set; } = new();
    [NijoAttr.DbName("REFERENCE_DETAILS")]
    public 参照明細SearchConditionFilter 参照明細 { get; set; } = new();
}
[NijoAttr.DbName("REFERENCE_DETAILS")]
public partial class 参照明細SearchConditionFilter {
    [NijoAttr.DbName("DETAIL_NO"), NijoAttr.IsKey]
    public FromTo<int?>? 明細番号 { get; set; }
    [NijoAttr.DbName("EVALUATION")]
    public 措置評価SearchConditionFilter 関連措置評価 { get; set; } = new();
}
#endregion 検索条件フィルター
