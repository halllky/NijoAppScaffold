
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


#region 検索クエリ型
/// <summary>
/// 連鎖段7の検索結果型。
/// SQLのSELECT句の形と対応する。
/// </summary>
[NijoAttr.DbName("CHAIN_7"), NijoAttr.LatinName("Chain Level 7"), NijoAttr.IsStored, NijoAttr.IsQueryable]
public partial class 連鎖段7SearchResult {
    /// <summary>機器ID</summary>
    [NijoAttr.DbName("PRODUCT_ID"), NijoAttr.IsKey, NijoAttr.IsNotNull, NijoAttr.MaxLength(20)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID { get; set; }
    /// <summary>機器名</summary>
    [NijoAttr.DbName("PRODUCT_NAME"), NijoAttr.IsNotNull, NijoAttr.MaxLength(100)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器名 { get; set; }
    /// <summary>単価</summary>
    [NijoAttr.DbName("PRICE"), NijoAttr.IsNotNull]
    public int? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_単価 { get; set; }
    /// <summary>機器分類ID</summary>
    [NijoAttr.DbName("CATEGORY_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(10)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器分類_機器分類ID { get; set; }
    /// <summary>機器分類名</summary>
    [NijoAttr.DbName("CATEGORY_NAME"), NijoAttr.MaxLength(50)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器分類_機器分類名 { get; set; }
    /// <summary>供給業者ID</summary>
    [NijoAttr.DbName("SUPPLIER_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(10)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_供給業者_供給業者ID { get; set; }
    /// <summary>供給業者名</summary>
    [NijoAttr.DbName("SUPPLIER_NAME"), NijoAttr.MaxLength(100)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_供給業者_供給業者名 { get; set; }
    /// <summary>担当者名</summary>
    [NijoAttr.DbName("CONTACT_PERSON"), NijoAttr.MaxLength(50)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_供給業者_担当者名 { get; set; }
    /// <summary>電話番号</summary>
    [NijoAttr.DbName("PHONE"), NijoAttr.MaxLength(20)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_供給業者_電話番号 { get; set; }
    /// <summary>メールアドレス</summary>
    [NijoAttr.DbName("EMAIL"), NijoAttr.MaxLength(100)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_供給業者_メールアドレス { get; set; }
    /// <summary>機器説明</summary>
    [NijoAttr.DbName("DESCRIPTION"), NijoAttr.MaxLength(1000)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器詳細_機器説明 { get; set; }
    /// <summary>重量</summary>
    [NijoAttr.DbName("WEIGHT")]
    public int? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器詳細_機器仕様_重量 { get; set; }
    /// <summary>幅</summary>
    [NijoAttr.DbName("WIDTH"), NijoAttr.TotalDigit(16)]
    public int? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器詳細_機器仕様_サイズ_幅 { get; set; }
    /// <summary>高さ</summary>
    [NijoAttr.DbName("HEIGHT"), NijoAttr.TotalDigit(16)]
    public int? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器詳細_機器仕様_サイズ_高さ { get; set; }
    /// <summary>奥行</summary>
    [NijoAttr.DbName("DEPTH"), NijoAttr.TotalDigit(16)]
    public int? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器詳細_機器仕様_サイズ_奥行 { get; set; }
    /// <summary>付属品</summary>
    [NijoAttr.DbName("ACCESSORIES")]
    public List<付属品SearchResult> 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器詳細_付属品 { get; set; } = new();
    /// <summary>保管庫ID</summary>
    [NijoAttr.DbName("WAREHOUSE_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(10)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID { get; set; }
    /// <summary>保管庫名</summary>
    [NijoAttr.DbName("WAREHOUSE_NAME"), NijoAttr.MaxLength(50)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫名 { get; set; }
    /// <summary>郵便番号</summary>
    [NijoAttr.DbName("POSTAL_CODE"), NijoAttr.MaxLength(8), NijoAttr.AvailableCharacter(NijoAttr.AvailableCharacterAttribute.E_Value.半角数字および半角ハイフンのみ)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_住所_郵便番号 { get; set; }
    /// <summary>都道府県</summary>
    [NijoAttr.DbName("PREFECTURE"), NijoAttr.MaxLength(10)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_住所_都道府県 { get; set; }
    /// <summary>市区町村</summary>
    [NijoAttr.DbName("CITY"), NijoAttr.MaxLength(20)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_住所_市区町村 { get; set; }
    /// <summary>番地建物名</summary>
    [NijoAttr.DbName("ADDRESS_LINE"), NijoAttr.MaxLength(100)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_住所_番地建物名 { get; set; }
    /// <summary>医療従事者ID</summary>
    [NijoAttr.DbName("ID"), NijoAttr.IsKey, NijoAttr.IsNotNull]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_管理責任者_医療従事者ID { get; set; }
    /// <summary>氏名</summary>
    [NijoAttr.DbName("NAME"), NijoAttr.IsNotNull, NijoAttr.MaxLength(40)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_管理責任者_氏名 { get; set; }
    /// <summary>氏名カナ</summary>
    [NijoAttr.DbName("NAME_KANA"), NijoAttr.MaxLength(40)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_管理責任者_氏名カナ { get; set; }
    /// <summary>所属診療科</summary>
    [NijoAttr.DbName("SHOZOKU")]
    public List<所属診療科SearchResult> 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_管理責任者_所属診療科 { get; set; } = new();
    /// <summary>権限</summary>
    [NijoAttr.DbName("AUTHORITY")]
    public List<権限SearchResult> 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_管理責任者_権限 { get; set; } = new();
    /// <summary>退職日</summary>
    [NijoAttr.DbName("TAISHOKU")]
    public DateOnly? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_管理責任者_退職日 { get; set; }
    /// <summary>在庫数</summary>
    [NijoAttr.DbName("STOCK_QUANTITY")]
    public int? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_在庫数 { get; set; }
    /// <summary>棚卸日時</summary>
    [NijoAttr.DbName("INVENTORY_DATE")]
    public DateTime? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_棚卸日時 { get; set; }
    /// <summary>在庫状況履歴</summary>
    [NijoAttr.DbName("STOCK_HISTORY")]
    public List<在庫状況履歴SearchResult> 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_在庫状況履歴 { get; set; } = new();
    /// <summary>点検日</summary>
    [NijoAttr.DbName("SURVEY_DATE"), NijoAttr.IsNotNull]
    public DateOnly? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_点検日 { get; set; }
    /// <summary>医療従事者ID</summary>
    [NijoAttr.DbName("ID"), NijoAttr.IsKey, NijoAttr.IsNotNull]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_点検担当者_医療従事者ID { get; set; }
    /// <summary>氏名</summary>
    [NijoAttr.DbName("NAME"), NijoAttr.IsNotNull, NijoAttr.MaxLength(40)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_点検担当者_氏名 { get; set; }
    /// <summary>氏名カナ</summary>
    [NijoAttr.DbName("NAME_KANA"), NijoAttr.MaxLength(40)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_点検担当者_氏名カナ { get; set; }
    /// <summary>所属診療科</summary>
    [NijoAttr.DbName("SHOZOKU")]
    public List<所属診療科SearchResult> 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_点検担当者_所属診療科 { get; set; } = new();
    /// <summary>権限</summary>
    [NijoAttr.DbName("AUTHORITY")]
    public List<権限SearchResult> 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_点検担当者_権限 { get; set; } = new();
    /// <summary>退職日</summary>
    [NijoAttr.DbName("TAISHOKU")]
    public DateOnly? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_点検担当者_退職日 { get; set; }
    /// <summary>実地確認数</summary>
    [NijoAttr.DbName("ACTUAL_COUNT"), NijoAttr.IsNotNull]
    public int? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_実地確認数 { get; set; }
    /// <summary>在庫差異</summary>
    [NijoAttr.DbName("INVENTORY_DIFF")]
    public int? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_在庫差異 { get; set; }
    /// <summary>点検メモ</summary>
    [NijoAttr.DbName("SURVEY_NOTE"), NijoAttr.MaxLength(500)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_点検メモ { get; set; }
    /// <summary>写真URL</summary>
    [NijoAttr.DbName("PHOTO_URL"), NijoAttr.MaxLength(200)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_写真URL { get; set; }
    /// <summary>措置ID</summary>
    [NijoAttr.DbName("ACTION_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(20)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_措置ID { get; set; }
    /// <summary>措置種別</summary>
    [NijoAttr.DbName("ACTION_TYPE")]
    public action_type? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_措置種別 { get; set; }
    /// <summary>実施状況</summary>
    [NijoAttr.DbName("STATUS")]
    public status_type? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_実施状況 { get; set; }
    /// <summary>実施日</summary>
    [NijoAttr.DbName("ACTION_DATE")]
    public DateOnly? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_実施日 { get; set; }
    /// <summary>医療従事者ID</summary>
    [NijoAttr.DbName("ID"), NijoAttr.IsKey, NijoAttr.IsNotNull]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_実施担当者_医療従事者ID { get; set; }
    /// <summary>氏名</summary>
    [NijoAttr.DbName("NAME"), NijoAttr.IsNotNull, NijoAttr.MaxLength(40)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_実施担当者_氏名 { get; set; }
    /// <summary>氏名カナ</summary>
    [NijoAttr.DbName("NAME_KANA"), NijoAttr.MaxLength(40)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_実施担当者_氏名カナ { get; set; }
    /// <summary>所属診療科</summary>
    [NijoAttr.DbName("SHOZOKU")]
    public List<所属診療科SearchResult> 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_実施担当者_所属診療科 { get; set; } = new();
    /// <summary>権限</summary>
    [NijoAttr.DbName("AUTHORITY")]
    public List<権限SearchResult> 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_実施担当者_権限 { get; set; } = new();
    /// <summary>退職日</summary>
    [NijoAttr.DbName("TAISHOKU")]
    public DateOnly? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_実施担当者_退職日 { get; set; }
    /// <summary>措置詳細</summary>
    [NijoAttr.DbName("ACTION_DETAIL"), NijoAttr.MaxLength(500)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_措置詳細 { get; set; }
    /// <summary>結果日時</summary>
    [NijoAttr.DbName("RESULT_DATETIME"), NijoAttr.IsNotNull]
    public DateTime? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_結果日時 { get; set; }
    /// <summary>医療従事者ID</summary>
    [NijoAttr.DbName("ID"), NijoAttr.IsKey, NijoAttr.IsNotNull]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_結果担当者_医療従事者ID { get; set; }
    /// <summary>氏名</summary>
    [NijoAttr.DbName("NAME"), NijoAttr.IsNotNull, NijoAttr.MaxLength(40)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_結果担当者_氏名 { get; set; }
    /// <summary>氏名カナ</summary>
    [NijoAttr.DbName("NAME_KANA"), NijoAttr.MaxLength(40)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_結果担当者_氏名カナ { get; set; }
    /// <summary>所属診療科</summary>
    [NijoAttr.DbName("SHOZOKU")]
    public List<所属診療科SearchResult> 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_結果担当者_所属診療科 { get; set; } = new();
    /// <summary>権限</summary>
    [NijoAttr.DbName("AUTHORITY")]
    public List<権限SearchResult> 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_結果担当者_権限 { get; set; } = new();
    /// <summary>退職日</summary>
    [NijoAttr.DbName("TAISHOKU")]
    public DateOnly? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_結果担当者_退職日 { get; set; }
    /// <summary>改善効果</summary>
    [NijoAttr.DbName("ACHIEVEMENT")]
    public int? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_改善効果 { get; set; }
    /// <summary>結果状態</summary>
    [NijoAttr.DbName("RESULT_STATUS"), NijoAttr.IsNotNull]
    public result_status? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_結果状態 { get; set; }
    /// <summary>フィードバック</summary>
    [NijoAttr.DbName("FEEDBACK"), NijoAttr.MaxLength(1000)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_フィードバック { get; set; }
    /// <summary>措置種別</summary>
    [NijoAttr.DbName("NEXT_ACTION_TYPE")]
    public action_type? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_次回措置_措置種別 { get; set; }
    /// <summary>予定日</summary>
    [NijoAttr.DbName("PLANNED_DATE")]
    public DateOnly? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_次回措置_予定日 { get; set; }
    /// <summary>医療従事者ID</summary>
    [NijoAttr.DbName("ID"), NijoAttr.IsKey, NijoAttr.IsNotNull]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_次回措置_担当者_医療従事者ID { get; set; }
    /// <summary>氏名</summary>
    [NijoAttr.DbName("NAME"), NijoAttr.IsNotNull, NijoAttr.MaxLength(40)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_次回措置_担当者_氏名 { get; set; }
    /// <summary>氏名カナ</summary>
    [NijoAttr.DbName("NAME_KANA"), NijoAttr.MaxLength(40)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_次回措置_担当者_氏名カナ { get; set; }
    /// <summary>所属診療科</summary>
    [NijoAttr.DbName("SHOZOKU")]
    public List<所属診療科SearchResult> 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_次回措置_担当者_所属診療科 { get; set; } = new();
    /// <summary>権限</summary>
    [NijoAttr.DbName("AUTHORITY")]
    public List<権限SearchResult> 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_次回措置_担当者_権限 { get; set; } = new();
    /// <summary>退職日</summary>
    [NijoAttr.DbName("TAISHOKU")]
    public DateOnly? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_次回措置_担当者_退職日 { get; set; }
    /// <summary>内容</summary>
    [NijoAttr.DbName("NEXT_CONTENT"), NijoAttr.MaxLength(500)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_次回措置_内容 { get; set; }
    /// <summary>資料ID</summary>
    [NijoAttr.DbName("DOCUMENT_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(20)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_資料ID { get; set; }
    /// <summary>資料名</summary>
    [NijoAttr.DbName("DOCUMENT_NAME"), NijoAttr.IsNotNull, NijoAttr.MaxLength(100)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_資料名 { get; set; }
    /// <summary>資料種別</summary>
    [NijoAttr.DbName("DOCUMENT_TYPE")]
    public document_type? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_資料種別 { get; set; }
    /// <summary>ファイルパス</summary>
    [NijoAttr.DbName("FILE_PATH"), NijoAttr.MaxLength(200)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_ファイルパス { get; set; }
    /// <summary>登録日時</summary>
    [NijoAttr.DbName("REGISTER_DATETIME")]
    public DateTime? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_登録日時 { get; set; }
    /// <summary>評価日</summary>
    [NijoAttr.DbName("EVAL_DATE")]
    public DateOnly? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価日 { get; set; }
    /// <summary>医療従事者ID</summary>
    [NijoAttr.DbName("ID"), NijoAttr.IsKey, NijoAttr.IsNotNull]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価者_医療従事者ID { get; set; }
    /// <summary>氏名</summary>
    [NijoAttr.DbName("NAME"), NijoAttr.IsNotNull, NijoAttr.MaxLength(40)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価者_氏名 { get; set; }
    /// <summary>氏名カナ</summary>
    [NijoAttr.DbName("NAME_KANA"), NijoAttr.MaxLength(40)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価者_氏名カナ { get; set; }
    /// <summary>所属診療科</summary>
    [NijoAttr.DbName("SHOZOKU")]
    public List<所属診療科SearchResult> 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価者_所属診療科 { get; set; } = new();
    /// <summary>権限</summary>
    [NijoAttr.DbName("AUTHORITY")]
    public List<権限SearchResult> 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価者_権限 { get; set; } = new();
    /// <summary>退職日</summary>
    [NijoAttr.DbName("TAISHOKU")]
    public DateOnly? 前段明細_Parent_前段明細_Parent_前段明細_Parent_評価者_退職日 { get; set; }
    /// <summary>明細番号</summary>
    [NijoAttr.DbName("DETAIL_NO"), NijoAttr.IsKey]
    public int? 前段明細_Parent_前段明細_Parent_前段明細_明細番号 { get; set; }
    /// <summary>機器ID</summary>
    [NijoAttr.DbName("PRODUCT_ID"), NijoAttr.IsKey, NijoAttr.IsNotNull, NijoAttr.MaxLength(20)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_Parent_機器ID { get; set; }
    /// <summary>機器名</summary>
    [NijoAttr.DbName("PRODUCT_NAME"), NijoAttr.IsNotNull, NijoAttr.MaxLength(100)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_Parent_機器名 { get; set; }
    /// <summary>単価</summary>
    [NijoAttr.DbName("PRICE"), NijoAttr.IsNotNull]
    public int? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_Parent_単価 { get; set; }
    /// <summary>機器分類ID</summary>
    [NijoAttr.DbName("CATEGORY_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(10)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_Parent_機器分類_機器分類ID { get; set; }
    /// <summary>機器分類名</summary>
    [NijoAttr.DbName("CATEGORY_NAME"), NijoAttr.MaxLength(50)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_Parent_機器分類_機器分類名 { get; set; }
    /// <summary>供給業者ID</summary>
    [NijoAttr.DbName("SUPPLIER_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(10)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_Parent_供給業者_供給業者ID { get; set; }
    /// <summary>供給業者名</summary>
    [NijoAttr.DbName("SUPPLIER_NAME"), NijoAttr.MaxLength(100)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_Parent_供給業者_供給業者名 { get; set; }
    /// <summary>担当者名</summary>
    [NijoAttr.DbName("CONTACT_PERSON"), NijoAttr.MaxLength(50)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_Parent_供給業者_担当者名 { get; set; }
    /// <summary>電話番号</summary>
    [NijoAttr.DbName("PHONE"), NijoAttr.MaxLength(20)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_Parent_供給業者_電話番号 { get; set; }
    /// <summary>メールアドレス</summary>
    [NijoAttr.DbName("EMAIL"), NijoAttr.MaxLength(100)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_Parent_供給業者_メールアドレス { get; set; }
    /// <summary>機器説明</summary>
    [NijoAttr.DbName("DESCRIPTION"), NijoAttr.MaxLength(1000)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_Parent_機器詳細_機器説明 { get; set; }
    /// <summary>重量</summary>
    [NijoAttr.DbName("WEIGHT")]
    public int? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_Parent_機器詳細_機器仕様_重量 { get; set; }
    /// <summary>幅</summary>
    [NijoAttr.DbName("WIDTH"), NijoAttr.TotalDigit(16)]
    public int? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_Parent_機器詳細_機器仕様_サイズ_幅 { get; set; }
    /// <summary>高さ</summary>
    [NijoAttr.DbName("HEIGHT"), NijoAttr.TotalDigit(16)]
    public int? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_Parent_機器詳細_機器仕様_サイズ_高さ { get; set; }
    /// <summary>奥行</summary>
    [NijoAttr.DbName("DEPTH"), NijoAttr.TotalDigit(16)]
    public int? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_Parent_機器詳細_機器仕様_サイズ_奥行 { get; set; }
    /// <summary>付属品</summary>
    [NijoAttr.DbName("ACCESSORIES")]
    public List<付属品SearchResult> 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_Parent_機器詳細_付属品 { get; set; } = new();
    /// <summary>保管庫ID</summary>
    [NijoAttr.DbName("WAREHOUSE_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(10)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_保管庫_保管庫ID { get; set; }
    /// <summary>保管庫名</summary>
    [NijoAttr.DbName("WAREHOUSE_NAME"), NijoAttr.MaxLength(50)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_保管庫_保管庫名 { get; set; }
    /// <summary>郵便番号</summary>
    [NijoAttr.DbName("POSTAL_CODE"), NijoAttr.MaxLength(8), NijoAttr.AvailableCharacter(NijoAttr.AvailableCharacterAttribute.E_Value.半角数字および半角ハイフンのみ)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_保管庫_住所_郵便番号 { get; set; }
    /// <summary>都道府県</summary>
    [NijoAttr.DbName("PREFECTURE"), NijoAttr.MaxLength(10)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_保管庫_住所_都道府県 { get; set; }
    /// <summary>市区町村</summary>
    [NijoAttr.DbName("CITY"), NijoAttr.MaxLength(20)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_保管庫_住所_市区町村 { get; set; }
    /// <summary>番地建物名</summary>
    [NijoAttr.DbName("ADDRESS_LINE"), NijoAttr.MaxLength(100)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_保管庫_住所_番地建物名 { get; set; }
    /// <summary>医療従事者ID</summary>
    [NijoAttr.DbName("ID"), NijoAttr.IsKey, NijoAttr.IsNotNull]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_保管庫_管理責任者_医療従事者ID { get; set; }
    /// <summary>氏名</summary>
    [NijoAttr.DbName("NAME"), NijoAttr.IsNotNull, NijoAttr.MaxLength(40)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_保管庫_管理責任者_氏名 { get; set; }
    /// <summary>氏名カナ</summary>
    [NijoAttr.DbName("NAME_KANA"), NijoAttr.MaxLength(40)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_保管庫_管理責任者_氏名カナ { get; set; }
    /// <summary>所属診療科</summary>
    [NijoAttr.DbName("SHOZOKU")]
    public List<所属診療科SearchResult> 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_保管庫_管理責任者_所属診療科 { get; set; } = new();
    /// <summary>権限</summary>
    [NijoAttr.DbName("AUTHORITY")]
    public List<権限SearchResult> 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_保管庫_管理責任者_権限 { get; set; } = new();
    /// <summary>退職日</summary>
    [NijoAttr.DbName("TAISHOKU")]
    public DateOnly? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_保管庫_管理責任者_退職日 { get; set; }
    /// <summary>在庫数</summary>
    [NijoAttr.DbName("STOCK_QUANTITY")]
    public int? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_在庫数 { get; set; }
    /// <summary>棚卸日時</summary>
    [NijoAttr.DbName("INVENTORY_DATE")]
    public DateTime? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_Parent_棚卸日時 { get; set; }
    /// <summary>履歴ID</summary>
    [NijoAttr.DbName("HISTORY_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(36)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_履歴ID { get; set; }
    /// <summary>変更日時</summary>
    [NijoAttr.DbName("CHANGE_DATE")]
    public DateTime? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_変更日時 { get; set; }
    /// <summary>変更前在庫数</summary>
    [NijoAttr.DbName("PREVIOUS_QUANTITY")]
    public int? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_変更前在庫数 { get; set; }
    /// <summary>変更後在庫数</summary>
    [NijoAttr.DbName("CURRENT_QUANTITY")]
    public int? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_変更後在庫数 { get; set; }
    /// <summary>医療従事者ID</summary>
    [NijoAttr.DbName("ID"), NijoAttr.IsKey, NijoAttr.IsNotNull]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_担当者_医療従事者ID { get; set; }
    /// <summary>氏名</summary>
    [NijoAttr.DbName("NAME"), NijoAttr.IsNotNull, NijoAttr.MaxLength(40)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_担当者_氏名 { get; set; }
    /// <summary>氏名カナ</summary>
    [NijoAttr.DbName("NAME_KANA"), NijoAttr.MaxLength(40)]
    public string? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_担当者_氏名カナ { get; set; }
    /// <summary>所属診療科</summary>
    [NijoAttr.DbName("SHOZOKU")]
    public List<所属診療科SearchResult> 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_担当者_所属診療科 { get; set; } = new();
    /// <summary>権限</summary>
    [NijoAttr.DbName("AUTHORITY")]
    public List<権限SearchResult> 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_担当者_権限 { get; set; } = new();
    /// <summary>退職日</summary>
    [NijoAttr.DbName("TAISHOKU")]
    public DateOnly? 前段明細_Parent_前段明細_Parent_前段明細_参照履歴_担当者_退職日 { get; set; }
    /// <summary>点数</summary>
    [NijoAttr.DbName("SCORE")]
    public int? 前段明細_Parent_前段明細_Parent_前段明細_点数 { get; set; }
    /// <summary>備考</summary>
    [NijoAttr.DbName("NOTE"), NijoAttr.MaxLength(100)]
    public string? 前段明細_Parent_前段明細_Parent_備考 { get; set; }
    /// <summary>明細番号</summary>
    [NijoAttr.DbName("DETAIL_NO"), NijoAttr.IsKey]
    public int? 前段明細_Parent_前段明細_明細番号 { get; set; }
    /// <summary>医療従事者ID</summary>
    [NijoAttr.DbName("ID"), NijoAttr.IsKey, NijoAttr.IsNotNull]
    public string? 前段明細_Parent_前段明細_担当者_医療従事者ID { get; set; }
    /// <summary>氏名</summary>
    [NijoAttr.DbName("NAME"), NijoAttr.IsNotNull, NijoAttr.MaxLength(40)]
    public string? 前段明細_Parent_前段明細_担当者_氏名 { get; set; }
    /// <summary>氏名カナ</summary>
    [NijoAttr.DbName("NAME_KANA"), NijoAttr.MaxLength(40)]
    public string? 前段明細_Parent_前段明細_担当者_氏名カナ { get; set; }
    /// <summary>所属診療科</summary>
    [NijoAttr.DbName("SHOZOKU")]
    public List<所属診療科SearchResult> 前段明細_Parent_前段明細_担当者_所属診療科 { get; set; } = new();
    /// <summary>権限</summary>
    [NijoAttr.DbName("AUTHORITY")]
    public List<権限SearchResult> 前段明細_Parent_前段明細_担当者_権限 { get; set; } = new();
    /// <summary>退職日</summary>
    [NijoAttr.DbName("TAISHOKU")]
    public DateOnly? 前段明細_Parent_前段明細_担当者_退職日 { get; set; }
    /// <summary>備考</summary>
    [NijoAttr.DbName("NOTE"), NijoAttr.MaxLength(100)]
    public string? 前段明細_Parent_備考 { get; set; }
    /// <summary>明細番号</summary>
    [NijoAttr.DbName("DETAIL_NO"), NijoAttr.IsKey]
    public int? 前段明細_明細番号 { get; set; }
    /// <summary>医療従事者ID</summary>
    [NijoAttr.DbName("ID"), NijoAttr.IsKey, NijoAttr.IsNotNull]
    public string? 前段明細_担当者_医療従事者ID { get; set; }
    /// <summary>氏名</summary>
    [NijoAttr.DbName("NAME"), NijoAttr.IsNotNull, NijoAttr.MaxLength(40)]
    public string? 前段明細_担当者_氏名 { get; set; }
    /// <summary>氏名カナ</summary>
    [NijoAttr.DbName("NAME_KANA"), NijoAttr.MaxLength(40)]
    public string? 前段明細_担当者_氏名カナ { get; set; }
    /// <summary>所属診療科</summary>
    [NijoAttr.DbName("SHOZOKU")]
    public List<所属診療科SearchResult> 前段明細_担当者_所属診療科 { get; set; } = new();
    /// <summary>権限</summary>
    [NijoAttr.DbName("AUTHORITY")]
    public List<権限SearchResult> 前段明細_担当者_権限 { get; set; } = new();
    /// <summary>退職日</summary>
    [NijoAttr.DbName("TAISHOKU")]
    public DateOnly? 前段明細_担当者_退職日 { get; set; }
    /// <summary>備考</summary>
    [NijoAttr.DbName("NOTE"), NijoAttr.MaxLength(100)]
    public string? 備考 { get; set; }
    /// <summary>
    /// 楽観排他制御用のバージョン。
    /// null許容でないのは、データベース上に存在する時点で必ずバージョンも存在するため。
    /// </summary>
    public int Version { get; set; }
}
#endregion 検索クエリ型
