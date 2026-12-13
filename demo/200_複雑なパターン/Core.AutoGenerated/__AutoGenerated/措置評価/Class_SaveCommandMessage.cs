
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
/// 措置評価 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 措置評価SaveCommandMessages : MessageSetter {
    public 措置評価SaveCommandMessages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.評価対象資料 = new MessageSetter([.. path, "評価対象資料"], context);
        this.評価日 = new MessageSetter([.. path, "評価日"], context);
        this.評価者 = new MessageSetter([.. path, "評価者"], context);
        this.評価明細 = new MessageSetterList<評価明細SaveCommandMessages>([.. path, "評価明細"], rowIndex => {
            return new 評価明細SaveCommandMessages([.. path, "評価明細", rowIndex.ToString()], context);
        }, context);
    }

    /// <summary>評価対象資料に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 評価対象資料 { get; }
    /// <summary>評価日に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 評価日 { get; }
    /// <summary>評価者に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 評価者 { get; }
    /// <summary>評価明細に対して発生したメッセージの入れ物</summary>
    public IMessageSetterList<評価明細SaveCommandMessages> 評価明細 { get; }
}
/// <summary>
/// 評価明細 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 評価明細SaveCommandMessages : MessageSetter {
    public 評価明細SaveCommandMessages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.明細番号 = new MessageSetter([.. path, "明細番号"], context);
        this.参照履歴 = new MessageSetter([.. path, "参照履歴"], context);
        this.点数 = new MessageSetter([.. path, "点数"], context);
    }

    /// <summary>明細番号に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 明細番号 { get; }
    /// <summary>参照履歴に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 参照履歴 { get; }
    /// <summary>点数に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 点数 { get; }
}
#endregion 登録更新の過程で発生したメッセージの入れ物クラス
