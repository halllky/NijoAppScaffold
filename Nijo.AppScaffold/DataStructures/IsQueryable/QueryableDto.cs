using Nijo.CodeGenerating;
using Nijo.Parts.JavaScript;
using Nijo.Util.DotnetEx;
using System;
using System.Collections.Generic;
using System.Linq;
using Nijo.DataStructures.Aggregates;
using Nijo.DataStructures.ValueMemberTypes;
using Nijo.DataStructures;
using Nijo.Commands;

namespace Nijo.DataStructures.IsQueryable {
    /// <summary>
    /// 画面から検索するデータ構造のDTO。<see cref="QueryableEditDto"/> から編集用の状態を除いた、データだけのオブジェクト。
    /// 他の集約から参照されるときと、コマンドの引数・戻り値の種類に Dto が指定されたときに使う。
    /// </summary>
    internal static class QueryableDto {

        /// <summary>
        /// <see cref="QueryableDto"/> に関連するモジュールは、
        /// その集約が他のどの集約からもコマンドからも参照されていない場合はレンダリングしないため、
        /// そのツリー内部で参照されているもののみを集めるメソッド。
        /// </summary>
        internal static (Entry[] Entries, DtoBase[] NotEntries) GetReferedMembersRecursively(RootAggregate rootAggregate) {

            // ほかの集約またはコマンドから参照されている集約のエントリーと、その祖先・子孫を再帰的に列挙する。
            // コマンドから指定できるのはルート集約だけなので、コマンドからの参照はルート集約についてのみ調べる。
            var entries = new List<Entry>();
            var notEntries = new Dictionary<(AggregateBase Agg, ISchemaPathNode? Prev), DtoBase>();
            foreach (var agg in rootAggregate.EnumerateThisAndDescendants()) {
                var isReferred = agg.GetRefFroms().Any()
                    || agg == rootAggregate && CommandRoot.IsReferredAs(rootAggregate, ObjectKind.DTO);
                if (!isReferred) continue;

                var entry = new Entry(agg.AsEntry());
                entries.Add(entry);

                var members = entry
                    .GetMetadataRecursively()
                    .OfType<DtoBase>()
                    .Where(member => member.Aggregate.GetRoot() == rootAggregate);
                foreach (var member in members) {
                    // エントリー以外のクラスは集約とその1個前の集約の組み合わせで一意
                    notEntries[(member.Aggregate, member.Aggregate.PreviousNode)] = member;
                }
            }

            return (entries.ToArray(), notEntries.Values.ToArray());
        }

        #region レンダリング
        /// <summary>
        /// 参照されているもののみ再帰的にレンダリングする
        /// </summary>
        internal static string RenderCSharpRecursively(RootAggregate rootAggregate, CodeRenderingContext ctx) {
            var (entries, notEntries) = GetReferedMembersRecursively(rootAggregate);

            return $$"""
                #region DTO
                {{entries.SelectTextTemplate(entry => $$"""
                {{entry.RenderCsClass(ctx)}}

                """)}}
                {{notEntries.SelectTextTemplate(parent => $$"""
                {{parent.RenderCsClass(ctx)}}

                """)}}
                #endregion DTO
                """;
        }
        /// <summary>
        /// 参照されているもののみ再帰的にレンダリングする
        /// </summary>
        internal static string RenderTypeScriptRecursively(RootAggregate rootAggregate, CodeRenderingContext ctx) {
            var (entries, _) = GetReferedMembersRecursively(rootAggregate);

            return $$"""
                //#region DTO
                {{entries.SelectTextTemplate(entry => $$"""
                {{entry.RenderTypeScriptTypeDef(ctx)}}

                """)}}
                //#endregion DTO
                """;
        }

        internal static string RenderTypeScriptFunctionsRecursively(RootAggregate rootAggregate, CodeRenderingContext ctx) {
            var (entries, _) = GetReferedMembersRecursively(rootAggregate);

            return $$"""
                //#region DTO新規作成関数
                {{entries.SelectTextTemplate(entry => $$"""
                {{entry.RenderTypeScriptObjectCreationFunction(ctx)}}

                """)}}
                //#endregion DTO新規作成関数
                """;
        }
        #endregion レンダリング


        /// <summary>
        /// エントリー、Child, Children, Parent の基底クラス
        /// </summary>
        internal abstract class DtoBase : IPresentationLayerStructure, IInstancePropertyOwnerMetadata {
            internal DtoBase(AggregateBase aggregate) { Aggregate = aggregate; }

            internal AggregateBase Aggregate { get; private set; }

            public abstract string CsClassName { get; }
            public abstract string TsTypeName { get; }

            IEnumerable<IInstancePropertyMetadata> IPresentationLayerStructure.GetMembers() => GetMembers();
            IEnumerable<IInstancePropertyMetadata> IInstancePropertyOwnerMetadata.GetMembers() => GetMembers();
            public IEnumerable<IPresentationLayerStructure.IMember> GetMembers() {
                var parent = Aggregate.GetParent();
                if (parent != null && Aggregate.PreviousNode != (ISchemaPathNode)parent) {
                    yield return new DtoParentMember(parent);
                }
                foreach (var member in Aggregate.GetMembers()) {
                    if (member is ValueMember vm) {

                        // 検索条件にのみ存在するメンバー
                        if (vm.OnlySearchCondition) continue;

                        // 汎用参照テーブルのハードコードされる項目
                        if (vm.IsHardCodedPrimaryKey) continue;

                        yield return new DtoValueMember(vm);

                    } else if (member is RefToMember refTo && Aggregate.PreviousNode != (ISchemaPathNode)refTo) {
                        yield return new DtoRefToMember(refTo);

                    } else if (member is ChildAggregate child && Aggregate.PreviousNode != (ISchemaPathNode)child) {
                        yield return new DtoChildMember(child);

                    } else if (member is ChildrenAggregate children && Aggregate.PreviousNode != (ISchemaPathNode)children) {

                        // Parent の Children は生成しない（理由は IsReachedFromChild を参照）。
                        // それ以外の Children は、編集用DTOとメンバーの構成をそろえるため常に生成する。
                        // 読み込むデータが多すぎる場合は、参照専用の、画面から検索するデータ構造を定義して対処する想定。
                        if (Aggregate.IsReachedFromChild()) continue;

                        yield return new DtoChildrenMember(children);
                    }
                }
            }

            /// <summary>
            /// 型のコメント。エントリー以外の型は、どのエントリーのDTOの一部なのかを示す。
            /// </summary>
            protected string RenderTypeComment() {
                var entry = (AggregateBase)Aggregate.GetEntry();
                return entry.XElement == Aggregate.XElement
                    ? $"{entry.DisplayName}のDTO"
                    : $"{entry.DisplayName}のDTOの、{Aggregate.DisplayName}の部分の型";
            }

            internal string RenderCsClass(CodeRenderingContext ctx) {
                return $$"""
                    /// <summary>
                    /// {{RenderTypeComment()}}
                    /// </summary>
                    {{NijoAttr.RenderAttributeValues(ctx, Aggregate)}}
                    public partial class {{CsClassName}} {
                    {{GetMembers().SelectTextTemplate(member => $$"""
                        {{WithIndent(member.RenderDeclaringCSharp(ctx))}}
                    """)}}
                    }
                    """;
            }
        }

        /// <summary>
        /// エントリー。エントリーが子孫要素になる場合もある。
        /// </summary>
        internal class Entry : DtoBase, ICreatablePresentationLayerStructure {
            internal Entry(AggregateBase aggregate) : base(aggregate) { }

            public override string CsClassName => $"{base.Aggregate.TypePhysicalName}Dto";
            public override string TsTypeName => TypeScriptSectionRootModule.GetExportName(base.Aggregate, "Dto");
            string IPresentationLayerStructure.CsClassName => CsClassName;
            AggregateBase ICreatablePresentationLayerStructure.Aggregate => base.Aggregate;

            #region TypeScript側オブジェクト新規作成関数
            public string TsNewObjectFunction => $"createNew{TsTypeName}";

            internal string RenderTypeScriptTypeDef(CodeRenderingContext ctx) {
                return $$"""
                    /**
                     * {{RenderTypeComment()}}
                     */
                    export type {{TsTypeName}} = {
                    {{GetMembers().SelectTextTemplate(member => $$"""
                      {{WithIndent(member.RenderDeclaringTypeScript())}}
                    """)}}
                    }
                    """;
            }
            internal string RenderTypeScriptObjectCreationFunction(CodeRenderingContext ctx) {
                return $$"""
                    /** {{CsClassName}}を新規作成します。 */
                    export function {{TsNewObjectFunction}}(): {{TsTypeName}} {
                      return {{WithIndent(RenderTsNewObjectFunctionBody(), "  ")}}
                    }
                    """;
            }
            public string RenderTsNewObjectFunctionBody() {
                return $$"""
                    {
                      {{WithIndent(RenderMembersRecursively(this))}}
                    }
                    """;
                static IEnumerable<string> RenderMembersRecursively(DtoBase obj) {
                    foreach (var member in obj.GetMembers()) {
                        if (member is DtoValueMember vm) {
                            yield return $$"""
                                {{member.PhysicalName}}: undefined,
                                """;

                        } else if (member is DtoChildrenMember children) {
                            yield return $$"""
                                {{member.PhysicalName}}: [],
                                """;

                        } else if (member is DtoBase container) {
                            yield return $$"""
                                {{member.PhysicalName}}: {
                                  {{WithIndent(RenderMembersRecursively(container))}}
                                },
                                """;

                        } else {
                            throw new NotImplementedException();
                        }
                    }
                }
            }
            #endregion TypeScript側オブジェクト新規作成関数
        }


        #region Entry以外のメンバー

        /// <summary>
        /// ValueMember
        /// </summary>
        internal class DtoValueMember : IPresentationLayerStructure.IMember, IInstanceValuePropertyMetadata {
            internal DtoValueMember(ValueMember member) {
                Member = member;
            }
            public ValueMember Member { get; }

            public string PhysicalName => Member.PhysicalName;
            public string DisplayName => Member.DisplayName;
            public string GetTypeName(E_CsTs csts) => csts == E_CsTs.CSharp ? Member.Type.CsDomainTypeName : Member.Type.TsTypeName;

            IValueMemberType IInstanceValuePropertyMetadata.Type => Member.Type;
            ISchemaPathNode IInstancePropertyMetadata.SchemaPathNode => Member;
            string IInstancePropertyMetadata.GetPropertyName(E_CsTs csts) => PhysicalName;

            string IPresentationLayerStructure.IMember.RenderDeclaringCSharp(CodeRenderingContext ctx) {
                return $$"""
                    {{NijoAttr.RenderAttributeValues(ctx, Member)}}
                    public {{GetTypeName(E_CsTs.CSharp)}}? {{PhysicalName}} { get; set; }
                    """;
            }

            string IPresentationLayerStructure.IMember.RenderDeclaringTypeScript() {
                return $$"""
                    {{PhysicalName}}?: {{Member.Type.TsTypeName}}
                    """;
            }
        }

        /// <summary>
        /// Ref
        /// </summary>
        internal class DtoRefToMember : Entry, IPresentationLayerStructure.IMember, IInstanceStructurePropertyMetadata {
            internal DtoRefToMember(RefToMember member) : base(member.RefTo) {
                _member = member;
            }
            private readonly RefToMember _member;

            public string PhysicalName => _member.PhysicalName;
            public string DisplayName => _member.DisplayName;
            public string GetTypeName(E_CsTs csts) => csts == E_CsTs.CSharp ? CsClassName : TsTypeName;

            ISchemaPathNode IInstancePropertyMetadata.SchemaPathNode => _member;
            bool IInstanceStructurePropertyMetadata.IsArray => false;
            string IInstancePropertyMetadata.GetPropertyName(E_CsTs csts) => PhysicalName;

            string IPresentationLayerStructure.IMember.RenderDeclaringCSharp(CodeRenderingContext ctx) {
                return $$"""
                    {{NijoAttr.RenderAttributeValues(ctx, _member)}}
                    public {{GetTypeName(E_CsTs.CSharp)}} {{PhysicalName}} { get; set; } = new();
                    """;
            }

            string IPresentationLayerStructure.IMember.RenderDeclaringTypeScript() {
                var refTo = new Entry(_member.RefTo);
                var refToTsTypeName = new TypeScriptSectionRootModule(_member.RefTo.GetRoot()).QualifyFrom(_member.Owner, refTo.TsTypeName);

                return $$"""
                    {{PhysicalName}}: {{refToTsTypeName}}
                    """;
            }
        }

        /// <summary>
        /// Child
        /// </summary>
        internal class DtoChildMember : DtoBase, IPresentationLayerStructure.IMember, IInstanceStructurePropertyMetadata {
            internal DtoChildMember(ChildAggregate member) : base(member) {
                _member = member;
            }
            private readonly ChildAggregate _member;

            public string PhysicalName => _member.PhysicalName;
            public string DisplayName => _member.DisplayName;
            public string GetTypeName(E_CsTs csts) => csts == E_CsTs.CSharp
                ? $"{_member.TypePhysicalName}DtoVia{_member.PreviousNode!.XElement.Name.LocalName.ToCSharpSafe()}"
                : $"{_member.TypePhysicalName}DtoVia{_member.PreviousNode!.XElement.Name.LocalName.ToCSharpSafe()}";
            public override string CsClassName => GetTypeName(E_CsTs.CSharp);
            public override string TsTypeName => throw new InvalidOperationException("このオブジェクトはTSの名前つきの型ではない");

            ISchemaPathNode IInstancePropertyMetadata.SchemaPathNode => _member;
            bool IInstanceStructurePropertyMetadata.IsArray => false;
            string IInstancePropertyMetadata.GetPropertyName(E_CsTs csts) => PhysicalName;

            string IPresentationLayerStructure.IMember.RenderDeclaringCSharp(CodeRenderingContext ctx) {
                return $$"""
                    {{NijoAttr.RenderAttributeValues(ctx, _member)}}
                    public {{GetTypeName(E_CsTs.CSharp)}} {{PhysicalName}} { get; set; } = new();
                    """;
            }

            string IPresentationLayerStructure.IMember.RenderDeclaringTypeScript() {
                return $$"""
                    {{PhysicalName}}: {
                    {{GetMembers().SelectTextTemplate(member => $$"""
                      {{WithIndent(member.RenderDeclaringTypeScript())}}
                    """)}}
                    }
                    """;
            }
        }

        /// <summary>
        /// Children
        /// </summary>
        internal class DtoChildrenMember : DtoBase, IPresentationLayerStructure.IMember, IInstanceStructurePropertyMetadata {
            internal DtoChildrenMember(ChildrenAggregate member) : base(member) {
                ChildrenAggregate = member;
            }
            internal ChildrenAggregate ChildrenAggregate { get; }

            public string PhysicalName => ChildrenAggregate.PhysicalName;
            public string DisplayName => ChildrenAggregate.DisplayName;
            public string GetTypeName(E_CsTs csts) => $"{ChildrenAggregate.TypePhysicalName}DtoVia{ChildrenAggregate.PreviousNode!.XElement.Name.LocalName.ToCSharpSafe()}";
            public override string CsClassName => GetTypeName(E_CsTs.CSharp);
            public override string TsTypeName => throw new InvalidOperationException("このオブジェクトはTSの名前つきの型ではない");

            ISchemaPathNode IInstancePropertyMetadata.SchemaPathNode => ChildrenAggregate;
            bool IInstanceStructurePropertyMetadata.IsArray => true;
            string IInstancePropertyMetadata.GetPropertyName(E_CsTs csts) => PhysicalName;

            string IPresentationLayerStructure.IMember.RenderDeclaringCSharp(CodeRenderingContext ctx) {
                return $$"""
                    {{NijoAttr.RenderAttributeValues(ctx, ChildrenAggregate)}}
                    public List<{{GetTypeName(E_CsTs.CSharp)}}> {{PhysicalName}} { get; set; } = [];
                    """;
            }

            string IPresentationLayerStructure.IMember.RenderDeclaringTypeScript() {
                return $$"""
                    {{PhysicalName}}: {
                    {{GetMembers().SelectTextTemplate(member => $$"""
                      {{WithIndent(member.RenderDeclaringTypeScript())}}
                    """)}}
                    }[]
                    """;
            }
        }

        /// <summary>
        /// Parent
        /// </summary>
        internal class DtoParentMember : DtoBase, IPresentationLayerStructure.IMember, IInstanceStructurePropertyMetadata {
            internal DtoParentMember(AggregateBase parent) : base(parent) {
                _parent = parent;
            }
            private readonly AggregateBase _parent;

            public string PhysicalName => "Parent";
            public string DisplayName => _parent.DisplayName;
            public string GetTypeName(E_CsTs csts) => $"{_parent.TypePhysicalName}DtoVia{_parent.PreviousNode!.XElement.Name.LocalName.ToCSharpSafe()}";
            public override string CsClassName => GetTypeName(E_CsTs.CSharp);
            public override string TsTypeName => throw new InvalidOperationException("このオブジェクトはTSの名前つきの型ではない");

            ISchemaPathNode IInstancePropertyMetadata.SchemaPathNode => _parent;
            bool IInstanceStructurePropertyMetadata.IsArray => false;
            string IInstancePropertyMetadata.GetPropertyName(E_CsTs csts) => PhysicalName;

            string IPresentationLayerStructure.IMember.RenderDeclaringCSharp(CodeRenderingContext ctx) {
                return $$"""
                    {{NijoAttr.RenderAttributeValues(ctx, _parent)}}
                    public {{GetTypeName(E_CsTs.CSharp)}} {{PhysicalName}} { get; set; } = new();
                    """;
            }

            string IPresentationLayerStructure.IMember.RenderDeclaringTypeScript() {
                return $$"""
                    {{PhysicalName}}: {
                    {{GetMembers().SelectTextTemplate(member => $$"""
                      {{WithIndent(member.RenderDeclaringTypeScript())}}
                    """)}}
                    }
                    """;
            }
        }
        #endregion Entry以外のメンバー
    }
}
