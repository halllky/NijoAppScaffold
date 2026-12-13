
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


#region 検索クエリ型
/// <summary>
/// 保守計画の検索結果型。
/// SQLのSELECT句の形と対応する。
/// </summary>
[NijoAttr.LatinName("Maintenance Plan"), NijoAttr.IsStored, NijoAttr.IsQueryable, NijoAttr.UseSoftDelete]
public partial class 保守計画SearchResult {
    /// <summary>保守計画ID</summary>
    [NijoAttr.DbName("PLAN_ID"), NijoAttr.IsKey, NijoAttr.IsNotNull, NijoAttr.MaxLength(20)]
    public string? 保守計画ID { get; set; }
    /// <summary>計画名</summary>
    [NijoAttr.DbName("PLAN_NAME"), NijoAttr.MaxLength(100)]
    public string? 計画名 { get; set; }
    /// <summary>作業工程</summary>
    [NijoAttr.DbName("PROCESS")]
    public List<作業工程SearchResult> 作業工程 { get; set; } = new();
    /// <summary>
    /// 楽観排他制御用のバージョン。
    /// null許容でないのは、データベース上に存在する時点で必ずバージョンも存在するため。
    /// </summary>
    public int Version { get; set; }
}
/// <summary>
/// 作業工程の検索結果型。
/// SQLのSELECT句の形と対応する。
/// </summary>
[NijoAttr.DbName("PROCESS")]
public partial class 作業工程SearchResult {
    /// <summary>工程番号</summary>
    [NijoAttr.DbName("PROCESS_NO"), NijoAttr.IsKey]
    public int? 工程番号 { get; set; }
    /// <summary>工程名</summary>
    [NijoAttr.DbName("PROCESS_NAME"), NijoAttr.MaxLength(100)]
    public string? 工程名 { get; set; }
    /// <summary>作業手順</summary>
    [NijoAttr.DbName("PROCEDURE")]
    public List<作業手順SearchResult> 作業手順 { get; set; } = new();
    /// <summary>責任者名</summary>
    [NijoAttr.DbName("LEADER_NAME"), NijoAttr.MaxLength(50)]
    public string? 作業体制_責任者名 { get; set; }
    /// <summary>作業者</summary>
    [NijoAttr.DbName("WORKER")]
    public List<作業者SearchResult> 作業体制_作業者 { get; set; } = new();
    /// <summary>
    /// 作業体制がデータベース上に存在しているかどうかのフラグ。
    /// 基本的に子テーブル側の主キーがNULLか否かで判定されることを想定。
    /// </summary>
    public bool 作業体制_ExistsInDatabase { get; set; }
}
/// <summary>
/// 作業手順の検索結果型。
/// SQLのSELECT句の形と対応する。
/// </summary>
[NijoAttr.DbName("PROCEDURE")]
public partial class 作業手順SearchResult {
    /// <summary>手順番号</summary>
    [NijoAttr.DbName("PROCEDURE_NO"), NijoAttr.IsKey]
    public int? 手順番号 { get; set; }
    /// <summary>手順内容</summary>
    [NijoAttr.DbName("PROCEDURE_TEXT"), NijoAttr.MaxLength(1000)]
    public string? 手順内容 { get; set; }
    /// <summary>確認項目</summary>
    [NijoAttr.DbName("CHECK_ITEM")]
    public List<確認項目SearchResult> 確認項目 { get; set; } = new();
}
/// <summary>
/// 確認項目の検索結果型。
/// SQLのSELECT句の形と対応する。
/// </summary>
[NijoAttr.DbName("CHECK_ITEM")]
public partial class 確認項目SearchResult {
    /// <summary>確認項目番号</summary>
    [NijoAttr.DbName("CHECK_ITEM_NO"), NijoAttr.IsKey]
    public int? 確認項目番号 { get; set; }
    /// <summary>確認内容</summary>
    [NijoAttr.DbName("CHECK_TEXT"), NijoAttr.MaxLength(100)]
    public string? 確認内容 { get; set; }
    /// <summary>判定基準</summary>
    [NijoAttr.DbName("CRITERION")]
    public List<判定基準SearchResult> 判定基準 { get; set; } = new();
}
/// <summary>
/// 判定基準の検索結果型。
/// SQLのSELECT句の形と対応する。
/// </summary>
[NijoAttr.DbName("CRITERION")]
public partial class 判定基準SearchResult {
    /// <summary>判定基準番号</summary>
    [NijoAttr.DbName("CRITERION_NO"), NijoAttr.IsKey]
    public int? 判定基準番号 { get; set; }
    /// <summary>基準値</summary>
    [NijoAttr.DbName("THRESHOLD")]
    public decimal? 基準値 { get; set; }
    /// <summary>判定根拠</summary>
    [NijoAttr.DbName("CRITERION_BASIS")]
    public List<判定根拠SearchResult> 判定根拠 { get; set; } = new();
}
/// <summary>
/// 判定根拠の検索結果型。
/// SQLのSELECT句の形と対応する。
/// </summary>
[NijoAttr.DbName("CRITERION_BASIS")]
public partial class 判定根拠SearchResult {
    /// <summary>根拠番号</summary>
    [NijoAttr.DbName("BASIS_NO"), NijoAttr.IsKey]
    public int? 根拠番号 { get; set; }
    /// <summary>根拠文書</summary>
    [NijoAttr.DbName("BASIS_DOCUMENT"), NijoAttr.MaxLength(100)]
    public string? 根拠文書 { get; set; }
    /// <summary>医療従事者ID</summary>
    [NijoAttr.DbName("ID"), NijoAttr.IsKey, NijoAttr.IsNotNull]
    public string? 確認者_医療従事者ID { get; set; }
    /// <summary>氏名</summary>
    [NijoAttr.DbName("NAME"), NijoAttr.IsNotNull, NijoAttr.MaxLength(40)]
    public string? 確認者_氏名 { get; set; }
    /// <summary>氏名カナ</summary>
    [NijoAttr.DbName("NAME_KANA"), NijoAttr.MaxLength(40)]
    public string? 確認者_氏名カナ { get; set; }
    /// <summary>所属診療科</summary>
    [NijoAttr.DbName("SHOZOKU")]
    public List<所属診療科SearchResult> 確認者_所属診療科 { get; set; } = new();
    /// <summary>権限</summary>
    [NijoAttr.DbName("AUTHORITY")]
    public List<権限SearchResult> 確認者_権限 { get; set; } = new();
    /// <summary>退職日</summary>
    [NijoAttr.DbName("TAISHOKU")]
    public DateOnly? 確認者_退職日 { get; set; }
}
/// <summary>
/// 作業者の検索結果型。
/// SQLのSELECT句の形と対応する。
/// </summary>
[NijoAttr.DbName("WORKER")]
public partial class 作業者SearchResult {
    /// <summary>作業者番号</summary>
    [NijoAttr.DbName("WORKER_NO"), NijoAttr.IsKey]
    public int? 作業者番号 { get; set; }
    /// <summary>作業者名</summary>
    [NijoAttr.DbName("WORKER_NAME"), NijoAttr.MaxLength(50)]
    public string? 作業者名 { get; set; }
}
#endregion 検索クエリ型
