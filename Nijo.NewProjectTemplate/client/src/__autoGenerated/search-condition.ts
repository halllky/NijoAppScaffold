
// このファイルは自動生成されました。このファイルの内容を直接書き換えても、次回の自動生成処理で上書きされるのでご注意ください。
// ※ このファイルを生成したクラス  : CommandQueryMappings.IsQueryable.cs
// ※ このファイルを生成したメソッド: RenderQueryableDataStructureModules
// ※ このファイルを生成した nijo のバージョン: 0.0.0-dev

import type * as Util from "./index"
import type { QueryableDataStructureName } from "./model-types"

/** SearchCondition型一覧 */
export interface TypeMap {
}
/** SearchCondition新規作成関数 */
export const create: { [K in QueryableDataStructureName]: (() => TypeMap[K]) } = {
}
/** ソート可能メンバーの型（「昇順」「降順」抜き） */
export interface SortableMemberTypeMap {
}
/** ソート可能メンバー一覧取得関数 */
export const getSortableMembers: { [K in QueryableDataStructureName]: (() => string[]) } = {
}
/** 画面から検索するデータ構造のメタデータ */
export const metadata: { [K in QueryableDataStructureName]: { dto: Util.AggregateMetadata.Table, searchCondition: Util.AggregateMetadata.Table } } = {
}
