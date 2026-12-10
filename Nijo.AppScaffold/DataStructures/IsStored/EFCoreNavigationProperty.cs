using Microsoft.EntityFrameworkCore;
using Nijo.CodeGenerating;
using Nijo.Util.DotnetEx;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nijo.DataStructures.IsGenericLookupTable;
using Nijo.DataStructures.IsQueryable;
using Nijo.DataStructures.Aggregates;
using Nijo.DataStructures;

namespace Nijo.DataStructures.IsStored;

/// <summary>
/// EFCoreのナビゲーションプロパティ
/// </summary>
internal abstract class NavigationProperty {
    internal abstract PrincipalOrRelevant Principal { get; }
    internal abstract PrincipalOrRelevant Relevant { get; }

    /// <summary>HasOneWithOneのときだけ設定時に型引数が必要らしいので</summary>
    internal bool IsOneToOne => !Principal.OtherSideIsMany && !Relevant.OtherSideIsMany;
    /// <summary>RDBMS上で主たるエンティティが削除されたときの挙動</summary>
    internal abstract DeleteBehavior PrincipalDeletedBehavior { get; }
    /// <summary>RDBMS上の制約の物理名</summary>
    internal abstract string GetConstraintName();
    /// <summary>外部キー項目を列挙</summary>
    internal abstract IEnumerable<EFCoreEntity.EFCoreEntityColumn> GetRelevantForeignKeys();

    /// <summary>
    /// 集約から適切なインスタンスを取得
    /// </summary>
    protected static IEFCoreEntity GetConcreteClass(AggregateBase aggregate, bool isDeletedTable) {
        var root = aggregate.GetRoot();
        if (root.IsView) {
            // ビューの場合はSearchResultを返す
            if (aggregate is RootAggregate rootAgg) {
                return new SearchResult(rootAgg);
            } else if (aggregate is ChildrenAggregate children) {
                return new SearchResult.SearchResultChildrenMember(children, false);
            } else {
                throw new InvalidOperationException("SearchResultのナビゲーションプロパティの集約が不正です");
            }
        }
        // それ以外はEFCoreEntityを返す
        return new EFCoreEntity(aggregate, isDeletedTable);
    }

    protected static IEFCoreEntity GetConcreteClass(RefToMember relation, bool isDeletedTable) {
        if (GenericLookupRefToInfo.TryCreate(relation, out var info)) {
            return new GenericLookupViewEntity(info.RootAggregate, info.Category);
        }
        return GetConcreteClass(relation.RefTo, isDeletedTable);
    }

    public override string ToString() {
        // デバッグ用
        return $"Principal = {Principal.ThisSide}, Relevant = {Relevant.ThisSide}";
    }

    internal class PrincipalOrRelevant : IInstanceStructurePropertyMetadata {
        internal required NavigationProperty NavigationProperty { get; init; }
        internal required AggregateBase ThisSide { get; init; }
        internal required AggregateBase OtherSide { get; init; }
        internal required string OtherSidePhysicalName { get; init; }
        internal required bool OtherSideIsMany { get; init; }
        internal required IEFCoreEntity OthersideConcreteClass { get; init; }

        bool IInstanceStructurePropertyMetadata.IsArray => OtherSideIsMany;
        ISchemaPathNode IInstancePropertyMetadata.SchemaPathNode => OtherSide;
        string IInstancePropertyMetadata.GetPropertyName(E_CsTs csts) => OtherSidePhysicalName;
        string IInstanceStructurePropertyMetadata.GetTypeName(E_CsTs csts) => OthersideConcreteClass.CsClassName;
        IEnumerable<IInstancePropertyMetadata> IInstancePropertyOwnerMetadata.GetMembers() {
            var otherSideMetadata = OthersideConcreteClass as IInstancePropertyOwnerMetadata
                ?? throw new InvalidOperationException($"インスタンスが必要なインターフェースを実装していません: {OthersideConcreteClass.GetType()}");

            foreach (var member in otherSideMetadata.GetMembers()) {
                // 無限ループに陥るのでこのインスタンス自身は列挙しない
                if (member is PrincipalOrRelevant por && por.OtherSide == ThisSide) continue;

                // 無限ループに陥るので被参照ナビゲーションプロパティは列挙しない。
                // IInstancePropertyOwnerMetadata.GetMembers で被参照ナビゲーションプロパティを列挙したい状況もおそらく無いはず……多分
                if (NavigationProperty is NavigationOfRef refNav && refNav.Relation.RefTo == ThisSide) continue;

                yield return member;
            }
        }

        /// <summary>C#型名</summary>
        /// <param name="withNullable">末尾にNull許容演算子をつけるかどうか</param>
        internal string GetOtherSideCsTypeName(bool withNullable = false) {
            var className = OthersideConcreteClass.CsClassName;
            if (OtherSideIsMany) {
                return $"ICollection<{className}>";
            } else {
                return withNullable
                    ? $"{className}?"
                    : className;
            }
        }
        /// <summary>プロパティ初期化式</summary>
        internal string GetInitializerStatement() {
            if (OtherSideIsMany) {
                return $" = [];";
            } else {
                return string.Empty;
            }
        }

        public override string ToString() {
            // デバッグ用
            return $"({ThisSide.DisplayName}).{OtherSidePhysicalName}";
        }
    }

    /// <summary>
    /// 親子間のナビゲーションプロパティ
    /// </summary>
    internal class NavigationOfParentChild : NavigationProperty {
        internal NavigationOfParentChild(AggregateBase parent, AggregateBase child, bool isDeletedTable = false) {
            Principal = new() {
                NavigationProperty = this,
                ThisSide = parent,
                OtherSide = child,
                OtherSideIsMany = child is ChildrenAggregate,
                OtherSidePhysicalName = child.PhysicalName,
                OthersideConcreteClass = GetConcreteClass(child, isDeletedTable),
            };
            Relevant = new() {
                NavigationProperty = this,
                ThisSide = child,
                OtherSide = parent,
                OtherSideIsMany = false,
                OtherSidePhysicalName = "Parent",
                OthersideConcreteClass = GetConcreteClass(parent, isDeletedTable),
            };

            _isDeletedTable = isDeletedTable;
        }

        private readonly bool _isDeletedTable;

        internal override PrincipalOrRelevant Principal { get; }
        internal override PrincipalOrRelevant Relevant { get; }

        internal override DeleteBehavior PrincipalDeletedBehavior => DeleteBehavior.Cascade;

        internal override string GetConstraintName() {
            return _isDeletedTable
                ? $"FK_DELETED_{Principal.ThisSide.DbName}_{Relevant.ThisSide.DbName}"
                : $"FK_{Principal.ThisSide.DbName}_{Relevant.ThisSide.DbName}";
        }
        internal override IEnumerable<EFCoreEntity.EFCoreEntityColumn> GetRelevantForeignKeys() {
            var parentKeys = Relevant.OthersideConcreteClass
                .GetColumns()
                .Select(c => c.Member?.ToMappingKey())
                .OfType<SchemaNodeIdentity>()
                .ToHashSet();

            return Principal.OthersideConcreteClass
                .GetColumns()
                .Where(c => c.IsKey)
                .Where(c => {
                    // 子の主キーのうち、親の主キーのいずれかとマッピングキーが合致するもの
                    if (c.Member is not null && parentKeys.Contains(c.Member.ToMappingKey())) return true;
                    // 論理削除テーブルのキー
                    if (c is EFCoreEntity.DeletedUuidColumn) return true;

                    return false;
                });
        }
    }

    /// <summary>
    /// 外部参照のナビゲーションプロパティ
    /// </summary>
    internal class NavigationOfRef : NavigationProperty {
        public NavigationOfRef(RefToMember relation) {
            Relation = relation;

            var hasUniqueConstraintOnlyForThisRef = relation.Owner
                .GetUniqueConstraints()
                .Any(c => c.IsSingleRefTo(relation));
            var isOneToOne = hasUniqueConstraintOnlyForThisRef
                || relation.RefTo.IsSingleKeyOf(relation.Owner);

            Principal = new() {
                NavigationProperty = this,
                ThisSide = relation.RefTo,
                OtherSide = relation.Owner,
                OtherSideIsMany = !isOneToOne,
                OtherSidePhysicalName = $"RefFrom{relation.Owner.TypePhysicalName}_{relation.PhysicalName}",
                OthersideConcreteClass = GetConcreteClass(relation.Owner, isDeletedTable: false),
            };
            Relevant = new() {
                NavigationProperty = this,
                ThisSide = relation.Owner,
                OtherSide = relation.RefTo,
                OtherSideIsMany = false,
                OtherSidePhysicalName = relation.PhysicalName,
                OthersideConcreteClass = GetConcreteClass(relation, isDeletedTable: false),
            };
        }
        internal RefToMember Relation { get; }

        internal override PrincipalOrRelevant Principal { get; }
        internal override PrincipalOrRelevant Relevant { get; }

        internal override DeleteBehavior PrincipalDeletedBehavior => DeleteBehavior.NoAction;

        internal override string GetConstraintName() {
            // 同じテーブルから同じテーブルへ複数の参照経路があるときのための物理名衝突回避用ハッシュ
            var hash = Relation.PhysicalName.ToHashedString().ToUpper().Substring(0, 8);

            return $"FK_{Principal.ThisSide.DbName}_{Relevant.ThisSide.DbName}_{hash}";
        }
        internal override IEnumerable<EFCoreEntity.EFCoreEntityColumn> GetRelevantForeignKeys() {
            var refFrom = GetConcreteClass(Relevant.ThisSide, isDeletedTable: false);
            return refFrom
                .GetColumns()
                .Where(col => col is EFCoreEntity.RefKeyMember rm
                           && rm.RefEntry == Relation);
        }
    }
}
