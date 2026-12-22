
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

/** 構造体の編集用DTO型一覧 */
export interface TypeMap {
  '入荷詳細': 入荷詳細.EditDto
  'パスワード再発行Parameter': パスワード再発行Parameter.EditDto
  '従業員一括更新Parameter': 従業員一括更新Parameter.EditDto
  '売上詳細': 売上詳細.EditDto
  '売上詳細画面初期表示Parameter': 売上詳細画面初期表示Parameter.EditDto
  '在庫調整Parameter': 在庫調整Parameter.EditDto
  '商品管理システムの商品': 商品管理システムの商品.EditDto
  '商品管理システムの在庫数量': 商品管理システムの在庫数量.EditDto
  'ログインParameter': ログインParameter.EditDto
  'パスワード変更Parameter': パスワード変更Parameter.EditDto
  '通知既読設定Parameter': 通知既読設定Parameter.EditDto
  '未読通知件数ReturnValue': 未読通知件数ReturnValue.EditDto
  '入荷詳細画面初期表示Parameter': 入荷詳細画面初期表示Parameter.EditDto
  'ログインユーザー情報': ログインユーザー情報.EditDto
  '売上新規登録ReturnValue': 売上新規登録ReturnValue.EditDto
  '入荷登録ReturnValue': 入荷登録ReturnValue.EditDto
}
/** 構造体の編集用DTO新規作成関数 */
export const create: { [K in StructureName]: (() => TypeMap[K]) } = {
  '入荷詳細': 入荷詳細.createNewEditDto,
  'パスワード再発行Parameter': パスワード再発行Parameter.createNewEditDto,
  '従業員一括更新Parameter': 従業員一括更新Parameter.createNewEditDto,
  '売上詳細': 売上詳細.createNewEditDto,
  '売上詳細画面初期表示Parameter': 売上詳細画面初期表示Parameter.createNewEditDto,
  '在庫調整Parameter': 在庫調整Parameter.createNewEditDto,
  '商品管理システムの商品': 商品管理システムの商品.createNewEditDto,
  '商品管理システムの在庫数量': 商品管理システムの在庫数量.createNewEditDto,
  'ログインParameter': ログインParameter.createNewEditDto,
  'パスワード変更Parameter': パスワード変更Parameter.createNewEditDto,
  '通知既読設定Parameter': 通知既読設定Parameter.createNewEditDto,
  '未読通知件数ReturnValue': 未読通知件数ReturnValue.createNewEditDto,
  '入荷詳細画面初期表示Parameter': 入荷詳細画面初期表示Parameter.createNewEditDto,
  'ログインユーザー情報': ログインユーザー情報.createNewEditDto,
  '売上新規登録ReturnValue': 売上新規登録ReturnValue.createNewEditDto,
  '入荷登録ReturnValue': 入荷登録ReturnValue.createNewEditDto,
}
