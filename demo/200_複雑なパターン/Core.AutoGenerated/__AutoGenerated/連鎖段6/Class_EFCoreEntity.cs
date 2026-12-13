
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
/// 連鎖段6の Entity Framework Core エンティティ型。RDBMSのテーブル定義と対応。
/// </summary>
[NijoAttr.DbName("CHAIN_6"), NijoAttr.LatinName("Chain Level 6"), NijoAttr.IsStored, NijoAttr.IsQueryable]
public partial class 連鎖段6DbEntity {
    /// <summary>機器ID</summary>
    [NijoAttr.DbName("PRODUCT_ID"), NijoAttr.IsKey, NijoAttr.IsNotNull, NijoAttr.MaxLength(20)]
    public string? 前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID { get; set; }
    /// <summary>保管庫ID</summary>
    [NijoAttr.DbName("WAREHOUSE_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(10)]
    public string? 前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID { get; set; }
    /// <summary>措置ID</summary>
    [NijoAttr.DbName("ACTION_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(20)]
    public string? 前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_措置ID { get; set; }
    /// <summary>資料ID</summary>
    [NijoAttr.DbName("DOCUMENT_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(20)]
    public string? 前段明細_Parent_前段明細_Parent_評価対象資料_資料ID { get; set; }
    /// <summary>明細番号</summary>
    [NijoAttr.DbName("DETAIL_NO"), NijoAttr.IsKey]
    public int? 前段明細_Parent_前段明細_明細番号 { get; set; }
    /// <summary>明細番号</summary>
    [NijoAttr.DbName("DETAIL_NO"), NijoAttr.IsKey]
    public int? 前段明細_明細番号 { get; set; }
    /// <summary>備考</summary>
    [NijoAttr.DbName("NOTE"), NijoAttr.MaxLength(100)]
    public string? 備考 { get; set; }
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

    [NijoAttr.DbName("PREV_DETAIL"), NijoAttr.IsKey]
    public virtual 段5明細DbEntity? 前段明細 { get; set; }
    [NijoAttr.DbName("CHAIN_6_DETAILS")]
    public virtual ICollection<段6明細DbEntity> 段6明細 { get; set; } = [];

    /// <summary>このオブジェクトと比較対象のオブジェクトの主キーが一致するかを返します。</summary>
    public bool KeyEquals(連鎖段6DbEntity entity) {
        if (entity.前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID != this.前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID) return false;
        if (entity.前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID != this.前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID) return false;
        if (entity.前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_措置ID != this.前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_措置ID) return false;
        if (entity.前段明細_Parent_前段明細_Parent_評価対象資料_資料ID != this.前段明細_Parent_前段明細_Parent_評価対象資料_資料ID) return false;
        if (entity.前段明細_Parent_前段明細_明細番号 != this.前段明細_Parent_前段明細_明細番号) return false;
        if (entity.前段明細_明細番号 != this.前段明細_明細番号) return false;
        return true;
    }
}
/// <summary>
/// 段6明細の Entity Framework Core エンティティ型。RDBMSのテーブル定義と対応。
/// </summary>
[NijoAttr.DbName("CHAIN_6_DETAILS")]
public partial class 段6明細DbEntity {
    /// <summary>機器ID</summary>
    [NijoAttr.DbName("PRODUCT_ID"), NijoAttr.IsKey, NijoAttr.IsNotNull, NijoAttr.MaxLength(20)]
    public string? Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID { get; set; }
    /// <summary>保管庫ID</summary>
    [NijoAttr.DbName("WAREHOUSE_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(10)]
    public string? Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID { get; set; }
    /// <summary>措置ID</summary>
    [NijoAttr.DbName("ACTION_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(20)]
    public string? Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_措置ID { get; set; }
    /// <summary>資料ID</summary>
    [NijoAttr.DbName("DOCUMENT_ID"), NijoAttr.IsKey, NijoAttr.MaxLength(20)]
    public string? Parent_前段明細_Parent_前段明細_Parent_評価対象資料_資料ID { get; set; }
    /// <summary>明細番号</summary>
    [NijoAttr.DbName("DETAIL_NO"), NijoAttr.IsKey]
    public int? Parent_前段明細_Parent_前段明細_明細番号 { get; set; }
    /// <summary>明細番号</summary>
    [NijoAttr.DbName("DETAIL_NO"), NijoAttr.IsKey]
    public int? Parent_前段明細_明細番号 { get; set; }
    /// <summary>明細番号</summary>
    [NijoAttr.DbName("DETAIL_NO"), NijoAttr.IsKey]
    public int? 明細番号 { get; set; }
    /// <summary>医療従事者ID</summary>
    [NijoAttr.DbName("ID"), NijoAttr.IsKey, NijoAttr.IsNotNull]
    public string? 担当者_医療従事者ID { get; set; }
    /// <summary>データが新規作成された日時</summary>
    public DateTime? CreatedAt { get; set; }
    /// <summary>データが更新された日時</summary>
    public DateTime? UpdatedAt { get; set; }
    /// <summary>データを新規作成したユーザー</summary>
    public string? CreateUser { get; set; }
    /// <summary>データを更新したユーザー</summary>
    public string? UpdateUser { get; set; }

    [NijoAttr.DbName("CHAIN_6"), NijoAttr.LatinName("Chain Level 6"), NijoAttr.IsStored, NijoAttr.IsQueryable]
    public virtual 連鎖段6DbEntity? Parent { get; set; }
    [NijoAttr.DbName("STAFF_ID")]
    public virtual 医療従事者マスタDbEntity? 担当者 { get; set; }
    [NijoAttr.DbName("PREV_DETAIL"), NijoAttr.IsKey]
    public virtual 連鎖段7DbEntity? RefFrom連鎖段7_前段明細 { get; set; }

    /// <summary>このオブジェクトと比較対象のオブジェクトの主キーが一致するかを返します。</summary>
    public bool KeyEquals(段6明細DbEntity entity) {
        if (entity.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID != this.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID) return false;
        if (entity.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID != this.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID) return false;
        if (entity.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_措置ID != this.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_措置ID) return false;
        if (entity.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_資料ID != this.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_資料ID) return false;
        if (entity.Parent_前段明細_Parent_前段明細_明細番号 != this.Parent_前段明細_Parent_前段明細_明細番号) return false;
        if (entity.Parent_前段明細_明細番号 != this.Parent_前段明細_明細番号) return false;
        if (entity.明細番号 != this.明細番号) return false;
        return true;
    }
}

partial class AutoGeneratedDbContext {
    /// <summary>
    /// テーブルやカラムの詳細を定義します。
    /// 参考: "Fluent API" （Entity FrameWork Core の仕組み）
    /// </summary>
    protected virtual void OnModelCreating連鎖段6(ModelBuilder modelBuilder) {
        modelBuilder.Entity<連鎖段6DbEntity>(entity => {
            entity.ToTable("CHAIN_6");
    
            entity.HasKey(e => new {
                e.前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID,
                e.前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID,
                e.前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_措置ID,
                e.前段明細_Parent_前段明細_Parent_評価対象資料_資料ID,
                e.前段明細_Parent_前段明細_明細番号,
                e.前段明細_明細番号,
            })
            .HasName("PK_CHAIN_6");
    
            entity.Property(e => e.前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID)
                .HasColumnName("前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_PRODUCT_ID")
                .HasMaxLength(20)
                .IsRequired(true)
                .HasColumnOrder(0);
            entity.Property(e => e.前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID)
                .HasColumnName("前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_WAREHOUSE_ID")
                .HasMaxLength(10)
                .IsRequired(true)
                .HasColumnOrder(1);
            entity.Property(e => e.前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_措置ID)
                .HasColumnName("前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_ACTION_ID")
                .HasMaxLength(20)
                .IsRequired(true)
                .HasColumnOrder(2);
            entity.Property(e => e.前段明細_Parent_前段明細_Parent_評価対象資料_資料ID)
                .HasColumnName("前段明細_Parent_前段明細_Parent_評価対象資料_DOCUMENT_ID")
                .HasMaxLength(20)
                .IsRequired(true)
                .HasColumnOrder(3);
            entity.Property(e => e.前段明細_Parent_前段明細_明細番号)
                .HasColumnName("前段明細_Parent_前段明細_DETAIL_NO")
                .IsRequired(true)
                .HasColumnOrder(4);
            entity.Property(e => e.前段明細_明細番号)
                .HasColumnName("前段明細_DETAIL_NO")
                .IsRequired(true)
                .HasColumnOrder(5);
            entity.Property(e => e.備考)
                .HasColumnName("NOTE")
                .HasMaxLength(100)
                .IsRequired(false)
                .HasColumnOrder(6);
            entity.Property(e => e.CreatedAt)
                .HasColumnName("CreatedAt")
                .IsRequired(false)
                .HasColumnOrder(7);
            entity.Property(e => e.CreateUser)
                .HasColumnName("CreateUser")
                .IsRequired(false)
                .HasColumnOrder(8);
            entity.Property(e => e.UpdatedAt)
                .HasColumnName("UpdatedAt")
                .IsRequired(false)
                .HasColumnOrder(9);
            entity.Property(e => e.UpdateUser)
                .HasColumnName("UpdateUser")
                .IsRequired(false)
                .HasColumnOrder(10);
            entity.Property(e => e.Version)
                .HasColumnName("Version")
                .IsRequired(true)
                .IsConcurrencyToken(true)
                .HasColumnOrder(11);
    
            entity.HasMany(e => e.段6明細)
                .WithOne(e => e.Parent)
                .HasForeignKey(e => new {
                    e.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID,
                    e.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID,
                    e.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_措置ID,
                    e.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_資料ID,
                    e.Parent_前段明細_Parent_前段明細_明細番号,
                    e.Parent_前段明細_明細番号,
                })
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_CHAIN_6_CHAIN_6_DETAILS");
    
            entity.HasOne(e => e.前段明細)
                .WithOne(e => e.RefFrom連鎖段6_前段明細)
                .HasForeignKey<連鎖段6DbEntity>(e => new {
                    e.前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID,
                    e.前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID,
                    e.前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_措置ID,
                    e.前段明細_Parent_前段明細_Parent_評価対象資料_資料ID,
                    e.前段明細_Parent_前段明細_明細番号,
                    e.前段明細_明細番号,
                })
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_CHAIN_5_DETAILS_CHAIN_6_XF58A69C");
        });
    }
    /// <summary>
    /// テーブルやカラムの詳細を定義します。
    /// 参考: "Fluent API" （Entity FrameWork Core の仕組み）
    /// </summary>
    protected virtual void OnModelCreating段6明細(ModelBuilder modelBuilder) {
        modelBuilder.Entity<段6明細DbEntity>(entity => {
            entity.ToTable("CHAIN_6_DETAILS");
    
            entity.HasKey(e => new {
                e.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID,
                e.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID,
                e.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_措置ID,
                e.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_資料ID,
                e.Parent_前段明細_Parent_前段明細_明細番号,
                e.Parent_前段明細_明細番号,
                e.明細番号,
            })
            .HasName("PK_CHAIN_6_DETAILS");
    
            entity.Property(e => e.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID)
                .HasColumnName("Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_PRODUCT_ID")
                .HasMaxLength(20)
                .IsRequired(true)
                .HasColumnOrder(0);
            entity.Property(e => e.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID)
                .HasColumnName("Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_WAREHOUSE_ID")
                .HasMaxLength(10)
                .IsRequired(true)
                .HasColumnOrder(1);
            entity.Property(e => e.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_措置ID)
                .HasColumnName("Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_ACTION_ID")
                .HasMaxLength(20)
                .IsRequired(true)
                .HasColumnOrder(2);
            entity.Property(e => e.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_資料ID)
                .HasColumnName("Parent_前段明細_Parent_前段明細_Parent_評価対象資料_DOCUMENT_ID")
                .HasMaxLength(20)
                .IsRequired(true)
                .HasColumnOrder(3);
            entity.Property(e => e.Parent_前段明細_Parent_前段明細_明細番号)
                .HasColumnName("Parent_前段明細_Parent_前段明細_DETAIL_NO")
                .IsRequired(true)
                .HasColumnOrder(4);
            entity.Property(e => e.Parent_前段明細_明細番号)
                .HasColumnName("Parent_前段明細_DETAIL_NO")
                .IsRequired(true)
                .HasColumnOrder(5);
            entity.Property(e => e.明細番号)
                .HasColumnName("DETAIL_NO")
                .IsRequired(true)
                .HasColumnOrder(6);
            entity.Property(e => e.担当者_医療従事者ID)
                .HasColumnName("担当者_ID")
                .IsRequired(false)
                .HasColumnOrder(7);
            entity.Property(e => e.CreatedAt)
                .HasColumnName("CreatedAt")
                .IsRequired(false)
                .HasColumnOrder(8);
            entity.Property(e => e.CreateUser)
                .HasColumnName("CreateUser")
                .IsRequired(false)
                .HasColumnOrder(9);
            entity.Property(e => e.UpdatedAt)
                .HasColumnName("UpdatedAt")
                .IsRequired(false)
                .HasColumnOrder(10);
            entity.Property(e => e.UpdateUser)
                .HasColumnName("UpdateUser")
                .IsRequired(false)
                .HasColumnOrder(11);
    
            entity.HasOne(e => e.担当者)
                .WithMany(e => e.RefFrom段6明細_担当者)
                .HasForeignKey(e => new {
                    e.担当者_医療従事者ID,
                })
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_EMPLOYEE_CHAIN_6_DETAILS_XB332A41");
        });
    }
}
#endregion Entity Framework Core エンティティ定義
