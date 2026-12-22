
// このファイルは自動生成されました。このファイルの内容を直接書き換えても、次回の自動生成処理で上書きされるのでご注意ください。
// ※ このファイルを生成したクラス  : CommandQueryMappings.cs
// ※ このファイルを生成したメソッド: RenderTypeScript
// ※ このファイルを生成した nijo のバージョン: 0.0.0-dev

import type * as Util from "./index"
import type { QueryableDataStructureName, StructureName } from "./model-types"
import type * as EditDto from "./edit-dto"
import type * as StructureEditDto from "./structure-model-edit-dto"
import * as ジョブ一覧 from "./models/ジョブ一覧"
import * as パスワード再発行Parameter from "./models/パスワード再発行Parameter"
import * as パスワード変更Parameter from "./models/パスワード変更Parameter"
import * as ログインParameter from "./models/ログインParameter"
import * as ログインユーザー情報 from "./models/ログインユーザー情報"
import * as 入荷一覧 from "./models/入荷一覧"
import * as 入荷登録ReturnValue from "./models/入荷登録ReturnValue"
import * as 入荷詳細 from "./models/入荷詳細"
import * as 入荷詳細画面初期表示Parameter from "./models/入荷詳細画面初期表示Parameter"
import * as 商品 from "./models/商品"
import * as 商品一覧 from "./models/商品一覧"
import * as 商品在庫増減履歴 from "./models/商品在庫増減履歴"
import * as 商品管理システムの商品 from "./models/商品管理システムの商品"
import * as 商品管理システムの在庫数量 from "./models/商品管理システムの在庫数量"
import * as 在庫調整Parameter from "./models/在庫調整Parameter"
import * as 売上一覧 from "./models/売上一覧"
import * as 売上新規登録ReturnValue from "./models/売上新規登録ReturnValue"
import * as 売上詳細 from "./models/売上詳細"
import * as 売上詳細画面初期表示Parameter from "./models/売上詳細画面初期表示Parameter"
import * as 従業員Ref from "./models/従業員Ref"
import * as 従業員マスタ from "./models/従業員マスタ"
import * as 従業員一括更新Parameter from "./models/従業員一括更新Parameter"
import * as 未読通知件数ReturnValue from "./models/未読通知件数ReturnValue"
import * as 添付ファイルRef from "./models/添付ファイルRef"
import * as 通知一覧 from "./models/通知一覧"
import * as 通知既読設定Parameter from "./models/通知既読設定Parameter"

/**
 * 2つのDTOをディープイコールで比較し、等しい場合はtrueを返す関数。
 *
 * * 以下は差があっても変更なしと判定します。
 *   * ネストされたオブジェクトや配列の参照等価性
 *   * existsInDatabase の差分
 *   * willBeChanged の差分
 * * 以下は変更ありと判定します。
 *   * 配列の要素の並び替え。 instanceId の順番で比較します。
 *   * willBeDeleted の差分
 * * 以下はオプションでルールを変更できます。
 *   * stringやnumberの値比較ルール。
 *     例えばnullとundefinedと空文字を同じとみなすかどうかなど。
 *     未指定の場合は Object.is が使用されます。
 *
 * @param left 比較対象のオブジェクト
 * @param right 比較対象のオブジェクト。オプションを指定すると、差分があるオブジェクトの willBeChanged を自動的に変更することもできます。
 * @param option 比較ルールのオプション
 */
export const deepEqualFunction: {
  [K in QueryableDataStructureName | StructureName]: (
    left: K extends QueryableDataStructureName
      ? EditDto.TypeMap[K]
      : K extends StructureName
      ? StructureEditDto.TypeMap[K]
      : never,
    right: K extends QueryableDataStructureName
      ? EditDto.TypeMap[K]
      : K extends StructureName
      ? StructureEditDto.TypeMap[K]
      : never,
    option?: Util.EditDtoDeepEqualOption
  ) => boolean
} = {
  '商品': 商品.deepEqual,
  '従業員Ref': 従業員Ref.deepEqual,
  '従業員マスタ': 従業員マスタ.deepEqual,
  '売上一覧': 売上一覧.deepEqual,
  '入荷一覧': 入荷一覧.deepEqual,
  '商品一覧': 商品一覧.deepEqual,
  '商品在庫増減履歴': 商品在庫増減履歴.deepEqual,
  '通知一覧': 通知一覧.deepEqual,
  'ジョブ一覧': ジョブ一覧.deepEqual,
  '添付ファイルRef': 添付ファイルRef.deepEqual,
  '入荷詳細': 入荷詳細.deepEqual,
  'パスワード再発行Parameter': パスワード再発行Parameter.deepEqual,
  '従業員一括更新Parameter': 従業員一括更新Parameter.deepEqual,
  '売上詳細': 売上詳細.deepEqual,
  '売上詳細画面初期表示Parameter': 売上詳細画面初期表示Parameter.deepEqual,
  '在庫調整Parameter': 在庫調整Parameter.deepEqual,
  '商品管理システムの商品': 商品管理システムの商品.deepEqual,
  '商品管理システムの在庫数量': 商品管理システムの在庫数量.deepEqual,
  'ログインParameter': ログインParameter.deepEqual,
  'パスワード変更Parameter': パスワード変更Parameter.deepEqual,
  '通知既読設定Parameter': 通知既読設定Parameter.deepEqual,
  '未読通知件数ReturnValue': 未読通知件数ReturnValue.deepEqual,
  '入荷詳細画面初期表示Parameter': 入荷詳細画面初期表示Parameter.deepEqual,
  'ログインユーザー情報': ログインユーザー情報.deepEqual,
  '売上新規登録ReturnValue': 売上新規登録ReturnValue.deepEqual,
  '入荷登録ReturnValue': 入荷登録ReturnValue.deepEqual,
}
