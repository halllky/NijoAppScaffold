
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


#region 検索条件エントリーポイント
/// <summary>
/// ジョブ一覧の一覧検索条件
/// </summary>
[NijoAttr.IsQueryable, NijoAttr.OperationAccessLevel(NijoAttr.OperationAccessLevelAttribute.E_Value.ログインユーザー全員)]
public partial class ジョブ一覧SearchCondition {
    /// <summary>絞り込み条件</summary>
    [JsonPropertyName("filter")]
    public ジョブ一覧SearchConditionFilter Filter { get; set; } = new();
    /// <summary>並び順</summary>
    [JsonPropertyName("sort")]
    public List<string> Sort { get; set; } = [];
    /// <summary>ページングに使用。検索結果のうち先頭から何件スキップするか。</summary>
    [JsonPropertyName("skip")]
    public int? Skip { get; set; }
    /// <summary>ページングに使用。検索結果のうち先頭から何件抽出するか。</summary>
    [JsonPropertyName("take")]
    public int? Take { get; set; }
}
#endregion 検索条件エントリーポイント

#region 検索条件フィルター
[NijoAttr.IsQueryable, NijoAttr.OperationAccessLevel(NijoAttr.OperationAccessLevelAttribute.E_Value.ログインユーザー全員)]
public partial class ジョブ一覧SearchConditionFilter {
    [NijoAttr.IsKey]
    public FromTo<long?>? ジョブID { get; set; }
    public string? 種類 { get; set; }
    public ジョブの状態SearchCondition? 状態 { get; set; }
    public string? 起動したユーザー { get; set; }
    public FromTo<DateTime?>? 登録日時 { get; set; }
    public FromTo<DateTime?>? 開始日時 { get; set; }
    public FromTo<DateTime?>? 終了日時 { get; set; }
    public string? 結果メッセージ { get; set; }
    public スプールのファイルSearchConditionFilter スプールのファイル { get; set; } = new();
}
public partial class スプールのファイルSearchConditionFilter {
    public string? ファイル名 { get; set; }
}
#endregion 検索条件フィルター
