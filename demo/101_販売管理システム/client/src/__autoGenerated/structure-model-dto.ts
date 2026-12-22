
// このファイルは自動生成されました。このファイルの内容を直接書き換えても、次回の自動生成処理で上書きされるのでご注意ください。
// ※ このファイルを生成したクラス  : CommandQueryMappings.Structure.cs
// ※ このファイルを生成したメソッド: RenderStructureModules
// ※ このファイルを生成した nijo のバージョン: 0.0.0-dev

import type { StructureName } from "./model-types"
import * as パスワード再発行Parameter from "./models/パスワード再発行Parameter"
import * as パスワード変更Parameter from "./models/パスワード変更Parameter"
import * as ログインParameter from "./models/ログインParameter"
import * as ログインユーザー情報 from "./models/ログインユーザー情報"
import * as 入荷登録ReturnValue from "./models/入荷登録ReturnValue"
import * as 入荷詳細 from "./models/入荷詳細"
import * as 入荷詳細画面初期表示Parameter from "./models/入荷詳細画面初期表示Parameter"
import * as 商品管理システムの商品 from "./models/商品管理システムの商品"
import * as 商品管理システムの在庫数量 from "./models/商品管理システムの在庫数量"
import * as 在庫調整Parameter from "./models/在庫調整Parameter"
import * as 売上新規登録ReturnValue from "./models/売上新規登録ReturnValue"
import * as 売上詳細 from "./models/売上詳細"
import * as 売上詳細画面初期表示Parameter from "./models/売上詳細画面初期表示Parameter"
import * as 従業員一括更新Parameter from "./models/従業員一括更新Parameter"
import * as 未読通知件数ReturnValue from "./models/未読通知件数ReturnValue"
import * as 通知既読設定Parameter from "./models/通知既読設定Parameter"

/** 構造体のDTO型一覧 */
export interface TypeMap {
  '入荷詳細': 入荷詳細.Dto
  'パスワード再発行Parameter': パスワード再発行Parameter.Dto
  '従業員一括更新Parameter': 従業員一括更新Parameter.Dto
  '売上詳細': 売上詳細.Dto
  '売上詳細画面初期表示Parameter': 売上詳細画面初期表示Parameter.Dto
  '在庫調整Parameter': 在庫調整Parameter.Dto
  '商品管理システムの商品': 商品管理システムの商品.Dto
  '商品管理システムの在庫数量': 商品管理システムの在庫数量.Dto
  'ログインParameter': ログインParameter.Dto
  'パスワード変更Parameter': パスワード変更Parameter.Dto
  '通知既読設定Parameter': 通知既読設定Parameter.Dto
  '未読通知件数ReturnValue': 未読通知件数ReturnValue.Dto
  '入荷詳細画面初期表示Parameter': 入荷詳細画面初期表示Parameter.Dto
  'ログインユーザー情報': ログインユーザー情報.Dto
  '売上新規登録ReturnValue': 売上新規登録ReturnValue.Dto
  '入荷登録ReturnValue': 入荷登録ReturnValue.Dto
}
/** 構造体のDTO新規作成関数 */
export const create: { [K in StructureName]: (() => TypeMap[K]) } = {
  '入荷詳細': 入荷詳細.createNewDto,
  'パスワード再発行Parameter': パスワード再発行Parameter.createNewDto,
  '従業員一括更新Parameter': 従業員一括更新Parameter.createNewDto,
  '売上詳細': 売上詳細.createNewDto,
  '売上詳細画面初期表示Parameter': 売上詳細画面初期表示Parameter.createNewDto,
  '在庫調整Parameter': 在庫調整Parameter.createNewDto,
  '商品管理システムの商品': 商品管理システムの商品.createNewDto,
  '商品管理システムの在庫数量': 商品管理システムの在庫数量.createNewDto,
  'ログインParameter': ログインParameter.createNewDto,
  'パスワード変更Parameter': パスワード変更Parameter.createNewDto,
  '通知既読設定Parameter': 通知既読設定Parameter.createNewDto,
  '未読通知件数ReturnValue': 未読通知件数ReturnValue.createNewDto,
  '入荷詳細画面初期表示Parameter': 入荷詳細画面初期表示Parameter.createNewDto,
  'ログインユーザー情報': ログインユーザー情報.createNewDto,
  '売上新規登録ReturnValue': 売上新規登録ReturnValue.createNewDto,
  '入荷登録ReturnValue': 入荷登録ReturnValue.createNewDto,
}
