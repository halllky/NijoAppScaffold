
// このファイルは自動生成されました。このファイルの内容を直接書き換えても、次回の自動生成処理で上書きされるのでご注意ください。
// ※ このファイルを生成したクラス  : SaveCommand.cs
// ※ このファイルを生成したメソッド: RenderInterface
// ※ このファイルを生成した nijo のバージョン: 0.0.0-dev

using System.Diagnostics.CodeAnalysis;

namespace MyApp;

/// <summary>
/// 新規登録・更新・削除のコマンド。
/// 集約の種類を問わずにコマンドを扱う共通処理を書くときに使う。
/// </summary>
/// <typeparam name="TValidated">検証済みコマンドの型</typeparam>
public interface ISaveCommand<TValidated> where TValidated : ValidatedCommand {

    /// <summary>
    /// このコマンドの現在の値を検証します。このコマンドの状態は変更しません。
    /// 必須チェックなどスキーマ定義から自動生成されるチェックと、楽観排他のバージョンの食い違いのチェックが行なわれます。
    /// </summary>
    /// <param name="destination">
    /// 検証エラーの書き込み先。このコマンドの各項目のエラーは、この書き込み先の下の、コマンドと同じ名前のパスに書き込まれます。楽観排他のエラーは書き込み先そのものに書き込まれます。
    /// </param>
    /// <param name="validated">
    /// エラーが無い場合のみ、現時点の値を固定した検証済みコマンド。
    /// 以降にこのコマンドを書き換えても影響を受けない。
    /// </param>
    /// <returns>
    /// この検証でエラーが書き込まれなければ true。
    /// <paramref name="destination"/> に元から入っていたエラーの影響は受けません。
    /// </returns>
    bool TryValidate(IMessageSetter destination, [NotNullWhen(true)] out TValidated? validated);
}
