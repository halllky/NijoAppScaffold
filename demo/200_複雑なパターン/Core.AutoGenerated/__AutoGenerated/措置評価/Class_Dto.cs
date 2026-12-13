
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


#region DTO
/// <summary>
/// 評価明細のDTO
/// </summary>
[NijoAttr.DbName("EVAL_DETAILS")]
public partial class 評価明細Dto {
    [NijoAttr.DbName("ACTION_EVALUATION"), NijoAttr.LatinName("Action Evaluation"), NijoAttr.IsStored, NijoAttr.IsQueryable]
    public 措置評価DtoVia評価明細 Parent { get; set; } = new();
    [NijoAttr.DbName("DETAIL_NO"), NijoAttr.IsKey]
    public int? 明細番号 { get; set; }
    [NijoAttr.DbName("REF_HISTORY")]
    public 在庫状況履歴Dto 参照履歴 { get; set; } = new();
    [NijoAttr.DbName("SCORE")]
    public int? 点数 { get; set; }
}

/// <summary>
/// 評価明細のDTOの、措置評価の部分の型
/// </summary>
[NijoAttr.DbName("ACTION_EVALUATION"), NijoAttr.LatinName("Action Evaluation"), NijoAttr.IsStored, NijoAttr.IsQueryable]
public partial class 措置評価DtoVia評価明細 {
    [NijoAttr.DbName("EVAL_DOCUMENT"), NijoAttr.IsKey]
    public 添付資料Dto 評価対象資料 { get; set; } = new();
    [NijoAttr.DbName("EVAL_DATE")]
    public DateOnly? 評価日 { get; set; }
    [NijoAttr.DbName("EVAL_STAFF_ID")]
    public 医療従事者マスタDto 評価者 { get; set; } = new();
}

#endregion DTO
