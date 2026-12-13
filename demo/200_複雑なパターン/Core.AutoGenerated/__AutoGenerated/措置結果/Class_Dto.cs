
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
/// 添付資料のDTO
/// </summary>
[NijoAttr.DbName("ATTACHMENTS")]
public partial class 添付資料Dto {
    [NijoAttr.LatinName("Action Result"), NijoAttr.IsStored, NijoAttr.IsQueryable]
    public 措置結果DtoVia添付資料 Parent { get; set; } = new();
    [NijoAttr.DbName("DOCUMENT_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(20)]
    public string? 資料ID { get; set; }
    [NijoAttr.DbName("DOCUMENT_NAME"), NijoAttr.IsNotNull, NijoAttr.MaxLength(100)]
    public string? 資料名 { get; set; }
    [NijoAttr.DbName("DOCUMENT_TYPE")]
    public document_type? 資料種別 { get; set; }
    [NijoAttr.DbName("FILE_PATH"), NijoAttr.MaxLength(200)]
    public string? ファイルパス { get; set; }
    [NijoAttr.DbName("REGISTER_DATETIME")]
    public DateTime? 登録日時 { get; set; }
}

/// <summary>
/// 添付資料のDTOの、措置結果の部分の型
/// </summary>
[NijoAttr.LatinName("Action Result"), NijoAttr.IsStored, NijoAttr.IsQueryable]
public partial class 措置結果DtoVia添付資料 {
    [NijoAttr.DbName("ACTION_REF"), NijoAttr.IsKey]
    public 対応措置Dto 対象措置 { get; set; } = new();
    [NijoAttr.DbName("RESULT_DATETIME"), NijoAttr.IsNotNull]
    public DateTime? 結果日時 { get; set; }
    [NijoAttr.DbName("RESULT_STAFF_ID"), NijoAttr.IsNotNull]
    public 医療従事者マスタDto 結果担当者 { get; set; } = new();
    [NijoAttr.DbName("ACHIEVEMENT")]
    public int? 改善効果 { get; set; }
    [NijoAttr.DbName("RESULT_STATUS"), NijoAttr.IsNotNull]
    public result_status? 結果状態 { get; set; }
    [NijoAttr.DbName("FEEDBACK"), NijoAttr.MaxLength(1000)]
    public string? フィードバック { get; set; }
    [NijoAttr.DbName("NEXT_ACTION")]
    public 次回措置DtoVia措置結果 次回措置 { get; set; } = new();
}

/// <summary>
/// 添付資料のDTOの、次回措置の部分の型
/// </summary>
[NijoAttr.DbName("NEXT_ACTION")]
public partial class 次回措置DtoVia措置結果 {
    [NijoAttr.DbName("NEXT_ACTION_TYPE")]
    public action_type? 措置種別 { get; set; }
    [NijoAttr.DbName("PLANNED_DATE")]
    public DateOnly? 予定日 { get; set; }
    [NijoAttr.DbName("NEXT_STAFF_ID")]
    public 医療従事者マスタDto 担当者 { get; set; } = new();
    [NijoAttr.DbName("NEXT_CONTENT"), NijoAttr.MaxLength(500)]
    public string? 内容 { get; set; }
}

#endregion DTO
