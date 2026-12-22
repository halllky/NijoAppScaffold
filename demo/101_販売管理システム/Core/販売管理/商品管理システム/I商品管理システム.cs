namespace MyApp.Core.外部システム.商品管理システム;

/// <summary>
/// 商品管理システム インターフェース。
/// 開発環境ではモック、本番環境では実際の外部システム連携クラスを使う。
/// （このアプリケーションはデモなので本番環境は無い。あくまでイメージ）
///
/// 切り替えは appsettings.json の設定値を介してDIコンテナで行う。
/// </summary>
public interface I商品管理システム {
    /// <summary>
    /// 最新の商品データを取得して返します。
    /// </summary>
    IEnumerable<商品管理システムの商品Dto> Enumerate商品データ();
    /// <summary>
    /// 在庫数量を更新します。
    /// </summary>
    void Update在庫数量(商品管理システムの在庫数量Dto 在庫);
}
