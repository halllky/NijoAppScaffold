
// このファイルは自動生成されました。このファイルの内容を直接書き換えても、次回の自動生成処理で上書きされるのでご注意ください。
// ※ このファイルを生成したクラス  : CommandQueryMappings.cs
// ※ このファイルを生成したメソッド: RenderTypeScript
// ※ このファイルを生成した nijo のバージョン: 0.0.0-dev

/** DataModelの種類の一覧。ルート集約のみ。 */
export type DataModelType
  = never

/** 画面から検索するデータ構造の種類の一覧。ルート集約のみ。 */
export type QueryModelType
  = never

/** 画面から検索するデータ構造のルート集約, Child, Children の集約名。 */
export type QueryModelTypeAll
  = never

/** ほかの集約から参照されている、画面から検索するデータ構造の種類の一覧 */
export type ReferedQueryModelType
  = never

/** コマンドの種類の一覧 */
export type CommandModelType
  = never

/** StructureModelの種類の一覧 */
export type StructureModelType
  = never

/** DataModelの種類の一覧を文字列として返します。 */
export function getDataModelTypeList(): DataModelType[] {
  return [
  ]
}

/** 画面から検索するデータ構造の種類の一覧を文字列として返します。 */
export function getQueryModelTypeList(): QueryModelType[] {
  return [
  ]
}

/** コマンドの種類の一覧を文字列として返します。 */
export function getCommandModelTypeList(): CommandModelType[] {
  return [
  ]
}

/** StructureModelの種類の一覧を文字列として返します。 */
export function getStructureModelTypeList(): StructureModelType[] {
  return [
  ]
}

/** 一覧検索処理のパラメータ指定でメンバー名の後ろにこの文字列をつけるとサーバー側処理でソートしてくれる */
export type ASC_SUFFIX = '（昇順）'
/** 一覧検索処理のパラメータ指定でメンバー名の後ろにこの文字列をつけるとサーバー側処理でソートしてくれる */
export type DESC_SUFFIX = '（降順）'
