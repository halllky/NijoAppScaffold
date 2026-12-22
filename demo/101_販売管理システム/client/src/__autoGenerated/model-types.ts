
// このファイルは自動生成されました。このファイルの内容を直接書き換えても、次回の自動生成処理で上書きされるのでご注意ください。
// ※ このファイルを生成したクラス  : CommandQueryMappings.cs
// ※ このファイルを生成したメソッド: RenderTypeScript
// ※ このファイルを生成した nijo のバージョン: 0.0.0-dev

/** DBに保存するデータ構造の種類の一覧。ルート集約のみ。 */
export type StoredDataStructureName
  = '商品'
  | '従業員'
  | 'セッション'
  | '冪等キー'
  | '通知'
  | 'ジョブ'
  | '添付ファイル'
  | '入荷'
  | '入荷明細'
  | '売上'
  | '在庫調整'

/** 画面から検索するデータ構造の種類の一覧。ルート集約のみ。 */
export type QueryableDataStructureName
  = '商品'
  | '従業員Ref'
  | '従業員マスタ'
  | '売上一覧'
  | '入荷一覧'
  | '商品一覧'
  | '商品在庫増減履歴'
  | '通知一覧'
  | 'ジョブ一覧'
  | '添付ファイルRef'

/** 画面から検索するデータ構造のルート集約, Child, Children の集約名。 */
export type QueryableAggregateName
  = '商品'
  | '従業員Ref'
  | '従業員マスタ'
  | '従業員マスタ/権限'
  | '売上一覧'
  | '入荷一覧'
  | '商品一覧'
  | '商品在庫増減履歴'
  | '商品在庫増減履歴/増減履歴引当元売上一覧'
  | '通知一覧'
  | 'ジョブ一覧'
  | 'ジョブ一覧/スプールのファイル'
  | '添付ファイルRef'

/** ほかの集約から参照されている、画面から検索するデータ構造の種類の一覧 */
export type ReferedQueryableDataStructureName
  = 'ref-to:商品'
  | 'ref-to:従業員Ref'
  | 'ref-to:従業員マスタ'
  | 'ref-to:添付ファイルRef'

/** コマンドの種類の一覧 */
export type CommandName
  = '入荷登録'
  | '商品データ取込'
  | 'ログイン'
  | 'ログアウト'
  | 'パスワード再発行'
  | '従業員一括更新'
  | '売上新規登録'
  | '売上詳細画面初期表示'
  | '売上修正'
  | '入荷修正'
  | '在庫調整登録'
  | 'パスワード変更'
  | 'クリーンナップ'
  | '入荷詳細画面初期表示'
  | '売上金額シミュレート'
  | 'ログイン状態確認'
  | '通知既読設定'
  | '通知すべて既読'
  | '未読通知件数'

/** 構造体の種類の一覧 */
export type StructureName
  = '入荷詳細'
  | 'パスワード再発行Parameter'
  | '従業員一括更新Parameter'
  | '売上詳細'
  | '売上詳細画面初期表示Parameter'
  | '在庫調整Parameter'
  | '商品管理システムの商品'
  | '商品管理システムの在庫数量'
  | 'ログインParameter'
  | 'パスワード変更Parameter'
  | '通知既読設定Parameter'
  | '未読通知件数ReturnValue'
  | '入荷詳細画面初期表示Parameter'
  | 'ログインユーザー情報'
  | '売上新規登録ReturnValue'
  | '入荷登録ReturnValue'

/** DBに保存するデータ構造の種類の一覧を文字列として返します。 */
export function getStoredDataStructureNameList(): StoredDataStructureName[] {
  return [
    '商品',
    '従業員',
    'セッション',
    '冪等キー',
    '通知',
    'ジョブ',
    '添付ファイル',
    '入荷',
    '入荷明細',
    '売上',
    '在庫調整',
  ]
}

/** 画面から検索するデータ構造の種類の一覧を文字列として返します。 */
export function getQueryableDataStructureNameList(): QueryableDataStructureName[] {
  return [
    '商品',
    '従業員Ref',
    '従業員マスタ',
    '売上一覧',
    '入荷一覧',
    '商品一覧',
    '商品在庫増減履歴',
    '通知一覧',
    'ジョブ一覧',
    '添付ファイルRef',
  ]
}

/** コマンドの種類の一覧を文字列として返します。 */
export function getCommandNameList(): CommandName[] {
  return [
    '入荷登録',
    '商品データ取込',
    'ログイン',
    'ログアウト',
    'パスワード再発行',
    '従業員一括更新',
    '売上新規登録',
    '売上詳細画面初期表示',
    '売上修正',
    '入荷修正',
    '在庫調整登録',
    'パスワード変更',
    'クリーンナップ',
    '入荷詳細画面初期表示',
    '売上金額シミュレート',
    'ログイン状態確認',
    '通知既読設定',
    '通知すべて既読',
    '未読通知件数',
  ]
}

/** 構造体の種類の一覧を文字列として返します。 */
export function getStructureNameList(): StructureName[] {
  return [
    '入荷詳細',
    'パスワード再発行Parameter',
    '従業員一括更新Parameter',
    '売上詳細',
    '売上詳細画面初期表示Parameter',
    '在庫調整Parameter',
    '商品管理システムの商品',
    '商品管理システムの在庫数量',
    'ログインParameter',
    'パスワード変更Parameter',
    '通知既読設定Parameter',
    '未読通知件数ReturnValue',
    '入荷詳細画面初期表示Parameter',
    'ログインユーザー情報',
    '売上新規登録ReturnValue',
    '入荷登録ReturnValue',
  ]
}

/** 一覧検索処理のパラメータ指定でメンバー名の後ろにこの文字列をつけるとサーバー側処理でソートしてくれる */
export type ASC_SUFFIX = '（昇順）'
/** 一覧検索処理のパラメータ指定でメンバー名の後ろにこの文字列をつけるとサーバー側処理でソートしてくれる */
export type DESC_SUFFIX = '（降順）'
