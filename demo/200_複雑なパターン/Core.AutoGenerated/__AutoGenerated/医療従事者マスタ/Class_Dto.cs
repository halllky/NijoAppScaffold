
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
/// 医療従事者マスタのDto
/// </summary>
[NijoAttr.DbName("EMPLOYEE"), NijoAttr.IsStored, NijoAttr.IsQueryable]
public partial class 医療従事者マスタDto {
    [NijoAttr.DbName("ID"), NijoAttr.IsKey, NijoAttr.IsNotNull]
    public 医療従事者ID型? 医療従事者ID { get; set; }
    [NijoAttr.DbName("NAME"), NijoAttr.IsNotNull, NijoAttr.MaxLength(40)]
    public string? 氏名 { get; set; }
    [NijoAttr.DbName("NAME_KANA"), NijoAttr.MaxLength(40)]
    public string? 氏名カナ { get; set; }
    [NijoAttr.DbName("SHOZOKU")]
    public List<所属診療科DtoVia医療従事者マスタ> 所属診療科 { get; set; } = [];
    [NijoAttr.DbName("AUTHORITY")]
    public List<権限DtoVia医療従事者マスタ> 権限 { get; set; } = [];
    [NijoAttr.DbName("TAISHOKU")]
    public DateOnly? 退職日 { get; set; }
}

/// <summary>
/// 権限のDto
/// </summary>
[NijoAttr.DbName("AUTHORITY")]
public partial class 権限Dto {
    [NijoAttr.DbName("EMPLOYEE"), NijoAttr.IsStored, NijoAttr.IsQueryable]
    public 医療従事者マスタDtoVia権限 Parent { get; set; } = new();
    [NijoAttr.DbName("AUTHORITY_LEVEL"), NijoAttr.IsKey]
    public 権限レベル? 権限レベル { get; set; }
}

/// <summary>
/// 医療従事者マスタのDtoの、所属診療科の部分の型
/// </summary>
[NijoAttr.DbName("SHOZOKU")]
public partial class 所属診療科DtoVia医療従事者マスタ {
    [NijoAttr.DbName("NENDO"), NijoAttr.IsKey, NijoAttr.IsNotNull]
    public int? 年度 { get; set; }
    [NijoAttr.DbName("BUSHO_CD"), NijoAttr.IsNotNull]
    public 診療科Dto 診療科 { get; set; } = new();
}

/// <summary>
/// 医療従事者マスタのDtoの、権限の部分の型
/// </summary>
[NijoAttr.DbName("AUTHORITY")]
public partial class 権限DtoVia医療従事者マスタ {
    [NijoAttr.DbName("AUTHORITY_LEVEL"), NijoAttr.IsKey]
    public 権限レベル? 権限レベル { get; set; }
}

/// <summary>
/// 権限のDtoの、医療従事者マスタの部分の型
/// </summary>
[NijoAttr.DbName("EMPLOYEE"), NijoAttr.IsStored, NijoAttr.IsQueryable]
public partial class 医療従事者マスタDtoVia権限 {
    [NijoAttr.DbName("ID"), NijoAttr.IsKey, NijoAttr.IsNotNull]
    public 医療従事者ID型? 医療従事者ID { get; set; }
    [NijoAttr.DbName("NAME"), NijoAttr.IsNotNull, NijoAttr.MaxLength(40)]
    public string? 氏名 { get; set; }
    [NijoAttr.DbName("NAME_KANA"), NijoAttr.MaxLength(40)]
    public string? 氏名カナ { get; set; }
    [NijoAttr.DbName("TAISHOKU")]
    public DateOnly? 退職日 { get; set; }
}

#endregion Dto
