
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
/// 段6明細のDTO
/// </summary>
[NijoAttr.DbName("CHAIN_6_DETAILS")]
public partial class 段6明細Dto {
    [NijoAttr.DbName("CHAIN_6"), NijoAttr.LatinName("Chain Level 6"), NijoAttr.IsStored, NijoAttr.IsQueryable]
    public 連鎖段6DtoVia段6明細 Parent { get; set; } = new();
    [NijoAttr.DbName("DETAIL_NO"), NijoAttr.IsKey]
    public int? 明細番号 { get; set; }
    [NijoAttr.DbName("STAFF_ID")]
    public 医療従事者マスタDto 担当者 { get; set; } = new();
}

/// <summary>
/// 段6明細のDTOの、連鎖段6の部分の型
/// </summary>
[NijoAttr.DbName("CHAIN_6"), NijoAttr.LatinName("Chain Level 6"), NijoAttr.IsStored, NijoAttr.IsQueryable]
public partial class 連鎖段6DtoVia段6明細 {
    [NijoAttr.DbName("PREV_DETAIL"), NijoAttr.IsKey]
    public 段5明細Dto 前段明細 { get; set; } = new();
    [NijoAttr.DbName("NOTE"), NijoAttr.MaxLength(100)]
    public string? 備考 { get; set; }
}

#endregion DTO
