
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
[NijoAttr.LatinName("Login User Information")]
public partial class ログインユーザー情報Dto {
    public string? ユーザーID { get; set; }
    public string? 表示名 { get; set; }
    public string? メールアドレス { get; set; }
    public DateTime? 最終ログイン日時 { get; set; }
    public 所属情報Dto 所属情報 { get; set; } = new();
    public List<権限一覧Dto> 権限一覧 { get; set; } = new();
    public セッション情報Dto セッション情報 { get; set; } = new();
    public 設定情報Dto 設定情報 { get; set; } = new();
}
/// <summary>
/// 所属情報のDto。
/// </summary>
public partial class 所属情報Dto {
    public string? 診療科コード { get; set; }
    public string? 診療科名 { get; set; }
    public position_type? 役職 { get; set; }
    public DateOnly? 入職日 { get; set; }
}
/// <summary>
/// 権限一覧のDto。
/// </summary>
public partial class 権限一覧Dto {
    public string? 権限コード { get; set; }
    public string? 権限名 { get; set; }
    public DateOnly? 有効期限 { get; set; }
    public List<操作一覧Dto> 操作一覧 { get; set; } = new();
}
/// <summary>
/// 操作一覧のDto。
/// </summary>
public partial class 操作一覧Dto {
    public string? 操作コード { get; set; }
    public string? 操作名 { get; set; }
    public string? 説明 { get; set; }
}
/// <summary>
/// セッション情報のDto。
/// </summary>
public partial class セッション情報Dto {
    public string? セッションID { get; set; }
    public DateTime? 発行日時 { get; set; }
    public DateTime? 有効期限 { get; set; }
    public List<アクセス履歴Dto> アクセス履歴 { get; set; } = new();
}
/// <summary>
/// アクセス履歴のDto。
/// </summary>
public partial class アクセス履歴Dto {
    public DateTime? アクセス日時 { get; set; }
    public string? アクセスURL { get; set; }
    public string? IPアドレス { get; set; }
    public string? ユーザーエージェント { get; set; }
}
/// <summary>
/// 設定情報のDto。
/// </summary>
public partial class 設定情報Dto {
    public string? 言語設定 { get; set; }
    public string? タイムゾーン { get; set; }
    public List<通知設定一覧Dto> 通知設定一覧 { get; set; } = new();
}
/// <summary>
/// 通知設定一覧のDto。
/// </summary>
public partial class 通知設定一覧Dto {
    public string? 通知種別 { get; set; }
    public string? メール通知 { get; set; }
    public string? プッシュ通知 { get; set; }
}
#endregion Dto
