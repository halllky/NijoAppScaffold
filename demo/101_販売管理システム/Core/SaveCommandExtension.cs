using System.Diagnostics.CodeAnalysis;

namespace MyApp;

/// <summary>
/// 自動生成された登録・更新・削除コマンドの拡張メソッド。
/// </summary>
public static class SaveCommandExtension {

    /// <summary>
    /// コマンドの現在の値を検証し、エラーを <paramref name="writeTo"/> に書き込みます。
    /// エラーは <see cref="IMessageSetter.CopyTo"/> と同じく同名のパスに書き込まれるので、
    /// 画面とコマンドで階層が異なる場合は対応する階層（例: <c>messages.明細[i]</c>）を渡してください。
    /// 戻り値は今回の検証結果だけで決まり、<paramref name="writeTo"/> に前から入っていたエラーの影響は受けません。
    /// 画面に返さずにエラーの内容を見たい場合や、項目名を読み替えて書き込みたい場合は、自動生成された
    /// <see cref="ISaveCommand{TValidated, TMessages}.TryValidate"/> を使ってください。
    /// </summary>
    /// <param name="writeTo">エラーの書き込み先</param>
    /// <param name="validated">エラーが無い場合のみ、現時点の値を固定した検証済みコマンド</param>
    /// <returns>エラーが無ければ true</returns>
    public static bool TryValidate<TValidated, TMessages>(
        this ISaveCommand<TValidated, TMessages> command,
        IMessageSetter writeTo,
        [NotNullWhen(true)] out TValidated? validated)
        where TValidated : ValidatedCommand
        where TMessages : MessageSetter {

        var isValid = command.TryValidate(out validated, out var errors);
        errors.CopyTo(writeTo);
        return isValid;
    }
}
