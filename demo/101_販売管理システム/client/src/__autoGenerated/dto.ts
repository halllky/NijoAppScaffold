
// このファイルは自動生成されました。このファイルの内容を直接書き換えても、次回の自動生成処理で上書きされるのでご注意ください。
// ※ このファイルを生成したクラス  : CommandQueryMappings.IsQueryable.cs
// ※ このファイルを生成したメソッド: RenderQueryableDataStructureModules
// ※ このファイルを生成した nijo のバージョン: 0.0.0-dev

import type * as Util from "./index"
import type { ReferedQueryableDataStructureName } from "./model-types"
import * as 商品 from "./models/商品"
import * as 従業員Ref from "./models/従業員Ref"
import * as 従業員マスタ from "./models/従業員マスタ"
import * as 添付ファイルRef from "./models/添付ファイルRef"

/** DTO型一覧 */
export interface TypeMap {
  'ref-to:商品': 商品.Dto
  'ref-to:従業員Ref': 従業員Ref.Dto
  'ref-to:従業員マスタ': 従業員マスタ.Dto
  'ref-to:添付ファイルRef': 添付ファイルRef.Dto
}
/** DTO新規作成関数 */
export const create: { [K in ReferedQueryableDataStructureName]: (() => TypeMap[K]) } = {
  'ref-to:商品': 商品.createNewDto,
  'ref-to:従業員Ref': 従業員Ref.createNewDto,
  'ref-to:従業員マスタ': 従業員マスタ.createNewDto,
  'ref-to:添付ファイルRef': 添付ファイルRef.createNewDto,
}
/**
 * 参照先の、画面から検索するデータ構造のメタデータ。
 * 子孫集約への参照は、メタデータの表のキーがルート集約から見たパスになっていて参照先から見たパスと一致しないため含まない。
 */
export const metadata: { [K in ReferedQueryableDataStructureName]?: { dto: Util.AggregateMetadata.Table, searchCondition: Util.AggregateMetadata.Table } } = {
  'ref-to:商品': 商品.metadata,
  'ref-to:従業員Ref': 従業員Ref.metadata,
  'ref-to:従業員マスタ': 従業員マスタ.metadata,
  'ref-to:添付ファイルRef': 添付ファイルRef.metadata,
}
