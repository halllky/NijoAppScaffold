using Nijo.CodeGenerating;
using Nijo.DataStructures;
using Nijo.DataStructures.Aggregates;
using Nijo.DataStructures.IsQueryable;
using Nijo.SchemaParsing;
using Nijo.Parts.JavaScript;
using Nijo.Util.DotnetEx;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Nijo.Parts.Common {
    partial class CommandQueryMappings {

        /// <summary>
        /// 画面から検索するデータ構造のメタデータの型
        /// </summary>
        private const string TS_QUERYABLE_DATA_STRUCTURE_METADATA = $$"""{ dto: {{TS_METADATA_TABLE}}, searchCondition: {{TS_METADATA_TABLE}} }""";

        /// <summary>
        /// 画面から検索するデータ構造の種類をキーにした対応表のモジュールをレンダリングします。
        /// </summary>
        private static IEnumerable<SourceFile> RenderQueryableDataStructureModules(RenderingTargets targets) {
            // 編集用DTO
            yield return new SourceFile {
                FileName = $"{TS_EDIT_DTO}.ts",
                Contents = $$"""
                    {{RenderTsModelTypesImport(QUERYABLE_AGGREGATE_NAME)}}
                    {{RenderImports(targets.QueryableDataStructures, false)}}

                    /** 編集用DTO型一覧 */
                    export interface TypeMap {
                    {{targets.QueryableAggregates.SelectTextTemplate(agg => $$"""
                      '{{agg.EnumerateThisAndAncestors().Select(x => x.PhysicalName).Join("/")}}': {{Q(agg, new QueryableEditDto(agg).TsTypeName)}}
                    """)}}
                    }
                    /** 編集用DTO新規作成関数 */
                    export const create: { [K in {{QUERYABLE_AGGREGATE_NAME}}]: (() => TypeMap[K]) } = {
                    {{targets.QueryableAggregates.SelectTextTemplate(agg => $$"""
                      '{{agg.EnumerateThisAndAncestors().Select(x => x.PhysicalName).Join("/")}}': {{Q(agg, new QueryableEditDto(agg).TsNewObjectFunction)}},
                    """)}}
                    }
                    """,
            };

            // 純粋DTO
            yield return new SourceFile {
                FileName = $"{TS_DTO}.ts",
                Contents = $$"""
                    import type * as Util from "./index"
                    {{RenderTsModelTypesImport(REFERED_QUERYABLE_DATA_STRUCTURE_NAME)}}
                    {{RenderImports(targets.ReferedRefEntries.Select(x => x.Aggregate), false)}}

                    /** DTO型一覧 */
                    export interface TypeMap {
                    {{targets.ReferedRefEntries.SelectTextTemplate(refEntry => $$"""
                      '{{refEntry.Aggregate.RefEntryName}}': {{Q(refEntry.Aggregate, refEntry.TsTypeName)}}
                    """)}}
                    }
                    /** DTO新規作成関数 */
                    export const create: { [K in {{REFERED_QUERYABLE_DATA_STRUCTURE_NAME}}]: (() => TypeMap[K]) } = {
                    {{targets.ReferedRefEntries.SelectTextTemplate(refEntry => $$"""
                      '{{refEntry.Aggregate.RefEntryName}}': {{Q(refEntry.Aggregate, refEntry.TsNewObjectFunction)}},
                    """)}}
                    }
                    /**
                     * 参照先の、画面から検索するデータ構造のメタデータ。
                     * 子孫集約への参照は、メタデータの表のキーがルート集約から見たパスになっていて参照先から見たパスと一致しないため含まない。
                     */
                    export const metadata: { [K in {{REFERED_QUERYABLE_DATA_STRUCTURE_NAME}}]?: {{TS_QUERYABLE_DATA_STRUCTURE_METADATA}} } = {
                    {{targets.ReferedRefEntries.Where(refEntry => refEntry.Aggregate is RootAggregate).SelectTextTemplate(refEntry => $$"""
                      '{{refEntry.Aggregate.RefEntryName}}': {{Q(refEntry.Aggregate, AggregateMetadata.CONST_NAME)}},
                    """)}}
                    }
                    """,
            };

            // 検索条件
            yield return new SourceFile {
                FileName = $"{TS_SEARCH_CONDITION}.ts",
                Contents = $$"""
                    import type * as Util from "./index"
                    {{RenderTsModelTypesImport(QUERYABLE_DATA_STRUCTURE_NAME)}}
                    {{RenderImports(targets.QueryableDataStructures, false)}}

                    /** SearchCondition型一覧 */
                    export interface TypeMap {
                    {{targets.QueryableDataStructures.SelectTextTemplate(agg => $$"""
                      '{{agg.PhysicalName}}': {{Q(agg, new SearchCondition.Entry(agg).TsTypeName)}}
                    """)}}
                    }
                    /** SearchCondition新規作成関数 */
                    export const create: { [K in {{QUERYABLE_DATA_STRUCTURE_NAME}}]: (() => TypeMap[K]) } = {
                    {{targets.QueryableDataStructures.SelectTextTemplate(agg => $$"""
                      '{{agg.PhysicalName}}': {{Q(agg, new SearchCondition.Entry(agg).TsNewObjectFunction)}},
                    """)}}
                    }
                    /** ソート可能メンバーの型（「昇順」「降順」抜き） */
                    export interface SortableMemberTypeMap {
                    {{targets.QueryableDataStructures.SelectTextTemplate(agg => $$"""
                      '{{agg.PhysicalName}}': {{Q(agg, new SearchCondition.Entry(agg).TypeScriptSortableMemberType)}}
                    """)}}
                    }
                    /** ソート可能メンバー一覧取得関数 */
                    export const getSortableMembers: { [K in {{QUERYABLE_DATA_STRUCTURE_NAME}}]: (() => string[]) } = {
                    {{targets.QueryableDataStructures.SelectTextTemplate(agg => $$"""
                      '{{agg.PhysicalName}}': {{Q(agg, new SearchCondition.Entry(agg).GetTypeScriptSortableMemberType)}},
                    """)}}
                    }
                    /** 画面から検索するデータ構造のメタデータ */
                    export const metadata: { [K in {{QUERYABLE_DATA_STRUCTURE_NAME}}]: {{TS_QUERYABLE_DATA_STRUCTURE_METADATA}} } = {
                    {{targets.QueryableDataStructures.SelectTextTemplate(agg => $$"""
                      '{{agg.PhysicalName}}': {{Q(agg, AggregateMetadata.CONST_NAME)}},
                    """)}}
                    }
                    """,
            };
        }
    }
}
