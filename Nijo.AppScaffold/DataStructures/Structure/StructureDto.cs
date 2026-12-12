using System;
using System.Collections.Generic;
using System.Linq;
using Nijo.CodeGenerating;
using Nijo.Parts.JavaScript;
using Nijo.DataStructures.IsQueryable;
using Nijo.DataStructures.Aggregates;
using Nijo.DataStructures.ValueMemberTypes;
using Nijo.DataStructures;

namespace Nijo.DataStructures.Structure;

/// <summary>
/// 構造体の Dto。<see cref="StructureEditDto"/> から編集用の状態を除いた、データだけのオブジェクト。
/// メンバーはスキーマ定義のとおり。
/// </summary>
internal class StructureDto : IInstancePropertyOwnerMetadata, ICreatablePresentationLayerStructure {
    internal StructureDto(RootAggregate aggregate) { Aggregate = aggregate; }
    protected StructureDto(AggregateBase aggregate) { Aggregate = aggregate; }
    internal AggregateBase Aggregate { get; }
    AggregateBase ICreatablePresentationLayerStructure.Aggregate => Aggregate;

    public string CsClassName => $"{Aggregate.TypePhysicalName}Dto";
    public string TsTypeName => TypeScriptSectionRootModule.GetExportName(Aggregate, "Dto");

    /// <summary>
    /// TypeScriptの新規オブジェクト作成関数の名前
    /// </summary>
    public string TsNewObjectFunction => $"createNew{TsTypeName}";

    IEnumerable<IInstancePropertyMetadata> IPresentationLayerStructure.GetMembers() {
        return ((IInstancePropertyOwnerMetadata)this).GetMembers();
    }
    IEnumerable<IInstancePropertyMetadata> IInstancePropertyOwnerMetadata.GetMembers() {
        foreach (var m in Aggregate.GetMembers()) {
            if (m is ValueMember vm) {
                yield return new StructureValueMember(vm);
            } else if (m is RefToMember refTo) {
                yield return new StructureRefToMember(refTo);
            } else if (m is ChildAggregate child) {
                yield return new StructureDescendantMember(child);
            } else if (m is ChildrenAggregate children) {
                yield return new StructureDescendantMember(children);
            } else {
                throw new NotImplementedException();
            }
        }
    }

    internal static string RenderCSharpRecursively(RootAggregate rootAggregate, CodeRenderingContext ctx) {
        var descendants = rootAggregate
            .EnumerateDescendants()
            .Select(agg => new StructureDescendantMember(agg));

        return $$"""
            #region Dto
            {{new StructureDto(rootAggregate).RenderCSharpDeclaring(ctx)}}
            {{descendants.SelectTextTemplate(node => $$"""
            {{node.RenderCSharpDeclaring(ctx)}}
            """)}}
            #endregion Dto
            """;
    }

    /// <summary>
    /// TypeScript新規オブジェクト作成関数を再帰的にレンダリングします。
    /// </summary>
    internal static string RenderTsNewObjectFunctionRecursively(RootAggregate rootAggregate, CodeRenderingContext ctx) {
        var descendants = rootAggregate
            .EnumerateDescendants()
            .Select(agg => new StructureDescendantMember(agg));

        return $$"""
            //#region Dto新規作成用関数
            {{new StructureDto(rootAggregate).RenderTypeScriptObjectCreationFunction(ctx)}}
            {{descendants.SelectTextTemplate(node => $$"""
            {{node.RenderTypeScriptObjectCreationFunction(ctx)}}
            """)}}
            //#endregion Dto新規作成用関数
            """;
    }

    /// <summary>
    /// TypeScript新規オブジェクト作成関数をレンダリングします。
    /// </summary>
    private string RenderTypeScriptObjectCreationFunction(CodeRenderingContext ctx) {
        return $$"""
            /** {{Aggregate.DisplayName}}のDtoの新しいインスタンスを作成します。 */
            export function {{TsNewObjectFunction}}(): {{TsTypeName}} {
              return {{WithIndent(RenderTsNewObjectFunctionBody(), "  ")}}
            }
            """;
    }
    public string RenderTsNewObjectFunctionBody() {
        return $$"""
            {
            {{((IInstancePropertyOwnerMetadata)this).GetMembers().SelectTextTemplate(member => $$"""
              {{WithIndent(RenderMemberTsNewObjectCreation(member))}}
            """)}}
            }
            """;
        static string RenderMemberTsNewObjectCreation(IInstancePropertyMetadata member) {
            if (member is IInstanceValuePropertyMetadata v) {
                return $$"""
                    {{member.GetPropertyName(E_CsTs.TypeScript)}}: undefined,
                    """;
            } else if (member is StructureRefToMember refTo) {
                return $$"""
                    {{member.GetPropertyName(E_CsTs.TypeScript)}}: {{refTo.GetTargetTsNewObjectFunction()}}(),
                    """;
            } else if (member is StructureDescendantMember s) {
                var initializer = s.IsArray ? "[]" : $"{s.RenderTsNewObjectFunctionBody()}";
                return $$"""
                    {{member.GetPropertyName(E_CsTs.TypeScript)}}: {{initializer}},
                    """;
            } else {
                throw new NotImplementedException();
            }
        }
    }

    internal string RenderCSharpDeclaring(CodeRenderingContext ctx) {
        var members = ((IInstancePropertyOwnerMetadata)this).GetMembers().ToArray();

        return $$"""
            /// <summary>
            /// {{Aggregate.DisplayName}}のDto。
            /// </summary>
            {{NijoAttr.RenderAttributeValues(ctx, Aggregate)}}
            public partial class {{CsClassName}} {
            {{members.SelectTextTemplate(member => $$"""
                {{WithIndent(RenderMemberCSharp(member, ctx))}}
            """)}}
            }
            """;

        static string RenderMemberCSharp(IInstancePropertyMetadata member, CodeRenderingContext ctx) {
            if (member is IInstanceValuePropertyMetadata v) {
                return $$"""
                    {{NijoAttr.RenderAttributeValues(ctx, v.SchemaPathNode)}}
                    public {{v.Type.CsDomainTypeName}}? {{member.GetPropertyName(E_CsTs.CSharp)}} { get; set; }
                    """;
            } else if (member is StructureRefToMember refTo) {
                return $$"""
                    {{NijoAttr.RenderAttributeValues(ctx, refTo.RefToMember)}}
                    public {{refTo.GetTargetStructure().CsClassName}} {{member.GetPropertyName(E_CsTs.CSharp)}} { get; set; } = new();
                    """;
            } else if (member is StructureDescendantMember s) {
                var csType = s.Aggregate is ChildrenAggregate
                    ? $"List<{s.CsClassName}>"
                    : s.CsClassName;
                var initializer = s.Aggregate is ChildrenAggregate ? "new()" : "new()";
                return $$"""
                    {{NijoAttr.RenderAttributeValues(ctx, s.Aggregate)}}
                    public {{csType}} {{member.GetPropertyName(E_CsTs.CSharp)}} { get; set; } = {{initializer}};
                    """;
            } else {
                throw new NotImplementedException();
            }
        }
    }

    internal static string RenderTypeScriptRecursively(RootAggregate rootAggregate, CodeRenderingContext ctx) {
        var descendants = rootAggregate
            .EnumerateDescendants()
            .Select(agg => new StructureDescendantMember(agg));

        return $$"""
            //#region Dto
            {{new StructureDto(rootAggregate).RenderTypeScriptType(ctx)}}
            {{descendants.SelectTextTemplate(node => $$"""
            {{node.RenderTypeScriptType(ctx)}}
            """)}}
            //#endregion Dto
            """;
    }

    private string RenderTypeScriptType(CodeRenderingContext ctx) {
        var members = ((IInstancePropertyOwnerMetadata)this).GetMembers().ToArray();

        return $$"""
            /** {{Aggregate.DisplayName}}のDto */
            export type {{TsTypeName}} = {
            {{members.SelectTextTemplate(member => $$"""
              {{WithIndent(RenderMemberTs(member, ctx))}}
            """)}}
            }
            """;

        static string RenderMemberTs(IInstancePropertyMetadata member, CodeRenderingContext ctx) {
            if (member is IInstanceValuePropertyMetadata v) {
                return $$"""
                    {{member.GetPropertyName(E_CsTs.TypeScript)}}: {{v.Type.TsTypeName}} | undefined
                    """;
            } else if (member is StructureRefToMember refTo) {
                return $$"""
                    {{member.GetPropertyName(E_CsTs.TypeScript)}}: {{refTo.GetTargetTsTypeName()}}
                    """;
            } else if (member is StructureDescendantMember s) {
                return $$"""
                    {{member.GetPropertyName(E_CsTs.TypeScript)}}: {{s.TsTypeName}}{{(s.IsArray ? "[]" : "")}}
                    """;
            } else {
                throw new NotImplementedException();
            }
        }
    }
}

/// <summary>
/// 構造体の値メンバー
/// </summary>
internal class StructureValueMember : IInstanceValuePropertyMetadata {
    internal StructureValueMember(ValueMember vm) { _vm = vm; }
    private readonly ValueMember _vm;

    public IValueMemberType Type => _vm.Type;
    ISchemaPathNode IInstancePropertyMetadata.SchemaPathNode => _vm;
    string IInstancePropertyMetadata.GetPropertyName(E_CsTs csts) => _vm.PhysicalName;
}

/// <summary>
/// 構造体の ref-to メンバー
/// </summary>
internal class StructureRefToMember : IInstanceStructurePropertyMetadata {
    internal StructureRefToMember(RefToMember refToMember) {
        _refToMember = refToMember;
    }
    private readonly RefToMember _refToMember;
    internal RefToMember RefToMember => _refToMember;

    /// <summary>
    /// 参照先のオブジェクト。参照先の種類に関係なく、RefToObject 属性の指定だけで決まる。
    /// </summary>
    internal ICreatablePresentationLayerStructure GetTargetStructure() {
        return ObjectKind.CreateRefToFromStructure(_refToMember);
    }
    /// <summary>このメンバーを保持する集約のモジュールから見た参照先の型名</summary>
    internal string GetTargetTsTypeName() {
        return new TypeScriptSectionRootModule(_refToMember.RefTo.GetRoot()).QualifyFrom(_refToMember.Owner, GetTargetStructure().TsTypeName);
    }
    /// <summary>このメンバーを保持する集約のモジュールから見た参照先の新規オブジェクト作成関数名</summary>
    internal string GetTargetTsNewObjectFunction() {
        return new TypeScriptSectionRootModule(_refToMember.RefTo.GetRoot()).QualifyFrom(_refToMember.Owner, GetTargetStructure().TsNewObjectFunction);
    }

    ISchemaPathNode IInstancePropertyMetadata.SchemaPathNode => _refToMember;
    bool IInstanceStructurePropertyMetadata.IsArray => false;
    string IInstancePropertyMetadata.GetPropertyName(E_CsTs csts) => _refToMember.PhysicalName;
    string IInstanceStructurePropertyMetadata.GetTypeName(E_CsTs csts) {
        return csts == E_CsTs.CSharp
            ? GetTargetStructure().CsClassName
            : GetTargetTsTypeName();
    }
    IEnumerable<IInstancePropertyMetadata> IInstancePropertyOwnerMetadata.GetMembers() {
        return GetTargetStructure().GetMembers();
    }
}

/// <summary>
/// 構造体の Child, Children メンバー
/// </summary>
internal class StructureDescendantMember : StructureDto, IInstanceStructurePropertyMetadata {
    internal StructureDescendantMember(AggregateBase aggregate) : base(aggregate) {
        if (aggregate is not ChildAggregate && aggregate is not ChildrenAggregate) {
            throw new ArgumentException("aggregate must be ChildAggregate or ChildrenAggregate");
        }
    }

    public bool IsArray => Aggregate is ChildrenAggregate;
    string IInstanceStructurePropertyMetadata.GetTypeName(E_CsTs csts) => csts == E_CsTs.CSharp ? CsClassName : TsTypeName;
    ISchemaPathNode IInstancePropertyMetadata.SchemaPathNode => Aggregate;
    string IInstancePropertyMetadata.GetPropertyName(E_CsTs csts) => Aggregate.PhysicalName;
}
