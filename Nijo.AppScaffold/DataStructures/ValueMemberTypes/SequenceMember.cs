using Nijo.CodeGenerating;
using Nijo.SchemaParsing;
using Nijo.Util.DotnetEx;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Nijo.DataStructures.IsStored;
using Nijo.DataStructures.IsQueryable;
using Nijo.DataStructures.Aggregates;

namespace Nijo.DataStructures.ValueMemberTypes {
    /// <summary>
    /// シーケンス。RDBMS登録時にデータベース側で採番処理がなされる整数型。
    /// C# の型だけが異なるシーケンスは、このクラスを継承して定義する（<see cref="SequenceLongMember"/>）。
    /// </summary>
    internal class SequenceMember : IValueMemberType {
        /// <summary>C# の整数型の名前</summary>
        protected virtual string CsTypeName => "int";
        protected virtual string TypePhysicalName => "Sequence";
        protected virtual string SchemaTypeName => "sequence";
        protected virtual string DisplayName => "シーケンス型";
        protected virtual string RangeDescription => "32ビット整数（最大値は約21億）";

        string IValueMemberType.TypePhysicalName => TypePhysicalName;
        string IValueMemberType.SchemaTypeName => SchemaTypeName;
        string IValueMemberType.CsDomainTypeName => CsTypeName;
        string IValueMemberType.CsPrimitiveTypeName => CsTypeName;
        string IValueMemberType.TsTypeName => "string";
        string IValueMemberType.DisplayName => DisplayName;

        string IValueMemberType.RenderSpecificationMarkdown() {
            return $$"""
                自動採番される整数値を格納する型です。値の範囲は{{RangeDescription}}です。
                データベース側で自動的に連番が付与されます。
                主キーや管理番号など、一意性が必要な数値データに適しています。
                検索時の挙動は範囲検索（以上・以下）が可能です。
                """;
        }

        void IValueMemberType.Validate(XElement element, SchemaParseContext context, Action<XElement, string> addError) {
            // シーケンス名は、DB に保存するデータ構造で、DB に採番させるために使う。
            // 検索結果のデータ構造など、DB に保存しないデータ構造では採番しないので、シーケンス名は指定しなくてよい（指定もできない）。
            // そのため、この項目が属するデータ構造（スキーマ定義の直下の要素）が DB に保存するものかどうかを見る
            var root = element.AncestorsAndSelf().Last(el => el.Parent?.Parent != null);
            if (root.Attribute(IsStoredOption.ATTRIBUTE_NAME)?.Value != "True") return;

            var sequenceName = element.Attribute(SequenceNameOption.ATTRIBUTE_NAME);
            if (sequenceName is null || string.IsNullOrWhiteSpace(sequenceName.Value)) {
                addError(element, "シーケンス名が指定されていません。");
            }
        }

        ValueMemberSearchBehavior? IValueMemberType.SearchBehavior => new() {
            FilterCsTypeName = $"{FromTo.CS_CLASS_NAME}<{CsTypeName}?>",
            FilterTsTypeName = "{ from?: string | null; to?: string | null }",
            RenderTsNewObjectFunctionValue = () => "{ from: '', to: '' }",
            RenderFiltering = ctx => RangeSearchRenderer.RenderRangeSearchFiltering(ctx),
        };


        void IValueMemberType.RegisterDependencies(CodeRenderingContext ctx) {
            // この型のシーケンスが1個以上定義されている場合、シーケンス採番の構文をユーザーに定義させる。
            // 定義させるメソッドの引数の型は C# の型ごとに異なる。is で判定すると派生クラスの項目も該当してしまうので、型が完全に一致する項目だけを数える
            var hasSequence = ctx.Schema
                .GetDataStructures()
                .Where(root => root.IsStored)
                .SelectMany(root => root.EnumerateThisAndDescendants())
                .SelectMany(agg => agg.GetMembers())
                .Any(member => member is ValueMember vm && vm.Type.GetType() == GetType());
            if (hasSequence) {
                ctx.Use<DbContextClass>().AddAdditionalMethod(
                    $$"""
                    /// <summary>
                    /// EFCoreのモデル定義処理で呼ばれます。
                    /// シーケンス作成定義、採番構文定義をしてください。
                    /// <code>
                    /// // SQL Server の場合
                    /// modelBuilder.HasSequence<{{CsTypeName}}>(sequenceName).StartsAt(1).IncrementsBy(1);
                    /// property.HasDefaultValueSql($"NEXT VALUE FOR {sequenceName}");
                    ///
                    /// // Oracle の場合
                    /// modelBuilder.HasSequence<{{CsTypeName}}>(sequenceName).StartsAt(1).IncrementsBy(1);
                    /// property.HasDefaultValueSql($"NEXTVAL('{sequenceName}')");
                    ///
                    /// // SQLite の場合（SQLiteにはシーケンスがないため、AUTO_INCREMENTを使用）
                    /// property.HasAnnotation("Sqlite:Autoincrement", true);
                    /// </code>
                    /// </summary>
                    protected abstract void {{CONFIGURE_MEMBER}}(
                        Microsoft.EntityFrameworkCore.ModelBuilder modelBuilder,
                        Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder entity,
                        Microsoft.EntityFrameworkCore.Metadata.Builders.PropertyBuilder<{{CsTypeName}}?> property,
                        string sequenceName);
                    """);
            }
        }
        void IValueMemberType.RenderStaticSources(CodeRenderingContext ctx) {
            // 特になし
        }

        string IValueMemberType.RenderCreateDummyDataValueBody(CodeRenderingContext ctx) {
            return $$"""
                return member.IsKey
                    ? context.GetNextSequence()
                    : context.Random.Next(0, 1000);
                """;
        }

        #region 採番処理
        /// <summary>
        /// <see cref="DbContextClass"/> で使用するメソッド名。
        /// 具体的なシーケンス設定方法はRDBMSにより異なるため、自動生成はせずにユーザーに定義させる。
        /// </summary>
        internal const string CONFIGURE_MEMBER = "ConfigureSequenceMember";
        #endregion 採番処理
    }

    /// <summary>
    /// 64ビット整数のシーケンス。32ビット整数（最大値は約21億）では足りないほど件数が増えうるデータ（処理の履歴など）に使う。
    /// </summary>
    internal class SequenceLongMember : SequenceMember {
        protected override string CsTypeName => "long";
        protected override string TypePhysicalName => "SequenceLong";
        protected override string SchemaTypeName => "sequence-long";
        protected override string DisplayName => "シーケンス型（64ビット）";
        protected override string RangeDescription => "64ビット整数（最大値は約922京）";
    }
}
