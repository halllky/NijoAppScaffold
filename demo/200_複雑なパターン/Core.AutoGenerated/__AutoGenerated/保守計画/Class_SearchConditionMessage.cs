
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
/// 保守計画 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 保守計画SearchConditionMessages : MessageSetter {
    public 保守計画SearchConditionMessages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.保守計画ID = new MessageSetter([.. path, "filter", "保守計画ID"], context);
        this.計画名 = new MessageSetter([.. path, "filter", "計画名"], context);
        this.作業工程 = new MessageSetter([.. path, "filter", "作業工程"], context);
    }

    /// <summary>保守計画IDに対して発生したメッセージの入れ物</summary>
    public IMessageSetter 保守計画ID { get; }
    /// <summary>計画名に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 計画名 { get; }
    /// <summary>作業工程に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 作業工程 { get; }
}
/// <summary>
/// 作業工程 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 作業工程SearchConditionMessages : MessageSetter {
    public 作業工程SearchConditionMessages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.工程番号 = new MessageSetter([.. path, "工程番号"], context);
        this.工程名 = new MessageSetter([.. path, "工程名"], context);
        this.作業手順 = new MessageSetter([.. path, "作業手順"], context);
        this.作業体制 = new MessageSetter([.. path, "作業体制"], context);
    }

    /// <summary>工程番号に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 工程番号 { get; }
    /// <summary>工程名に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 工程名 { get; }
    /// <summary>作業手順に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 作業手順 { get; }
    /// <summary>作業体制に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 作業体制 { get; }
}
/// <summary>
/// 作業手順 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 作業手順SearchConditionMessages : MessageSetter {
    public 作業手順SearchConditionMessages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.手順番号 = new MessageSetter([.. path, "手順番号"], context);
        this.手順内容 = new MessageSetter([.. path, "手順内容"], context);
        this.確認項目 = new MessageSetter([.. path, "確認項目"], context);
    }

    /// <summary>手順番号に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 手順番号 { get; }
    /// <summary>手順内容に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 手順内容 { get; }
    /// <summary>確認項目に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 確認項目 { get; }
}
/// <summary>
/// 確認項目 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 確認項目SearchConditionMessages : MessageSetter {
    public 確認項目SearchConditionMessages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.確認項目番号 = new MessageSetter([.. path, "確認項目番号"], context);
        this.確認内容 = new MessageSetter([.. path, "確認内容"], context);
        this.判定基準 = new MessageSetter([.. path, "判定基準"], context);
    }

    /// <summary>確認項目番号に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 確認項目番号 { get; }
    /// <summary>確認内容に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 確認内容 { get; }
    /// <summary>判定基準に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 判定基準 { get; }
}
/// <summary>
/// 判定基準 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 判定基準SearchConditionMessages : MessageSetter {
    public 判定基準SearchConditionMessages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.判定基準番号 = new MessageSetter([.. path, "判定基準番号"], context);
        this.基準値 = new MessageSetter([.. path, "基準値"], context);
        this.判定根拠 = new MessageSetter([.. path, "判定根拠"], context);
    }

    /// <summary>判定基準番号に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 判定基準番号 { get; }
    /// <summary>基準値に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 基準値 { get; }
    /// <summary>判定根拠に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 判定根拠 { get; }
}
/// <summary>
/// 判定根拠 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 判定根拠SearchConditionMessages : MessageSetter {
    public 判定根拠SearchConditionMessages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.根拠番号 = new MessageSetter([.. path, "根拠番号"], context);
        this.根拠文書 = new MessageSetter([.. path, "根拠文書"], context);
        this.確認者 = new MessageSetter([.. path, "確認者"], context);
    }

    /// <summary>根拠番号に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 根拠番号 { get; }
    /// <summary>根拠文書に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 根拠文書 { get; }
    /// <summary>確認者に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 確認者 { get; }
}
/// <summary>
/// 作業体制 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 作業体制SearchConditionMessages : MessageSetter {
    public 作業体制SearchConditionMessages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.責任者名 = new MessageSetter([.. path, "責任者名"], context);
        this.作業者 = new MessageSetter([.. path, "作業者"], context);
    }

    /// <summary>責任者名に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 責任者名 { get; }
    /// <summary>作業者に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 作業者 { get; }
}
/// <summary>
/// 作業者 のデータ構造と対応したメッセージの入れ物
/// </summary>
public class 作業者SearchConditionMessages : MessageSetter {
    public 作業者SearchConditionMessages(IEnumerable<string> path, MessageContainer context) : base(path, context) {
        this.作業者番号 = new MessageSetter([.. path, "作業者番号"], context);
        this.作業者名 = new MessageSetter([.. path, "作業者名"], context);
    }

    /// <summary>作業者番号に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 作業者番号 { get; }
    /// <summary>作業者名に対して発生したメッセージの入れ物</summary>
    public IMessageSetter 作業者名 { get; }
}
#endregion 検索条件クラスのデータ構造と対応するメッセージの入れ物クラス
