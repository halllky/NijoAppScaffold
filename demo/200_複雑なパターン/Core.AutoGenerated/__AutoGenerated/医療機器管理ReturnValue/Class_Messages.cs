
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
/// 医療機器管理ReturnValue のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 医療機器管理ReturnValueMessages : MessageSetter {
    public 医療機器管理ReturnValueMessages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.処理結果 = new MessageSetter([.. path, "処理結果"], context);
        this.処理日時 = new MessageSetter([.. path, "処理日時"], context);
        this.管理済み機器リスト = new MessageSetterList<管理済み機器リストMessages>([.. path, "管理済み機器リスト"], rowIndex => {
            return new 管理済み機器リストMessages([.. path, "管理済み機器リスト", rowIndex.ToString()], context);
        }, context);
        this.エラー情報 = new エラー情報Messages([.. path, "エラー情報"], context);
        this.承認情報 = new 承認情報Messages([.. path, "承認情報"], context);
    }

    /// <summary>処理結果に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 処理結果 { get; }
    /// <summary>処理日時に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 処理日時 { get; }
    /// <summary>管理済み機器リストに対して発生したメッセージの入れ物</summary>
    public IMessageSetterList<管理済み機器リストMessages> 管理済み機器リスト { get; }
    /// <summary>エラー情報に対して発生したメッセージの入れ物</summary>
    public エラー情報Messages エラー情報 { get; }
    /// <summary>承認情報に対して発生したメッセージの入れ物</summary>
    public 承認情報Messages 承認情報 { get; }
}
/// <summary>
/// 管理済み機器リスト のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 管理済み機器リストMessages : MessageSetter {
    public 管理済み機器リストMessages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.医療機器 = new 医療機器マスタMessages([.. path, "医療機器"], context);
        this.保管庫 = new 保管庫マスタMessages([.. path, "保管庫"], context);
        this.管理前数量 = new MessageSetter([.. path, "管理前数量"], context);
        this.管理後数量 = new MessageSetter([.. path, "管理後数量"], context);
        this.差分 = new MessageSetter([.. path, "差分"], context);
    }

    /// <summary>医療機器に対して発生したメッセージの入れ物</summary>
    public 医療機器マスタMessages 医療機器 { get; }
    /// <summary>保管庫に対して発生したメッセージの入れ物</summary>
    public 保管庫マスタMessages 保管庫 { get; }
    /// <summary>管理前数量に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 管理前数量 { get; }
    /// <summary>管理後数量に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 管理後数量 { get; }
    /// <summary>差分に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 差分 { get; }
}
/// <summary>
/// エラー情報 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class エラー情報Messages : MessageSetter {
    public エラー情報Messages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.エラーコード = new MessageSetter([.. path, "エラーコード"], context);
        this.エラーメッセージ = new MessageSetter([.. path, "エラーメッセージ"], context);
    }

    /// <summary>エラーコードに対して発生したメッセージの入れ物</summary>
    public IMessageSetter エラーコード { get; }
    /// <summary>エラーメッセージに対して発生したメッセージの入れ物</summary>
    public IMessageSetter エラーメッセージ { get; }
}
/// <summary>
/// 承認情報 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 承認情報Messages : MessageSetter {
    public 承認情報Messages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.承認者 = new 医療従事者マスタMessages([.. path, "承認者"], context);
        this.承認日時 = new MessageSetter([.. path, "承認日時"], context);
        this.コメント = new MessageSetter([.. path, "コメント"], context);
    }

    /// <summary>承認者に対して発生したメッセージの入れ物</summary>
    public 医療従事者マスタMessages 承認者 { get; }
    /// <summary>承認日時に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 承認日時 { get; }
    /// <summary>コメントに対して発生したメッセージの入れ物</summary>
    public IMessageSetter コメント { get; }
}
#endregion メッセージの入れ物クラス
