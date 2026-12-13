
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
/// 判定根拠参照の Entity Framework Core エンティティ型。RDBMSのテーブル定義と対応。
/// </summary>
[NijoAttr.DbName("CRITERION_BASIS_REFERENCE"), NijoAttr.LatinName("Criterion Basis Reference"), NijoAttr.IsStored, NijoAttr.IsQueryable]
public partial class 判定根拠参照DbEntity {
    /// <summary>保守計画ID</summary>
    [NijoAttr.DbName("PLAN_ID"), NijoAttr.IsKey, NijoAttr.IsNotNull, NijoAttr.MaxLength(20)]
    public string? 参照先根拠_Parent_Parent_Parent_Parent_Parent_保守計画ID { get; set; }
    /// <summary>工程番号</summary>
    [NijoAttr.DbName("PROCESS_NO"), NijoAttr.IsKey]
    public int? 参照先根拠_Parent_Parent_Parent_Parent_工程番号 { get; set; }
    /// <summary>手順番号</summary>
    [NijoAttr.DbName("PROCEDURE_NO"), NijoAttr.IsKey]
    public int? 参照先根拠_Parent_Parent_Parent_手順番号 { get; set; }
    /// <summary>確認項目番号</summary>
    [NijoAttr.DbName("CHECK_ITEM_NO"), NijoAttr.IsKey]
    public int? 参照先根拠_Parent_Parent_確認項目番号 { get; set; }
    /// <summary>判定基準番号</summary>
    [NijoAttr.DbName("CRITERION_NO"), NijoAttr.IsKey]
    public int? 参照先根拠_Parent_判定基準番号 { get; set; }
    /// <summary>根拠番号</summary>
    [NijoAttr.DbName("BASIS_NO"), NijoAttr.IsKey]
    public int? 参照先根拠_根拠番号 { get; set; }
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

    [NijoAttr.DbName("BASIS"), NijoAttr.IsKey]
    public virtual 判定根拠DbEntity? 参照先根拠 { get; set; }
    [NijoAttr.DbName("REFERENCE_DETAILS")]
    public virtual ICollection<参照明細DbEntity> 参照明細 { get; set; } = [];

    /// <summary>このオブジェクトと比較対象のオブジェクトの主キーが一致するかを返します。</summary>
    public bool KeyEquals(判定根拠参照DbEntity entity) {
        if (entity.参照先根拠_Parent_Parent_Parent_Parent_Parent_保守計画ID != this.参照先根拠_Parent_Parent_Parent_Parent_Parent_保守計画ID) return false;
        if (entity.参照先根拠_Parent_Parent_Parent_Parent_工程番号 != this.参照先根拠_Parent_Parent_Parent_Parent_工程番号) return false;
        if (entity.参照先根拠_Parent_Parent_Parent_手順番号 != this.参照先根拠_Parent_Parent_Parent_手順番号) return false;
        if (entity.参照先根拠_Parent_Parent_確認項目番号 != this.参照先根拠_Parent_Parent_確認項目番号) return false;
        if (entity.参照先根拠_Parent_判定基準番号 != this.参照先根拠_Parent_判定基準番号) return false;
        if (entity.参照先根拠_根拠番号 != this.参照先根拠_根拠番号) return false;
        return true;
    }
}
/// <summary>
/// 参照明細の Entity Framework Core エンティティ型。RDBMSのテーブル定義と対応。
/// </summary>
[NijoAttr.DbName("REFERENCE_DETAILS")]
public partial class 参照明細DbEntity {
    /// <summary>保守計画ID</summary>
    [NijoAttr.DbName("PLAN_ID"), NijoAttr.IsKey, NijoAttr.IsNotNull, NijoAttr.MaxLength(20)]
    public string? Parent_参照先根拠_Parent_Parent_Parent_Parent_Parent_保守計画ID { get; set; }
    /// <summary>工程番号</summary>
    [NijoAttr.DbName("PROCESS_NO"), NijoAttr.IsKey]
    public int? Parent_参照先根拠_Parent_Parent_Parent_Parent_工程番号 { get; set; }
    /// <summary>手順番号</summary>
    [NijoAttr.DbName("PROCEDURE_NO"), NijoAttr.IsKey]
    public int? Parent_参照先根拠_Parent_Parent_Parent_手順番号 { get; set; }
    /// <summary>確認項目番号</summary>
    [NijoAttr.DbName("CHECK_ITEM_NO"), NijoAttr.IsKey]
    public int? Parent_参照先根拠_Parent_Parent_確認項目番号 { get; set; }
    /// <summary>判定基準番号</summary>
    [NijoAttr.DbName("CRITERION_NO"), NijoAttr.IsKey]
    public int? Parent_参照先根拠_Parent_判定基準番号 { get; set; }
    /// <summary>根拠番号</summary>
    [NijoAttr.DbName("BASIS_NO"), NijoAttr.IsKey]
    public int? Parent_参照先根拠_根拠番号 { get; set; }
    /// <summary>明細番号</summary>
    [NijoAttr.DbName("DETAIL_NO"), NijoAttr.IsKey]
    public int? 明細番号 { get; set; }
    /// <summary>機器ID</summary>
    [NijoAttr.DbName("PRODUCT_ID"), NijoAttr.IsKey, NijoAttr.IsNotNull, NijoAttr.MaxLength(20)]
    public string? 関連措置評価_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID { get; set; }
    /// <summary>保管庫ID</summary>
    [NijoAttr.DbName("WAREHOUSE_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(10)]
    public string? 関連措置評価_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID { get; set; }
    /// <summary>措置ID</summary>
    [NijoAttr.DbName("ACTION_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(20)]
    public string? 関連措置評価_Parent_評価対象資料_Parent_対象措置_措置ID { get; set; }
    /// <summary>資料ID</summary>
    [NijoAttr.DbName("DOCUMENT_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(20)]
    public string? 関連措置評価_Parent_評価対象資料_資料ID { get; set; }
    /// <summary>明細番号</summary>
    [NijoAttr.DbName("DETAIL_NO"), NijoAttr.IsKey]
    public int? 関連措置評価_明細番号 { get; set; }
    /// <summary>データが新規作成された日時</summary>
    public DateTime? CreatedAt { get; set; }
    /// <summary>データが更新された日時</summary>
    public DateTime? UpdatedAt { get; set; }
    /// <summary>データを新規作成したユーザー</summary>
    public string? CreateUser { get; set; }
    /// <summary>データを更新したユーザー</summary>
    public string? UpdateUser { get; set; }

    [NijoAttr.DbName("CRITERION_BASIS_REFERENCE"), NijoAttr.LatinName("Criterion Basis Reference"), NijoAttr.IsStored, NijoAttr.IsQueryable]
    public virtual 判定根拠参照DbEntity? Parent { get; set; }
    [NijoAttr.DbName("EVALUATION")]
    public virtual 評価明細DbEntity? 関連措置評価 { get; set; }

    /// <summary>このオブジェクトと比較対象のオブジェクトの主キーが一致するかを返します。</summary>
    public bool KeyEquals(参照明細DbEntity entity) {
        if (entity.Parent_参照先根拠_Parent_Parent_Parent_Parent_Parent_保守計画ID != this.Parent_参照先根拠_Parent_Parent_Parent_Parent_Parent_保守計画ID) return false;
        if (entity.Parent_参照先根拠_Parent_Parent_Parent_Parent_工程番号 != this.Parent_参照先根拠_Parent_Parent_Parent_Parent_工程番号) return false;
        if (entity.Parent_参照先根拠_Parent_Parent_Parent_手順番号 != this.Parent_参照先根拠_Parent_Parent_Parent_手順番号) return false;
        if (entity.Parent_参照先根拠_Parent_Parent_確認項目番号 != this.Parent_参照先根拠_Parent_Parent_確認項目番号) return false;
        if (entity.Parent_参照先根拠_Parent_判定基準番号 != this.Parent_参照先根拠_Parent_判定基準番号) return false;
        if (entity.Parent_参照先根拠_根拠番号 != this.Parent_参照先根拠_根拠番号) return false;
        if (entity.明細番号 != this.明細番号) return false;
        return true;
    }
}

partial class AutoGeneratedDbContext {
    /// <summary>
    /// テーブルやカラムの詳細を定義します。
    /// 参考: "Fluent API" （Entity FrameWork Core の仕組み）
    /// </summary>
    protected virtual void OnModelCreating判定根拠参照(ModelBuilder modelBuilder) {
        modelBuilder.Entity<判定根拠参照DbEntity>(entity => {
            entity.ToTable("CRITERION_BASIS_REFERENCE");
    
            entity.HasKey(e => new {
                e.参照先根拠_Parent_Parent_Parent_Parent_Parent_保守計画ID,
                e.参照先根拠_Parent_Parent_Parent_Parent_工程番号,
                e.参照先根拠_Parent_Parent_Parent_手順番号,
                e.参照先根拠_Parent_Parent_確認項目番号,
                e.参照先根拠_Parent_判定基準番号,
                e.参照先根拠_根拠番号,
            })
            .HasName("PK_CRITERION_BASIS_REFERENCE");
    
            entity.Property(e => e.参照先根拠_Parent_Parent_Parent_Parent_Parent_保守計画ID)
                .HasColumnName("参照先根拠_Parent_Parent_Parent_Parent_Parent_PLAN_ID")
                .HasMaxLength(20)
                .IsRequired(true)
                .HasColumnOrder(0);
            entity.Property(e => e.参照先根拠_Parent_Parent_Parent_Parent_工程番号)
                .HasColumnName("参照先根拠_Parent_Parent_Parent_Parent_PROCESS_NO")
                .IsRequired(true)
                .HasColumnOrder(1);
            entity.Property(e => e.参照先根拠_Parent_Parent_Parent_手順番号)
                .HasColumnName("参照先根拠_Parent_Parent_Parent_PROCEDURE_NO")
                .IsRequired(true)
                .HasColumnOrder(2);
            entity.Property(e => e.参照先根拠_Parent_Parent_確認項目番号)
                .HasColumnName("参照先根拠_Parent_Parent_CHECK_ITEM_NO")
                .IsRequired(true)
                .HasColumnOrder(3);
            entity.Property(e => e.参照先根拠_Parent_判定基準番号)
                .HasColumnName("参照先根拠_Parent_CRITERION_NO")
                .IsRequired(true)
                .HasColumnOrder(4);
            entity.Property(e => e.参照先根拠_根拠番号)
                .HasColumnName("参照先根拠_BASIS_NO")
                .IsRequired(true)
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
    
            entity.HasMany(e => e.参照明細)
                .WithOne(e => e.Parent)
                .HasForeignKey(e => new {
                    e.Parent_参照先根拠_Parent_Parent_Parent_Parent_Parent_保守計画ID,
                    e.Parent_参照先根拠_Parent_Parent_Parent_Parent_工程番号,
                    e.Parent_参照先根拠_Parent_Parent_Parent_手順番号,
                    e.Parent_参照先根拠_Parent_Parent_確認項目番号,
                    e.Parent_参照先根拠_Parent_判定基準番号,
                    e.Parent_参照先根拠_根拠番号,
                })
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_CRITERION_BASIS_REFERENCE_REFERENCE_DETAILS");
    
            entity.HasOne(e => e.参照先根拠)
                .WithOne(e => e.RefFrom判定根拠参照_参照先根拠)
                .HasForeignKey<判定根拠参照DbEntity>(e => new {
                    e.参照先根拠_Parent_Parent_Parent_Parent_Parent_保守計画ID,
                    e.参照先根拠_Parent_Parent_Parent_Parent_工程番号,
                    e.参照先根拠_Parent_Parent_Parent_手順番号,
                    e.参照先根拠_Parent_Parent_確認項目番号,
                    e.参照先根拠_Parent_判定基準番号,
                    e.参照先根拠_根拠番号,
                })
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_CRITERION_BASIS_CRITERION_BASIS_REFERENCE_X9BEB72C");
        });
    }
    /// <summary>
    /// テーブルやカラムの詳細を定義します。
    /// 参考: "Fluent API" （Entity FrameWork Core の仕組み）
    /// </summary>
    protected virtual void OnModelCreating参照明細(ModelBuilder modelBuilder) {
        modelBuilder.Entity<参照明細DbEntity>(entity => {
            entity.ToTable("REFERENCE_DETAILS");
    
            entity.HasKey(e => new {
                e.Parent_参照先根拠_Parent_Parent_Parent_Parent_Parent_保守計画ID,
                e.Parent_参照先根拠_Parent_Parent_Parent_Parent_工程番号,
                e.Parent_参照先根拠_Parent_Parent_Parent_手順番号,
                e.Parent_参照先根拠_Parent_Parent_確認項目番号,
                e.Parent_参照先根拠_Parent_判定基準番号,
                e.Parent_参照先根拠_根拠番号,
                e.明細番号,
            })
            .HasName("PK_REFERENCE_DETAILS");
    
            entity.Property(e => e.Parent_参照先根拠_Parent_Parent_Parent_Parent_Parent_保守計画ID)
                .HasColumnName("Parent_参照先根拠_Parent_Parent_Parent_Parent_Parent_PLAN_ID")
                .HasMaxLength(20)
                .IsRequired(true)
                .HasColumnOrder(0);
            entity.Property(e => e.Parent_参照先根拠_Parent_Parent_Parent_Parent_工程番号)
                .HasColumnName("Parent_参照先根拠_Parent_Parent_Parent_Parent_PROCESS_NO")
                .IsRequired(true)
                .HasColumnOrder(1);
            entity.Property(e => e.Parent_参照先根拠_Parent_Parent_Parent_手順番号)
                .HasColumnName("Parent_参照先根拠_Parent_Parent_Parent_PROCEDURE_NO")
                .IsRequired(true)
                .HasColumnOrder(2);
            entity.Property(e => e.Parent_参照先根拠_Parent_Parent_確認項目番号)
                .HasColumnName("Parent_参照先根拠_Parent_Parent_CHECK_ITEM_NO")
                .IsRequired(true)
                .HasColumnOrder(3);
            entity.Property(e => e.Parent_参照先根拠_Parent_判定基準番号)
                .HasColumnName("Parent_参照先根拠_Parent_CRITERION_NO")
                .IsRequired(true)
                .HasColumnOrder(4);
            entity.Property(e => e.Parent_参照先根拠_根拠番号)
                .HasColumnName("Parent_参照先根拠_BASIS_NO")
                .IsRequired(true)
                .HasColumnOrder(5);
            entity.Property(e => e.明細番号)
                .HasColumnName("DETAIL_NO")
                .IsRequired(true)
                .HasColumnOrder(6);
            entity.Property(e => e.関連措置評価_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID)
                .HasColumnName("関連措置評価_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_PRODUCT_ID")
                .HasMaxLength(20)
                .IsRequired(false)
                .HasColumnOrder(7);
            entity.Property(e => e.関連措置評価_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID)
                .HasColumnName("関連措置評価_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_WAREHOUSE_ID")
                .HasMaxLength(10)
                .IsRequired(false)
                .HasColumnOrder(8);
            entity.Property(e => e.関連措置評価_Parent_評価対象資料_Parent_対象措置_措置ID)
                .HasColumnName("関連措置評価_Parent_評価対象資料_Parent_対象措置_ACTION_ID")
                .HasMaxLength(20)
                .IsRequired(false)
                .HasColumnOrder(9);
            entity.Property(e => e.関連措置評価_Parent_評価対象資料_資料ID)
                .HasColumnName("関連措置評価_Parent_評価対象資料_DOCUMENT_ID")
                .HasMaxLength(20)
                .IsRequired(false)
                .HasColumnOrder(10);
            entity.Property(e => e.関連措置評価_明細番号)
                .HasColumnName("関連措置評価_DETAIL_NO")
                .IsRequired(false)
                .HasColumnOrder(11);
            entity.Property(e => e.CreatedAt)
                .HasColumnName("CreatedAt")
                .IsRequired(false)
                .HasColumnOrder(12);
            entity.Property(e => e.CreateUser)
                .HasColumnName("CreateUser")
                .IsRequired(false)
                .HasColumnOrder(13);
            entity.Property(e => e.UpdatedAt)
                .HasColumnName("UpdatedAt")
                .IsRequired(false)
                .HasColumnOrder(14);
            entity.Property(e => e.UpdateUser)
                .HasColumnName("UpdateUser")
                .IsRequired(false)
                .HasColumnOrder(15);
    
            entity.HasOne(e => e.関連措置評価)
                .WithMany(e => e.RefFrom参照明細_関連措置評価)
                .HasForeignKey(e => new {
                    e.関連措置評価_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID,
                    e.関連措置評価_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID,
                    e.関連措置評価_Parent_評価対象資料_Parent_対象措置_措置ID,
                    e.関連措置評価_Parent_評価対象資料_資料ID,
                    e.関連措置評価_明細番号,
                })
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_EVAL_DETAILS_REFERENCE_DETAILS_X95C9E7D");
        });
    }
}
#endregion Entity Framework Core エンティティ定義
