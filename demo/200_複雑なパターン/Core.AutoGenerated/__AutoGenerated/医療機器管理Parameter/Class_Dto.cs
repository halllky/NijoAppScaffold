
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
/// 医療機器管理ParameterのDto。
/// </summary>
public partial class 医療機器管理ParameterDto {
    [NijoAttr.RefToObject(NijoAttr.RefToObjectAttribute.E_Value.EditDto)]
    public 医療従事者マスタEditDto 担当者 { get; set; } = new();
    [NijoAttr.RefToObject(NijoAttr.RefToObjectAttribute.E_Value.EditDto)]
    public 診療科マスタEditDto 診療科 { get; set; } = new();
    public string? 管理理由 { get; set; }
    public DateTime? 実施日時 { get; set; }
    public List<管理機器リストDto> 管理機器リスト { get; set; } = new();
    public 権限確認Dto 権限確認 { get; set; } = new();
    [NijoAttr.RefToObject(NijoAttr.RefToObjectAttribute.E_Value.EditDto)]
    public 診療収益分析EditDto 診療データ { get; set; } = new();
}
/// <summary>
/// 管理機器リストのDto。
/// </summary>
public partial class 管理機器リストDto {
    [NijoAttr.RefToObject(NijoAttr.RefToObjectAttribute.E_Value.EditDto)]
    public 医療機器マスタEditDto 医療機器 { get; set; } = new();
    [NijoAttr.RefToObject(NijoAttr.RefToObjectAttribute.E_Value.EditDto)]
    public 保管庫マスタEditDto 保管庫 { get; set; } = new();
    public int? 現在数量 { get; set; }
    public int? 管理後数量 { get; set; }
    [NijoAttr.RefToObject(NijoAttr.RefToObjectAttribute.E_Value.Dto)]
    public 在庫状況履歴Dto 過去履歴 { get; set; } = new();
}
/// <summary>
/// 権限確認のDto。
/// </summary>
public partial class 権限確認Dto {
    [NijoAttr.RefToObject(NijoAttr.RefToObjectAttribute.E_Value.EditDto)]
    public 権限EditDtoWithParent 権限レベル { get; set; } = new();
    [NijoAttr.RefToObject(NijoAttr.RefToObjectAttribute.E_Value.EditDto)]
    public 医療従事者マスタEditDto 承認者 { get; set; } = new();
}
#endregion Dto
