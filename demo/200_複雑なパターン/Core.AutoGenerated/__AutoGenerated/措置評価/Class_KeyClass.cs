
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
/// 措置評価 のキー
/// </summary>
[NijoAttr.DbName("ACTION_EVALUATION"), NijoAttr.LatinName("Action Evaluation"), NijoAttr.IsStored, NijoAttr.IsQueryable]
public partial class 措置評価Key {
    /// <summary>評価対象資料</summary>
    [NijoAttr.DbName("EVAL_DOCUMENT"), NijoAttr.IsKey]
    public required 添付資料Key? 評価対象資料 { get; set; }

    /// <summary>
    /// <see cref="措置評価CreateCommand"/> を <see cref="措置評価Key"> のインスタンスに変換します。
    /// </summary>
    public static 措置評価Key FromCreateCommand(措置評価CreateCommand createCommand) {
        return new 措置評価Key {
            評価対象資料 = new() {
                措置結果 = new() {
                    対象措置 = new() {
                        機器点検報告 = new() {
                            対象機器 = new() {
                                医療機器マスタ = new() {
                                    機器ID = createCommand.評価対象資料?.措置結果?.対象措置?.機器点検報告?.対象機器?.医療機器マスタ?.機器ID,
                                },
                                保管庫 = new() {
                                    保管庫ID = createCommand.評価対象資料?.措置結果?.対象措置?.機器点検報告?.対象機器?.保管庫?.保管庫ID,
                                },
                            },
                        },
                        措置ID = createCommand.評価対象資料?.措置結果?.対象措置?.措置ID,
                    },
                },
                資料ID = createCommand.評価対象資料?.資料ID,
            },
        };
    }
    /// <summary>
    /// <see cref="措置評価DbEntity"/> を <see cref="措置評価Key"> に変換します。
    /// </summary>
    public static 措置評価Key FromDbEntity(措置評価DbEntity entity) {
        return new 措置評価Key {
            評価対象資料 = new() {
                措置結果 = new() {
                    対象措置 = new() {
                        機器点検報告 = new() {
                            対象機器 = new() {
                                医療機器マスタ = new() {
                                    機器ID = entity.評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID,
                                },
                                保管庫 = new() {
                                    保管庫ID = entity.評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID,
                                },
                            },
                        },
                        措置ID = entity.評価対象資料_Parent_対象措置_措置ID,
                    },
                },
                資料ID = entity.評価対象資料_資料ID,
            },
        };
    }
    /// <summary>
    /// <see cref="措置評価DbEntity"/> からこのクラスのインスタンスを取り出します。
    /// </summary>
    public static 措置評価Key FromRootDbEntity(措置評価DbEntity root) {
        if (root == null) throw new ArgumentNullException(nameof(root));
        return FromDbEntity(root);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) {
        return obj is 措置評価Key other
            && object.Equals(this.評価対象資料, other.評価対象資料)
            ;
    }
    /// <inheritdoc />
    public override int GetHashCode() {
        var hash = new HashCode();
        hash.Add(this.評価対象資料);
        return hash.ToHashCode();
    }
}

/// <summary>
/// 評価明細 のキー
/// </summary>
[NijoAttr.DbName("EVAL_DETAILS")]
public partial class 評価明細Key {
    /// <summary>措置評価</summary>
    [NijoAttr.DbName("ACTION_EVALUATION"), NijoAttr.LatinName("Action Evaluation"), NijoAttr.IsStored, NijoAttr.IsQueryable]
    public required 措置評価Key? 措置評価 { get; set; }
    /// <summary>明細番号</summary>
    [NijoAttr.DbName("DETAIL_NO"), NijoAttr.IsKey]
    public required int? 明細番号 { get; set; }

    /// <summary>
    /// <see cref="措置評価CreateCommand"/> を <see cref="評価明細Key"> のインスタンス複数個に変換します。
    /// </summary>
    public static IEnumerable<評価明細Key> FromCreateCommand(措置評価CreateCommand createCommand) {
        foreach (var x in createCommand.評価明細) {
            yield return new 評価明細Key {
                措置評価 = new() {
                    評価対象資料 = new() {
                        措置結果 = new() {
                            対象措置 = new() {
                                機器点検報告 = new() {
                                    対象機器 = new() {
                                        医療機器マスタ = new() {
                                            機器ID = createCommand.評価対象資料?.措置結果?.対象措置?.機器点検報告?.対象機器?.医療機器マスタ?.機器ID,
                                        },
                                        保管庫 = new() {
                                            保管庫ID = createCommand.評価対象資料?.措置結果?.対象措置?.機器点検報告?.対象機器?.保管庫?.保管庫ID,
                                        },
                                    },
                                },
                                措置ID = createCommand.評価対象資料?.措置結果?.対象措置?.措置ID,
                            },
                        },
                        資料ID = createCommand.評価対象資料?.資料ID,
                    },
                },
                明細番号 = x.明細番号,
            };
        }
    }
    /// <summary>
    /// <see cref="評価明細DbEntity"/> を <see cref="評価明細Key"> に変換します。
    /// </summary>
    public static 評価明細Key FromDbEntity(評価明細DbEntity entity) {
        return new 評価明細Key {
            措置評価 = new() {
                評価対象資料 = new() {
                    措置結果 = new() {
                        対象措置 = new() {
                            機器点検報告 = new() {
                                対象機器 = new() {
                                    医療機器マスタ = new() {
                                        機器ID = entity.Parent_評価対象資料_Parent_対象措置_Parent_対象機器_Parent_機器ID,
                                    },
                                    保管庫 = new() {
                                        保管庫ID = entity.Parent_評価対象資料_Parent_対象措置_Parent_対象機器_保管庫_保管庫ID,
                                    },
                                },
                            },
                            措置ID = entity.Parent_評価対象資料_Parent_対象措置_措置ID,
                        },
                    },
                    資料ID = entity.Parent_評価対象資料_資料ID,
                },
            },
            明細番号 = entity.明細番号,
        };
    }
    /// <summary>
    /// <see cref="措置評価DbEntity"/> からこのクラスのインスタンスを取り出します。
    /// </summary>
    public static IEnumerable<評価明細Key> FromRootDbEntity(措置評価DbEntity root) {
        return root.評価明細.Select(x => FromDbEntity(x));
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) {
        return obj is 評価明細Key other
            && object.Equals(this.措置評価, other.措置評価)
            && this.明細番号 == other.明細番号
            ;
    }
    /// <inheritdoc />
    public override int GetHashCode() {
        var hash = new HashCode();
        hash.Add(this.措置評価);
        hash.Add(this.明細番号);
        return hash.ToHashCode();
    }
}

/// <summary>
/// 措置評価 のキーと、楽観排他制御で期待するバージョン
/// </summary>
public partial class 措置評価KeyWithVersion : 措置評価Key {
    /// <param name="version">
    /// 楽観排他制御で期待するバージョン。画面からの更新の場合は更新時ではなく画面表示時のバージョンを指定してください。
    /// </param>
    /// <exception cref="ArgumentNullException">バージョンが null の場合。集約の更新では楽観排他制御が必須です。</exception>
    public 措置評価KeyWithVersion(int? version) {
        ArgumentNullException.ThrowIfNull(version);
        Version = version.Value;
    }

    /// <summary>楽観排他制御で期待するバージョン</summary>
    public int Version { get; }
}

#endregion キー項目のみのオブジェクト
