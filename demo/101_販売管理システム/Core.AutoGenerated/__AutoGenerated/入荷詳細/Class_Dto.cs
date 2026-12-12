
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
/// 入荷詳細のDto。
/// </summary>
public partial class 入荷詳細Dto {
    public string? 入荷ID { get; set; }
    public DateTime? 入荷日時 { get; set; }
    [NijoAttr.RefToObject(NijoAttr.RefToObjectAttribute.E_Value.Dto)]
    public 従業員RefDto 担当者 { get; set; } = new();
    public string? 備考 { get; set; }
    public int? Version { get; set; }
    public List<入荷商品一覧Dto> 入荷商品一覧 { get; set; } = new();
    [NijoAttr.DisplayName("添付書類")]
    public List<入荷詳細の添付書類Dto> 添付書類 { get; set; } = new();
}
/// <summary>
/// 入荷商品一覧のDto。
/// </summary>
public partial class 入荷商品一覧Dto {
    public string? 入荷明細ID { get; set; }
    [NijoAttr.RefToObject(NijoAttr.RefToObjectAttribute.E_Value.Dto)]
    public 商品Dto 商品 { get; set; } = new();
    [NijoAttr.IsQuantity]
    public int? 数量 { get; set; }
    [NijoAttr.IsCurrency]
    public decimal? 仕入単価_税抜 { get; set; }
    public 消費税区分? 消費税区分 { get; set; }
    public string? 備考 { get; set; }
    public int? Version { get; set; }
}
/// <summary>
/// 添付書類のDto。
/// </summary>
[NijoAttr.DisplayName("添付書類")]
public partial class 入荷詳細の添付書類Dto {
    public string? 添付書類ID { get; set; }
    [NijoAttr.RefToObject(NijoAttr.RefToObjectAttribute.E_Value.Dto)]
    public 添付ファイルRefDto ファイル { get; set; } = new();
    public string? 備考 { get; set; }
}
#endregion Dto
