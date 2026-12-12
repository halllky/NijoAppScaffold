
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
/// 医療機器管理ReturnValueのDto。
/// </summary>
public partial class 医療機器管理ReturnValueDto {
    public string? 処理結果 { get; set; }
    public DateTime? 処理日時 { get; set; }
    public List<管理済み機器リストDto> 管理済み機器リスト { get; set; } = new();
    public エラー情報Dto エラー情報 { get; set; } = new();
    public 承認情報Dto 承認情報 { get; set; } = new();
}
/// <summary>
/// 管理済み機器リストのDto。
/// </summary>
public partial class 管理済み機器リストDto {
    [NijoAttr.RefToObject(NijoAttr.RefToObjectAttribute.E_Value.EditDto)]
    public 医療機器マスタEditDto 医療機器 { get; set; } = new();
    [NijoAttr.RefToObject(NijoAttr.RefToObjectAttribute.E_Value.EditDto)]
    public 保管庫マスタEditDto 保管庫 { get; set; } = new();
    public int? 管理前数量 { get; set; }
    public int? 管理後数量 { get; set; }
    public int? 差分 { get; set; }
}
/// <summary>
/// エラー情報のDto。
/// </summary>
public partial class エラー情報Dto {
    public string? エラーコード { get; set; }
    public string? エラーメッセージ { get; set; }
}
/// <summary>
/// 承認情報のDto。
/// </summary>
public partial class 承認情報Dto {
    [NijoAttr.RefToObject(NijoAttr.RefToObjectAttribute.E_Value.EditDto)]
    public 医療従事者マスタEditDto 承認者 { get; set; } = new();
    public DateTime? 承認日時 { get; set; }
    public string? コメント { get; set; }
}
#endregion Dto
