using Nijo.SchemaParsing;
using System.Linq;

namespace Nijo.DataStructures.Members;

/// <summary>
/// 構造体から外部参照するときに、参照先から生成されるオブジェクトのうちどれをメンバーの型にするかを指定する属性。
/// 参照先が構造体でも画面から検索するデータ構造でも指定が必須（理由は <see cref="ObjectKind"/> を参照）。
/// </summary>
internal sealed class RefToObjectOption : NodeOption {
    internal const string ATTRIBUTE_NAME = "RefToObject";

    public override string AttributeName => ATTRIBUTE_NAME;
    public override string DisplayName => "参照先オブジェクト";
    public override E_NodeOptionType Type => E_NodeOptionType.EnumSelect;
    public override string[]? TypeEnumValues => ObjectKind.AvailableForRefTo.ToArray();
    public override string HelpText => $$"""
        構造体（IsStored 属性も IsQueryable 属性も指定されていないデータ構造）から外部参照するときに、
        参照先から生成されるオブジェクトのうちどれをこのメンバーの型にするかを指定します。必須です。
        - {{ObjectKind.DTO}}: 編集用の状態を持たない、データだけのオブジェクト。既存データを選んで指すだけのときや、画面以外での受け渡しに使います。
        - {{ObjectKind.EDIT_DTO}}: 画面で編集するための状態を持つオブジェクト。一括編集のように、参照先のデータそのものを画面で編集するときに使います。
        """;

    public override bool IsAvailable(NodeOptionTarget target) {
        return target.IsStructure && target.NodeType == E_NodeType.Ref;
    }
}
