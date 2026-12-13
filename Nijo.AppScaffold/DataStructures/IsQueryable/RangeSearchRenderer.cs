using Nijo.CodeGenerating;
using Nijo.Util.DotnetEx;
using System;
using System.Linq;
using Nijo.DataStructures.ValueMemberTypes;

namespace Nijo.DataStructures.IsQueryable {
    /// <summary>
    /// 範囲検索のレンダリングを共通化するユーティリティクラス
    /// </summary>
    public static class RangeSearchRenderer {
        /// <summary>
        /// 範囲検索のレンダリングを行う
        /// </summary>
        /// <param name="ctx">フィルタリングのレンダリングコンテキスト</param>
        /// <param name="includeWholeMinuteOfTo">
        /// 範囲の終わりに指定した分の終わりまでを含めるかどうか。日付時刻に使う。
        /// 画面からは分までしか指定できないが、保存されている日時は秒をもつため、終わりの次の分の始まり「未満」で比べる。
        /// </param>
        /// <returns>レンダリングされたC#コード</returns>
        public static string RenderRangeSearchFiltering(FilterStatementRenderingContext ctx, bool includeWholeMinuteOfTo = false) {
            var query = ctx.Query.Root.Name;
            var cast = ctx.SearchCondition.Metadata.Type.RenderCastToPrimitiveType();

            var fullpathNullable = ctx.SearchCondition.GetJoinedPathFromInstance(E_CsTs.CSharp, "?.");
            var fullpathNotNull = ctx.SearchCondition.GetJoinedPathFromInstance(E_CsTs.CSharp, ".");

            var toOperator = includeWholeMinuteOfTo ? "<" : "<=";
            var fromToCondition = ctx.RenderQueryCondition(target => RenderComparison(target, ">=", "from") + " && " + RenderComparison(target, toOperator, "to"));
            var fromCondition = ctx.RenderQueryCondition(target => RenderComparison(target, ">=", "from"));
            var toCondition = ctx.RenderQueryCondition(target => RenderComparison(target, toOperator, "to"));
            var toDeclaration = includeWholeMinuteOfTo
                ? $$"""
                    // 指定した分の終わりまで含めるよう、次の分の始まり「未満」で比べる
                    var toValue = {{fullpathNotNull}}!.To!.Value;
                    var to = new DateTime(toValue.Year, toValue.Month, toValue.Day, toValue.Hour, toValue.Minute, 0).AddMinutes(1);
                    """
                : $"var to = {cast}{fullpathNotNull}!.To;";

            return $$"""
                if ({{fullpathNullable}}?.From != null && {{fullpathNullable}}?.To != null) {
                    var from = {{cast}}{{fullpathNotNull}}!.From;
                    {{WithIndent(toDeclaration)}}
                    {{query}} = {{query}}.Where(x => {{fromToCondition}});
                } else if ({{fullpathNullable}}?.From != null) {
                    var from = {{cast}}{{fullpathNotNull}}!.From;
                    {{query}} = {{query}}.Where(x => {{fromCondition}});
                } else if ({{fullpathNullable}}?.To != null) {
                    {{WithIndent(toDeclaration)}}
                    {{query}} = {{query}}.Where(x => {{toCondition}});
                }
                """;

            string RenderComparison(string target, string op, string value) {
                if (ctx.Query.Metadata.Type.CsPrimitiveTypeName == "string") {
                    return $"string.Compare({target}, {value}) {op} 0";
                }

                return $"{target} {op} {value}";
            }
        }
    }
}
