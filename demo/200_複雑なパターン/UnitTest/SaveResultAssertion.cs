namespace MyApp.UnitTest;

/// <summary>
/// コマンドの検証と保存処理の結果の検証
/// </summary>
internal static class SaveResultAssertion {
    /// <summary>どこにも表示しない、メッセージの入れ物を作成します。</summary>
    public static MessageSetter CreateMessages() {
        return new([], new MessageContainer());
    }

    /// <summary>検証エラーが無いことを検証し、検証済みコマンドを返します。</summary>
    public static TValidated AssertValid<TValidated>(this ISaveCommand<TValidated> command) where TValidated : ValidatedCommand {
        var errors = CreateMessages();
        if (command.TryValidate(errors, out var validated)) return validated;

        throw new AssertionException(string.Join(Environment.NewLine, errors.GetAllMessages()));
    }

    /// <summary>新規登録または更新を1件保存し、成功したことを検証して、保存後のデータを返します。失敗した場合はエラーメッセージをテスト結果に出力します。</summary>
    public static async Task<T> SaveAndAssertSucceededAsync<T>(this OverridedDbContext db, ValidatedCommand<T> command) where T : class {
        var messages = CreateMessages();
        var result = await db.TrySaveAsync(command, messages);
        AssertSucceeded(result, messages);
        return result.Updated;
    }
    /// <summary>削除を1件保存し、成功したことを検証します。失敗した場合はエラーメッセージをテスト結果に出力します。</summary>
    public static async Task SaveAndAssertSucceededAsync<T>(this OverridedDbContext db, ValidatedDeleteCommand<T> command) where T : class {
        var messages = CreateMessages();
        AssertSucceeded(await db.TrySaveAsync(command, messages), messages);
    }
    /// <summary>複数件をまとめて保存し、成功したことを検証して、保存後のデータを返します。失敗した場合はエラーメッセージをテスト結果に出力します。</summary>
    public static async Task<IList<T>> SaveAndAssertSucceededAsync<T>(this OverridedDbContext db, IReadOnlyList<ValidatedCommand<T>> commands) where T : class {
        var messages = CreateMessages();
        var result = await db.TrySaveAsync(commands, messages);
        AssertSucceeded(result, messages);
        return result.Updated;
    }

    private static void AssertSucceeded(SaveResult result, MessageSetter messages) {
        Assert.That(result.Success, Is.True, string.Join(Environment.NewLine, messages.GetAllMessages()));
    }
}
