using Nijo.CodeGenerating;
using Nijo.SchemaParsing;
using Nijo.Util.DotnetEx;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Nijo.DataStructures.IsQueryable;

namespace Nijo.DataStructures.ValueMemberTypes;

/// <summary>
/// 整数型。
/// C# の型だけが異なる整数型は、このクラスを継承して定義する（<see cref="LongMember"/>）。
/// </summary>
internal class IntMember : IValueMemberType {
    /// <summary>C# の整数型の名前</summary>
    protected virtual string CsTypeName => "int";
    protected virtual string TypePhysicalName => "Integer";
    protected virtual string SchemaTypeName => "int";
    protected virtual string DisplayName => "整数型";
    protected virtual string RangeDescription => "32ビット整数（最大値は約21億）";

    string IValueMemberType.TypePhysicalName => TypePhysicalName;
    string IValueMemberType.SchemaTypeName => SchemaTypeName;
    string IValueMemberType.CsDomainTypeName => CsTypeName;
    string IValueMemberType.CsPrimitiveTypeName => CsTypeName;
    string IValueMemberType.TsTypeName => "string";
    string IValueMemberType.DisplayName => DisplayName;

    string IValueMemberType.RenderSpecificationMarkdown() {
        return $$"""
            整数値を格納する型です。値の範囲は{{RangeDescription}}です。
            数量、回数、順序番号などの数値データに適しています。
            検索時の挙動は範囲検索（以上・以下）が可能です。
            """;
    }

    void IValueMemberType.Validate(XElement element, SchemaParseContext context, Action<XElement, string> addError) {
        // 整数型の検証
        // 必要に応じて最小値や最大値の制約を検証するコードをここに追加できます
    }

    ValueMemberSearchBehavior? IValueMemberType.SearchBehavior => new() {
        FilterCsTypeName = $"{FromTo.CS_CLASS_NAME}<{CsTypeName}?>",
        FilterTsTypeName = "{ from?: string | null; to?: string | null }",
        RenderTsNewObjectFunctionValue = () => "{ from: '', to: '' }",
        RenderFiltering = ctx => RangeSearchRenderer.RenderRangeSearchFiltering(ctx),
    };

    void IValueMemberType.RegisterDependencies(CodeRenderingContext ctx) {
        // 特になし
    }

    string IValueMemberType.RenderCreateDummyDataValueBody(CodeRenderingContext ctx) => RenderCreateDummyDataValueBody();
    protected virtual string RenderCreateDummyDataValueBody() {
        return $$"""
            if (member.TotalDigit is int totalDigits && totalDigits > 0) {
                var max = 1;
                for (var i = 0; i < totalDigits && max <= int.MaxValue / 10; i++) {
                    max *= 10;
                }
                if (max <= 1) max = int.MaxValue;
                max -= 1;
                return member.IsKey
                    ? (int)(context.GetNextSequence() % (max + 1))
                    : context.Random.Next(0, max + 1);
            }

            return member.IsKey
                ? context.GetNextSequence()
                : context.Random.Next(0, 1000);
            """;
    }

    void IValueMemberType.RenderStaticSources(CodeRenderingContext ctx) {
        // 特になし
    }
}

/// <summary>
/// 64ビットの整数型。32ビット整数（最大値は約21億）に収まらない値に使う。
/// </summary>
internal class LongMember : IntMember {
    protected override string CsTypeName => "long";
    protected override string TypePhysicalName => "Long";
    protected override string SchemaTypeName => "long";
    protected override string DisplayName => "整数型（64ビット）";
    protected override string RangeDescription => "64ビット整数（最大値は約922京）";

    protected override string RenderCreateDummyDataValueBody() {
        // 生成するダミーデータの値は、項目の C# の型に合わせて long にする
        return $$"""
            if (member.TotalDigit is int totalDigits && totalDigits > 0) {
                var max = 1L;
                for (var i = 0; i < totalDigits && max <= long.MaxValue / 10; i++) {
                    max *= 10;
                }
                if (max <= 1) max = long.MaxValue;
                max -= 1;
                return member.IsKey
                    ? (long)context.GetNextSequence() % (max + 1)
                    : context.Random.NextInt64(0, max + 1);
            }

            return member.IsKey
                ? (long)context.GetNextSequence()
                : context.Random.NextInt64(0, 1000);
            """;
    }
}
