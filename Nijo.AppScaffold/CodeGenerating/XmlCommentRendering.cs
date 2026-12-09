using Nijo.SchemaParsing;
using Nijo.Util.DotnetEx;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using System.Xml.XPath;
using System;

namespace Nijo.CodeGenerating;

/// <summary>
/// nijo.xml のXML要素の直前に書かれたコメントを、生成されるソースコード上のコメントとしてレンダリングする。
/// </summary>
internal static class XmlCommentRendering {
    /// <summary>
    /// このXElementの直前にXCommentがあればそのテキストを返し、なければ空文字列を返します。
    /// 改行コードは \r\n または \n に置き換えられます。
    /// バックスラッシュとクォート文字は適切にエスケープされます。
    /// </summary>
    internal static string GetCommentSingleLine(this XElement xElement, E_CsTs csts) {
        var rawText = xElement.PreviousNode is XComment comment ? comment.Value.Trim() : string.Empty;

        // バックスラッシュとダブルクォートをエスケープ
        var escaped = csts == E_CsTs.CSharp
            ? rawText.Replace("\\", "\\\\").Replace("\"", "\\\"")
            : rawText.Replace("\\", "\\\\").Replace("'", "\\'");

        // 改行コードを置き換え
        var lineEndingReplaced = csts == E_CsTs.CSharp
            ? escaped.ReplaceLineEndings("\\r\\n")
            : escaped.ReplaceLineEndings("\\n");

        return lineEndingReplaced;
    }
    /// <summary>
    /// C#用のXMLコメントまたはTypeScript用のJSDocコメントを生成します。
    /// 値、DisplayName、コメントの順に、それぞれを段落として並べます。
    /// 値は、IDE 上でシンボルにマウスカーソルを当てたときに見えるように、渡された場合に含まれます。
    /// DisplayName は、物理名と異なる場合に含まれます。
    /// 含めるものが何も無い場合、XMLコメントやJsDocの開始終了のタグや記号すらも生成されません。
    /// </summary>
    /// <param name="value">定数の値やテンプレート文字列など、コメントに含める値。改行を含まない前提。</param>
    internal static string RenderXmlCommentOrJsDoc(this XElement xElement, E_CsTs csts, string? value = null) {
        var physicalName = xElement.Name.LocalName;
        var displayName = xElement.GetDisplayName();

        var rawComment = xElement.PreviousNode is XComment comment ? comment.Value.Trim() : string.Empty;
        var commentLines = rawComment
            .ReplaceLineEndings(Environment.NewLine)
            .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        var paragraphs = new List<string[]>();
        if (value != null) {
            paragraphs.Add([value == string.Empty
                ? EMPTY_VALUE
                : csts == E_CsTs.CSharp ? $"<c>{EscapeXml(value)}</c>" : ToMarkdownCodeSpan(value)]);
        }
        if (physicalName != displayName) paragraphs.Add([displayName]);
        if (commentLines.Length > 0) paragraphs.Add(commentLines);

        // レンダリングされるべき情報が一切無い場合
        if (paragraphs.Count == 0) {
            return SKIP_MARKER;
        }

        if (csts == E_CsTs.CSharp) {
            // 2つ目以降の段落は para タグで囲む
            return $$"""
                /// <summary>
                {{paragraphs.SelectTextTemplate((lines, i) => $$"""
                {{If(i > 0, () => $$"""
                /// <para>
                """)}}
                {{lines.SelectTextTemplate(line => $$"""
                /// {{line}}
                """)}}
                {{If(i > 0, () => $$"""
                /// </para>
                """)}}
                """)}}
                /// </summary>
                """;

        } else {
            // 段落の間は空行で区切る
            return $$"""
                /**
                {{paragraphs.SelectTextTemplate((lines, i) => $$"""
                {{If(i > 0, () => $$"""
                 *
                """)}}
                {{lines.SelectTextTemplate(line => $$"""
                 * {{line}}
                """)}}
                """)}}
                 */
                """;
        }
    }

    /// <summary>値が空文字列のときに、値の代わりに表示する文言。空のインラインコードは表示が崩れるため</summary>
    private const string EMPTY_VALUE = "（空文字列）";

    private static string EscapeXml(string text) {
        return text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
    }

    /// <summary>
    /// JSDoc の中にインラインコードとして置ける形にします。
    /// 値の中のバッククォートより長いバッククォートで囲み、値の中の "*/" でコメントが終わらないようにする。
    /// </summary>
    private static string ToMarkdownCodeSpan(string text) {
        var longestBackquotes = Regex.Matches(text, "`+").Select(m => m.Length).DefaultIfEmpty(0).Max();
        var fence = new string('`', longestBackquotes + 1);
        var padding = text.StartsWith('`') || text.EndsWith('`') ? " " : "";
        return $"{fence}{padding}{text.Replace("*/", "*\\/")}{padding}{fence}";
    }
}
