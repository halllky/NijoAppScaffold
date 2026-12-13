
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
/// 保守計画の一覧検索条件
/// </summary>
[NijoAttr.LatinName("Maintenance Plan"), NijoAttr.IsStored, NijoAttr.IsQueryable, NijoAttr.UseSoftDelete]
public partial class 保守計画SearchCondition {
    /// <summary>絞り込み条件</summary>
    [JsonPropertyName("filter")]
    public 保守計画SearchConditionFilter Filter { get; set; } = new();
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
[NijoAttr.LatinName("Maintenance Plan"), NijoAttr.IsStored, NijoAttr.IsQueryable, NijoAttr.UseSoftDelete]
public partial class 保守計画SearchConditionFilter {
    [NijoAttr.DbName("PLAN_ID"), NijoAttr.IsKey, NijoAttr.IsNotNull, NijoAttr.MaxLength(20)]
    public string? 保守計画ID { get; set; }
    [NijoAttr.DbName("PLAN_NAME"), NijoAttr.MaxLength(100)]
    public string? 計画名 { get; set; }
    [NijoAttr.DbName("PROCESS")]
    public 作業工程SearchConditionFilter 作業工程 { get; set; } = new();
}
[NijoAttr.DbName("PROCESS")]
public partial class 作業工程SearchConditionFilter {
    [NijoAttr.DbName("PROCESS_NO"), NijoAttr.IsKey]
    public FromTo<int?>? 工程番号 { get; set; }
    [NijoAttr.DbName("PROCESS_NAME"), NijoAttr.MaxLength(100)]
    public string? 工程名 { get; set; }
    [NijoAttr.DbName("PROCEDURE")]
    public 作業手順SearchConditionFilter 作業手順 { get; set; } = new();
    [NijoAttr.DbName("WORK_TEAM")]
    public 作業体制SearchConditionFilter 作業体制 { get; set; } = new();
}
[NijoAttr.DbName("PROCEDURE")]
public partial class 作業手順SearchConditionFilter {
    [NijoAttr.DbName("PROCEDURE_NO"), NijoAttr.IsKey]
    public FromTo<int?>? 手順番号 { get; set; }
    [NijoAttr.DbName("PROCEDURE_TEXT"), NijoAttr.MaxLength(1000)]
    public string? 手順内容 { get; set; }
    [NijoAttr.DbName("CHECK_ITEM")]
    public 確認項目SearchConditionFilter 確認項目 { get; set; } = new();
}
[NijoAttr.DbName("CHECK_ITEM")]
public partial class 確認項目SearchConditionFilter {
    [NijoAttr.DbName("CHECK_ITEM_NO"), NijoAttr.IsKey]
    public FromTo<int?>? 確認項目番号 { get; set; }
    [NijoAttr.DbName("CHECK_TEXT"), NijoAttr.MaxLength(100)]
    public string? 確認内容 { get; set; }
    [NijoAttr.DbName("CRITERION")]
    public 判定基準SearchConditionFilter 判定基準 { get; set; } = new();
}
[NijoAttr.DbName("CRITERION")]
public partial class 判定基準SearchConditionFilter {
    [NijoAttr.DbName("CRITERION_NO"), NijoAttr.IsKey]
    public FromTo<int?>? 判定基準番号 { get; set; }
    [NijoAttr.DbName("THRESHOLD")]
    public FromTo<decimal?>? 基準値 { get; set; }
    [NijoAttr.DbName("CRITERION_BASIS")]
    public 判定根拠SearchConditionFilter 判定根拠 { get; set; } = new();
}
[NijoAttr.DbName("CRITERION_BASIS")]
public partial class 判定根拠SearchConditionFilter {
    [NijoAttr.DbName("BASIS_NO"), NijoAttr.IsKey]
    public FromTo<int?>? 根拠番号 { get; set; }
    [NijoAttr.DbName("BASIS_DOCUMENT"), NijoAttr.MaxLength(100)]
    public string? 根拠文書 { get; set; }
    [NijoAttr.DbName("CONFIRMED_BY")]
    public 医療従事者マスタSearchConditionFilter 確認者 { get; set; } = new();
}
[NijoAttr.DbName("WORK_TEAM")]
public partial class 作業体制SearchConditionFilter {
    [NijoAttr.DbName("LEADER_NAME"), NijoAttr.MaxLength(50)]
    public string? 責任者名 { get; set; }
    [NijoAttr.DbName("WORKER")]
    public 作業者SearchConditionFilter 作業者 { get; set; } = new();
}
[NijoAttr.DbName("WORKER")]
public partial class 作業者SearchConditionFilter {
    [NijoAttr.DbName("WORKER_NO"), NijoAttr.IsKey]
    public FromTo<int?>? 作業者番号 { get; set; }
    [NijoAttr.DbName("WORKER_NAME"), NijoAttr.MaxLength(50)]
    public string? 作業者名 { get; set; }
}
#endregion 検索条件フィルター
