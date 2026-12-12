using Nijo.SchemaParsing;

namespace Nijo.Commands;

/// <summary>
/// コマンドの引数の型を指定する属性
/// </summary>
internal sealed class ParameterOption : CommandTypeSpecificationOption {
    internal const string ATTRIBUTE_NAME = "Parameter";

    public override string AttributeName => ATTRIBUTE_NAME;
    public override string DisplayName => "コマンドの引数の型";
    public override string HelpText => $$"""
        コマンドの引数の型を指定します。
        {{RenderHelpTextOfValue()}}
        指定しなかった場合は引数なしのコマンドとみなされます。
        """;

    public override bool IsAvailable(NodeOptionTarget target) {
        return target.Section == E_Section.Commands && target.NodeType == E_NodeType.RootAggregate;
    }
}
