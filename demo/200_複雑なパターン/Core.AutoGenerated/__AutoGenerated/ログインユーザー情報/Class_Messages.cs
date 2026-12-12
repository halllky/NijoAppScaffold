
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
/// ログインユーザー情報 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class ログインユーザー情報Messages : MessageSetter {
    public ログインユーザー情報Messages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.ユーザーID = new MessageSetter([.. path, "ユーザーID"], context);
        this.表示名 = new MessageSetter([.. path, "表示名"], context);
        this.メールアドレス = new MessageSetter([.. path, "メールアドレス"], context);
        this.最終ログイン日時 = new MessageSetter([.. path, "最終ログイン日時"], context);
        this.所属情報 = new 所属情報Messages([.. path, "所属情報"], context);
        this.権限一覧 = new MessageSetterList<権限一覧Messages>([.. path, "権限一覧"], rowIndex => {
            return new 権限一覧Messages([.. path, "権限一覧", rowIndex.ToString()], context);
        }, context);
        this.セッション情報 = new セッション情報Messages([.. path, "セッション情報"], context);
        this.設定情報 = new 設定情報Messages([.. path, "設定情報"], context);
    }

    /// <summary>ユーザーIDに対して発生したメッセージの入れ物</summary>
    public IMessageSetter ユーザーID { get; }
    /// <summary>表示名に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 表示名 { get; }
    /// <summary>メールアドレスに対して発生したメッセージの入れ物</summary>
    public IMessageSetter メールアドレス { get; }
    /// <summary>最終ログイン日時に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 最終ログイン日時 { get; }
    /// <summary>所属情報に対して発生したメッセージの入れ物</summary>
    public 所属情報Messages 所属情報 { get; }
    /// <summary>権限一覧に対して発生したメッセージの入れ物</summary>
    public IMessageSetterList<権限一覧Messages> 権限一覧 { get; }
    /// <summary>セッション情報に対して発生したメッセージの入れ物</summary>
    public セッション情報Messages セッション情報 { get; }
    /// <summary>設定情報に対して発生したメッセージの入れ物</summary>
    public 設定情報Messages 設定情報 { get; }
}
/// <summary>
/// 所属情報 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 所属情報Messages : MessageSetter {
    public 所属情報Messages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.診療科コード = new MessageSetter([.. path, "診療科コード"], context);
        this.診療科名 = new MessageSetter([.. path, "診療科名"], context);
        this.役職 = new MessageSetter([.. path, "役職"], context);
        this.入職日 = new MessageSetter([.. path, "入職日"], context);
    }

    /// <summary>診療科コードに対して発生したメッセージの入れ物</summary>
    public IMessageSetter 診療科コード { get; }
    /// <summary>診療科名に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 診療科名 { get; }
    /// <summary>役職に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 役職 { get; }
    /// <summary>入職日に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 入職日 { get; }
}
/// <summary>
/// 権限一覧 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 権限一覧Messages : MessageSetter {
    public 権限一覧Messages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.権限コード = new MessageSetter([.. path, "権限コード"], context);
        this.権限名 = new MessageSetter([.. path, "権限名"], context);
        this.有効期限 = new MessageSetter([.. path, "有効期限"], context);
        this.操作一覧 = new MessageSetterList<操作一覧Messages>([.. path, "操作一覧"], rowIndex => {
            return new 操作一覧Messages([.. path, "操作一覧", rowIndex.ToString()], context);
        }, context);
    }

    /// <summary>権限コードに対して発生したメッセージの入れ物</summary>
    public IMessageSetter 権限コード { get; }
    /// <summary>権限名に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 権限名 { get; }
    /// <summary>有効期限に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 有効期限 { get; }
    /// <summary>操作一覧に対して発生したメッセージの入れ物</summary>
    public IMessageSetterList<操作一覧Messages> 操作一覧 { get; }
}
/// <summary>
/// 操作一覧 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 操作一覧Messages : MessageSetter {
    public 操作一覧Messages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.操作コード = new MessageSetter([.. path, "操作コード"], context);
        this.操作名 = new MessageSetter([.. path, "操作名"], context);
        this.説明 = new MessageSetter([.. path, "説明"], context);
    }

    /// <summary>操作コードに対して発生したメッセージの入れ物</summary>
    public IMessageSetter 操作コード { get; }
    /// <summary>操作名に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 操作名 { get; }
    /// <summary>説明に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 説明 { get; }
}
/// <summary>
/// セッション情報 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class セッション情報Messages : MessageSetter {
    public セッション情報Messages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.セッションID = new MessageSetter([.. path, "セッションID"], context);
        this.発行日時 = new MessageSetter([.. path, "発行日時"], context);
        this.有効期限 = new MessageSetter([.. path, "有効期限"], context);
        this.アクセス履歴 = new MessageSetterList<アクセス履歴Messages>([.. path, "アクセス履歴"], rowIndex => {
            return new アクセス履歴Messages([.. path, "アクセス履歴", rowIndex.ToString()], context);
        }, context);
    }

    /// <summary>セッションIDに対して発生したメッセージの入れ物</summary>
    public IMessageSetter セッションID { get; }
    /// <summary>発行日時に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 発行日時 { get; }
    /// <summary>有効期限に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 有効期限 { get; }
    /// <summary>アクセス履歴に対して発生したメッセージの入れ物</summary>
    public IMessageSetterList<アクセス履歴Messages> アクセス履歴 { get; }
}
/// <summary>
/// アクセス履歴 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class アクセス履歴Messages : MessageSetter {
    public アクセス履歴Messages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.アクセス日時 = new MessageSetter([.. path, "アクセス日時"], context);
        this.アクセスURL = new MessageSetter([.. path, "アクセスURL"], context);
        this.IPアドレス = new MessageSetter([.. path, "IPアドレス"], context);
        this.ユーザーエージェント = new MessageSetter([.. path, "ユーザーエージェント"], context);
    }

    /// <summary>アクセス日時に対して発生したメッセージの入れ物</summary>
    public IMessageSetter アクセス日時 { get; }
    /// <summary>アクセスURLに対して発生したメッセージの入れ物</summary>
    public IMessageSetter アクセスURL { get; }
    /// <summary>IPアドレスに対して発生したメッセージの入れ物</summary>
    public IMessageSetter IPアドレス { get; }
    /// <summary>ユーザーエージェントに対して発生したメッセージの入れ物</summary>
    public IMessageSetter ユーザーエージェント { get; }
}
/// <summary>
/// 設定情報 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 設定情報Messages : MessageSetter {
    public 設定情報Messages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.言語設定 = new MessageSetter([.. path, "言語設定"], context);
        this.タイムゾーン = new MessageSetter([.. path, "タイムゾーン"], context);
        this.通知設定一覧 = new MessageSetterList<通知設定一覧Messages>([.. path, "通知設定一覧"], rowIndex => {
            return new 通知設定一覧Messages([.. path, "通知設定一覧", rowIndex.ToString()], context);
        }, context);
    }

    /// <summary>言語設定に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 言語設定 { get; }
    /// <summary>タイムゾーンに対して発生したメッセージの入れ物</summary>
    public IMessageSetter タイムゾーン { get; }
    /// <summary>通知設定一覧に対して発生したメッセージの入れ物</summary>
    public IMessageSetterList<通知設定一覧Messages> 通知設定一覧 { get; }
}
/// <summary>
/// 通知設定一覧 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 通知設定一覧Messages : MessageSetter {
    public 通知設定一覧Messages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.通知種別 = new MessageSetter([.. path, "通知種別"], context);
        this.メール通知 = new MessageSetter([.. path, "メール通知"], context);
        this.プッシュ通知 = new MessageSetter([.. path, "プッシュ通知"], context);
    }

    /// <summary>通知種別に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 通知種別 { get; }
    /// <summary>メール通知に対して発生したメッセージの入れ物</summary>
    public IMessageSetter メール通知 { get; }
    /// <summary>プッシュ通知に対して発生したメッセージの入れ物</summary>
    public IMessageSetter プッシュ通知 { get; }
}
#endregion メッセージの入れ物クラス
