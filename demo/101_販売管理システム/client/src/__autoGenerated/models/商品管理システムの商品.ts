
// このファイルは自動生成されました。このファイルの内容を直接書き換えても、次回の自動生成処理で上書きされるのでご注意ください。
// ※ このファイルを生成したクラス  : DataStructuresSection.cs
// ※ このファイルを生成したメソッド: Render
// ※ このファイルを生成した nijo のバージョン: 0.0.0-dev

import type * as Util from ".."
import * as EnumDefs from "../enum-defs"

//#region 型定義
//#region DTO
/** 商品管理システムの商品のDTO */
export type Dto = {
  外部システム側ID: string | undefined
  商品名: string | undefined
  売値単価_税抜: string | undefined
  消費税区分: string | undefined
}
//#endregion DTO

//#region DTO新規作成用関数
/** 商品管理システムの商品のDTOの新しいインスタンスを作成します。 */
export function createNewDto(): Dto {
  return {
    外部システム側ID: undefined,
    商品名: undefined,
    売値単価_税抜: undefined,
    消費税区分: undefined,
  }
}
//#endregion DTO新規作成用関数

//#region 編集用DTO
/** 商品管理システムの商品の編集用DTO。 */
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
  商品名?: string | null
  売値単価_税抜?: string | null
  /**
   * 商品管理システムでの区分の名前。このシステムの消費税区分に無い値が送られてくることもあるため、文字列で受け取る。
   */
  消費税区分?: string | null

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
/** 商品管理システムの商品の編集用DTOの新しいインスタンスを作成します。 */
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
    商品名: '',
    売値単価_税抜: '',
    消費税区分: '',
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

  // 商品管理システムの商品 の等価比較
  if (areEqual商品管理システムの商品(left, right, compareFunction)) {
    if (option?.setRightObjectWillBeChanged) right.willBeChanged = false;
  } else {
    if (option?.setRightObjectWillBeChanged) right.willBeChanged = true;
    areEqual = false;
  }

  return areEqual;

  // ------ 値比較関数 --------

  function areEqual商品管理システムの商品(left: EditDto, right: EditDto, equals: Exclude<Util.EditDtoDeepEqualOption["compareFunction"], undefined>): boolean {
    if (!equals('Word', left.外部システム側ID, right.外部システム側ID)) return false;
    if (!equals('Word', left.商品名, right.商品名)) return false;
    if (!equals('Decimal', left.売値単価_税抜, right.売値単価_税抜)) return false;
    if (!equals('Word', left.消費税区分, right.消費税区分)) return false;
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
    uniqueId: 'b24e2c60-fe23-42aa-8aa3-7ade14cb9239',
    displayName: '商品管理システムの商品',
    comment: '外部システム（商品管理システム）から取り込む商品1件のデータ。\n@[商品](a1b2c3d4-e5f6-4a1b-8c2d-3e4f5a6b7c8d) マスタにマージする。',
    members: ['外部システム側ID', '商品名', '売値単価_税抜', '消費税区分'],
  },
  dto: {
    '外部システム側ID': {
      kind: 'value',
      parent: null,
      isOutsideTree: false,
      uniqueId: '21fee02d-2ffd-4ff4-bca7-e973f14c4021',
      type: 'word',
      displayName: '外部システム側ID',
      comment: '商品管理システムでの商品の識別番号',
    },
    '商品名': {
      kind: 'value',
      parent: null,
      isOutsideTree: false,
      uniqueId: '90fde618-e89d-4323-8187-8809b02c4365',
      type: 'word',
      displayName: '商品名',
    },
    '売値単価_税抜': {
      kind: 'value',
      parent: null,
      isOutsideTree: false,
      uniqueId: '23228ae0-c57a-4de2-b068-f7c111062b5e',
      type: 'decimal',
      displayName: '売値単価_税抜',
    },
    '消費税区分': {
      kind: 'value',
      parent: null,
      isOutsideTree: false,
      uniqueId: '64d272ee-1a11-4101-bf56-807e1701b3ad',
      type: 'word',
      displayName: '消費税区分',
      comment: '商品管理システムでの区分の名前。このシステムの消費税区分に無い値が送られてくることもあるため、文字列で受け取る。',
    },
  },
} as const satisfies Util.AggregateMetadata.Entry

//#endregion メタデータ

//#endregion 関数
