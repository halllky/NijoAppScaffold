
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


#region キー項目のみのオブジェクト
/// <summary>
/// 判定根拠参照 のキー
/// </summary>
[NijoAttr.DbName("CRITERION_BASIS_REFERENCE"), NijoAttr.LatinName("Criterion Basis Reference"), NijoAttr.IsStored, NijoAttr.IsQueryable]
public partial class 判定根拠参照Key {
    /// <summary>参照先根拠</summary>
    [NijoAttr.DbName("BASIS"), NijoAttr.IsKey]
    public required 判定根拠Key? 参照先根拠 { get; set; }

    /// <summary>
    /// <see cref="判定根拠参照CreateCommand"/> を <see cref="判定根拠参照Key"> のインスタンスに変換します。
    /// </summary>
    public static 判定根拠参照Key FromCreateCommand(判定根拠参照CreateCommand createCommand) {
        return new 判定根拠参照Key {
            参照先根拠 = new() {
                判定基準 = new() {
                    確認項目 = new() {
                        作業手順 = new() {
                            作業工程 = new() {
                                保守計画 = new() {
                                    保守計画ID = createCommand.参照先根拠?.判定基準?.確認項目?.作業手順?.作業工程?.保守計画?.保守計画ID,
                                },
                                工程番号 = createCommand.参照先根拠?.判定基準?.確認項目?.作業手順?.作業工程?.工程番号,
                            },
                            手順番号 = createCommand.参照先根拠?.判定基準?.確認項目?.作業手順?.手順番号,
                        },
                        確認項目番号 = createCommand.参照先根拠?.判定基準?.確認項目?.確認項目番号,
                    },
                    判定基準番号 = createCommand.参照先根拠?.判定基準?.判定基準番号,
                },
                根拠番号 = createCommand.参照先根拠?.根拠番号,
            },
        };
    }
    /// <summary>
    /// <see cref="判定根拠参照DbEntity"/> を <see cref="判定根拠参照Key"> に変換します。
    /// </summary>
    public static 判定根拠参照Key FromDbEntity(判定根拠参照DbEntity entity) {
        return new 判定根拠参照Key {
            参照先根拠 = new() {
                判定基準 = new() {
                    確認項目 = new() {
                        作業手順 = new() {
                            作業工程 = new() {
                                保守計画 = new() {
                                    保守計画ID = entity.参照先根拠_Parent_Parent_Parent_Parent_Parent_保守計画ID,
                                },
                                工程番号 = entity.参照先根拠_Parent_Parent_Parent_Parent_工程番号,
                            },
                            手順番号 = entity.参照先根拠_Parent_Parent_Parent_手順番号,
                        },
                        確認項目番号 = entity.参照先根拠_Parent_Parent_確認項目番号,
                    },
                    判定基準番号 = entity.参照先根拠_Parent_判定基準番号,
                },
                根拠番号 = entity.参照先根拠_根拠番号,
            },
        };
    }
    /// <summary>
    /// <see cref="判定根拠参照DbEntity"/> からこのクラスのインスタンスを取り出します。
    /// </summary>
    public static 判定根拠参照Key FromRootDbEntity(判定根拠参照DbEntity root) {
        if (root == null) throw new ArgumentNullException(nameof(root));
        return FromDbEntity(root);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) {
        return obj is 判定根拠参照Key other
            && object.Equals(this.参照先根拠, other.参照先根拠)
            ;
    }
    /// <inheritdoc />
    public override int GetHashCode() {
        var hash = new HashCode();
        hash.Add(this.参照先根拠);
        return hash.ToHashCode();
    }
}

/// <summary>
/// 判定根拠参照 のキーと、楽観排他制御で期待するバージョン
/// </summary>
public partial class 判定根拠参照KeyWithVersion : 判定根拠参照Key {
    /// <param name="version">
    /// 楽観排他制御で期待するバージョン。画面からの更新の場合は更新時ではなく画面表示時のバージョンを指定してください。
    /// </param>
    /// <exception cref="ArgumentNullException">バージョンが null の場合。集約の更新では楽観排他制御が必須です。</exception>
    public 判定根拠参照KeyWithVersion(int? version) {
        ArgumentNullException.ThrowIfNull(version);
        Version = version.Value;
    }

    /// <summary>楽観排他制御で期待するバージョン</summary>
    public int Version { get; }
}

#endregion キー項目のみのオブジェクト
