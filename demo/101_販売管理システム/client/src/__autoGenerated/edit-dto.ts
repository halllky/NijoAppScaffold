
// このファイルは自動生成されました。このファイルの内容を直接書き換えても、次回の自動生成処理で上書きされるのでご注意ください。
// ※ このファイルを生成したクラス  : CommandQueryMappings.IsQueryable.cs
// ※ このファイルを生成したメソッド: RenderQueryableDataStructureModules
// ※ このファイルを生成した nijo のバージョン: 0.0.0-dev

import type { QueryableAggregateName } from "./model-types"
import * as ジョブ一覧 from "./models/ジョブ一覧"
import * as 入荷一覧 from "./models/入荷一覧"
import * as 商品 from "./models/商品"
import * as 商品一覧 from "./models/商品一覧"
import * as 商品在庫増減履歴 from "./models/商品在庫増減履歴"
import * as 売上一覧 from "./models/売上一覧"
import * as 従業員Ref from "./models/従業員Ref"
import * as 従業員マスタ from "./models/従業員マスタ"
import * as 添付ファイルRef from "./models/添付ファイルRef"
import * as 通知一覧 from "./models/通知一覧"

/** 編集用DTO型一覧 */
export interface TypeMap {
  '商品': 商品.EditDto
  '従業員Ref': 従業員Ref.EditDto
  '従業員マスタ': 従業員マスタ.EditDto
  '従業員マスタ/権限': 従業員マスタ.EditDto_権限
  '売上一覧': 売上一覧.EditDto
  '入荷一覧': 入荷一覧.EditDto
  '商品一覧': 商品一覧.EditDto
  '商品在庫増減履歴': 商品在庫増減履歴.EditDto
  '商品在庫増減履歴/増減履歴引当元売上一覧': 商品在庫増減履歴.EditDto_増減履歴引当元売上一覧
  '通知一覧': 通知一覧.EditDto
  'ジョブ一覧': ジョブ一覧.EditDto
  'ジョブ一覧/スプールのファイル': ジョブ一覧.EditDto_スプールのファイル
  '添付ファイルRef': 添付ファイルRef.EditDto
}
/** 編集用DTO新規作成関数 */
export const create: { [K in QueryableAggregateName]: (() => TypeMap[K]) } = {
  '商品': 商品.createNewEditDto,
  '従業員Ref': 従業員Ref.createNewEditDto,
  '従業員マスタ': 従業員マスタ.createNewEditDto,
  '従業員マスタ/権限': 従業員マスタ.createNewEditDto_権限,
  '売上一覧': 売上一覧.createNewEditDto,
  '入荷一覧': 入荷一覧.createNewEditDto,
  '商品一覧': 商品一覧.createNewEditDto,
  '商品在庫増減履歴': 商品在庫増減履歴.createNewEditDto,
  '商品在庫増減履歴/増減履歴引当元売上一覧': 商品在庫増減履歴.createNewEditDto_増減履歴引当元売上一覧,
  '通知一覧': 通知一覧.createNewEditDto,
  'ジョブ一覧': ジョブ一覧.createNewEditDto,
  'ジョブ一覧/スプールのファイル': ジョブ一覧.createNewEditDto_スプールのファイル,
  '添付ファイルRef': 添付ファイルRef.createNewEditDto,
}
