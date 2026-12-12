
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
/// ログインユーザー情報のDto。
/// </summary>
public partial class ログインユーザー情報Dto {
    public string? 従業員番号 { get; set; }
    public string? 氏名 { get; set; }
    public List<ログインユーザー情報の権限Dto> 権限 { get; set; } = new();
}
/// <summary>
/// 権限のDto。
/// </summary>
public partial class ログインユーザー情報の権限Dto {
    public 権限区分? 権限区分 { get; set; }
}
#endregion Dto
