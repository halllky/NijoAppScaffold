using Nijo.SchemaParsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Nijo.DataStructures.Aggregates;
using Nijo.DataStructures;
using Nijo.CodeGenerating;

namespace Nijo.Commands;

/// <summary>
/// Commands セクションに定義されたコマンド1個。
/// 引数と戻り値の型は、<see cref="ParameterOption"/>, <see cref="ReturnValueOption"/> 属性で指定されたデータ構造から決まる。
/// </summary>
public sealed class CommandRoot : SectionRoot {
    internal CommandRoot(XElement xElement, SchemaParseContext ctx) : base(xElement, ctx) { }

    /// <summary>
    /// このコマンドの引数の型を返します。引数が無い場合は null を返します。
    /// </summary>
    public ICreatablePresentationLayerStructure? GetParameterStructure() {
        var parameter = XElement.Attribute(ParameterOption.ATTRIBUTE_NAME);
        return parameter == null ? null : GetTargetStructure(parameter);
    }
    /// <summary>
    /// このコマンドの戻り値の型を返します。戻り値が無い場合は null を返します。
    /// </summary>
    public ICreatablePresentationLayerStructure? GetReturnValueStructure() {
        var returnValue = XElement.Attribute(ReturnValueOption.ATTRIBUTE_NAME);
        return returnValue == null ? null : GetTargetStructure(returnValue);
    }

    private ICreatablePresentationLayerStructure GetTargetStructure(XAttribute attribute) {
        if (!CommandTypeSpecification.TryParse(attribute.Value, out var specification)) {
            throw new InvalidOperationException($"不正な型指定: {attribute.Value}");
        }
        var targetXElement = specification.FindDataStructure(_ctx)
            ?? throw new InvalidOperationException($"対象の集約が見つかりません: {specification.DataStructureName}");

        return specification.CreateStructure((RootAggregate)_ctx.ToAggregateBase(targetXElement, null));
    }

    /// <summary>
    /// 引数のデータ構造の、指定された種類のオブジェクトが、いずれかのコマンドの引数または戻り値に指定されているかどうかを返します。
    /// </summary>
    internal static bool IsReferredAs(RootAggregate dataStructure, string objectKind) {
        var commandElements = dataStructure.XElement.Document?.GetRootElements(E_Section.Commands) ?? [];
        return commandElements
            .SelectMany(command => new[] {
                command.Attribute(ParameterOption.ATTRIBUTE_NAME)?.Value,
                command.Attribute(ReturnValueOption.ATTRIBUTE_NAME)?.Value,
            })
            .Any(value => CommandTypeSpecification.TryParse(value, out var specification)
                       && specification.DataStructureName == dataStructure.XElement.Name.LocalName
                       && specification.ObjectKind == objectKind);
    }
}
