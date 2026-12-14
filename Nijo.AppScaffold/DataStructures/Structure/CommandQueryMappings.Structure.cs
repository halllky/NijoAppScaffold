using Nijo.CodeGenerating;
using Nijo.DataStructures;
using Nijo.DataStructures.Aggregates;
using Nijo.DataStructures.Structure;
using Nijo.SchemaParsing;
using Nijo.Parts.JavaScript;
using Nijo.Util.DotnetEx;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Nijo.Parts.Common {
    partial class CommandQueryMappings {

        /// <summary>
        /// 構造体の種類をキーにした対応表のモジュールをレンダリングします。
        /// </summary>
        private static IEnumerable<SourceFile> RenderStructureModules(RenderingTargets targets) {
            yield return RenderModule(TS_STRUCTURE_DTO, "DTO", agg => new StructureDto(agg));
            yield return RenderModule(TS_STRUCTURE_EDIT_DTO, "編集用DTO", agg => new StructureEditDto(agg));

            SourceFile RenderModule(string fileName, string objectKindName, Func<RootAggregate, ICreatablePresentationLayerStructure> createStructure) => new() {
                FileName = $"{fileName}.ts",
                Contents = $$"""
                    {{RenderTsModelTypesImport(STRUCTURE_NAME)}}
                    {{RenderImports(targets.Structures, false)}}

                    /** 構造体の{{objectKindName}}型一覧 */
                    export interface TypeMap {
                    {{targets.Structures.SelectTextTemplate(agg => $$"""
                      '{{agg.PhysicalName}}': {{Q(agg, createStructure(agg).TsTypeName)}}
                    """)}}
                    }
                    /** 構造体の{{objectKindName}}新規作成関数 */
                    export const create: { [K in {{STRUCTURE_NAME}}]: (() => TypeMap[K]) } = {
                    {{targets.Structures.SelectTextTemplate(agg => $$"""
                      '{{agg.PhysicalName}}': {{Q(agg, createStructure(agg).TsNewObjectFunction)}},
                    """)}}
                    }
                    """,
            };
        }
    }
}
