
// このファイルは自動生成されました。このファイルの内容を直接書き換えても、次回の自動生成処理で上書きされるのでご注意ください。
// ※ このファイルを生成したクラス  : ConstantsSection.cs
// ※ このファイルを生成したメソッド: RenderRootAggregate
// ※ このファイルを生成した nijo のバージョン: 0.0.0-dev

namespace MyApp;

/// <summary>
/// アプリケーション設定
/// <para>
/// アプリケーション設定の定数定義
/// </para>
/// </summary>
public static class ApplicationSettings {
    /// <summary>
    /// <c>医療機器管理システム</c>
    /// <para>
    /// アプリケーション名
    /// </para>
    /// <para>
    /// クライアント側のトップページの表示に利用。
    /// </para>
    /// </summary>
    public const string AppName = "医療機器管理システム";
    /// <summary>
    /// <c>1.0.0</c>
    /// <para>
    /// バージョン
    /// </para>
    /// <para>
    /// csprojファイルのバージョン番号と合わせること。
    /// </para>
    /// </summary>
    public const string Version = "1.0.0";
    /// <summary>
    /// <c>3</c>
    /// <para>
    /// 最大リトライ回数
    /// </para>
    /// </summary>
    public const int MaxRetryCount = 3;
    /// <summary>
    /// <c>30.5</c>
    /// <para>
    /// タイムアウト秒数
    /// </para>
    /// </summary>
    public const decimal TimeoutSeconds = 30.5m;
    /// <summary>
    /// データベース設定
    /// </summary>
    public static class Database {
        /// <summary>
        /// <c>30</c>
        /// <para>
        /// 接続タイムアウト
        /// </para>
        /// </summary>
        public const int ConnectionTimeout = 30;
        /// <summary>
        /// <c>60</c>
        /// <para>
        /// コマンドタイムアウト
        /// </para>
        /// </summary>
        public const int CommandTimeout = 60;
        /// <summary>
        /// <c>100</c>
        /// <para>
        /// 最大接続数
        /// </para>
        /// </summary>
        public const int MaxConnections = 100;
    }
    /// <summary>
    /// API設定
    /// </summary>
    public static class API {
        /// <summary>
        /// <c>https://api.example-medical-test.local.example.com</c>
        /// <para>
        /// APIベースURL
        /// </para>
        /// </summary>
        public const string BaseUrl = "https://api.example-medical-test.local.example.com";
    }
    /// <summary>
    /// UI設定
    /// </summary>
    public static class UI {
        /// <summary>
        /// <c>20</c>
        /// <para>
        /// ページサイズ
        /// </para>
        /// </summary>
        public const int PageSize = 20;
        /// <summary>
        /// <c>10.5</c>
        /// <para>
        /// 最大ファイルサイズ(MB)
        /// </para>
        /// </summary>
        public const decimal MaxFileSize = 10.5m;
        /// <summary>
        /// カラー設定
        /// </summary>
        public static class Colors {
            /// <summary>
            /// <c>#007bff</c>
            /// <para>
            /// プライマリカラー
            /// </para>
            /// </summary>
            public const string Primary = "#007bff";
            /// <summary>
            /// <c>#6c757d</c>
            /// <para>
            /// セカンダリカラー
            /// </para>
            /// </summary>
            public const string Secondary = "#6c757d";
            /// <summary>
            /// <c>#28a745</c>
            /// <para>
            /// 成功カラー
            /// </para>
            /// </summary>
            public const string Success = "#28a745";
            /// <summary>
            /// <c>#ffc107</c>
            /// <para>
            /// 警告カラー
            /// </para>
            /// </summary>
            public const string Warning = "#ffc107";
            /// <summary>
            /// <c>#dc3545</c>
            /// <para>
            /// エラーカラー
            /// </para>
            /// </summary>
            public const string Error = "#dc3545";
        }
    }
}
