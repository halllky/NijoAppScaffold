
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


#region 検索条件クラスのデータ構造と対応するメッセージの入れ物クラス
/// <summary>
/// 連鎖段7 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 連鎖段7SearchConditionMessages : MessageSetter {
    public 連鎖段7SearchConditionMessages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.前段明細 = new MessageSetter([.. path, "filter", "前段明細"], context);
        this.備考 = new MessageSetter([.. path, "filter", "備考"], context);
    }

    /// <summary>前段明細に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 前段明細 { get; }
    /// <summary>備考に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 備考 { get; }
}
#endregion 検索条件クラスのデータ構造と対応するメッセージの入れ物クラス
