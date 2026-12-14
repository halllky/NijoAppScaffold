using Nijo.CodeGenerating;
using Nijo.SchemaParsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Nijo.DataStructures.IsQueryable;
using Nijo.DataStructures;

namespace Nijo.DataStructures.ValueMemberTypes {
    /// <summary>
    /// 値メンバーの種類。
    /// 単語型、日付型、整数型、…など
    /// </summary>
    public interface IValueMemberType {
        #region Ui
        /// <summary>
        /// UI上の表示名
        /// </summary>
        string DisplayName { get; }
        /// <summary>
        /// この型の仕様をレンダリングする。ドキュメント用。
        /// 技術的詳細は含めず、この型がアプリケーションのユーザー目線でどのようなものかを記載するに留めること。
        /// また、基本的に見出しを含めず、本文のみの記載とする。やむを得ず見出しを含める場合は `###` 以降を使用すること。
        /// </summary>
        string RenderSpecificationMarkdown();
        #endregion Ui


        #region SchemaParsing
        /// <summary>
        /// XMLスキーマ定義でこの型を指定するときの型名
        /// </summary>
        string SchemaTypeName { get; }

        /// <summary>
        /// スキーマ定義の指定内容の検証を行ないます。
        /// </summary>
        public void Validate(XElement element, SchemaParseContext context, Action<XElement, string> addError);
        #endregion SchemaParsing


        #region CodeGenerating
        /// <summary>
        /// この型の名前がソースコード中に表れるときの物理名
        /// </summary>
        string TypePhysicalName { get; }

        /// <summary>
        /// C#型名（ドメインロジック用）
        /// </summary>
        string CsDomainTypeName { get; }
        /// <summary>
        /// C#型名（EFCoreやJSONとの変換に用いられるプリミティブ型）
        /// </summary>
        string CsPrimitiveTypeName { get; }
        /// <summary>
        /// TypeScript型名
        /// </summary>
        string TsTypeName { get; }

        /// <summary>
        /// 型に由来する生成ソースがある場合はここで登録する
        /// </summary>
        void RegisterDependencies(CodeRenderingContext ctx);
        /// <summary>
        /// 型に由来する生成ソースがある場合はここでレンダリングする
        /// </summary>
        void RenderStaticSources(CodeRenderingContext ctx);

        /// <summary>
        /// 画面から検索するデータ構造での検索時の振る舞い。
        /// パスワードなど検索条件に指定することができない型の場合はこれがnullになる。
        /// </summary>
        ValueMemberSearchBehavior? SearchBehavior { get; }

        /// <summary>
        /// ダミーデータ生成処理の既定の処理をレンダリングします。
        /// <code>return /* 値 */;</code> の式を返してください。
        /// </summary>
        string RenderCreateDummyDataValueBody(CodeRenderingContext ctx);
        #endregion CodeGenerating
    }


    /// <summary>
    /// 画面から検索するデータ構造で検索条件に指定することが可能な <see cref="IValueMemberType"/> について、検索の振る舞い。
    /// </summary>
    public class ValueMemberSearchBehavior {
        /// <summary>
        /// 検索条件のフィルタリングの属性の型（C#）
        /// </summary>
        public required string FilterCsTypeName { get; init; }
        /// <summary>
        /// 検索条件のフィルタリングの属性の型（TypeScript）
        /// </summary>
        public required string FilterTsTypeName { get; init; }
        /// <summary>
        /// 検索条件オブジェクトの新規作成関数でこの型のメンバーがとる空の値。
        /// 検索条件がObjectの場合など、必ずしもundefinedを初期値としてよいわけではないため、型ごとに指定させている。
        /// </summary>
        public required Func<string> RenderTsNewObjectFunctionValue { get; init; }
        /// <summary>
        /// EFCoreを使ったWhere句付加処理のレンダリング
        /// </summary>
        public required Func<FilterStatementRenderingContext, string> RenderFiltering { get; init; }
    }

    /// <summary>
    /// 画面から検索するデータ構造の検索条件による絞り込み処理のレンダリングに渡されるコンテキスト情報
    /// </summary>
    public class FilterStatementRenderingContext {
        /// <summary>
        /// <see cref="SearchResult"/> の変数の情報
        /// </summary>
        public required InstanceValueProperty Query { get; init; }
        /// <summary>
        /// <see cref="SearchCondition.Filter"/> の変数の情報
        /// </summary>
        public required InstanceValueProperty SearchCondition { get; init; }
        /// <inheritdoc cref="CodeGenerating.CodeRenderingContext"/>
        public required CodeRenderingContext CodeRenderingContext { get; init; }

        /// <summary>
        /// 検索結果の値についての条件式を、<c>x =&gt;</c> に続くラムダ式の本体としてレンダリングする。
        /// 値が子配列の中にあるときは、子配列の段ごとに Any を入れ子にして、いずれかの要素が条件を満たすかを判定する。
        /// </summary>
        /// <remarks>
        /// SelectMany で平坦化してから Any をとる書き方は、子配列が3段入れ子になると EF Core が SQL に変換できない（EF Core 10.0.12 で確認）。
        /// Any の入れ子なら、段の数によらず EXISTS の入れ子に変換される。
        /// </remarks>
        /// <param name="renderCondition">検索結果の値を参照する式（例: <c>x.金額</c>、<c>y.数量</c>）を受け取り、条件式を返す関数</param>
        public string RenderQueryCondition(Func<string, string> renderCondition) {
            var opening = new StringBuilder();
            var closing = new StringBuilder();
            var variable = "x";
            var members = new List<string>();
            var depth = 0;

            foreach (var prop in Query.GetPathFromInstance()) {
                members.Add(prop.Metadata.GetPropertyName(E_CsTs.CSharp));

                if (prop.Metadata is IInstanceStructurePropertyMetadata { IsArray: true }) {
                    depth++;
                    var element = depth == 1 ? "y" : $"y{depth}";
                    opening.Append($"{variable}.{string.Join(".", members)}.Any({element} => ");
                    closing.Append(')');
                    variable = element;
                    members.Clear();
                }
            }

            return $"{opening}{renderCondition($"{variable}.{string.Join(".", members)}")}{closing}";
        }
    }
}

namespace Nijo {
    using Nijo.DataStructures.ValueMemberTypes;

    internal static class IValueMemberTypeExtension {

        /// <summary>
        /// (string?) のようなC#のキャスト処理をレンダリングする
        /// </summary>
        internal static string RenderCastToPrimitiveType(this IValueMemberType vmType, bool notNull = false) {
            return vmType.CsDomainTypeName == vmType.CsPrimitiveTypeName
                ? string.Empty
                : $"({vmType.CsPrimitiveTypeName}{(notNull ? "" : "?")})";
        }

        /// <summary>
        /// (XxxxxID?) のようなC#のキャスト処理をレンダリングする
        /// </summary>
        internal static string RenderCastToDomainType(this IValueMemberType vmType, bool notNull = false) {
            return vmType.CsDomainTypeName == vmType.CsPrimitiveTypeName
                ? string.Empty
                : $"({vmType.CsDomainTypeName}{(notNull ? "" : "?")})";
        }
    }
}
