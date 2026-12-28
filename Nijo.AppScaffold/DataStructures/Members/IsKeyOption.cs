using Nijo.DataStructures.IsQueryable;
using Nijo.DataStructures.IsStored;
using Nijo.SchemaParsing;
using System;
using System.Linq;

namespace Nijo.DataStructures.Members;

/// <summary>
/// データ構造のメンバーがその集約のキーであることを表す属性
/// </summary>
internal sealed class IsKeyOption : NodeOption {
    internal const string ATTRIBUTE_NAME = "IsKey";

    public override string AttributeName => ATTRIBUTE_NAME;
    public override string DisplayName => "キー";
    public override E_NodeOptionType Type => E_NodeOptionType.Boolean;
    public override string HelpText => $$"""
        この項目がその集約のキーであることを表します。キーの働きは、データ構造の種類によって異なります。

        - {{IsStoredOption.ATTRIBUTE_NAME}} が指定されたデータ構造: DBの主キーになります。ルート集約とChildrenには指定必須です。
        - {{MapToViewOption.ATTRIBUTE_NAME}} が指定されたデータ構造: ビューの行を特定するキーになります。Child/Childrenがある場合、ルート集約とChildrenには指定必須です。
        - それ以外の、{{IsQueryableOption.ATTRIBUTE_NAME}} のみが指定されたデータ構造: DBの主キーにはなりません。ルート集約にだけ、任意で指定できます。

        {{IsQueryableOption.ATTRIBUTE_NAME}} が指定されたデータ構造では、一覧検索の結果が、指定された並び順の後にルート集約のキーの順で並びます。
        キーを指定しないと、並び順の値が同じ行どうしの順番が決まらず、ページを切り替えたときに同じ行が重複したり、抜けたりする可能性があります。
        検索結果の行を1つに特定できる項目（複数の項目の組み合わせでもよい）がある場合は、その項目に指定してください。
        外部参照の項目に指定する場合は、参照先のデータ構造にもキーが必要です。
        """;

    public override bool IsAvailable(NodeOptionTarget target) {
        return (target.IsStored || target.IsQueryable)
            && (target.NodeType == E_NodeType.ValueMember || target.NodeType == E_NodeType.Ref);
    }

    public override void Validate(NodeOptionValidateContext ctx) {
        var owner = ctx.XElement.Parent;
        if (owner == null) return;

        var ownerType = ctx.SchemaParseContext.GetNodeType(owner);

        // DBに保存するデータ構造の子集約には付与不可
        if (ctx.Target.IsStored && ownerType == E_NodeType.ChildAggregate) {
            ctx.AddError($"{IsStoredOption.ATTRIBUTE_NAME}属性が指定されたデータ構造の子集約にはキーを指定できません。");
        }

        if (!ctx.Target.IsStored && ctx.Target.IsQueryable) {
            var isView = ctx.XElement.GetRootAggregateElement().Attribute(MapToViewOption.ATTRIBUTE_NAME) != null;

            // 子集約には付与不可
            if (ownerType == E_NodeType.ChildAggregate) {
                ctx.AddError($"{IsQueryableOption.ATTRIBUTE_NAME}属性のみが指定されたデータ構造の子集約にはキーを指定できません。");
            }
            // 子配列は、ビューにマッピングされない場合は付与不可。一覧検索の並び順にはルート集約のキーだけを使うので、指定しても効果が無いため
            if (ownerType == E_NodeType.ChildrenAggregate && !isView) {
                ctx.AddError($"{IsQueryableOption.ATTRIBUTE_NAME}属性のみが指定されたデータ構造の子配列には、ビューにマッピングされない場合はキーを指定できません。");
            }
        }
    }
}
