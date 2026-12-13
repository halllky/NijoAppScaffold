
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


#region Entity Framework Core エンティティ定義
/// <summary>
/// 措置評価の Entity Framework Core エンティティ型。RDBMSのテーブル定義と対応。
/// </summary>
[NijoAttr.DbName("ACTION_EVALUATION"), NijoAttr.LatinName("Action Evaluation"), NijoAttr.IsStored, NijoAttr.IsQueryable]
public partial class 措置評価DbEntity {
    /// <summary>機器ID</summary>
    [NijoAttr.DbName("PRODUCT_ID"), NijoAttr.IsKey, NijoAttr.IsNotNull, NijoAttr.MaxLength(20)]
    public string? 評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID { get; set; }
    /// <summary>保管庫ID</summary>
    [NijoAttr.DbName("WAREHOUSE_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(10)]
    public string? 評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID { get; set; }
    /// <summary>措置ID</summary>
    [NijoAttr.DbName("ACTION_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(20)]
    public string? 評価対象資料_Parent_対象措置_措置ID { get; set; }
    /// <summary>資料ID</summary>
    [NijoAttr.DbName("DOCUMENT_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(20)]
    public string? 評価対象資料_資料ID { get; set; }
    /// <summary>評価日</summary>
    [NijoAttr.DbName("EVAL_DATE")]
    public DateOnly? 評価日 { get; set; }
    /// <summary>医療従事者ID</summary>
    [NijoAttr.DbName("ID"), NijoAttr.IsKey, NijoAttr.IsNotNull]
    public string? 評価者_医療従事者ID { get; set; }
    /// <summary>データが新規作成された日時</summary>
    public DateTime? CreatedAt { get; set; }
    /// <summary>データが更新された日時</summary>
    public DateTime? UpdatedAt { get; set; }
    /// <summary>データを新規作成したユーザー</summary>
    public string? CreateUser { get; set; }
    /// <summary>データを更新したユーザー</summary>
    public string? UpdateUser { get; set; }
    /// <summary>楽観排他制御用のバージョニング用カラム</summary>
    public int? Version { get; set; }

    [NijoAttr.DbName("EVAL_DOCUMENT"), NijoAttr.IsKey]
    public virtual 添付資料DbEntity? 評価対象資料 { get; set; }
    [NijoAttr.DbName("EVAL_STAFF_ID")]
    public virtual 医療従事者マスタDbEntity? 評価者 { get; set; }
    [NijoAttr.DbName("EVAL_DETAILS")]
    public virtual ICollection<評価明細DbEntity> 評価明細 { get; set; } = [];

    /// <summary>このオブジェクトと比較対象のオブジェクトの主キーが一致するかを返します。</summary>
    public bool KeyEquals(措置評価DbEntity entity) {
        if (entity.評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID != this.評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID) return false;
        if (entity.評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID != this.評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID) return false;
        if (entity.評価対象資料_Parent_対象措置_措置ID != this.評価対象資料_Parent_対象措置_措置ID) return false;
        if (entity.評価対象資料_資料ID != this.評価対象資料_資料ID) return false;
        return true;
    }
}
/// <summary>
/// 評価明細の Entity Framework Core エンティティ型。RDBMSのテーブル定義と対応。
/// </summary>
[NijoAttr.DbName("EVAL_DETAILS")]
public partial class 評価明細DbEntity {
    /// <summary>機器ID</summary>
    [NijoAttr.DbName("PRODUCT_ID"), NijoAttr.IsKey, NijoAttr.IsNotNull, NijoAttr.MaxLength(20)]
    public string? Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID { get; set; }
    /// <summary>保管庫ID</summary>
    [NijoAttr.DbName("WAREHOUSE_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(10)]
    public string? Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID { get; set; }
    /// <summary>措置ID</summary>
    [NijoAttr.DbName("ACTION_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(20)]
    public string? Parent_評価対象資料_Parent_対象措置_措置ID { get; set; }
    /// <summary>資料ID</summary>
    [NijoAttr.DbName("DOCUMENT_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(20)]
    public string? Parent_評価対象資料_資料ID { get; set; }
    /// <summary>明細番号</summary>
    [NijoAttr.DbName("DETAIL_NO"), NijoAttr.IsKey]
    public int? 明細番号 { get; set; }
    /// <summary>機器ID</summary>
    [NijoAttr.DbName("PRODUCT_ID"), NijoAttr.IsKey, NijoAttr.IsNotNull, NijoAttr.MaxLength(20)]
    public string? 参照履歴_Parent_Parent_機器ID { get; set; }
    /// <summary>保管庫ID</summary>
    [NijoAttr.DbName("WAREHOUSE_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(10)]
    public string? 参照履歴_Parent_保管庫_保管庫ID { get; set; }
    /// <summary>履歴ID</summary>
    [NijoAttr.DbName("HISTORY_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(36)]
    public string? 参照履歴_履歴ID { get; set; }
    /// <summary>点数</summary>
    [NijoAttr.DbName("SCORE")]
    public int? 点数 { get; set; }
    /// <summary>データが新規作成された日時</summary>
    public DateTime? CreatedAt { get; set; }
    /// <summary>データが更新された日時</summary>
    public DateTime? UpdatedAt { get; set; }
    /// <summary>データを新規作成したユーザー</summary>
    public string? CreateUser { get; set; }
    /// <summary>データを更新したユーザー</summary>
    public string? UpdateUser { get; set; }

    [NijoAttr.DbName("ACTION_EVALUATION"), NijoAttr.LatinName("Action Evaluation"), NijoAttr.IsStored, NijoAttr.IsQueryable]
    public virtual 措置評価DbEntity? Parent { get; set; }
    [NijoAttr.DbName("REF_HISTORY")]
    public virtual 在庫状況履歴DbEntity? 参照履歴 { get; set; }
    [NijoAttr.DbName("PREV_DETAIL"), NijoAttr.IsKey]
    public virtual 連鎖段5DbEntity? RefFrom連鎖段5_前段明細 { get; set; }
    [NijoAttr.DbName("EVALUATION")]
    public virtual ICollection<参照明細DbEntity> RefFrom参照明細_関連措置評価 { get; set; } = [];

    /// <summary>このオブジェクトと比較対象のオブジェクトの主キーが一致するかを返します。</summary>
    public bool KeyEquals(評価明細DbEntity entity) {
        if (entity.Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID != this.Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID) return false;
        if (entity.Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID != this.Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID) return false;
        if (entity.Parent_評価対象資料_Parent_対象措置_措置ID != this.Parent_評価対象資料_Parent_対象措置_措置ID) return false;
        if (entity.Parent_評価対象資料_資料ID != this.Parent_評価対象資料_資料ID) return false;
        if (entity.明細番号 != this.明細番号) return false;
        return true;
    }
}

partial class AutoGeneratedDbContext {
    /// <summary>
    /// テーブルやカラムの詳細を定義します。
    /// 参考: "Fluent API" （Entity FrameWork Core の仕組み）
    /// </summary>
    protected virtual void OnModelCreating措置評価(ModelBuilder modelBuilder) {
        modelBuilder.Entity<措置評価DbEntity>(entity => {
            entity.ToTable("ACTION_EVALUATION");
    
            entity.HasKey(e => new {
                e.評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID,
                e.評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID,
                e.評価対象資料_Parent_対象措置_措置ID,
                e.評価対象資料_資料ID,
            })
            .HasName("PK_ACTION_EVALUATION");
    
            entity.Property(e => e.評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID)
                .HasColumnName("評価対象資料_Parent_対象措置_Parent_対象機器_Parent_PRODUCT_ID")
                .HasMaxLength(20)
                .IsRequired(true)
                .HasColumnOrder(0);
            entity.Property(e => e.評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID)
                .HasColumnName("評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_WAREHOUSE_ID")
                .HasMaxLength(10)
                .IsRequired(true)
                .HasColumnOrder(1);
            entity.Property(e => e.評価対象資料_Parent_対象措置_措置ID)
                .HasColumnName("評価対象資料_Parent_対象措置_ACTION_ID")
                .HasMaxLength(20)
                .IsRequired(true)
                .HasColumnOrder(2);
            entity.Property(e => e.評価対象資料_資料ID)
                .HasColumnName("評価対象資料_DOCUMENT_ID")
                .HasMaxLength(20)
                .IsRequired(true)
                .HasColumnOrder(3);
            entity.Property(e => e.評価日)
                .HasColumnName("EVAL_DATE")
                .IsRequired(false)
                .HasColumnOrder(4);
            entity.Property(e => e.評価者_医療従事者ID)
                .HasColumnName("評価者_ID")
                .IsRequired(false)
                .HasColumnOrder(5);
            entity.Property(e => e.CreatedAt)
                .HasColumnName("CreatedAt")
                .IsRequired(false)
                .HasColumnOrder(6);
            entity.Property(e => e.CreateUser)
                .HasColumnName("CreateUser")
                .IsRequired(false)
                .HasColumnOrder(7);
            entity.Property(e => e.UpdatedAt)
                .HasColumnName("UpdatedAt")
                .IsRequired(false)
                .HasColumnOrder(8);
            entity.Property(e => e.UpdateUser)
                .HasColumnName("UpdateUser")
                .IsRequired(false)
                .HasColumnOrder(9);
            entity.Property(e => e.Version)
                .HasColumnName("Version")
                .IsRequired(true)
                .IsConcurrencyToken(true)
                .HasColumnOrder(10);
    
            entity.HasMany(e => e.評価明細)
                .WithOne(e => e.Parent)
                .HasForeignKey(e => new {
                    e.Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID,
                    e.Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID,
                    e.Parent_評価対象資料_Parent_対象措置_措置ID,
                    e.Parent_評価対象資料_資料ID,
                })
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ACTION_EVALUATION_EVAL_DETAILS");
    
            entity.HasOne(e => e.評価対象資料)
                .WithOne(e => e.RefFrom措置評価_評価対象資料)
                .HasForeignKey<措置評価DbEntity>(e => new {
                    e.評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID,
                    e.評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID,
                    e.評価対象資料_Parent_対象措置_措置ID,
                    e.評価対象資料_資料ID,
                })
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_ATTACHMENTS_ACTION_EVALUATION_X3989AF5");
    
            entity.HasOne(e => e.評価者)
                .WithMany(e => e.RefFrom措置評価_評価者)
                .HasForeignKey(e => new {
                    e.評価者_医療従事者ID,
                })
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_EMPLOYEE_ACTION_EVALUATION_X3F95ACD");
        });
    }
    /// <summary>
    /// テーブルやカラムの詳細を定義します。
    /// 参考: "Fluent API" （Entity FrameWork Core の仕組み）
    /// </summary>
    protected virtual void OnModelCreating評価明細(ModelBuilder modelBuilder) {
        modelBuilder.Entity<評価明細DbEntity>(entity => {
            entity.ToTable("EVAL_DETAILS");
    
            entity.HasKey(e => new {
                e.Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID,
                e.Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID,
                e.Parent_評価対象資料_Parent_対象措置_措置ID,
                e.Parent_評価対象資料_資料ID,
                e.明細番号,
            })
            .HasName("PK_EVAL_DETAILS");
    
            entity.Property(e => e.Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID)
                .HasColumnName("Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_PRODUCT_ID")
                .HasMaxLength(20)
                .IsRequired(true)
                .HasColumnOrder(0);
            entity.Property(e => e.Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID)
                .HasColumnName("Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_WAREHOUSE_ID")
                .HasMaxLength(10)
                .IsRequired(true)
                .HasColumnOrder(1);
            entity.Property(e => e.Parent_評価対象資料_Parent_対象措置_措置ID)
                .HasColumnName("Parent_評価対象資料_Parent_対象措置_ACTION_ID")
                .HasMaxLength(20)
                .IsRequired(true)
                .HasColumnOrder(2);
            entity.Property(e => e.Parent_評価対象資料_資料ID)
                .HasColumnName("Parent_評価対象資料_DOCUMENT_ID")
                .HasMaxLength(20)
                .IsRequired(true)
                .HasColumnOrder(3);
            entity.Property(e => e.明細番号)
                .HasColumnName("DETAIL_NO")
                .IsRequired(true)
                .HasColumnOrder(4);
            entity.Property(e => e.参照履歴_Parent_Parent_機器ID)
                .HasColumnName("参照履歴_Parent_Parent_PRODUCT_ID")
                .HasMaxLength(20)
                .IsRequired(false)
                .HasColumnOrder(5);
            entity.Property(e => e.参照履歴_Parent_保管庫_保管庫ID)
                .HasColumnName("参照履歴_Parent_保管庫_WAREHOUSE_ID")
                .HasMaxLength(10)
                .IsRequired(false)
                .HasColumnOrder(6);
            entity.Property(e => e.参照履歴_履歴ID)
                .HasColumnName("参照履歴_HISTORY_ID")
                .HasMaxLength(36)
                .IsRequired(false)
                .HasColumnOrder(7);
            entity.Property(e => e.点数)
                .HasColumnName("SCORE")
                .IsRequired(false)
                .HasColumnOrder(8);
            entity.Property(e => e.CreatedAt)
                .HasColumnName("CreatedAt")
                .IsRequired(false)
                .HasColumnOrder(9);
            entity.Property(e => e.CreateUser)
                .HasColumnName("CreateUser")
                .IsRequired(false)
                .HasColumnOrder(10);
            entity.Property(e => e.UpdatedAt)
                .HasColumnName("UpdatedAt")
                .IsRequired(false)
                .HasColumnOrder(11);
            entity.Property(e => e.UpdateUser)
                .HasColumnName("UpdateUser")
                .IsRequired(false)
                .HasColumnOrder(12);
    
            entity.HasOne(e => e.参照履歴)
                .WithMany(e => e.RefFrom評価明細_参照履歴)
                .HasForeignKey(e => new {
                    e.参照履歴_Parent_Parent_機器ID,
                    e.参照履歴_Parent_保管庫_保管庫ID,
                    e.参照履歴_履歴ID,
                })
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_STOCK_HISTORY_EVAL_DETAILS_X2B4ADDF");
        });
    }
}
#endregion Entity Framework Core エンティティ定義
