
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
/// 商品管理システムの商品のDTO。
/// </summary>
public partial class 商品管理システムの商品Dto {
    public string? 外部システム側ID { get; set; }
    public string? 商品名 { get; set; }
    public decimal? 売値単価_税抜 { get; set; }
    public string? 消費税区分 { get; set; }
}
#endregion DTO
