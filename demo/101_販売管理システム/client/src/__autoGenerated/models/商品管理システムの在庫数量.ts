
// このファイルは自動生成されました。このファイルの内容を直接書き換えても、次回の自動生成処理で上書きされるのでご注意ください。
// ※ このファイルを生成したクラス  : DataStructuresSection.cs
// ※ このファイルを生成したメソッド: Render
// ※ このファイルを生成した nijo のバージョン: 0.0.0-dev

import type * as Util from ".."
import * as EnumDefs from "../enum-defs"

//#region 型定義
//#region DTO
/** 商品管理システムの在庫数量のDTO */
export type Dto = {
  外部システム側ID: string | undefined
  在庫数量: string | undefined
  更新日時: string | undefined
}
//#endregion DTO

//#region DTO新規作成用関数
/** 商品管理システムの在庫数量のDTOの新しいインスタンスを作成します。 */
export function createNewDto(): Dto {
  return {
    外部システム側ID: undefined,
    在庫数量: undefined,
    更新日時: undefined,
  }
}
//#endregion DTO新規作成用関数

//#region 編集用DTO
/** 商品管理システムの在庫数量の編集用DTO。 */
export type EditDto = {
  /**
   * 画面初期表示から保存までの間でこのインスタンスを識別する番号。
   * GUIでのでの利用を想定している。例えば通常の主キーはデータベース保存前は未定義であり
   * エラーメッセージとの紐づけなどに使用できないため、そういった用途に使用する。
   */
  instanceId: string
  /**
   * 商品管理システムでの商品の識別番号
   */
  外部システム側ID?: string | null
  在庫数量?: string | null
  /**
   * このシステムで在庫が増減した日時。商品管理システムが、新しい在庫数量を古い在庫数量で上書きしないために使う。
   */
  更新日時?: string | null

  /** このデータがDBに保存済みかどうか */
  existsInDatabase: boolean
  /** このデータに更新がかかっているかどうか */
  willBeChanged: boolean
  /** このデータが更新確定時に削除されるかどうか */
  willBeDeleted: boolean
}
//#endregion 編集用DTO

//#endregion 型定義


//#region 関数
//#region 編集用DTO新規作成用関数
/** 商品管理システムの在庫数量の編集用DTOの新しいインスタンスを作成します。 */
export function createNewEditDto(): EditDto {
  // タイムスタンプ(ミリ秒) + ランダム文字列 で一意のIDを生成
  function generateRandomUniqueId(): string {
    return [
      Date.now().toString(36).substring(0, 8),
      Math.random().toString(36).substring(2, 6),
      Math.random().toString(36).substring(2, 6),
      Math.random().toString(36).substring(2, 6),
      Math.random().toString(36).replace('.', ''),
    ].join('-')
  }

  return {
    instanceId: generateRandomUniqueId(),
    外部システム側ID: '',
    在庫数量: '',
    更新日時: '',
    existsInDatabase: false,
    willBeChanged: true,
    willBeDeleted: false,
  }
}
//#endregion 編集用DTO新規作成用関数

//#region ディープイコール関数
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
export function deepEqual(left: EditDto, right: EditDto, option?: Util.EditDtoDeepEqualOption): boolean {
  const compareFunction: Exclude<Util.EditDtoDeepEqualOption["compareFunction"], undefined> = option?.compareFunction ?? ((_, left, right, __?, ___?) => Object.is(left, right));
  let areEqual = true;

  // 商品管理システムの在庫数量 の等価比較
  if (areEqual商品管理システムの在庫数量(left, right, compareFunction)) {
    if (option?.setRightObjectWillBeChanged) right.willBeChanged = false;
  } else {
    if (option?.setRightObjectWillBeChanged) right.willBeChanged = true;
    areEqual = false;
  }

  return areEqual;

  // ------ 値比較関数 --------

  function areEqual商品管理システムの在庫数量(left: EditDto, right: EditDto, equals: Exclude<Util.EditDtoDeepEqualOption["compareFunction"], undefined>): boolean {
    if (!equals('Word', left.外部システム側ID, right.外部システム側ID)) return false;
    if (!equals('Integer', left.在庫数量, right.在庫数量)) return false;
    if (!equals('DateTime', left.更新日時, right.更新日時)) return false;
    if ((left.willBeDeleted ?? false) !== (right.willBeDeleted ?? false)) return false;
    return true;
  }
}
//#endregion ディープイコール関数

//#region メタデータ

/** この集約のメタデータ */
export const metadata = {
  root: {
    kind: 'root',
    isStored: false,
    isQueryable: false,
    uniqueId: '3ec9e899-8d6b-40d4-a1d8-c076a7364fbc',
    displayName: '商品管理システムの在庫数量',
    comment: '外部システム（商品管理システム）に送る、商品1件の最新の在庫数量。\nこのシステムで在庫が増減するたびに送る。',
    members: ['外部システム側ID', '在庫数量', '更新日時'],
  },
  dto: {
    '外部システム側ID': {
      kind: 'value',
      parent: null,
      isOutsideTree: false,
      uniqueId: 'e735c3a4-66f2-406d-8ff6-b70a29e85a60',
      type: 'word',
      displayName: '外部システム側ID',
      comment: '商品管理システムでの商品の識別番号',
    },
    '在庫数量': {
      kind: 'value',
      parent: null,
      isOutsideTree: false,
      uniqueId: 'cbae4f36-3e72-423c-8c6f-5f9be4ff8b08',
      type: 'int',
      displayName: '在庫数量',
    },
    '更新日時': {
      kind: 'value',
      parent: null,
      isOutsideTree: false,
      uniqueId: '5f474783-efca-481a-a9d5-c2b79aca43f5',
      type: 'datetime',
      displayName: '更新日時',
      comment: 'このシステムで在庫が増減した日時。商品管理システムが、新しい在庫数量を古い在庫数量で上書きしないために使う。',
    },
  },
} as const satisfies Util.AggregateMetadata.Entry

//#endregion メタデータ

//#endregion 関数
