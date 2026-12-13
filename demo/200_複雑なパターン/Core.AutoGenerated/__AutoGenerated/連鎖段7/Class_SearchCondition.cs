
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
/// 連鎖段7の一覧検索条件
/// </summary>
[NijoAttr.DbName("CHAIN_7"), NijoAttr.LatinName("Chain Level 7"), NijoAttr.IsStored, NijoAttr.IsQueryable]
public partial class 連鎖段7SearchCondition {
    /// <summary>絞り込み条件</summary>
    [JsonPropertyName("filter")]
    public 連鎖段7SearchConditionFilter Filter { get; set; } = new();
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
[NijoAttr.DbName("CHAIN_7"), NijoAttr.LatinName("Chain Level 7"), NijoAttr.IsStored, NijoAttr.IsQueryable]
public partial class 連鎖段7SearchConditionFilter {
    [NijoAttr.DbName("PREV_DETAIL"), NijoAttr.IsKey]
    public 連鎖段6SearchConditionFilter 前段明細 { get; set; } = new();
    [NijoAttr.DbName("NOTE"), NijoAttr.MaxLength(100)]
    public string? 備考 { get; set; }
}
#endregion 検索条件フィルター
