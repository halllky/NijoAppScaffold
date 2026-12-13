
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
/// 連鎖段6 のキー
/// </summary>
[NijoAttr.DbName("CHAIN_6"), NijoAttr.LatinName("Chain Level 6"), NijoAttr.IsStored, NijoAttr.IsQueryable]
public partial class 連鎖段6Key {
    /// <summary>前段明細</summary>
    [NijoAttr.DbName("PREV_DETAIL"), NijoAttr.IsKey]
    public required 段5明細Key? 前段明細 { get; set; }

    /// <summary>
    /// <see cref="連鎖段6CreateCommand"/> を <see cref="連鎖段6Key"> のインスタンスに変換します。
    /// </summary>
    public static 連鎖段6Key FromCreateCommand(連鎖段6CreateCommand createCommand) {
        return new 連鎖段6Key {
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
                                                    機器ID = createCommand.前段明細?.連鎖段5?.前段明細?.措置評価?.評価対象資料?.措置結果?.対象措置?.機器点検報告?.対象機器?.医療機器マスタ?.機器ID,
                                                },
                                                保管庫 = new() {
                                                    保管庫ID = createCommand.前段明細?.連鎖段5?.前段明細?.措置評価?.評価対象資料?.措置結果?.対象措置?.機器点検報告?.対象機器?.保管庫?.保管庫ID,
                                                },
                                            },
                                        },
                                        措置ID = createCommand.前段明細?.連鎖段5?.前段明細?.措置評価?.評価対象資料?.措置結果?.対象措置?.措置ID,
                                    },
                                },
                                資料ID = createCommand.前段明細?.連鎖段5?.前段明細?.措置評価?.評価対象資料?.資料ID,
                            },
                        },
                        明細番号 = createCommand.前段明細?.連鎖段5?.前段明細?.明細番号,
                    },
                },
                明細番号 = createCommand.前段明細?.明細番号,
            },
        };
    }
    /// <summary>
    /// <see cref="連鎖段6DbEntity"/> を <see cref="連鎖段6Key"> に変換します。
    /// </summary>
    public static 連鎖段6Key FromDbEntity(連鎖段6DbEntity entity) {
        return new 連鎖段6Key {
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
                                                    機器ID = entity.前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID,
                                                },
                                                保管庫 = new() {
                                                    保管庫ID = entity.前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID,
                                                },
                                            },
                                        },
                                        措置ID = entity.前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_措置ID,
                                    },
                                },
                                資料ID = entity.前段明細_Parent_前段明細_Parent_評価対象資料_資料ID,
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
    /// <see cref="連鎖段6DbEntity"/> からこのクラスのインスタンスを取り出します。
    /// </summary>
    public static 連鎖段6Key FromRootDbEntity(連鎖段6DbEntity root) {
        if (root == null) throw new ArgumentNullException(nameof(root));
        return FromDbEntity(root);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) {
        return obj is 連鎖段6Key other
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
/// 段6明細 のキー
/// </summary>
[NijoAttr.DbName("CHAIN_6_DETAILS")]
public partial class 段6明細Key {
    /// <summary>連鎖段6</summary>
    [NijoAttr.DbName("CHAIN_6"), NijoAttr.LatinName("Chain Level 6"), NijoAttr.IsStored, NijoAttr.IsQueryable]
    public required 連鎖段6Key? 連鎖段6 { get; set; }
    /// <summary>明細番号</summary>
    [NijoAttr.DbName("DETAIL_NO"), NijoAttr.IsKey]
    public required int? 明細番号 { get; set; }

    /// <summary>
    /// <see cref="連鎖段6CreateCommand"/> を <see cref="段6明細Key"> のインスタンス複数個に変換します。
    /// </summary>
    public static IEnumerable<段6明細Key> FromCreateCommand(連鎖段6CreateCommand createCommand) {
        foreach (var x in createCommand.段6明細) {
            yield return new 段6明細Key {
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
                                                            機器ID = createCommand.前段明細?.連鎖段5?.前段明細?.措置評価?.評価対象資料?.措置結果?.対象措置?.機器点検報告?.対象機器?.医療機器マスタ?.機器ID,
                                                        },
                                                        保管庫 = new() {
                                                            保管庫ID = createCommand.前段明細?.連鎖段5?.前段明細?.措置評価?.評価対象資料?.措置結果?.対象措置?.機器点検報告?.対象機器?.保管庫?.保管庫ID,
                                                        },
                                                    },
                                                },
                                                措置ID = createCommand.前段明細?.連鎖段5?.前段明細?.措置評価?.評価対象資料?.措置結果?.対象措置?.措置ID,
                                            },
                                        },
                                        資料ID = createCommand.前段明細?.連鎖段5?.前段明細?.措置評価?.評価対象資料?.資料ID,
                                    },
                                },
                                明細番号 = createCommand.前段明細?.連鎖段5?.前段明細?.明細番号,
                            },
                        },
                        明細番号 = createCommand.前段明細?.明細番号,
                    },
                },
                明細番号 = x.明細番号,
            };
        }
    }
    /// <summary>
    /// <see cref="段6明細DbEntity"/> を <see cref="段6明細Key"> に変換します。
    /// </summary>
    public static 段6明細Key FromDbEntity(段6明細DbEntity entity) {
        return new 段6明細Key {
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
                                                        機器ID = entity.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID,
                                                    },
                                                    保管庫 = new() {
                                                        保管庫ID = entity.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID,
                                                    },
                                                },
                                            },
                                            措置ID = entity.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_Parent_対象措置_措置ID,
                                        },
                                    },
                                    資料ID = entity.Parent_前段明細_Parent_前段明細_Parent_評価対象資料_資料ID,
                                },
                            },
                            明細番号 = entity.Parent_前段明細_Parent_前段明細_明細番号,
                        },
                    },
                    明細番号 = entity.Parent_前段明細_明細番号,
                },
            },
            明細番号 = entity.明細番号,
        };
    }
    /// <summary>
    /// <see cref="連鎖段6DbEntity"/> からこのクラスのインスタンスを取り出します。
    /// </summary>
    public static IEnumerable<段6明細Key> FromRootDbEntity(連鎖段6DbEntity root) {
        return root.段6明細.Select(x => FromDbEntity(x));
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) {
        return obj is 段6明細Key other
            && object.Equals(this.連鎖段6, other.連鎖段6)
            && this.明細番号 == other.明細番号
            ;
    }
    /// <inheritdoc />
    public override int GetHashCode() {
        var hash = new HashCode();
        hash.Add(this.連鎖段6);
        hash.Add(this.明細番号);
        return hash.ToHashCode();
    }
}

/// <summary>
/// 連鎖段6 のキーと、楽観排他制御で期待するバージョン
/// </summary>
public partial class 連鎖段6KeyWithVersion : 連鎖段6Key {
    /// <param name="version">
    /// 楽観排他制御で期待するバージョン。画面からの更新の場合は更新時ではなく画面表示時のバージョンを指定してください。
    /// </param>
    /// <exception cref="ArgumentNullException">バージョンが null の場合。集約の更新では楽観排他制御が必須です。</exception>
    public 連鎖段6KeyWithVersion(int? version) {
        ArgumentNullException.ThrowIfNull(version);
        Version = version.Value;
    }

    /// <summary>楽観排他制御で期待するバージョン</summary>
    public int Version { get; }
}

#endregion キー項目のみのオブジェクト
