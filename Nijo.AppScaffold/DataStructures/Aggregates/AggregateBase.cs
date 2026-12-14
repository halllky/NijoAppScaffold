using Nijo.SchemaParsing;
using Nijo.Util.DotnetEx;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.XPath;
using Nijo.DataStructures.IsQueryable;
using Nijo.DataStructures.IsStored;
using Nijo.DataStructures.UseSoftDelete;
using Nijo.DataStructures;
using Nijo.CodeGenerating;
using Nijo.DataStructures.Members;

namespace Nijo.DataStructures.Aggregates {
    /// <summary>
    /// スキーマ定義の集約。
    /// 集約ルート, Child, Children のいずれか。
    /// </summary>
    public abstract class AggregateBase : ISchemaPathNode {

        internal AggregateBase(XElement xElement, SchemaParseContext ctx, ISchemaPathNode? previous) {
            XElement = xElement;
            _ctx = ctx;
            PreviousNode = previous;
        }
        public XElement XElement { get; }
        private protected readonly SchemaParseContext _ctx;

        XElement ISchemaPathNode.XElement => XElement;
        public ISchemaPathNode? PreviousNode { get; }
        public SchemaParseContext SchemaParseContext => _ctx;

        /// <summary>
        /// 物理名。親集約から見たこの集約の項目名で、プロパティ名、JSONのキー、メッセージのパスなどに使う。
        /// 親の中でだけ一意であり、スキーマ全体では他の集約と重複しうるので、型名には使わないこと。
        /// </summary>
        public string PhysicalName => XElement.Name.LocalName;
        /// <summary>
        /// 型名に使う物理名。スキーマ全体で一意になる。
        /// この集約から生成されるクラス名や、スキーマ全体で一意である必要がある識別子に使う。
        /// </summary>
        public string TypePhysicalName => _ctx.GetTypePhysicalName(XElement);
        /// <summary>
        /// 表示用名称
        /// </summary>
        public string DisplayName => XElement.GetDisplayName();
        /// <summary>
        /// データベーステーブル名
        /// </summary>
        public string DbName => DbNameOption.GetDbName(XElement);
        /// <summary>
        /// ラテン語名
        /// </summary>
        public string LatinName => XElement.GetLatinName();

        /// <summary>
        /// この集約が参照先エントリーとして参照された場合の名前。
        /// スキーマ定義xmlのType属性の表記と一致しているとメタデータを使った処理が書きやすくて嬉しいので合わせている。
        /// </summary>
        public string RefEntryName => $"ref-to:{EnumerateThisAndAncestors().Select(a => a.PhysicalName).Join("/")}";

        /// <summary>
        /// この集約が持つメンバーを列挙します。
        /// <list type="bullet">
        /// <item>親: 列挙しません。</item>
        /// <item>子(Child, Children): 列挙します。</item>
        /// <item>参照先(RefTo): 列挙します。</item>
        /// </list>
        /// </summary>
        public IEnumerable<IAggregateMember> GetMembers() {
            lock (_memberCacheLock) {
                return _memberCache ??= XElement
                    .Elements()
                    .Select(el => {
                        // パスの巻き戻しの場合（この集約の1つ前がこの集約の子、かつその子を列挙しようとしている場合）
                        // 新たにインスタンスを作るのでなく1つ前のインスタンスをそのまま使う
                        if (el == PreviousNode?.XElement) {
                            return (IAggregateMember)PreviousNode;
                        }

                        var nodeType = _ctx.GetNodeType(el);
                        return nodeType switch {
                            E_NodeType.ChildAggregate => new ChildAggregate(el, _ctx, this),
                            E_NodeType.ChildrenAggregate => new ChildrenAggregate(el, _ctx, this),
                            E_NodeType.Ref => new RefToMember(el, _ctx, this),
                            E_NodeType.ValueMember => new ValueMember(el, _ctx, this),
                            _ => throw new InvalidOperationException($"メンバーでない種類: {nodeType}（{el}）"),
                        };
                    })
                    .ToArray();
            }
        }
        private readonly Lock _memberCacheLock = new();
        /// <summary><see cref="GetMembers"/> は頻繁に呼ばれるためキャッシュする。</summary>
        private IAggregateMember[]? _memberCache;

        /// <summary>
        /// この集約に直接属するキー項目を返します。
        /// つまりキーに <see cref="RefToMember"/> が含まれるならばそのRef自身を列挙します。
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IAggregateMember> GetOwnKeys() {
            return GetMembers().Where(m => m is ValueMember vm && vm.IsKey
                                        || m is RefToMember rm && rm.IsKey);
        }
        /// <summary>
        /// キー項目のうち <see cref="ValueMember"/> を列挙します。
        /// つまりキーに <see cref="RefToMember"/> が含まれるならばそのRefの値メンバーを、
        /// キーに親が含まれるならば親の値メンバーを列挙します。
        /// </summary>
        public IEnumerable<ValueMember> GetKeyVMs() {
            // 親および祖先のキー項目を列挙
            var parent = GetParent();
            if (parent != null) {
                foreach (var parentKeyVm in parent.GetKeyVMs()) {
                    yield return parentKeyVm;
                }
            }
            // 自身のメンバーからキー項目を列挙
            foreach (var member in GetMembers()) {
                if (member is ValueMember vm && vm.IsKey) {
                    yield return vm;

                } else if (member is RefToMember refTo && refTo.IsKey) {
                    foreach (var refToVm in refTo.RefTo.GetKeyVMs()) {
                        yield return refToVm;
                    }
                }
            }
        }

        #region ユニーク制約
        /// <summary>
        /// この集約に定義されているユニーク制約を列挙します。
        /// </summary>
        public IEnumerable<UniqueConstraint> GetUniqueConstraints() {
            var attr = XElement.Attribute(UniqueConstraintsOption.ATTRIBUTE_NAME)?.Value;
            if (string.IsNullOrWhiteSpace(attr)) yield break;

            var membersByUniqueId = GetMembers()
                .Where(m => m is ValueMember or RefToMember)
                .Select(m => new {
                    Member = m,
                    Id = m switch {
                        ValueMember vm => vm.XElement.Attribute(SchemaParseContext.ATTR_UNIQUE_ID)?.Value,
                        RefToMember rt => rt.XElement.Attribute(SchemaParseContext.ATTR_UNIQUE_ID)?.Value,
                        _ => null,
                    },
                })
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .GroupBy(x => x.Id!, StringComparer.Ordinal)
                .ToDictionary(g => g.Key, g => g.First().Member, StringComparer.Ordinal);

            var constraintTexts = attr
                .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (var constraintText in constraintTexts) {
                var ids = constraintText
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .ToArray();

                if (ids.Length == 0) continue;

                var resolvedMembers = new List<IAggregateMember>(ids.Length);
                var missing = false;

                foreach (var id in ids) {
                    if (!membersByUniqueId.TryGetValue(id, out var member)) {
                        missing = true;
                        break;
                    }
                    resolvedMembers.Add(member);
                }

                if (missing || resolvedMembers.Count != ids.Length) continue;

                yield return new UniqueConstraint(this, resolvedMembers, ids);
            }
        }

        /// <summary>ユニーク制約定義の不変情報</summary>
        public sealed class UniqueConstraint {
            internal UniqueConstraint(AggregateBase aggregate, IReadOnlyList<IAggregateMember> members, IReadOnlyList<string> uniqueIds) {
                Aggregate = aggregate;
                Members = members;
                UniqueIds = uniqueIds;
                CanonicalKey = string.Join(",", uniqueIds.OrderBy(id => id, StringComparer.Ordinal));
            }

            public AggregateBase Aggregate { get; }
            public IReadOnlyList<IAggregateMember> Members { get; }
            public IReadOnlyList<string> UniqueIds { get; }
            public string CanonicalKey { get; }

            /// <summary>
            /// この制約が引数の参照のみから構成されているかどうか。
            /// </summary>
            public bool IsSingleRefTo(RefToMember refTo) {
                return Members.Count == 1 && Members[0].ToMappingKey() == refTo.ToMappingKey();
            }
        }
        #endregion ユニーク制約


        #region 親子
        /// <summary>
        /// この集約の親を返します。
        /// </summary>
        public AggregateBase? GetParent() {
            // この集約がルート集約の場合
            if (XElement.Parent?.Parent == XElement.Document?.Root) return null;

            // 1つ前の集約が親の場合
            if (PreviousNode is AggregateBase agg && agg.XElement == XElement.Parent) {
                return agg;
            }

            // 子から親に辿る場合
            return _ctx.ToAggregateBase(XElement.Parent ?? throw new InvalidOperationException(), this);
        }

        /// <summary>
        /// 祖先集約を列挙します。ルート集約が先
        /// </summary>
        public IEnumerable<AggregateBase> EnumerateAncestors() {
            var ancestors = new List<AggregateBase>();
            var current = GetParent();

            while (current != null) {
                ancestors.Add(current);
                current = current.GetParent();
            }

            // ルート集約が先になるよう逆順にして返す
            return ancestors.AsEnumerable().Reverse();
        }
        /// <summary>
        /// この集約と祖先集約を列挙します。ルート集約が先
        /// </summary>
        public IEnumerable<AggregateBase> EnumerateThisAndAncestors() {
            foreach (var ancestor in EnumerateAncestors()) {
                yield return ancestor;
            }

            yield return this;
        }
        /// <summary>
        /// ルート集約を返します。
        /// </summary>
        internal RootAggregate GetRoot() {
            var ancestor = this;
            while (true) {
                var parent = ancestor.GetParent();
                if (parent == null) return (RootAggregate)ancestor;
                ancestor = parent;
            }
        }

        /// <summary>
        /// ルート集約からこのメンバーまでのパスを列挙する。
        /// 経路情報はクリアされ、ルート集約がエントリーになる。
        /// </summary>
        public IEnumerable<AggregateBase> GetPathFromRoot() {
            var ancesotors = XElement
                .AncestorsAndSelf()
                .Reverse()
                // ドキュメントルート、セクションも祖先に含まれてしまうので除外
                .Skip(2);

            var prev = (AggregateBase?)null;

            foreach (var el in ancesotors) {
                var aggregate = _ctx.ToAggregateBase(el, prev);
                yield return aggregate;
                prev = aggregate;
            }
        }

        /// <summary>
        /// 子孫集約を列挙します。
        /// </summary>
        public IEnumerable<AggregateBase> EnumerateDescendants() {
            foreach (var child in GetMembers().OfType<AggregateBase>()) {
                yield return child;
                foreach (var descendant in child.EnumerateDescendants()) {
                    yield return descendant;
                }
            }
        }
        /// <summary>
        /// この集約と子孫集約を列挙します。
        /// </summary>
        public IEnumerable<AggregateBase> EnumerateThisAndDescendants() {
            yield return this;

            foreach (var descendant in EnumerateDescendants()) {
                yield return descendant;
            }
        }

        /// <summary>
        /// この集約が引数の集約の親か否かを返します。
        /// </summary>
        public bool IsParentOf(AggregateBase aggregate) {
            return aggregate.XElement.Parent == XElement;
        }
        /// <summary>
        /// この集約が引数の集約の子か否かを返します。
        /// （<see cref="ChildAggregate"/> または <see cref="ChildrenAggregate"/> のいずれでもtrue）
        /// </summary>
        public bool IsChildOf(AggregateBase aggregate) {
            return XElement.Parent == aggregate.XElement;
        }
        /// <summary>
        /// この集約が引数の集約の祖先か否かを返します。
        /// </summary>
        public bool IsAncestorOf(AggregateBase aggregate) {
            return aggregate.XElement.Ancestors().Contains(XElement);
        }
        /// <summary>
        /// この集約が引数の集約の子孫か否かを返します。
        /// </summary>
        public bool IsDescendantOf(AggregateBase aggregate) {
            return aggregate.XElement.Descendants().Contains(XElement);
        }
        #endregion 親子


        #region 外部参照
        /// <summary>
        /// この集約がメソッドの引数の集約の唯一のキーか否かを返します。
        /// なお、引数の集約がChildrenの場合、Childrenは親の主キーを継承するため、必ずfalseになります。
        /// </summary>
        /// <param name="refFrom">参照元</param>
        public bool IsSingleKeyOf(AggregateBase refFrom) {
            if (refFrom is ChildrenAggregate) return false;

            var keys = refFrom.GetOwnKeys().ToArray();
            if (keys.Length != 1) return false;
            if (keys[0] is not RefToMember rm) return false;
            if (rm.RefTo != this) return false;
            return true;
        }
        /// <summary>
        /// この集約を直接外部参照しているメンバーを列挙します。
        /// </summary>
        public IEnumerable<RefToMember> GetRefFroms() {
            return _ctx
                .FindRefFrom(XElement)
                .Select(el => el == PreviousNode?.XElement
                    ? (RefToMember)PreviousNode // パスの巻き戻しの場合
                    : new RefToMember(el, _ctx, this));
        }
        #endregion 外部参照


        /// <summary>
        /// <see cref="ISchemaPathNode"/> としての経路情報をクリアした新しいインスタンスを返す
        /// </summary>
        public abstract AggregateBase AsEntry();


        #region 等価比較
        public override int GetHashCode() {
            return XElement.GetHashCode();
        }
        public override bool Equals(object? obj) {
            return obj is AggregateBase agg
                && agg.XElement == XElement;
        }
        public static bool operator ==(AggregateBase? left, AggregateBase? right) => ReferenceEquals(left, null) ? ReferenceEquals(right, null) : left.Equals(right);
        public static bool operator !=(AggregateBase? left, AggregateBase? right) => !(left == right);
        #endregion 等価比較

        public override string ToString() {
            // デバッグ用
            return $"{GetType().Name}({this.GetPathFromEntry().Select(x => x.XElement.Name.LocalName).Join(">")})";
        }
    }

    /// <summary>
    /// データ構造のルート集約
    /// </summary>
    public class RootAggregate : AggregateBase, ISectionRoot {
        internal RootAggregate(XElement xElement, SchemaParseContext ctx, ISchemaPathNode? previous)
            : base(xElement, ctx, previous) { }

        public bool IsView => XElement.Attribute(MapToViewOption.ATTRIBUTE_NAME) != null;
        /// <summary>DBに保存するデータ構造かどうか（IsStored 属性）</summary>
        public bool IsStored => XElement.IsStored();
        /// <summary>画面から検索するデータ構造かどうか（IsQueryable 属性）</summary>
        public bool IsQueryable => XElement.IsQueryable();
        public bool UseSoftDelete => XElement.Attribute(UseSoftDeleteOption.ATTRIBUTE_NAME) != null;

        public override AggregateBase AsEntry() {
            return new RootAggregate(XElement, _ctx, null);
        }
    }

    /// <summary>
    /// 親集約と1対1で対応する子集約。
    /// </summary>
    public class ChildAggregate : AggregateBase, IRelationalMember {
        internal ChildAggregate(XElement xElement, SchemaParseContext ctx, ISchemaPathNode? previous)
            : base(xElement, ctx, previous) { }

        public decimal Order => XElement.ElementsBeforeSelf().Count();
        public AggregateBase Owner {
            get {
                var parent = XElement.Parent;
                return parent == PreviousNode?.XElement
                    ? (AggregateBase?)PreviousNode ?? throw new InvalidOperationException() // パスの巻き戻しの場合
                    : _ctx.ToAggregateBase(parent ?? throw new InvalidOperationException(), this);
            }
        }

        AggregateBase IRelationalMember.MemberAggregate => this;

        public override AggregateBase AsEntry() {
            return new ChildAggregate(XElement, _ctx, null);
        }
    }

    /// <summary>
    /// 親集約と1対多で対応する子集約。
    /// </summary>
    public class ChildrenAggregate : AggregateBase, IRelationalMember {
        internal ChildrenAggregate(XElement xElement, SchemaParseContext ctx, ISchemaPathNode? previous)
            : base(xElement, ctx, previous) { }

        public decimal Order => XElement.ElementsBeforeSelf().Count();
        public AggregateBase Owner {
            get {
                var parent = XElement.Parent;
                return parent == PreviousNode?.XElement
                    ? (AggregateBase?)PreviousNode ?? throw new InvalidOperationException() // パスの巻き戻しの場合
                    : _ctx.ToAggregateBase(parent ?? throw new InvalidOperationException(), this);
            }
        }
        AggregateBase IRelationalMember.MemberAggregate => this;

        public override AggregateBase AsEntry() {
            return new ChildrenAggregate(XElement, _ctx, null);
        }

        /// <summary>
        /// Childrenのメンバーに対するループ処理をレンダリングするとき、
        /// そのループ変数として使うために "x", "x0", "x1", ... という名前を返す。
        /// 引数に "i" を指定した場合は "i", "j", "k", ... という名前を返す。
        /// 変数は、宣言方法に気を付ければ、同じ深さのChildrenが複数あっても衝突しない名前になる。
        /// </summary>
        public string GetLoopVarName(string alpha = "x") {
            // 深さ。ルート集約直下のChildrenのとき0になる
            var depth = XElement
                .Ancestors()
                .Count()
                // ドキュメントルート、セクション、ルート集約を除く
                - 3;

            if (depth == 0) {
                return alpha;

            } else if (alpha == "i") {
                // i, j, k, ... を返す。
                // zまで到達した場合は aa, ab, ac, ... とする
                var index = depth + 8; // 'i'からのオフセット
                var sb = new StringBuilder();
                while (index >= 0) {
                    sb.Insert(0, (char)('a' + (index % 26)));
                    index = (index / 26) - 1;
                }
                return sb.ToString();

            } else {
                return alpha + depth;
            }
        }
    }
}
