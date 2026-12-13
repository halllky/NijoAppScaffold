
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


#region DTO
/// <summary>
/// 判定根拠のDTO
/// </summary>
[NijoAttr.DbName("CRITERION_BASIS")]
public partial class 判定根拠Dto {
    [NijoAttr.DbName("CRITERION")]
    public 判定基準DtoVia判定根拠 Parent { get; set; } = new();
    [NijoAttr.DbName("BASIS_NO"), NijoAttr.IsKey]
    public int? 根拠番号 { get; set; }
    [NijoAttr.DbName("BASIS_DOCUMENT"), NijoAttr.MaxLength(100)]
    public string? 根拠文書 { get; set; }
    [NijoAttr.DbName("CONFIRMED_BY")]
    public 医療従事者マスタDto 確認者 { get; set; } = new();
}

/// <summary>
/// 判定根拠のDTOの、判定基準の部分の型
/// </summary>
[NijoAttr.DbName("CRITERION")]
public partial class 判定基準DtoVia判定根拠 {
    [NijoAttr.DbName("CHECK_ITEM")]
    public 確認項目DtoVia判定基準 Parent { get; set; } = new();
    [NijoAttr.DbName("CRITERION_NO"), NijoAttr.IsKey]
    public int? 判定基準番号 { get; set; }
    [NijoAttr.DbName("THRESHOLD")]
    public decimal? 基準値 { get; set; }
}

/// <summary>
/// 判定根拠のDTOの、確認項目の部分の型
/// </summary>
[NijoAttr.DbName("CHECK_ITEM")]
public partial class 確認項目DtoVia判定基準 {
    [NijoAttr.DbName("PROCEDURE")]
    public 作業手順DtoVia確認項目 Parent { get; set; } = new();
    [NijoAttr.DbName("CHECK_ITEM_NO"), NijoAttr.IsKey]
    public int? 確認項目番号 { get; set; }
    [NijoAttr.DbName("CHECK_TEXT"), NijoAttr.MaxLength(100)]
    public string? 確認内容 { get; set; }
}

/// <summary>
/// 判定根拠のDTOの、作業手順の部分の型
/// </summary>
[NijoAttr.DbName("PROCEDURE")]
public partial class 作業手順DtoVia確認項目 {
    [NijoAttr.DbName("PROCESS")]
    public 作業工程DtoVia作業手順 Parent { get; set; } = new();
    [NijoAttr.DbName("PROCEDURE_NO"), NijoAttr.IsKey]
    public int? 手順番号 { get; set; }
    [NijoAttr.DbName("PROCEDURE_TEXT"), NijoAttr.MaxLength(1000)]
    public string? 手順内容 { get; set; }
}

/// <summary>
/// 判定根拠のDTOの、作業工程の部分の型
/// </summary>
[NijoAttr.DbName("PROCESS")]
public partial class 作業工程DtoVia作業手順 {
    [NijoAttr.LatinName("Maintenance Plan"), NijoAttr.IsStored, NijoAttr.IsQueryable, NijoAttr.UseSoftDelete]
    public 保守計画DtoVia作業工程 Parent { get; set; } = new();
    [NijoAttr.DbName("PROCESS_NO"), NijoAttr.IsKey]
    public int? 工程番号 { get; set; }
    [NijoAttr.DbName("PROCESS_NAME"), NijoAttr.MaxLength(100)]
    public string? 工程名 { get; set; }
    [NijoAttr.DbName("WORK_TEAM")]
    public 作業体制DtoVia作業工程 作業体制 { get; set; } = new();
}

/// <summary>
/// 判定根拠のDTOの、保守計画の部分の型
/// </summary>
[NijoAttr.LatinName("Maintenance Plan"), NijoAttr.IsStored, NijoAttr.IsQueryable, NijoAttr.UseSoftDelete]
public partial class 保守計画DtoVia作業工程 {
    [NijoAttr.DbName("PLAN_ID"), NijoAttr.IsKey, NijoAttr.IsNotNull, NijoAttr.MaxLength(20)]
    public string? 保守計画ID { get; set; }
    [NijoAttr.DbName("PLAN_NAME"), NijoAttr.MaxLength(100)]
    public string? 計画名 { get; set; }
}

/// <summary>
/// 判定根拠のDTOの、作業体制の部分の型
/// </summary>
[NijoAttr.DbName("WORK_TEAM")]
public partial class 作業体制DtoVia作業工程 {
    [NijoAttr.DbName("LEADER_NAME"), NijoAttr.MaxLength(50)]
    public string? 責任者名 { get; set; }
    [NijoAttr.DbName("WORKER")]
    public List<作業者DtoVia作業体制> 作業者 { get; set; } = [];
}

/// <summary>
/// 判定根拠のDTOの、作業者の部分の型
/// </summary>
[NijoAttr.DbName("WORKER")]
public partial class 作業者DtoVia作業体制 {
    [NijoAttr.DbName("WORKER_NO"), NijoAttr.IsKey]
    public int? 作業者番号 { get; set; }
    [NijoAttr.DbName("WORKER_NAME"), NijoAttr.MaxLength(50)]
    public string? 作業者名 { get; set; }
}

#endregion DTO
