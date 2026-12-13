using Nijo.DataStructures;
using Nijo.DataStructures.IsStored;
using Nijo.SchemaParsing;
using System.Linq;

namespace Nijo.Commands;

/// <summary>
/// コマンドの引数または戻り値の型を指定する属性。
/// 値は、データ構造のルート集約名と、そこから生成されるオブジェクトの種類をコロンで区切ったもの。
/// </summary>
internal abstract class CommandTypeSpecificationOption : NodeOption {

    public override E_NodeOptionType Type => E_NodeOptionType.String;

    protected static string RenderHelpTextOfValue() => $$"""
        「データ構造のルート集約名:種類」の形式で指定します。種類は省略できません。
        - 構造体（IsStored 属性も IsQueryable 属性も指定されていないデータ構造）: {{ObjectKind.DTO}}, {{ObjectKind.EDIT_DTO}}
        - IsQueryable 属性が指定されたデータ構造: {{ObjectKind.DTO}}, {{ObjectKind.EDIT_DTO}}, {{ObjectKind.SEARCH_CONDITION}}
        {{ObjectKind.DTO}} は編集用の状態を持たないデータだけのオブジェクト、{{ObjectKind.EDIT_DTO}} は画面で編集するための状態を持つオブジェクトです。
        """;

    public override void Validate(NodeOptionValidateContext ctx) {
        if (!CommandTypeSpecification.TryParse(ctx.Value, out var specification)) {
            ctx.AddError("値が不正です。「データ構造名:種類」の形式で指定してください。");
            return;
        }

        var target = specification.FindDataStructure(ctx.SchemaParseContext);
        if (target == null) {
            ctx.AddError($"データ構造が見つかりません。物理名: {specification.DataStructureName}");
            return;
        }

        var available = ObjectKind.GetAvailableForCommand(target);
        if (available.Count == 0) {
            ctx.AddError($"「{specification.DataStructureName}」からはDB用のコードしか自動生成されないため引数や戻り値に指定できません。"
                + $"{IsStoredOption.ATTRIBUTE_NAME} が指定されていないデータ構造を指定してください。");
        } else if (!available.Contains(specification.ObjectKind)) {
            ctx.AddError($"データ構造「{specification.DataStructureName}」に指定できる種類は {string.Join(", ", available)} です。");
        }
    }
}
