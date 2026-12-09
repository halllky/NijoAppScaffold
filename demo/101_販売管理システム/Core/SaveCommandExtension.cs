using System.Diagnostics.CodeAnalysis;

namespace MyApp;

/// <summary>
/// 自動生成された登録・更新・削除コマンドの拡張メソッド。
/// </summary>
public static class SaveCommandExtension {

    /// <summary>
    /// コマンドの現在の値を検証し、 <see cref="OverridedDbContext.TrySaveAsync"/> の引数に渡すための検証済みオブジェクトを作成します。
    /// エラーがある場合は検証済みオブジェクトを作成せず、引数のメッセージコンテナにエラーメッセージを書き込みます。
    /// 画面に返さずにエラーの内容を見たい場合や、項目名を読み替えて書き込みたい場合は、自動生成された
    /// <see cref="ISaveCommand{TValidated, TMessages}.TryValidate"/> を使ってください。
    /// </summary>
    /// <param name="messageContainer">エラーの書き込み先</param>
    /// <param name="validated">エラーが無い場合のみ、現時点の値を固定した検証済みコマンド</param>
    /// <returns>エラーが無ければ true。 <paramref name="messageContainer"/> に元から入っていたエラーの影響は受けません。</returns>
    public static bool TryValidate<TValidated, TMessages>(
        this ISaveCommand<TValidated, TMessages> command,
        IMessageSetter messageContainer,
        [NotNullWhen(true)] out TValidated? validated)
        where TValidated : ValidatedCommand
        where TMessages : MessageSetter {

        var isValid = command.TryValidate(out validated, out var errors);
        errors.CopyTo(messageContainer);
        return isValid;
    }
}
