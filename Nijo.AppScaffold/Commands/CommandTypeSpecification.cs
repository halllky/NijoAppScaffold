using Nijo.DataStructures;
using Nijo.DataStructures.Aggregates;
using Nijo.SchemaParsing;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Xml.Linq;

namespace Nijo.Commands;

/// <summary>
/// コマンドの <see cref="ParameterOption"/>, <see cref="ReturnValueOption"/> 属性の値。
/// 「データ構造名:オブジェクトの種類」の形式で表される。種類は省略できない（理由は <see cref="DataStructures.ObjectKind"/> を参照）。
/// </summary>
internal sealed record CommandTypeSpecification(string DataStructureName, string ObjectKind) {

    /// <summary>
    /// 属性の値を解釈します。形式が不正な場合は false を返します。
    /// </summary>
    internal static bool TryParse(string? value, [NotNullWhen(true)] out CommandTypeSpecification? specification) {
        var splitted = (value ?? string.Empty).Split(':');
        if (splitted.Length != 2 || splitted.Any(string.IsNullOrWhiteSpace)) {
            specification = null;
            return false;
        }
        specification = new CommandTypeSpecification(splitted[0], splitted[1]);
        return true;
    }

    /// <summary>
    /// 型として指定されたデータ構造のルート集約のXML要素を返します。見つからない場合は null を返します。
    /// </summary>
    internal XElement? FindDataStructure(SchemaParseContext ctx) {
        return ctx.GetRootElements(E_Section.DataStructures).SingleOrDefault(el => el.Name.LocalName == DataStructureName);
    }

    /// <summary>
    /// 型として指定されたオブジェクトを返します。
    /// </summary>
    internal ICreatablePresentationLayerStructure CreateStructure(RootAggregate dataStructure) {
        return DataStructures.ObjectKind.Create(ObjectKind, dataStructure);
    }
}
