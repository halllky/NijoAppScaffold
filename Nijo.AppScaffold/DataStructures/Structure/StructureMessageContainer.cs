using Nijo.CodeGenerating;
using Nijo.Parts.CSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nijo.DataStructures.IsQueryable;
using Nijo.DataStructures.Aggregates;
using Nijo.DataStructures;

namespace Nijo.DataStructures.Structure {
    /// <summary>
    /// 構造体の <see cref="StructureDto"/>, <see cref="StructureEditDto"/> の形と一致するメッセージの入れ物。
    /// 2つの形は項目が同じなので、メッセージの入れ物は1つで足りる。
    /// </summary>
    internal class StructureMessageContainer : MessageContainer.Setter {
        public StructureMessageContainer(AggregateBase aggregate) : base(aggregate) {
        }

        internal override string CsClassName => $"{_aggregate.TypePhysicalName}Messages";
        internal override string TsTypeName => $"{_aggregate.TypePhysicalName}Messages";

        protected override IEnumerable<MessageContainer.IMember> GetMembers() {
            var plainStructure = _aggregate is RootAggregate root
                ? new StructureDto(root)
                : new StructureDescendantMember(_aggregate);

            foreach (var member in ((IInstancePropertyOwnerMetadata)plainStructure).GetMembers()) {
                switch (member) {
                    case StructureValueMember valueMember:
                        yield return new ContainerMemberImpl {
                            PhysicalName = member.GetPropertyName(E_CsTs.CSharp),
                            DisplayName = member.DisplayName,
                            NestedObject = null,
                            CsType = null,
                            IsArray = false,
                        };
                        break;
                    case StructureRefToMember refToMember:
                        var targetStructure = refToMember.GetTargetStructure();
                        MessageContainer.Setter? targetMessage = targetStructure switch {
                            QueryableEditDto editDto => new QueryableMessageContainer(editDto.Aggregate),
                            // 親のデータは読み取り専用なので、メッセージは子孫自身の分だけ持つ
                            QueryableEditDtoWithParent editDto => new QueryableMessageContainer(editDto.Aggregate),
                            // 既存データを選んで指すだけなので、選んだこと自体に対するメッセージだけを持つ
                            QueryableDto.Entry => null,
                            StructureDto dto => new StructureMessageContainer(dto.Aggregate),
                            StructureEditDto editDto => new StructureMessageContainer(editDto.Aggregate),
                            _ => throw new NotImplementedException(),
                        };
                        yield return new ContainerMemberImpl {
                            PhysicalName = member.GetPropertyName(E_CsTs.CSharp),
                            DisplayName = member.DisplayName,
                            NestedObject = targetMessage,
                            CsType = targetMessage?.CsClassName,
                            IsArray = false,
                        };
                        break;
                    case StructureDescendantMember descendantMember:
                        var nestedObject = new StructureMessageContainer(descendantMember.Aggregate);
                        yield return new ContainerMemberImpl {
                            PhysicalName = member.GetPropertyName(E_CsTs.CSharp),
                            DisplayName = member.DisplayName,
                            NestedObject = nestedObject,
                            CsType = null,
                            IsArray = descendantMember.IsArray,
                        };
                        break;
                    default:
                        throw new NotImplementedException();
                }
            }
        }

        internal static string RenderCSharpRecursively(RootAggregate rootAggregate) {
            var tree = rootAggregate
                .EnumerateThisAndDescendants()
                .Select(agg => new StructureMessageContainer(agg))
                .ToArray();

            return $$"""
                #region メッセージの入れ物クラス
                {{tree.SelectTextTemplate(container => $$"""
                {{container.RenderCSharp()}}
                """)}}
                #endregion メッセージの入れ物クラス
                """;
        }

        private class ContainerMemberImpl : MessageContainer.IMember {
            public required string PhysicalName { get; init; }
            public required string DisplayName { get; init; }
            public required MessageContainer.Setter? NestedObject { get; init; }
            public required string? CsType { get; init; }
            public required bool IsArray { get; init; }

            public IEnumerable<string> GetPathSinceParent() {
                yield return PhysicalName;
            }
        }
    }
}
