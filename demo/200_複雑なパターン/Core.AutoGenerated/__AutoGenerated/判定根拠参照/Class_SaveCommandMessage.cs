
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
/// 判定根拠参照 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 判定根拠参照SaveCommandMessages : MessageSetter {
    public 判定根拠参照SaveCommandMessages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.参照先根拠 = new MessageSetter([.. path, "参照先根拠"], context);
        this.参照明細 = new MessageSetterList<参照明細SaveCommandMessages>([.. path, "参照明細"], rowIndex => {
            return new 参照明細SaveCommandMessages([.. path, "参照明細", rowIndex.ToString()], context);
        }, context);
    }

    /// <summary>参照先根拠に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 参照先根拠 { get; }
    /// <summary>参照明細に対して発生したメッセージの入れ物</summary>
    public IMessageSetterList<参照明細SaveCommandMessages> 参照明細 { get; }
}
/// <summary>
/// 参照明細 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 参照明細SaveCommandMessages : MessageSetter {
    public 参照明細SaveCommandMessages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.明細番号 = new MessageSetter([.. path, "明細番号"], context);
        this.関連措置評価 = new MessageSetter([.. path, "関連措置評価"], context);
    }

    /// <summary>明細番号に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 明細番号 { get; }
    /// <summary>関連措置評価に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 関連措置評価 { get; }
}
#endregion 登録更新の過程で発生したメッセージの入れ物クラス
