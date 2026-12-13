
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
/// 保守計画 のキー
/// </summary>
[NijoAttr.LatinName("Maintenance Plan"), NijoAttr.IsStored, NijoAttr.IsQueryable, NijoAttr.UseSoftDelete]
public partial class 保守計画Key {
    /// <summary>保守計画ID</summary>
    [NijoAttr.DbName("PLAN_ID"), NijoAttr.IsKey, NijoAttr.IsNotNull, NijoAttr.MaxLength(20)]
    public required string? 保守計画ID { get; set; }

    /// <summary>
    /// <see cref="保守計画CreateCommand"/> を <see cref="保守計画Key"> のインスタンスに変換します。
    /// </summary>
    public static 保守計画Key FromCreateCommand(保守計画CreateCommand createCommand) {
        return new 保守計画Key {
            保守計画ID = createCommand.保守計画ID,
        };
    }
    /// <summary>
    /// <see cref="保守計画DbEntity"/> を <see cref="保守計画Key"> に変換します。
    /// </summary>
    public static 保守計画Key FromDbEntity(保守計画DbEntity entity) {
        return new 保守計画Key {
            保守計画ID = entity.保守計画ID,
        };
    }
    /// <summary>
    /// <see cref="保守計画DbEntity"/> からこのクラスのインスタンスを取り出します。
    /// </summary>
    public static 保守計画Key FromRootDbEntity(保守計画DbEntity root) {
        if (root == null) throw new ArgumentNullException(nameof(root));
        return FromDbEntity(root);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) {
        return obj is 保守計画Key other
            && this.保守計画ID == other.保守計画ID
            ;
    }
    /// <inheritdoc />
    public override int GetHashCode() {
        var hash = new HashCode();
        hash.Add(this.保守計画ID);
        return hash.ToHashCode();
    }
}

/// <summary>
/// 作業工程 のキー
/// </summary>
[NijoAttr.DbName("PROCESS")]
public partial class 作業工程Key {
    /// <summary>保守計画</summary>
    [NijoAttr.LatinName("Maintenance Plan"), NijoAttr.IsStored, NijoAttr.IsQueryable, NijoAttr.UseSoftDelete]
    public required 保守計画Key? 保守計画 { get; set; }
    /// <summary>工程番号</summary>
    [NijoAttr.DbName("PROCESS_NO"), NijoAttr.IsKey]
    public required int? 工程番号 { get; set; }

    /// <summary>
    /// <see cref="保守計画CreateCommand"/> を <see cref="作業工程Key"> のインスタンス複数個に変換します。
    /// </summary>
    public static IEnumerable<作業工程Key> FromCreateCommand(保守計画CreateCommand createCommand) {
        foreach (var x in createCommand.作業工程) {
            yield return new 作業工程Key {
                保守計画 = new() {
                    保守計画ID = createCommand.保守計画ID,
                },
                工程番号 = x.工程番号,
            };
        }
    }
    /// <summary>
    /// <see cref="作業工程DbEntity"/> を <see cref="作業工程Key"> に変換します。
    /// </summary>
    public static 作業工程Key FromDbEntity(作業工程DbEntity entity) {
        return new 作業工程Key {
            保守計画 = new() {
                保守計画ID = entity.Parent_保守計画ID,
            },
            工程番号 = entity.工程番号,
        };
    }
    /// <summary>
    /// <see cref="保守計画DbEntity"/> からこのクラスのインスタンスを取り出します。
    /// </summary>
    public static IEnumerable<作業工程Key> FromRootDbEntity(保守計画DbEntity root) {
        return root.作業工程.Select(x => FromDbEntity(x));
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) {
        return obj is 作業工程Key other
            && object.Equals(this.保守計画, other.保守計画)
            && this.工程番号 == other.工程番号
            ;
    }
    /// <inheritdoc />
    public override int GetHashCode() {
        var hash = new HashCode();
        hash.Add(this.保守計画);
        hash.Add(this.工程番号);
        return hash.ToHashCode();
    }
}

/// <summary>
/// 作業手順 のキー
/// </summary>
[NijoAttr.DbName("PROCEDURE")]
public partial class 作業手順Key {
    /// <summary>作業工程</summary>
    [NijoAttr.DbName("PROCESS")]
    public required 作業工程Key? 作業工程 { get; set; }
    /// <summary>手順番号</summary>
    [NijoAttr.DbName("PROCEDURE_NO"), NijoAttr.IsKey]
    public required int? 手順番号 { get; set; }

    /// <summary>
    /// <see cref="保守計画CreateCommand"/> を <see cref="作業手順Key"> のインスタンス複数個に変換します。
    /// </summary>
    public static IEnumerable<作業手順Key> FromCreateCommand(保守計画CreateCommand createCommand) {
        foreach (var x in createCommand.作業工程) {
            foreach (var x1 in createCommand.作業工程.SelectMany(e => e.作業手順)) {
                yield return new 作業手順Key {
                    作業工程 = new() {
                        保守計画 = new() {
                            保守計画ID = createCommand.保守計画ID,
                        },
                        工程番号 = x.工程番号,
                    },
                    手順番号 = x1.手順番号,
                };
            }
        }
    }
    /// <summary>
    /// <see cref="作業手順DbEntity"/> を <see cref="作業手順Key"> に変換します。
    /// </summary>
    public static 作業手順Key FromDbEntity(作業手順DbEntity entity) {
        return new 作業手順Key {
            作業工程 = new() {
                保守計画 = new() {
                    保守計画ID = entity.Parent_Parent_保守計画ID,
                },
                工程番号 = entity.Parent_工程番号,
            },
            手順番号 = entity.手順番号,
        };
    }
    /// <summary>
    /// <see cref="保守計画DbEntity"/> からこのクラスのインスタンスを取り出します。
    /// </summary>
    public static IEnumerable<作業手順Key> FromRootDbEntity(保守計画DbEntity root) {
        return root.作業工程.SelectMany(x => x.作業手順).Select(x => FromDbEntity(x));
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) {
        return obj is 作業手順Key other
            && object.Equals(this.作業工程, other.作業工程)
            && this.手順番号 == other.手順番号
            ;
    }
    /// <inheritdoc />
    public override int GetHashCode() {
        var hash = new HashCode();
        hash.Add(this.作業工程);
        hash.Add(this.手順番号);
        return hash.ToHashCode();
    }
}

/// <summary>
/// 確認項目 のキー
/// </summary>
[NijoAttr.DbName("CHECK_ITEM")]
public partial class 確認項目Key {
    /// <summary>作業手順</summary>
    [NijoAttr.DbName("PROCEDURE")]
    public required 作業手順Key? 作業手順 { get; set; }
    /// <summary>確認項目番号</summary>
    [NijoAttr.DbName("CHECK_ITEM_NO"), NijoAttr.IsKey]
    public required int? 確認項目番号 { get; set; }

    /// <summary>
    /// <see cref="保守計画CreateCommand"/> を <see cref="確認項目Key"> のインスタンス複数個に変換します。
    /// </summary>
    public static IEnumerable<確認項目Key> FromCreateCommand(保守計画CreateCommand createCommand) {
        foreach (var x in createCommand.作業工程) {
            foreach (var x1 in createCommand.作業工程.SelectMany(e => e.作業手順)) {
                foreach (var x2 in createCommand.作業工程.SelectMany(e => e.作業手順).SelectMany(e => e.確認項目)) {
                    yield return new 確認項目Key {
                        作業手順 = new() {
                            作業工程 = new() {
                                保守計画 = new() {
                                    保守計画ID = createCommand.保守計画ID,
                                },
                                工程番号 = x.工程番号,
                            },
                            手順番号 = x1.手順番号,
                        },
                        確認項目番号 = x2.確認項目番号,
                    };
                }
            }
        }
    }
    /// <summary>
    /// <see cref="確認項目DbEntity"/> を <see cref="確認項目Key"> に変換します。
    /// </summary>
    public static 確認項目Key FromDbEntity(確認項目DbEntity entity) {
        return new 確認項目Key {
            作業手順 = new() {
                作業工程 = new() {
                    保守計画 = new() {
                        保守計画ID = entity.Parent_Parent_Parent_保守計画ID,
                    },
                    工程番号 = entity.Parent_Parent_工程番号,
                },
                手順番号 = entity.Parent_手順番号,
            },
            確認項目番号 = entity.確認項目番号,
        };
    }
    /// <summary>
    /// <see cref="保守計画DbEntity"/> からこのクラスのインスタンスを取り出します。
    /// </summary>
    public static IEnumerable<確認項目Key> FromRootDbEntity(保守計画DbEntity root) {
        return root.作業工程.SelectMany(x => x.作業手順).SelectMany(x => x.確認項目).Select(x => FromDbEntity(x));
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) {
        return obj is 確認項目Key other
            && object.Equals(this.作業手順, other.作業手順)
            && this.確認項目番号 == other.確認項目番号
            ;
    }
    /// <inheritdoc />
    public override int GetHashCode() {
        var hash = new HashCode();
        hash.Add(this.作業手順);
        hash.Add(this.確認項目番号);
        return hash.ToHashCode();
    }
}

/// <summary>
/// 判定基準 のキー
/// </summary>
[NijoAttr.DbName("CRITERION")]
public partial class 判定基準Key {
    /// <summary>確認項目</summary>
    [NijoAttr.DbName("CHECK_ITEM")]
    public required 確認項目Key? 確認項目 { get; set; }
    /// <summary>判定基準番号</summary>
    [NijoAttr.DbName("CRITERION_NO"), NijoAttr.IsKey]
    public required int? 判定基準番号 { get; set; }

    /// <summary>
    /// <see cref="保守計画CreateCommand"/> を <see cref="判定基準Key"> のインスタンス複数個に変換します。
    /// </summary>
    public static IEnumerable<判定基準Key> FromCreateCommand(保守計画CreateCommand createCommand) {
        foreach (var x in createCommand.作業工程) {
            foreach (var x1 in createCommand.作業工程.SelectMany(e => e.作業手順)) {
                foreach (var x2 in createCommand.作業工程.SelectMany(e => e.作業手順).SelectMany(e => e.確認項目)) {
                    foreach (var x3 in createCommand.作業工程.SelectMany(e => e.作業手順).SelectMany(e => e.確認項目).SelectMany(e => e.判定基準)) {
                        yield return new 判定基準Key {
                            確認項目 = new() {
                                作業手順 = new() {
                                    作業工程 = new() {
                                        保守計画 = new() {
                                            保守計画ID = createCommand.保守計画ID,
                                        },
                                        工程番号 = x.工程番号,
                                    },
                                    手順番号 = x1.手順番号,
                                },
                                確認項目番号 = x2.確認項目番号,
                            },
                            判定基準番号 = x3.判定基準番号,
                        };
                    }
                }
            }
        }
    }
    /// <summary>
    /// <see cref="判定基準DbEntity"/> を <see cref="判定基準Key"> に変換します。
    /// </summary>
    public static 判定基準Key FromDbEntity(判定基準DbEntity entity) {
        return new 判定基準Key {
            確認項目 = new() {
                作業手順 = new() {
                    作業工程 = new() {
                        保守計画 = new() {
                            保守計画ID = entity.Parent_Parent_Parent_Parent_保守計画ID,
                        },
                        工程番号 = entity.Parent_Parent_Parent_工程番号,
                    },
                    手順番号 = entity.Parent_Parent_手順番号,
                },
                確認項目番号 = entity.Parent_確認項目番号,
            },
            判定基準番号 = entity.判定基準番号,
        };
    }
    /// <summary>
    /// <see cref="保守計画DbEntity"/> からこのクラスのインスタンスを取り出します。
    /// </summary>
    public static IEnumerable<判定基準Key> FromRootDbEntity(保守計画DbEntity root) {
        return root.作業工程.SelectMany(x => x.作業手順).SelectMany(x => x.確認項目).SelectMany(x => x.判定基準).Select(x => FromDbEntity(x));
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) {
        return obj is 判定基準Key other
            && object.Equals(this.確認項目, other.確認項目)
            && this.判定基準番号 == other.判定基準番号
            ;
    }
    /// <inheritdoc />
    public override int GetHashCode() {
        var hash = new HashCode();
        hash.Add(this.確認項目);
        hash.Add(this.判定基準番号);
        return hash.ToHashCode();
    }
}

/// <summary>
/// 判定根拠 のキー
/// </summary>
[NijoAttr.DbName("CRITERION_BASIS")]
public partial class 判定根拠Key {
    /// <summary>判定基準</summary>
    [NijoAttr.DbName("CRITERION")]
    public required 判定基準Key? 判定基準 { get; set; }
    /// <summary>根拠番号</summary>
    [NijoAttr.DbName("BASIS_NO"), NijoAttr.IsKey]
    public required int? 根拠番号 { get; set; }

    /// <summary>
    /// <see cref="保守計画CreateCommand"/> を <see cref="判定根拠Key"> のインスタンス複数個に変換します。
    /// </summary>
    public static IEnumerable<判定根拠Key> FromCreateCommand(保守計画CreateCommand createCommand) {
        foreach (var x in createCommand.作業工程) {
            foreach (var x1 in createCommand.作業工程.SelectMany(e => e.作業手順)) {
                foreach (var x2 in createCommand.作業工程.SelectMany(e => e.作業手順).SelectMany(e => e.確認項目)) {
                    foreach (var x3 in createCommand.作業工程.SelectMany(e => e.作業手順).SelectMany(e => e.確認項目).SelectMany(e => e.判定基準)) {
                        foreach (var x4 in createCommand.作業工程.SelectMany(e => e.作業手順).SelectMany(e => e.確認項目).SelectMany(e => e.判定基準).SelectMany(e => e.判定根拠)) {
                            yield return new 判定根拠Key {
                                判定基準 = new() {
                                    確認項目 = new() {
                                        作業手順 = new() {
                                            作業工程 = new() {
                                                保守計画 = new() {
                                                    保守計画ID = createCommand.保守計画ID,
                                                },
                                                工程番号 = x.工程番号,
                                            },
                                            手順番号 = x1.手順番号,
                                        },
                                        確認項目番号 = x2.確認項目番号,
                                    },
                                    判定基準番号 = x3.判定基準番号,
                                },
                                根拠番号 = x4.根拠番号,
                            };
                        }
                    }
                }
            }
        }
    }
    /// <summary>
    /// <see cref="判定根拠DbEntity"/> を <see cref="判定根拠Key"> に変換します。
    /// </summary>
    public static 判定根拠Key FromDbEntity(判定根拠DbEntity entity) {
        return new 判定根拠Key {
            判定基準 = new() {
                確認項目 = new() {
                    作業手順 = new() {
                        作業工程 = new() {
                            保守計画 = new() {
                                保守計画ID = entity.Parent_Parent_Parent_Parent_Parent_保守計画ID,
                            },
                            工程番号 = entity.Parent_Parent_Parent_Parent_工程番号,
                        },
                        手順番号 = entity.Parent_Parent_Parent_手順番号,
                    },
                    確認項目番号 = entity.Parent_Parent_確認項目番号,
                },
                判定基準番号 = entity.Parent_判定基準番号,
            },
            根拠番号 = entity.根拠番号,
        };
    }
    /// <summary>
    /// <see cref="保守計画DbEntity"/> からこのクラスのインスタンスを取り出します。
    /// </summary>
    public static IEnumerable<判定根拠Key> FromRootDbEntity(保守計画DbEntity root) {
        return root.作業工程.SelectMany(x => x.作業手順).SelectMany(x => x.確認項目).SelectMany(x => x.判定基準).SelectMany(x => x.判定根拠).Select(x => FromDbEntity(x));
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) {
        return obj is 判定根拠Key other
            && object.Equals(this.判定基準, other.判定基準)
            && this.根拠番号 == other.根拠番号
            ;
    }
    /// <inheritdoc />
    public override int GetHashCode() {
        var hash = new HashCode();
        hash.Add(this.判定基準);
        hash.Add(this.根拠番号);
        return hash.ToHashCode();
    }
}

/// <summary>
/// 保守計画 のキーと、楽観排他制御で期待するバージョン
/// </summary>
public partial class 保守計画KeyWithVersion : 保守計画Key {
    /// <param name="version">
    /// 楽観排他制御で期待するバージョン。画面からの更新の場合は更新時ではなく画面表示時のバージョンを指定してください。
    /// </param>
    /// <exception cref="ArgumentNullException">バージョンが null の場合。集約の更新では楽観排他制御が必須です。</exception>
    public 保守計画KeyWithVersion(int? version) {
        ArgumentNullException.ThrowIfNull(version);
        Version = version.Value;
    }

    /// <summary>楽観排他制御で期待するバージョン</summary>
    public int Version { get; }
}

#endregion キー項目のみのオブジェクト
