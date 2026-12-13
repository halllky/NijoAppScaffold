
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
/// 連鎖段7 のキー
/// </summary>
[NijoAttr.DbName("CHAIN_7"), NijoAttr.LatinName("Chain Level 7"), NijoAttr.IsStored, NijoAttr.IsQueryable]
public partial class 連鎖段7Key {
    /// <summary>前段明細</summary>
    [NijoAttr.DbName("PREV_DETAIL"), NijoAttr.IsKey]
    public required 段6明細Key? 前段明細 { get; set; }

    /// <summary>
    /// <see cref="連鎖段7CreateCommand"/> を <see cref="連鎖段7Key"> のインスタンスに変換します。
    /// </summary>
    public static 連鎖段7Key FromCreateCommand(連鎖段7CreateCommand createCommand) {
        return new 連鎖段7Key {
            前段明細 = new() {
                連鎖段6 = new() {
                    前段明細 = new() {
                        連鎖段5 = new() {
                            前段明細 = new() {
                                措置評価 = new() {
                                    評価対象資料 = new() {
                                        措置結果 = new() {
                                            対象措置 = new() {
                                                機器点検報告 = new() {
                                                    対象機器 = new() {
                                                        医療機器マスタ = new() {
                                                            機器ID = createCommand.前段明細?.連鎖段6?.前段明細?.連鎖段5?.前段明細?.措置評価?.評価対象資料?.措置結果?.対象措置?.機器点検報告?.対象機器?.医療機器マスタ?.機器ID,
                                                        },
                                                        保管庫 = new() {
                                                            保管庫ID = createCommand.前段明細?.連鎖段6?.前段明細?.連鎖段5?.前段明細?.措置評価?.評価対象資料?.措置結果?.対象措置?.機器点検報告?.対象機器?.保管庫?.保管庫ID,
                                                        },
                                                    },
                                                },
                                                措置ID = createCommand.前段明細?.連鎖段6?.前段明細?.連鎖段5?.前段明細?.措置評価?.評価対象資料?.措置結果?.対象措置?.措置ID,
                                            },
                                        },
                                        資料ID = createCommand.前段明細?.連鎖段6?.前段明細?.連鎖段5?.前段明細?.措置評価?.評価対象資料?.資料ID,
                                    },
                                },
                                明細番号 = createCommand.前段明細?.連鎖段6?.前段明細?.連鎖段5?.前段明細?.明細番号,
                            },
                        },
                        明細番号 = createCommand.前段明細?.連鎖段6?.前段明細?.明細番号,
                    },
                },
                明細番号 = createCommand.前段明細?.明細番号,
            },
        };
    }
    /// <summary>
    /// <see cref="連鎖段7DbEntity"/> を <see cref="連鎖段7Key"> に変換します。
    /// </summary>
    public static 連鎖段7Key FromDbEntity(連鎖段7DbEntity entity) {
        return new 連鎖段7Key {
            前段明細 = new() {
                連鎖段6 = new() {
                    前段明細 = new() {
                        連鎖段5 = new() {
                            前段明細 = new() {
                                措置評価 = new() {
                                    評価対象資料 = new() {
                                        措置結果 = new() {
                                            対象措置 = new() {
                                                機器点検報告 = new() {
                                                    対象機器 = new() {
                                                        医療機器マスタ = new() {
                                                            機器ID = entity.前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID,
                                                        },
                                                        保管庫 = new() {
                                                            保管庫ID = entity.前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID,
                                                        },
                                                    },
                                                },
                                                措置ID = entity.前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_措置ID,
                                            },
                                        },
                                        資料ID = entity.前段明細_Parent_前段明細_Parent_前段明細_Parent_評価対象資料_資料ID,
                                    },
                                },
                                明細番号 = entity.前段明細_Parent_前段明細_Parent_前段明細_明細番号,
                            },
                        },
                        明細番号 = entity.前段明細_Parent_前段明細_明細番号,
                    },
                },
                明細番号 = entity.前段明細_明細番号,
            },
        };
    }
    /// <summary>
    /// <see cref="連鎖段7DbEntity"/> からこのクラスのインスタンスを取り出します。
    /// </summary>
    public static 連鎖段7Key FromRootDbEntity(連鎖段7DbEntity root) {
        if (root == null) throw new ArgumentNullException(nameof(root));
        return FromDbEntity(root);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) {
        return obj is 連鎖段7Key other
            && object.Equals(this.前段明細, other.前段明細)
            ;
    }
    /// <inheritdoc />
    public override int GetHashCode() {
        var hash = new HashCode();
        hash.Add(this.前段明細);
        return hash.ToHashCode();
    }
}

/// <summary>
/// 連鎖段7 のキーと、楽観排他制御で期待するバージョン
/// </summary>
public partial class 連鎖段7KeyWithVersion : 連鎖段7Key {
    /// <param name="version">
    /// 楽観排他制御で期待するバージョン。画面からの更新の場合は更新時ではなく画面表示時のバージョンを指定してください。
    /// </param>
    /// <exception cref="ArgumentNullException">バージョンが null の場合。集約の更新では楽観排他制御が必須です。</exception>
    public 連鎖段7KeyWithVersion(int? version) {
        ArgumentNullException.ThrowIfNull(version);
        Version = version.Value;
    }

    /// <summary>楽観排他制御で期待するバージョン</summary>
    public int Version { get; }
}

#endregion キー項目のみのオブジェクト
