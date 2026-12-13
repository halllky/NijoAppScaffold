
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


#region 登録更新の過程で発生したメッセージの入れ物クラス
/// <summary>
/// 連鎖段6 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 連鎖段6SaveCommandMessages : MessageSetter {
    public 連鎖段6SaveCommandMessages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.前段明細 = new MessageSetter([.. path, "前段明細"], context);
        this.備考 = new MessageSetter([.. path, "備考"], context);
        this.段6明細 = new MessageSetterList<段6明細SaveCommandMessages>([.. path, "段6明細"], rowIndex => {
            return new 段6明細SaveCommandMessages([.. path, "段6明細", rowIndex.ToString()], context);
        }, context);
    }

    /// <summary>前段明細に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 前段明細 { get; }
    /// <summary>備考に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 備考 { get; }
    /// <summary>段6明細に対して発生したメッセージの入れ物</summary>
    public IMessageSetterList<段6明細SaveCommandMessages> 段6明細 { get; }
}
/// <summary>
/// 段6明細 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 段6明細SaveCommandMessages : MessageSetter {
    public 段6明細SaveCommandMessages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.明細番号 = new MessageSetter([.. path, "明細番号"], context);
        this.担当者 = new MessageSetter([.. path, "担当者"], context);
    }

    /// <summary>明細番号に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 明細番号 { get; }
    /// <summary>担当者に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 担当者 { get; }
}
#endregion 登録更新の過程で発生したメッセージの入れ物クラス
