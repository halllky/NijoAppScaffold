
// このファイルは自動生成されました。このファイルの内容を直接書き換えても、次回の自動生成処理で上書きされるのでご注意ください。
// ※ このファイルを生成したクラス  : CommandQueryMappings.IsQueryable.cs
// ※ このファイルを生成したメソッド: RenderQueryableDataStructureModules
// ※ このファイルを生成した nijo のバージョン: 0.0.0-dev

import type * as Util from "./index"
import type { ReferedQueryableDataStructureName } from "./model-types"

/** DTO型一覧 */
export interface TypeMap {
}
/** DTO新規作成関数 */
export const create: { [K in ReferedQueryableDataStructureName]: (() => TypeMap[K]) } = {
}
/**
 * 参照先の、画面から検索するデータ構造のメタデータ。
 * 子孫集約への参照は、メタデータの表のキーがルート集約から見たパスになっていて参照先から見たパスと一致しないため含まない。
 */
export const metadata: { [K in ReferedQueryableDataStructureName]?: { dto: Util.AggregateMetadata.Table, searchCondition: Util.AggregateMetadata.Table } } = {
}
