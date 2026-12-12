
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


#region Dto
/// <summary>
/// 診療収益分析のDto
/// </summary>
[NijoAttr.DbName("V_診療収益分析"), NijoAttr.LatinName("Medical Revenue Analysis"), NijoAttr.IsQueryable, NijoAttr.MapToView]
public partial class 診療収益分析Dto {
    [NijoAttr.IsKey]
    public YearMonth? 年月 { get; set; }
    [NijoAttr.IsKey]
    public 診療科マスタDto 診療科 { get; set; } = new();
    public int? 診療収益合計 { get; set; }
    public int? 患者数 { get; set; }
    public int? 患者単価 { get; set; }
    [NijoAttr.DbName("V_機器分類別収益")]
    public List<機器分類別収益DtoVia診療収益分析> 機器分類別収益 { get; set; } = [];
    [NijoAttr.DbName("V_時間帯別収益")]
    public List<時間帯別収益DtoVia診療収益分析> 時間帯別収益 { get; set; } = [];
}

/// <summary>
/// 診療収益分析のDtoの、機器分類別収益の部分の型
/// </summary>
[NijoAttr.DbName("V_機器分類別収益")]
public partial class 機器分類別収益DtoVia診療収益分析 {
    [NijoAttr.IsKey]
    public 機器分類マスタDto 機器分類 { get; set; } = new();
    public int? 診療収益 { get; set; }
    public decimal? 収益構成比 { get; set; }
    [NijoAttr.DbName("V_機器別収益")]
    public List<機器別収益DtoVia機器分類別収益> 機器別収益 { get; set; } = [];
}

/// <summary>
/// 診療収益分析のDtoの、機器別収益の部分の型
/// </summary>
[NijoAttr.DbName("V_機器別収益")]
public partial class 機器別収益DtoVia機器分類別収益 {
    [NijoAttr.IsKey]
    public 医療機器マスタDto 医療機器 { get; set; } = new();
    public int? 診療収益 { get; set; }
    public int? 使用回数 { get; set; }
    public int? 平均単価 { get; set; }
}

/// <summary>
/// 診療収益分析のDtoの、時間帯別収益の部分の型
/// </summary>
[NijoAttr.DbName("V_時間帯別収益")]
public partial class 時間帯別収益DtoVia診療収益分析 {
    [NijoAttr.IsKey]
    public string? 時間帯 { get; set; }
    public int? 診療収益 { get; set; }
    public int? 診療件数 { get; set; }
    public int? 平均患者単価 { get; set; }
}

#endregion Dto
