using Nijo.SchemaParsing;

namespace Nijo.Commands;

/// <summary>
/// コマンドの戻り値の型を指定する属性
/// </summary>
internal sealed class ReturnValueOption : CommandTypeSpecificationOption {
    internal const string ATTRIBUTE_NAME = "ReturnValue";

    public override string AttributeName => ATTRIBUTE_NAME;
    public override string DisplayName => "コマンドの戻り値の型";
    public override string HelpText => $$"""
        コマンドの戻り値の型を指定します。
        {{RenderHelpTextOfValue()}}
        指定しなかった場合は戻り値なしのコマンドとみなされます。
        """;

    public override bool IsAvailable(NodeOptionTarget target) {
        return target.Section == E_Section.Commands && target.NodeType == E_NodeType.RootAggregate;
    }
}
