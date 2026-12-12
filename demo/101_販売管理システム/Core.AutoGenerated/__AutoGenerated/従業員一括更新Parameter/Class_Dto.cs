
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
/// 従業員一括更新ParameterのDto。
/// </summary>
public partial class 従業員一括更新ParameterDto {
    public List<更新対象従業員一覧Dto> 更新対象従業員一覧 { get; set; } = new();
}
/// <summary>
/// 更新対象従業員一覧のDto。
/// </summary>
public partial class 更新対象従業員一覧Dto {
    [NijoAttr.RefToObject(NijoAttr.RefToObjectAttribute.E_Value.EditDto)]
    public 従業員マスタEditDto 従業員 { get; set; } = new();
}
#endregion Dto
