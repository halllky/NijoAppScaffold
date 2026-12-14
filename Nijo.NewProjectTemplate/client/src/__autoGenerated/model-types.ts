
// このファイルは自動生成されました。このファイルの内容を直接書き換えても、次回の自動生成処理で上書きされるのでご注意ください。
// ※ このファイルを生成したクラス  : CommandQueryMappings.cs
// ※ このファイルを生成したメソッド: RenderTypeScript
// ※ このファイルを生成した nijo のバージョン: 0.0.0-dev

/** DBに保存するデータ構造の種類の一覧。ルート集約のみ。 */
export type StoredDataStructureName
  = never

/** 画面から検索するデータ構造の種類の一覧。ルート集約のみ。 */
export type QueryableDataStructureName
  = never

/** 画面から検索するデータ構造のルート集約, Child, Children の集約名。 */
export type QueryableAggregateName
  = never

/** ほかの集約から参照されている、画面から検索するデータ構造の種類の一覧 */
export type ReferedQueryableDataStructureName
  = never

/** コマンドの種類の一覧 */
export type CommandName
  = never

/** 構造体の種類の一覧 */
export type StructureName
  = never

/** DBに保存するデータ構造の種類の一覧を文字列として返します。 */
export function getStoredDataStructureNameList(): StoredDataStructureName[] {
  return [
  ]
}

/** 画面から検索するデータ構造の種類の一覧を文字列として返します。 */
export function getQueryableDataStructureNameList(): QueryableDataStructureName[] {
  return [
  ]
}

/** コマンドの種類の一覧を文字列として返します。 */
export function getCommandNameList(): CommandName[] {
  return [
  ]
}

/** 構造体の種類の一覧を文字列として返します。 */
export function getStructureNameList(): StructureName[] {
  return [
  ]
}

/** 一覧検索処理のパラメータ指定でメンバー名の後ろにこの文字列をつけるとサーバー側処理でソートしてくれる */
export type ASC_SUFFIX = '（昇順）'
/** 一覧検索処理のパラメータ指定でメンバー名の後ろにこの文字列をつけるとサーバー側処理でソートしてくれる */
export type DESC_SUFFIX = '（降順）'
