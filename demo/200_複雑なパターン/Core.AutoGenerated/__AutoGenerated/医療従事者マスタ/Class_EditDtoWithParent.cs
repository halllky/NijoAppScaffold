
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


/// <summary>
/// 権限のEditDtoに、親のデータを加えたもの。
/// </summary>
public partial class 権限EditDtoWithParent : 権限EditDto {
    /// <summary>
    /// 親のデータ。参照のためだけに持たせる読み取り専用のデータで、フレームワークはこの値を解釈しない。
    /// </summary>
    public 医療従事者マスタDtoVia権限 Parent { get; init; } = new();
}
