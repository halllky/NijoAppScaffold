
// このファイルは自動生成されました。このファイルの内容を直接書き換えても、次回の自動生成処理で上書きされるのでご注意ください。
// ※ このファイルを生成したクラス  : DataStructuresSection.cs
// ※ このファイルを生成したメソッド: Render
// ※ このファイルを生成した nijo のバージョン: 0.0.0-dev

import type * as Util from ".."
import * as EnumDefs from "../enum-defs"

//#region 型定義
//#region Dto
/** 売上新規登録ReturnValueのDto */
export type Dto = {
  売上SEQ: string | undefined
}
//#endregion Dto

//#region Dto新規作成用関数
/** 売上新規登録ReturnValueのDtoの新しいインスタンスを作成します。 */
export function createNewDto(): Dto {
  return {
    売上SEQ: undefined,
  }
}
//#endregion Dto新規作成用関数

//#region EditDto
/** 売上新規登録ReturnValueのEditDto。 */
export type EditDto = {
  /**
   * 画面初期表示から保存までの間でこのインスタンスを識別する番号。
   * GUIでのでの利用を想定している。例えば通常の主キーはデータベース保存前は未定義であり
   * エラーメッセージとの紐づけなどに使用できないため、そういった用途に使用する。
   */
  instanceId: string
  売上SEQ?: string | null

  /** このデータがDBに保存済みかどうか */
  existsInDatabase: boolean
  /** このデータに更新がかかっているかどうか */
  willBeChanged: boolean
  /** このデータが更新確定時に削除されるかどうか */
  willBeDeleted: boolean
}
//#endregion EditDto

//#endregion 型定義


//#region 関数
//#region EditDto新規作成用関数
/** 売上新規登録ReturnValueのEditDtoの新しいインスタンスを作成します。 */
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
    売上SEQ: '',
    existsInDatabase: false,
    willBeChanged: true,
    willBeDeleted: false,
  }
}
//#endregion EditDto新規作成用関数

//#region ディープイコール関数
/**
 * 2つのEditDtoをディープイコールで比較し、等しい場合はtrueを返す関数。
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

  // 売上新規登録ReturnValue の等価比較
  if (areEqual売上新規登録ReturnValue(left, right, compareFunction)) {
    if (option?.setRightObjectWillBeChanged) right.willBeChanged = false;
  } else {
    if (option?.setRightObjectWillBeChanged) right.willBeChanged = true;
    areEqual = false;
  }

  return areEqual;

  // ------ 値比較関数 --------

  function areEqual売上新規登録ReturnValue(left: EditDto, right: EditDto, equals: Exclude<Util.EditDtoDeepEqualOption["compareFunction"], undefined>): boolean {
    if (!equals('Integer', left.売上SEQ, right.売上SEQ)) return false;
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
    uniqueId: '7c3fe519-2692-4465-b151-9884cc73cdb7',
    displayName: '売上新規登録ReturnValue',
    comment: '新規登録完了後の編集画面への遷移に使用する',
    members: ['売上SEQ'],
  },
  dto: {
    '売上SEQ': {
      kind: 'value',
      parent: null,
      isOutsideTree: false,
      uniqueId: '10962443-eef8-450b-b44c-f6150aee1026',
      type: 'int',
      displayName: '売上SEQ',
    },
  },
} as const satisfies Util.AggregateMetadata.Entry

//#endregion メタデータ

//#endregion 関数
