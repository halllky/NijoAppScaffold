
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


#region メッセージの入れ物クラス
/// <summary>
/// 簡易診療登録ReturnValue のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 簡易診療登録ReturnValueMessages : MessageSetter {
    public 簡易診療登録ReturnValueMessages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.処理結果 = new MessageSetter([.. path, "処理結果"], context);
        this.診療番号 = new MessageSetter([.. path, "診療番号"], context);
    }

    /// <summary>処理結果に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 処理結果 { get; }
    /// <summary>診療番号に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 診療番号 { get; }
}
#endregion メッセージの入れ物クラス
