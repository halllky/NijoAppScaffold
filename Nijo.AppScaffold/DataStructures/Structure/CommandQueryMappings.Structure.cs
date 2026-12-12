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
        private static IEnumerable<SourceFile> RenderStructureModelModules(RenderingTargets targets) {
            yield return RenderModule(TS_STRUCTURE_MODEL_DTO, "Dto", agg => new StructureDto(agg));
            yield return RenderModule(TS_STRUCTURE_MODEL_EDIT_DTO, "EditDto", agg => new StructureEditDto(agg));

            SourceFile RenderModule(string fileName, string objectKindName, Func<RootAggregate, ICreatablePresentationLayerStructure> createStructure) => new() {
                FileName = $"{fileName}.ts",
                Contents = $$"""
                    {{RenderTsModelTypesImport(STRUCTURE_MODEL_TYPE)}}
                    {{RenderImports(targets.StructureModels, false)}}

                    /** StructureModelの{{objectKindName}}型一覧 */
                    export interface TypeMap {
                    {{targets.StructureModels.SelectTextTemplate(agg => $$"""
                      '{{agg.PhysicalName}}': {{Q(agg, createStructure(agg).TsTypeName)}}
                    """)}}
                    }
                    /** StructureModelの{{objectKindName}}新規作成関数 */
                    export const create: { [K in {{STRUCTURE_MODEL_TYPE}}]: (() => TypeMap[K]) } = {
                    {{targets.StructureModels.SelectTextTemplate(agg => $$"""
                      '{{agg.PhysicalName}}': {{Q(agg, createStructure(agg).TsNewObjectFunction)}},
                    """)}}
                    }
                    """,
            };
        }
    }
}
