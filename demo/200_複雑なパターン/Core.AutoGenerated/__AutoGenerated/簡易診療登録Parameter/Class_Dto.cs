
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
/// 簡易診療登録ParameterのDto。
/// </summary>
public partial class 簡易診療登録ParameterDto {
    public string? 患者ID { get; set; }
    public List<使用機器一覧Dto> 使用機器一覧 { get; set; } = new();
}
/// <summary>
/// 使用機器一覧のDto。
/// </summary>
public partial class 使用機器一覧Dto {
    public string? 機器ID { get; set; }
    public int? 使用数量 { get; set; }
}
#endregion Dto
