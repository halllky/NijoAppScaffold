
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
/// 商品管理システムの在庫数量 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 商品管理システムの在庫数量Messages : MessageSetter {
    public 商品管理システムの在庫数量Messages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.外部システム側ID = new MessageSetter([.. path, "外部システム側ID"], context);
        this.在庫数量 = new MessageSetter([.. path, "在庫数量"], context);
        this.更新日時 = new MessageSetter([.. path, "更新日時"], context);
    }

    /// <summary>外部システム側IDに対して発生したメッセージの入れ物</summary>
    public IMessageSetter 外部システム側ID { get; }
    /// <summary>在庫数量に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 在庫数量 { get; }
    /// <summary>更新日時に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 更新日時 { get; }
}
#endregion メッセージの入れ物クラス
