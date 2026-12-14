using Nijo.CodeGenerating;
using Nijo.SchemaParsing;
using Nijo.Parts.JavaScript;
using Nijo.Util.DotnetEx;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Nijo.Commands;
using Nijo.DataStructures.IsQueryable;
using Nijo.DataStructures.Structure;
using Nijo.DataStructures.Aggregates;
using Nijo.DataStructures;

namespace Nijo.Parts.Common {
    /// <summary>
    /// カスタマイズ用のマッピングモジュール。
    /// JavaScript向けに、画面から検索するデータ構造やコマンドの種類を表す文字列をキーにしてそれと対応するオブジェクトや関数を返すマッピング定義。
    /// 特定のセクションや属性にしか関係しない対応表のモジュールは、その持ち主のフォルダの partial クラスでレンダリングする。
    /// </summary>
    internal partial class CommandQueryMappings : ISharedSourceFile<CodeRenderingContext> {

        /// <summary>
        /// JavaScript用: DBに保存するデータ構造の型名のリテラル型
        /// </summary>
        internal const string STORED_DATA_STRUCTURE_NAME = "StoredDataStructureName";
        /// <summary>
        /// JavaScript用: 画面から検索するデータ構造の型名のリテラル型
        /// </summary>
        internal const string QUERYABLE_DATA_STRUCTURE_NAME = "QueryableDataStructureName";
        /// <summary>
        /// JavaScript用: 画面から検索するデータ構造のルート集約, Child, Children の集約名。
        /// 子孫集約の名前はルート集約からのスラッシュ区切り。
        /// </summary>
        internal const string QUERYABLE_AGGREGATE_NAME = "QueryableAggregateName";
        /// <summary>
        /// JavaScript用: ほかの集約から参照されている、画面から検索するデータ構造の型名のリテラル型
        /// </summary>
        internal const string REFERED_QUERYABLE_DATA_STRUCTURE_NAME = "ReferedQueryableDataStructureName";
        /// <summary>
        /// JavaScript用: コマンドの型名のリテラル型
        /// </summary>
        internal const string COMMAND_NAME = "CommandName";
        /// <summary>
        /// JavaScript用: 構造体の型名のリテラル型
        /// </summary>
        internal const string STRUCTURE_NAME = "StructureName";

        private readonly Lock _lock = new();
        private readonly List<RootAggregate> _queryableDataStructures = [];
        private readonly List<CommandRoot> _commands = [];
        private readonly List<RootAggregate> _storedDataStructures = [];
        private readonly List<RootAggregate> _structures = [];

        void ISharedSourceFile<CodeRenderingContext>.RegisterDependencies(CodeRenderingContext ctx) {
            // ディープイコールのオプション型に依存しているので
            ctx.Use<DeepEqualFunction.OptionType>();

            var indexTs = ctx.Use<IndexTs>()
                .AddModule(TS_MODEL_TYPES)
                .AddModule(TS_DEEP_EQUAL_FUNCTION);
            foreach (var (fileName, alias) in TsNamespaceModules) {
                indexTs.AddNamespaceModule(fileName, alias);
            }
        }

        void ISharedSourceFile<CodeRenderingContext>.Render(CodeRenderingContext ctx) {
            ctx.ReactProject(dir => {
                foreach (var sourceFile in RenderTypeScript(ctx)) {
                    dir.Generate(sourceFile);
                }
            });
        }

        /// <summary>
        /// TypeScript側で、このクラスが生成するモジュールのうち "import * as" で読み込んで再エクスポートされるものの、ファイル名（拡張子なし）と別名の一覧。
        /// </summary>
        private static IReadOnlyDictionary<string, string> TsNamespaceModules { get; } = new Dictionary<string, string> {
            [TS_EDIT_DTO] = "EditDto",
            [TS_DTO] = "Dto",
            [TS_SEARCH_CONDITION] = "SearchCondition",
            [TS_COMMAND_PARAM] = "CommandParam",
            [TS_COMMAND_RETURN_VALUE] = "CommandReturnValue",
            [TS_STRUCTURE_DTO] = "StructureDto",
            [TS_STRUCTURE_EDIT_DTO] = "StructureEditDto",
        };
        private const string TS_MODEL_TYPES = "model-types";
        private const string TS_EDIT_DTO = "edit-dto";
        private const string TS_DTO = "dto";
        private const string TS_SEARCH_CONDITION = "search-condition";
        private const string TS_COMMAND_PARAM = "command-param";
        private const string TS_COMMAND_RETURN_VALUE = "command-return-value";
        private const string TS_STRUCTURE_DTO = "structure-model-dto";
        private const string TS_STRUCTURE_EDIT_DTO = "structure-model-edit-dto";
        private const string TS_DEEP_EQUAL_FUNCTION = "deep-equal-function";

        /// <summary>
        /// Data,Command,Queryの種類の一覧が定義されるモジュールを、自動生成ディレクトリ直下のモジュールから読み込むimport文をレンダリングします。
        /// </summary>
        internal static string RenderTsModelTypesImport(params string[] modules) {
            return $"import type {{ {modules.Join(", ")} }} from \"./{TS_MODEL_TYPES}\"";
        }

        /// <summary>
        /// メタデータの対応表の値の型
        /// </summary>
        private const string TS_METADATA_TABLE = $"Util.{AggregateMetadata.NAMESPACE}.{AggregateMetadata.TYPE_TABLE}";

        /// <summary>
        /// 集約ごとのモジュールのimport文
        /// </summary>
        private static string RenderImports(IEnumerable<AggregateBase> aggregates, bool typeOnly) {
            return aggregates
                .Select(agg => new TypeScriptSectionRootModule(agg.GetRoot()))
                .DistinctBy(module => module.ImportAlias)
                .OrderBy(module => module.ImportAlias, StringComparer.Ordinal)
                .SelectTextTemplate(module => module.RenderImportFromRoot(typeOnly));
        }
        /// <summary>
        /// 集約ごとのモジュールのシンボルを、そのモジュールの別名で修飾した名前
        /// </summary>
        private static string Q(AggregateBase aggregate, string exportName) {
            return new TypeScriptSectionRootModule(aggregate.GetRoot()).Qualify(exportName);
        }

        private IEnumerable<SourceFile> RenderTypeScript(CodeRenderingContext ctx) {
            var targets = new RenderingTargets(ctx, _storedDataStructures, _queryableDataStructures, _commands, _structures);

            // Data,Command,Queryの種類の一覧
            yield return new SourceFile {
                FileName = $"{TS_MODEL_TYPES}.ts",
                Contents = $$"""
                    /** DBに保存するデータ構造の種類の一覧。ルート集約のみ。 */
                    export type {{STORED_DATA_STRUCTURE_NAME}}
                    {{If(targets.StoredDataStructures.Length == 0, () => $$"""
                      = never
                    """).Else(() => $$"""
                    {{targets.StoredDataStructures.SelectTextTemplate((agg, i) => $$"""
                      {{(i == 0 ? "=" : "|")}} '{{agg.PhysicalName}}'
                    """)}}
                    """)}}

                    /** 画面から検索するデータ構造の種類の一覧。ルート集約のみ。 */
                    export type {{QUERYABLE_DATA_STRUCTURE_NAME}}
                    {{If(targets.QueryableDataStructures.Length == 0, () => $$"""
                      = never
                    """).Else(() => $$"""
                    {{targets.QueryableDataStructures.SelectTextTemplate((agg, i) => $$"""
                      {{(i == 0 ? "=" : "|")}} '{{agg.PhysicalName}}'
                    """)}}
                    """)}}

                    /** 画面から検索するデータ構造のルート集約, Child, Children の集約名。 */
                    export type {{QUERYABLE_AGGREGATE_NAME}}
                    {{If(targets.QueryableAggregates.Length == 0, () => $$"""
                      = never
                    """).Else(() => $$"""
                    {{targets.QueryableAggregates.SelectTextTemplate((agg, i) => $$"""
                      {{(i == 0 ? "=" : "|")}} '{{agg.EnumerateThisAndAncestors().Select(x => x.PhysicalName).Join("/")}}'
                    """)}}
                    """)}}

                    /** ほかの集約から参照されている、画面から検索するデータ構造の種類の一覧 */
                    export type {{REFERED_QUERYABLE_DATA_STRUCTURE_NAME}}
                    {{If(targets.ReferedRefEntries.Length > 0, () => $$"""
                    {{targets.ReferedRefEntries.OrderBy(x => x.CsClassName, StringComparer.Ordinal).SelectTextTemplate((refEntry, i) => $$"""
                      {{(i == 0 ? "=" : "|")}} '{{refEntry.Aggregate.RefEntryName}}'
                    """)}}
                    """).Else(() => $$"""
                      = never
                    """)}}

                    /** コマンドの種類の一覧 */
                    export type {{COMMAND_NAME}}
                    {{If(targets.Commands.Length == 0, () => $$"""
                      = never
                    """).Else(() => $$"""
                    {{targets.Commands.SelectTextTemplate((agg, i) => $$"""
                      {{(i == 0 ? "=" : "|")}} '{{agg.PhysicalName}}'
                    """)}}
                    """)}}

                    /** 構造体の種類の一覧 */
                    export type {{STRUCTURE_NAME}}
                    {{If(targets.Structures.Length == 0, () => $$"""
                      = never
                    """).Else(() => $$"""
                    {{targets.Structures.SelectTextTemplate((agg, i) => $$"""
                      {{(i == 0 ? "=" : "|")}} '{{agg.PhysicalName}}'
                    """)}}
                    """)}}

                    /** DBに保存するデータ構造の種類の一覧を文字列として返します。 */
                    export function getStoredDataStructureNameList(): {{STORED_DATA_STRUCTURE_NAME}}[] {
                      return [
                    {{targets.StoredDataStructures.SelectTextTemplate(agg => $$"""
                        '{{agg.PhysicalName}}',
                    """)}}
                      ]
                    }

                    /** 画面から検索するデータ構造の種類の一覧を文字列として返します。 */
                    export function getQueryableDataStructureNameList(): {{QUERYABLE_DATA_STRUCTURE_NAME}}[] {
                      return [
                    {{targets.QueryableDataStructures.SelectTextTemplate(agg => $$"""
                        '{{agg.PhysicalName}}',
                    """)}}
                      ]
                    }

                    /** コマンドの種類の一覧を文字列として返します。 */
                    export function getCommandNameList(): {{COMMAND_NAME}}[] {
                      return [
                    {{targets.Commands.SelectTextTemplate(agg => $$"""
                        '{{agg.PhysicalName}}',
                    """)}}
                      ]
                    }

                    /** 構造体の種類の一覧を文字列として返します。 */
                    export function getStructureNameList(): {{STRUCTURE_NAME}}[] {
                      return [
                    {{targets.Structures.SelectTextTemplate(agg => $$"""
                        '{{agg.PhysicalName}}',
                    """)}}
                      ]
                    }

                    /** 一覧検索処理のパラメータ指定でメンバー名の後ろにこの文字列をつけるとサーバー側処理でソートしてくれる */
                    export type ASC_SUFFIX = '{{SearchCondition.ASC_SUFFIX}}'
                    /** 一覧検索処理のパラメータ指定でメンバー名の後ろにこの文字列をつけるとサーバー側処理でソートしてくれる */
                    export type DESC_SUFFIX = '{{SearchCondition.DESC_SUFFIX}}'
                    """,
            };

            foreach (var sourceFile in RenderQueryableDataStructureModules(targets)) yield return sourceFile;
            foreach (var sourceFile in RenderCommandModules(targets)) yield return sourceFile;
            foreach (var sourceFile in RenderStructureModules(targets)) yield return sourceFile;

            // ディープイコール関数
            yield return new SourceFile {
                FileName = $"{TS_DEEP_EQUAL_FUNCTION}.ts",
                Contents = $$"""
                    import type * as Util from "./index"
                    {{RenderTsModelTypesImport(QUERYABLE_DATA_STRUCTURE_NAME, STRUCTURE_NAME)}}
                    import type * as {{TsNamespaceModules[TS_EDIT_DTO]}} from "./{{TS_EDIT_DTO}}"
                    import type * as {{TsNamespaceModules[TS_STRUCTURE_EDIT_DTO]}} from "./{{TS_STRUCTURE_EDIT_DTO}}"
                    {{RenderImports(targets.QueryableDataStructures.Concat(targets.Structures), false)}}

                    {{DeepEqualFunction.JSDOC}}
                    export const deepEqualFunction: {
                      [K in {{QUERYABLE_DATA_STRUCTURE_NAME}} | {{STRUCTURE_NAME}}]: (
                        left: K extends {{QUERYABLE_DATA_STRUCTURE_NAME}}
                          ? {{TsNamespaceModules[TS_EDIT_DTO]}}.TypeMap[K]
                          : K extends {{STRUCTURE_NAME}}
                          ? {{TsNamespaceModules[TS_STRUCTURE_EDIT_DTO]}}.TypeMap[K]
                          : never,
                        right: K extends {{QUERYABLE_DATA_STRUCTURE_NAME}}
                          ? {{TsNamespaceModules[TS_EDIT_DTO]}}.TypeMap[K]
                          : K extends {{STRUCTURE_NAME}}
                          ? {{TsNamespaceModules[TS_STRUCTURE_EDIT_DTO]}}.TypeMap[K]
                          : never,
                        option?: Util.{{DeepEqualFunction.OptionType.TYPENAME}}
                      ) => boolean
                    } = {
                    {{targets.QueryableDataStructures.SelectTextTemplate(agg => $$"""
                      '{{agg.PhysicalName}}': {{Q(agg, new DeepEqualFunction(new QueryableEditDto(agg)).FunctionName)}},
                    """)}}
                    {{targets.Structures.SelectTextTemplate(agg => $$"""
                      '{{agg.PhysicalName}}': {{Q(agg, new DeepEqualFunction(new StructureEditDto(agg)).FunctionName)}},
                    """)}}
                    }
                    """,
            };
        }

        /// <summary>
        /// 対応表に載せるルート集約などを、データの流れの順に並べたもの
        /// </summary>
        private sealed class RenderingTargets {
            internal RenderingTargets(CodeRenderingContext ctx, IEnumerable<RootAggregate> storedDataStructures, IEnumerable<RootAggregate> queryableDataStructures, IEnumerable<CommandRoot> commands, IEnumerable<RootAggregate> structures) {
                StoredDataStructures = storedDataStructures.OrderByDataFlow(ctx.Schema).ToArray();
                QueryableDataStructures = queryableDataStructures.OrderByDataFlow(ctx.Schema).ToArray();
                Commands = commands.OrderByDataFlow(ctx.Schema).ToArray();
                Structures = structures.OrderByDataFlow(ctx.Schema).ToArray();

                QueryableAggregates = QueryableDataStructures
                    .SelectMany(x => x.EnumerateThisAndDescendants())
                    .OrderBy(x => x.GetRoot().GetIndexOfDataFlow(ctx.Schema))
                    .ThenBy(x => x.GetOrderInTree())
                    .ToArray();
                ReferedRefEntries = QueryableDataStructures
                    .SelectMany(rootAggregate => QueryableDto.GetReferedMembersRecursively(rootAggregate).Entries)
                    .ToArray();
            }

            /// <summary>DBに保存するデータ構造</summary>
            internal RootAggregate[] StoredDataStructures { get; }
            /// <summary>画面から検索するデータ構造</summary>
            internal RootAggregate[] QueryableDataStructures { get; }
            /// <summary>コマンド</summary>
            internal CommandRoot[] Commands { get; }
            /// <summary>構造体</summary>
            internal RootAggregate[] Structures { get; }
            /// <summary>画面から検索するデータ構造のルート集約だけでなくツリー全部</summary>
            internal AggregateBase[] QueryableAggregates { get; }
            /// <summary>DTO 関連モジュールは、ほかの集約またはコマンドから参照されているもののみ使用可能</summary>
            internal QueryableDto.Entry[] ReferedRefEntries { get; }
        }
        internal CommandQueryMappings AddQueryableDataStructure(RootAggregate rootAggregate) {
            lock (_lock) {
                _queryableDataStructures.Add(rootAggregate);
                return this;
            }
        }
        internal CommandQueryMappings AddCommand(CommandRoot rootAggregate) {
            lock (_lock) {
                _commands.Add(rootAggregate);
                return this;
            }
        }
        internal CommandQueryMappings AddStoredDataStructure(RootAggregate rootAggregate) {
            lock (_lock) {
                _storedDataStructures.Add(rootAggregate);
                return this;
            }
        }
        internal CommandQueryMappings AddStructure(RootAggregate rootAggregate) {
            lock (_lock) {
                _structures.Add(rootAggregate);
                return this;
            }
        }
    }
}
