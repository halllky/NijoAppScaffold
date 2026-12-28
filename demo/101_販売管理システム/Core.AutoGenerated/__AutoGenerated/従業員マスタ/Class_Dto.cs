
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
/// 従業員マスタのDTO
/// </summary>
[NijoAttr.IsQueryable, NijoAttr.OperationAccessLevel(NijoAttr.OperationAccessLevelAttribute.E_Value.権限で指定), NijoAttr.OperationAccessRole(global::MyApp.権限区分.システム管理者)]
public partial class 従業員マスタDto {
    [NijoAttr.IsKey, NijoAttr.StringSearchBehavior(NijoAttr.StringSearchBehaviorAttribute.E_Value.Exact), NijoAttr.StringNormalization(NijoAttr.StringNormalizationAttribute.E_Value.NFKC)]
    public string? 従業員番号 { get; set; }
    public string? 氏名 { get; set; }
    public List<従業員マスタの権限DtoVia従業員マスタ> 権限 { get; set; } = [];
    public int? Version { get; set; }
}

/// <summary>
/// 従業員マスタのDTOの、権限の部分の型
/// </summary>
public partial class 従業員マスタの権限DtoVia従業員マスタ {
    public 権限区分? 権限区分 { get; set; }
}

#endregion DTO
