
// このファイルは自動生成されました。このファイルの内容を直接書き換えても、次回の自動生成処理で上書きされるのでご注意ください。
// ※ このファイルを生成したクラス  : TemplatesSection.cs
// ※ このファイルを生成したメソッド: Render
// ※ このファイルを生成した nijo のバージョン: 0.0.0-dev

namespace MyApp;

/// <summary>
/// テンプレート文字列の種類ごとの、引数の値を埋め込む前の変換（エスケープなど）。
/// 種類は nijo.xml の TemplateKind 属性で指定したもの。
/// 変換の中身は、このインターフェースを実装するクラスに書き、そのクラスを <see cref="Templates{TKind}"/> の型引数に渡す。
/// サーバーと画面で同じ文字列になるように、TypeScript 側の変換と同じ結果を返すこと。
/// </summary>
public interface ITemplateKind {
    /// <summary>種類「JSON」の変換</summary>
    static abstract string JSON(string value);
    /// <summary>種類「文言」の変換</summary>
    static abstract string 文言(string value);
}

/// <summary>
/// nijo.xml の Templates セクションに定義したテンプレート文字列。
/// 引数の値は、型引数に渡したクラスの変換を通してから埋め込む。
/// アプリからは、型引数を決めたこのクラスを using static し、グループのクラスを直接参照して使う。
/// </summary>
/// <example>
/// global using static MyApp.Templates&lt;MyApp.TemplateKind&gt;;
/// </example>
public abstract class Templates<TKind> where TKind : ITemplateKind {
    /// <summary>
    /// アプリケーションのテンプレート文字列
    /// <para>
    /// アプリケーションのテンプレート文字列。入れ子のグループのテスト
    /// </para>
    /// </summary>
    public static class ApplicationTemplates {
        /// <summary>
        /// メッセージ
        /// </summary>
        public static class Messages {
            /// <summary>
            /// <c>正常に処理されました</c>
            /// <para>
            /// 成功メッセージ
            /// </para>
            /// <para>
            /// 引数が0個の場合のテスト
            /// </para>
            /// </summary>
            public static string Success() => $"正常に処理されました";
            /// <summary>
            /// <c>エラーが発生しました: {詳細}</c>
            /// <para>
            /// エラーメッセージ
            /// </para>
            /// <para>
            /// コロンの後ろには開発者向けの情報ではなくアプリケーションのユーザーに向けた文字にすること。
            /// </para>
            /// </summary>
            public static string Error(string 詳細) => $"エラーが発生しました: {TKind.文言(詳細)}";
            /// <summary>
            /// <c>{フィールド名}フィールドで{エラーの種類}エラーが発生しました。詳細: {詳細}</c>
            /// <para>
            /// バリデーションエラー
            /// </para>
            /// <para>
            /// 引数が複数ある場合のテスト
            /// </para>
            /// </summary>
            public static string ValidationError(string フィールド名, string エラーの種類, string 詳細) => $"{TKind.文言(フィールド名)}フィールドで{TKind.文言(エラーの種類)}エラーが発生しました。詳細: {TKind.文言(詳細)}";
            /// <summary>
            /// <c>システムメンテナンス中です。しばらくお待ちください。</c>
            /// <para>
            /// メンテナンスメッセージ
            /// </para>
            /// </summary>
            public static string SystemMaintenance() => $"システムメンテナンス中です。しばらくお待ちください。";
        }
        public static class API {
            /// <summary>
            /// <c>Bearer {トークン}</c>
            /// <para>
            /// 認証ヘッダー
            /// </para>
            /// </summary>
            public static string AuthHeader(string トークン) => $"Bearer {TKind.文言(トークン)}";
            /// <summary>
            /// <c>{{"message": "{メッセージ}", "timestamp": "{時刻}"}}</c>
            /// <para>
            /// JSONフォーマット
            /// </para>
            /// <para>
            /// 引用符と波括弧そのものを含む文字列、外側のグループのテンプレートの種類の上書きのテスト
            /// </para>
            /// </summary>
            public static string JsonFormat(string メッセージ, string 時刻) => $"{{\"message\": \"{TKind.JSON(メッセージ)}\", \"timestamp\": \"{TKind.JSON(時刻)}\"}}";
        }
    }
    /// <summary>
    /// システムメッセージ
    /// <para>
    /// システムメッセージ
    /// </para>
    /// </summary>
    public static class SystemMessages {
        /// <summary>
        /// <c>患者ID「{患者ID}」が見つかりません</c>
        /// <para>
        /// 患者未発見エラー
        /// </para>
        /// <para>
        /// 患者管理関連
        /// </para>
        /// </summary>
        public static string PatientNotFound(string 患者ID) => $"患者ID「{TKind.文言(患者ID)}」が見つかりません";
        /// <summary>
        /// <c>患者「{患者名}」を正常に登録しました</c>
        /// <para>
        /// 患者登録完了
        /// </para>
        /// </summary>
        public static string PatientRegistered(string 患者名) => $"患者「{TKind.文言(患者名)}」を正常に登録しました";
        /// <summary>
        /// <c>機器「{機器名}」のメンテナンスが必要です。最終点検日: {最終点検日}</c>
        /// <para>
        /// 機器メンテナンス通知
        /// </para>
        /// <para>
        /// 機器管理関連
        /// </para>
        /// </summary>
        public static string EquipmentMaintenance(string 機器名, string 最終点検日) => $"機器「{TKind.文言(機器名)}」のメンテナンスが必要です。最終点検日: {TKind.文言(最終点検日)}";
        /// <summary>
        /// <c>在庫不足: {品目名}の残り数量が{残数}個です</c>
        /// <para>
        /// 在庫アラート
        /// </para>
        /// </summary>
        public static string StockAlert(string 品目名, string 残数) => $"在庫不足: {TKind.文言(品目名)}の残り数量が{TKind.文言(残数)}個です";
        /// <summary>
        /// <c>予約を確定しました。予約番号: {予約番号}、日時: {日時}（予約番号 {予約番号} は控えておいてください）</c>
        /// <para>
        /// 予約確認
        /// </para>
        /// <para>
        /// 予約関連。同じ引数を2回使う場合のテスト
        /// </para>
        /// </summary>
        public static string ReservationConfirmed(string 予約番号, string 日時) => $"予約を確定しました。予約番号: {TKind.文言(予約番号)}、日時: {TKind.文言(日時)}（予約番号 {TKind.文言(予約番号)} は控えておいてください）";
        /// <summary>
        /// <c>予約がキャンセルされました</c>
        /// <para>
        /// 予約キャンセル
        /// </para>
        /// </summary>
        public static string ReservationCancelled() => $"予約がキャンセルされました";
        /// <summary>
        /// <c>{支払方法}での支払いを受け付けました（担当: {担当者}）</c>
        /// <para>
        /// 支払受付
        /// </para>
        /// </summary>
        public static string PaymentAccepted(string 支払方法, string 担当者) => $"{TKind.文言(支払方法)}での支払いを受け付けました（担当: {TKind.文言(担当者)}）";
        /// <summary>
        /// <c>console.log(`患者ID: ${{patientId}}, 名前: {名前}`);</c>
        /// <para>
        /// スクリプトテンプレート
        /// </para>
        /// <para>
        /// バックティック（`）と、波括弧そのものを含むテンプレート文字列のテスト
        /// </para>
        /// </summary>
        public static string ScriptTemplate(string 名前) => $"console.log(`患者ID: ${{patientId}}, 名前: {TKind.文言(名前)}`);";
        /// <summary>
        /// <c>{{"patientName": "{患者名}", "status": "active"}}</c>
        /// <para>
        /// JSONテンプレート
        /// </para>
        /// <para>
        /// ダブルクォート（"）を含むテンプレート文字列のテスト
        /// </para>
        /// </summary>
        public static string JsonTemplate(string 患者名) => $"{{\"patientName\": \"{TKind.JSON(患者名)}\", \"status\": \"active\"}}";
    }
    /// <summary>
    /// メッセージ
    /// <para>
    /// 利用者に見せるメッセージ。名前がメッセージの ID になる。
    /// 入力チェックや保存処理の共通部分で使うもの。業務ごとのメッセージは、別のグループに定義する。
    /// </para>
    /// </summary>
    public static class MSG {
        /// <summary>
        /// <c>{項目名} を入力してください。</c>
        /// <para>
        /// 必須入力エラー
        /// </para>
        /// </summary>
        public static string RequiredError(string 項目名) => $"{TKind.文言(項目名)} を入力してください。";
        /// <summary>
        /// <c>{項目名} は {最大文字数} 文字以内で入力してください。</c>
        /// <para>
        /// 文字数超過エラー
        /// </para>
        /// </summary>
        public static string MaxLengthError(string 項目名, string 最大文字数) => $"{TKind.文言(項目名)} は {TKind.文言(最大文字数)} 文字以内で入力してください。";
        /// <summary>
        /// <c>{項目名} は整数部 {整数部の桁数} 桁、小数部 {小数部の桁数} 桁以内で入力してください。</c>
        /// <para>
        /// 桁数超過エラー
        /// </para>
        /// </summary>
        public static string DigitsError(string 項目名, string 整数部の桁数, string 小数部の桁数) => $"{TKind.文言(項目名)} は整数部 {TKind.文言(整数部の桁数)} 桁、小数部 {TKind.文言(小数部の桁数)} 桁以内で入力してください。";
        /// <summary>
        /// <c>{項目名} に指定された区分値が存在しません。</c>
        /// <para>
        /// 区分値不在エラー
        /// </para>
        /// </summary>
        public static string GenericLookupValueNotFound(string 項目名) => $"{TKind.文言(項目名)} に指定された区分値が存在しません。";
        /// <summary>
        /// <c>ほかのユーザーが更新しました。</c>
        /// <para>
        /// 楽観排他エラー
        /// </para>
        /// <para>
        /// データを読み込んだ後に、ほかのユーザーが同じデータを更新していたとき
        /// </para>
        /// </summary>
        public static string ConcurrencyError() => $"ほかのユーザーが更新しました。";
        /// <summary>
        /// <c>更新対象のデータが見つかりません。</c>
        /// <para>
        /// データ不在エラー
        /// </para>
        /// <para>
        /// 更新対象・削除対象のデータがデータベース上で見つからなかったとき
        /// </para>
        /// </summary>
        public static string DataNotFoundError() => $"更新対象のデータが見つかりません。";
        /// <summary>
        /// <c>同じ値のデータが既に存在します。</c>
        /// <para>
        /// 一意制約違反エラー
        /// </para>
        /// </summary>
        public static string UniqueConstraintError() => $"同じ値のデータが既に存在します。";
        /// <summary>
        /// <c>登録処理でエラーが発生しました。</c>
        /// <para>
        /// 保存時エラー
        /// </para>
        /// <para>
        /// 登録・更新・削除のときに、データベースで何らかのエラーが起きたとき。エラーの内容は利用者に見せない
        /// </para>
        /// </summary>
        public static string UnknownUpdateError() => $"登録処理でエラーが発生しました。";
    }
}

/// <summary>
/// nijo.xml の Templates セクションに定義したテンプレート文字列の、
/// 引数の位置に渡された文字列を変換せずにそのまま置くメソッド。引数はすべて文字列で受け取る。
/// ASP.NET Core のルート定義（"/api/job/{jobId}"）のように、引数の位置に値以外のものを置くときに使う。
/// 変換しないので、利用者が入力した値など、任意の値を渡す用途には使わないこと。
/// </summary>
public static class TemplatePattern {
    /// <summary>
    /// アプリケーションのテンプレート文字列
    /// <para>
    /// アプリケーションのテンプレート文字列。入れ子のグループのテスト
    /// </para>
    /// </summary>
    public static class ApplicationTemplates {
        /// <summary>
        /// メッセージ
        /// </summary>
        public static class Messages {
            /// <summary>
            /// <c>正常に処理されました</c>
            /// <para>
            /// 成功メッセージ
            /// </para>
            /// <para>
            /// 引数が0個の場合のテスト
            /// </para>
            /// </summary>
            public static string Success() => $"正常に処理されました";
            /// <summary>
            /// <c>エラーが発生しました: {詳細}</c>
            /// <para>
            /// エラーメッセージ
            /// </para>
            /// <para>
            /// コロンの後ろには開発者向けの情報ではなくアプリケーションのユーザーに向けた文字にすること。
            /// </para>
            /// </summary>
            public static string Error(string 詳細) => $"エラーが発生しました: {詳細}";
            /// <summary>
            /// <c>{フィールド名}フィールドで{エラーの種類}エラーが発生しました。詳細: {詳細}</c>
            /// <para>
            /// バリデーションエラー
            /// </para>
            /// <para>
            /// 引数が複数ある場合のテスト
            /// </para>
            /// </summary>
            public static string ValidationError(string フィールド名, string エラーの種類, string 詳細) => $"{フィールド名}フィールドで{エラーの種類}エラーが発生しました。詳細: {詳細}";
            /// <summary>
            /// <c>システムメンテナンス中です。しばらくお待ちください。</c>
            /// <para>
            /// メンテナンスメッセージ
            /// </para>
            /// </summary>
            public static string SystemMaintenance() => $"システムメンテナンス中です。しばらくお待ちください。";
        }
        public static class API {
            /// <summary>
            /// <c>Bearer {トークン}</c>
            /// <para>
            /// 認証ヘッダー
            /// </para>
            /// </summary>
            public static string AuthHeader(string トークン) => $"Bearer {トークン}";
            /// <summary>
            /// <c>{{"message": "{メッセージ}", "timestamp": "{時刻}"}}</c>
            /// <para>
            /// JSONフォーマット
            /// </para>
            /// <para>
            /// 引用符と波括弧そのものを含む文字列、外側のグループのテンプレートの種類の上書きのテスト
            /// </para>
            /// </summary>
            public static string JsonFormat(string メッセージ, string 時刻) => $"{{\"message\": \"{メッセージ}\", \"timestamp\": \"{時刻}\"}}";
        }
    }
    /// <summary>
    /// システムメッセージ
    /// <para>
    /// システムメッセージ
    /// </para>
    /// </summary>
    public static class SystemMessages {
        /// <summary>
        /// <c>患者ID「{患者ID}」が見つかりません</c>
        /// <para>
        /// 患者未発見エラー
        /// </para>
        /// <para>
        /// 患者管理関連
        /// </para>
        /// </summary>
        public static string PatientNotFound(string 患者ID) => $"患者ID「{患者ID}」が見つかりません";
        /// <summary>
        /// <c>患者「{患者名}」を正常に登録しました</c>
        /// <para>
        /// 患者登録完了
        /// </para>
        /// </summary>
        public static string PatientRegistered(string 患者名) => $"患者「{患者名}」を正常に登録しました";
        /// <summary>
        /// <c>機器「{機器名}」のメンテナンスが必要です。最終点検日: {最終点検日}</c>
        /// <para>
        /// 機器メンテナンス通知
        /// </para>
        /// <para>
        /// 機器管理関連
        /// </para>
        /// </summary>
        public static string EquipmentMaintenance(string 機器名, string 最終点検日) => $"機器「{機器名}」のメンテナンスが必要です。最終点検日: {最終点検日}";
        /// <summary>
        /// <c>在庫不足: {品目名}の残り数量が{残数}個です</c>
        /// <para>
        /// 在庫アラート
        /// </para>
        /// </summary>
        public static string StockAlert(string 品目名, string 残数) => $"在庫不足: {品目名}の残り数量が{残数}個です";
        /// <summary>
        /// <c>予約を確定しました。予約番号: {予約番号}、日時: {日時}（予約番号 {予約番号} は控えておいてください）</c>
        /// <para>
        /// 予約確認
        /// </para>
        /// <para>
        /// 予約関連。同じ引数を2回使う場合のテスト
        /// </para>
        /// </summary>
        public static string ReservationConfirmed(string 予約番号, string 日時) => $"予約を確定しました。予約番号: {予約番号}、日時: {日時}（予約番号 {予約番号} は控えておいてください）";
        /// <summary>
        /// <c>予約がキャンセルされました</c>
        /// <para>
        /// 予約キャンセル
        /// </para>
        /// </summary>
        public static string ReservationCancelled() => $"予約がキャンセルされました";
        /// <summary>
        /// <c>{支払方法}での支払いを受け付けました（担当: {担当者}）</c>
        /// <para>
        /// 支払受付
        /// </para>
        /// </summary>
        public static string PaymentAccepted(string 支払方法, string 担当者) => $"{支払方法}での支払いを受け付けました（担当: {担当者}）";
        /// <summary>
        /// <c>console.log(`患者ID: ${{patientId}}, 名前: {名前}`);</c>
        /// <para>
        /// スクリプトテンプレート
        /// </para>
        /// <para>
        /// バックティック（`）と、波括弧そのものを含むテンプレート文字列のテスト
        /// </para>
        /// </summary>
        public static string ScriptTemplate(string 名前) => $"console.log(`患者ID: ${{patientId}}, 名前: {名前}`);";
        /// <summary>
        /// <c>{{"patientName": "{患者名}", "status": "active"}}</c>
        /// <para>
        /// JSONテンプレート
        /// </para>
        /// <para>
        /// ダブルクォート（"）を含むテンプレート文字列のテスト
        /// </para>
        /// </summary>
        public static string JsonTemplate(string 患者名) => $"{{\"patientName\": \"{患者名}\", \"status\": \"active\"}}";
    }
    /// <summary>
    /// メッセージ
    /// <para>
    /// 利用者に見せるメッセージ。名前がメッセージの ID になる。
    /// 入力チェックや保存処理の共通部分で使うもの。業務ごとのメッセージは、別のグループに定義する。
    /// </para>
    /// </summary>
    public static class MSG {
        /// <summary>
        /// <c>{項目名} を入力してください。</c>
        /// <para>
        /// 必須入力エラー
        /// </para>
        /// </summary>
        public static string RequiredError(string 項目名) => $"{項目名} を入力してください。";
        /// <summary>
        /// <c>{項目名} は {最大文字数} 文字以内で入力してください。</c>
        /// <para>
        /// 文字数超過エラー
        /// </para>
        /// </summary>
        public static string MaxLengthError(string 項目名, string 最大文字数) => $"{項目名} は {最大文字数} 文字以内で入力してください。";
        /// <summary>
        /// <c>{項目名} は整数部 {整数部の桁数} 桁、小数部 {小数部の桁数} 桁以内で入力してください。</c>
        /// <para>
        /// 桁数超過エラー
        /// </para>
        /// </summary>
        public static string DigitsError(string 項目名, string 整数部の桁数, string 小数部の桁数) => $"{項目名} は整数部 {整数部の桁数} 桁、小数部 {小数部の桁数} 桁以内で入力してください。";
        /// <summary>
        /// <c>{項目名} に指定された区分値が存在しません。</c>
        /// <para>
        /// 区分値不在エラー
        /// </para>
        /// </summary>
        public static string GenericLookupValueNotFound(string 項目名) => $"{項目名} に指定された区分値が存在しません。";
        /// <summary>
        /// <c>ほかのユーザーが更新しました。</c>
        /// <para>
        /// 楽観排他エラー
        /// </para>
        /// <para>
        /// データを読み込んだ後に、ほかのユーザーが同じデータを更新していたとき
        /// </para>
        /// </summary>
        public static string ConcurrencyError() => $"ほかのユーザーが更新しました。";
        /// <summary>
        /// <c>更新対象のデータが見つかりません。</c>
        /// <para>
        /// データ不在エラー
        /// </para>
        /// <para>
        /// 更新対象・削除対象のデータがデータベース上で見つからなかったとき
        /// </para>
        /// </summary>
        public static string DataNotFoundError() => $"更新対象のデータが見つかりません。";
        /// <summary>
        /// <c>同じ値のデータが既に存在します。</c>
        /// <para>
        /// 一意制約違反エラー
        /// </para>
        /// </summary>
        public static string UniqueConstraintError() => $"同じ値のデータが既に存在します。";
        /// <summary>
        /// <c>登録処理でエラーが発生しました。</c>
        /// <para>
        /// 保存時エラー
        /// </para>
        /// <para>
        /// 登録・更新・削除のときに、データベースで何らかのエラーが起きたとき。エラーの内容は利用者に見せない
        /// </para>
        /// </summary>
        public static string UnknownUpdateError() => $"登録処理でエラーが発生しました。";
    }
}
