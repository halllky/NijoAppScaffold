
// このファイルは自動生成されました。このファイルの内容を直接書き換えても、次回の自動生成処理で上書きされるのでご注意ください。
// ※ このファイルを生成したクラス  : CommandQueryMappings.Commands.cs
// ※ このファイルを生成したメソッド: RenderCommandModelModules
// ※ このファイルを生成した nijo のバージョン: 0.0.0-dev

import type * as Util from "./index"
import type { CommandModelType } from "./model-types"
import * as パスワード再発行Parameter from "./models/パスワード再発行Parameter"
import * as パスワード変更Parameter from "./models/パスワード変更Parameter"
import * as ログインParameter from "./models/ログインParameter"
import * as 入荷詳細 from "./models/入荷詳細"
import * as 入荷詳細画面初期表示Parameter from "./models/入荷詳細画面初期表示Parameter"
import * as 在庫調整Parameter from "./models/在庫調整Parameter"
import * as 売上詳細 from "./models/売上詳細"
import * as 売上詳細画面初期表示Parameter from "./models/売上詳細画面初期表示Parameter"
import * as 従業員一括更新Parameter from "./models/従業員一括更新Parameter"
import * as 通知既読設定Parameter from "./models/通知既読設定Parameter"

/** Commandパラメータ型一覧 */
export interface TypeMap {
  '入荷登録': 入荷詳細.EditDto
  '商品データ取込': Record<string, never> // 引数なし
  'ログイン': ログインParameter.EditDto
  'ログアウト': Record<string, never> // 引数なし
  'パスワード再発行': パスワード再発行Parameter.EditDto
  '従業員一括更新': 従業員一括更新Parameter.EditDto
  '売上新規登録': 売上詳細.EditDto
  '売上詳細画面初期表示': 売上詳細画面初期表示Parameter.EditDto
  '売上修正': 売上詳細.EditDto
  '入荷修正': 入荷詳細.EditDto
  '在庫調整登録': 在庫調整Parameter.EditDto
  'パスワード変更': パスワード変更Parameter.EditDto
  'クリーンナップ': Record<string, never> // 引数なし
  '入荷詳細画面初期表示': 入荷詳細画面初期表示Parameter.EditDto
  '売上金額シミュレート': 売上詳細.EditDto
  'ログイン状態確認': Record<string, never> // 引数なし
  '通知既読設定': 通知既読設定Parameter.EditDto
  '通知すべて既読': Record<string, never> // 引数なし
  '未読通知件数': Record<string, never> // 引数なし
}
/** Commandパラメータ新規作成関数 */
export const create: { [K in CommandModelType]: (() => TypeMap[K]) } = {
  '入荷登録': 入荷詳細.createNewEditDto,
  '商品データ取込': () => ({ /* 引数なし */ }),
  'ログイン': ログインParameter.createNewEditDto,
  'ログアウト': () => ({ /* 引数なし */ }),
  'パスワード再発行': パスワード再発行Parameter.createNewEditDto,
  '従業員一括更新': 従業員一括更新Parameter.createNewEditDto,
  '売上新規登録': 売上詳細.createNewEditDto,
  '売上詳細画面初期表示': 売上詳細画面初期表示Parameter.createNewEditDto,
  '売上修正': 売上詳細.createNewEditDto,
  '入荷修正': 入荷詳細.createNewEditDto,
  '在庫調整登録': 在庫調整Parameter.createNewEditDto,
  'パスワード変更': パスワード変更Parameter.createNewEditDto,
  'クリーンナップ': () => ({ /* 引数なし */ }),
  '入荷詳細画面初期表示': 入荷詳細画面初期表示Parameter.createNewEditDto,
  '売上金額シミュレート': 売上詳細.createNewEditDto,
  'ログイン状態確認': () => ({ /* 引数なし */ }),
  '通知既読設定': 通知既読設定Parameter.createNewEditDto,
  '通知すべて既読': () => ({ /* 引数なし */ }),
  '未読通知件数': () => ({ /* 引数なし */ }),
}
/**
 * Commandパラメータのメタデータ。引数なしの場合は null。
 * 引数が検索条件の場合は検索条件の表を、それ以外の場合は Dto の表を持つ。
 */
export const metadata: { [K in CommandModelType]: { kind: 'dto' | 'edit-dto', entry: { dto: Util.AggregateMetadata.Table } } | { kind: 'search-condition', entry: { searchCondition: Util.AggregateMetadata.Table } } | null } = {
  '入荷登録': { kind: 'edit-dto', entry: 入荷詳細.metadata },
  '商品データ取込': null,
  'ログイン': { kind: 'edit-dto', entry: ログインParameter.metadata },
  'ログアウト': null,
  'パスワード再発行': { kind: 'edit-dto', entry: パスワード再発行Parameter.metadata },
  '従業員一括更新': { kind: 'edit-dto', entry: 従業員一括更新Parameter.metadata },
  '売上新規登録': { kind: 'edit-dto', entry: 売上詳細.metadata },
  '売上詳細画面初期表示': { kind: 'edit-dto', entry: 売上詳細画面初期表示Parameter.metadata },
  '売上修正': { kind: 'edit-dto', entry: 売上詳細.metadata },
  '入荷修正': { kind: 'edit-dto', entry: 入荷詳細.metadata },
  '在庫調整登録': { kind: 'edit-dto', entry: 在庫調整Parameter.metadata },
  'パスワード変更': { kind: 'edit-dto', entry: パスワード変更Parameter.metadata },
  'クリーンナップ': null,
  '入荷詳細画面初期表示': { kind: 'edit-dto', entry: 入荷詳細画面初期表示Parameter.metadata },
  '売上金額シミュレート': { kind: 'edit-dto', entry: 売上詳細.metadata },
  'ログイン状態確認': null,
  '通知既読設定': { kind: 'edit-dto', entry: 通知既読設定Parameter.metadata },
  '通知すべて既読': null,
  '未読通知件数': null,
}
