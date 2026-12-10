using Microsoft.AspNetCore.Components.Rendering;
using Nijo.CodeGenerating;
using Nijo.Parts.CSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nijo.DataStructures.Aggregates;

namespace Nijo.DataStructures.IsQueryable {
    /// <summary>
    /// <see cref="SearchCondition.Entry"/> のデータ構造と対応するメッセージの入れ物
    /// </summary>
    internal class SearchConditionMessageContainer : MessageContainer.Setter {
        public SearchConditionMessageContainer(AggregateBase aggregate) : base(aggregate) {
            _filter = new SearchCondition.Filter(aggregate);
        }

        private readonly SearchCondition.Filter _filter;

        internal override string CsClassName => $"{_aggregate.TypePhysicalName}SearchConditionMessages";
        internal override string TsTypeName => $"{_aggregate.TypePhysicalName}SearchConditionMessages";

        protected override IEnumerable<MessageContainer.IMember> GetMembers() {
            return _filter
                .GetOwnMembers()
                .Select(m => new ContainerMemberImpl {
                    PhysicalName = m.GetPropertyName(E_CsTs.CSharp),
                    DisplayName = m.DisplayName,
                    NestedObject = m is IRelationalMember rm
                        ? new SearchConditionMessageContainer(rm.MemberAggregate)
                        : null,
                    CsType = null,
                    IsArray = m is IRelationalMember rm2 && rm2.MemberAggregate is ChildrenAggregate,
                    OwnerIsRoot = _aggregate is RootAggregate,
                });
        }

        private class ContainerMemberImpl : MessageContainer.IMember {
            public required string PhysicalName { get; init; }
            public required string DisplayName { get; init; }
            public required MessageContainer.Setter? NestedObject { get; init; }
            public required string? CsType { get; init; }
            public required bool IsArray { get; init; }
            /// <summary>filter直下のオブジェクトか否かの判定</summary>
            public required bool OwnerIsRoot { get; init; }

            public IEnumerable<string> GetPathSinceParent() {
                if (OwnerIsRoot) {
                    yield return SearchCondition.Entry.FILTER_TS;
                }
                yield return PhysicalName;
            }
        }

        internal static string RenderCSharpRecursively(RootAggregate rootAggregate) {
            var tree = rootAggregate
                .EnumerateThisAndDescendants()
                .Select(agg => new SearchConditionMessageContainer(agg))
                .ToArray();

            return $$"""
                #region 検索条件クラスのデータ構造と対応するメッセージの入れ物クラス
                {{tree.SelectTextTemplate(container => $$"""
                {{container.RenderCSharp()}}
                """)}}
                #endregion 検索条件クラスのデータ構造と対応するメッセージの入れ物クラス
                """;
        }
    }
}
