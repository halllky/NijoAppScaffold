namespace MyApp;

partial class OverridedApplicationService {
    protected override async Task OnExecute通知既読設定Async(通知既読設定ParameterDisplayData param, 通知既読設定ParameterMessages messages, OperationContext context) {
        if (param.既読 == null) {
            messages.既読.AddError(MSG.ReadStatusRequiredError());
            return;
        }

        // 他のユーザー宛ての通知は、存在しない通知と同じ扱いにし、存在することも知らせない。
        // 書き込むのは宛先の本人だけで、後から書いた方が勝っても困らないので、画面が読み込んだ時点ではなく、ここで読み込んだ時点のバージョンで楽観排他をかける
        var notificationId = param.通知ID;
        var notification = (await DbContext
            .LoadLatestForEdit通知WhereAsync(query => Filter自分宛て(query).Where(n => n.通知ID == notificationId)))
            .SingleOrDefault();
        if (notification == null) {
            messages.AddError(MSG.NotificationNotFoundError());
            return;
        }

        // すでに指定の状態なら、既読にした日時を変えないよう、何もしない
        if ((notification.既読日時 != null) == param.既読) return;
        notification.既読日時 = param.既読.Value ? CurrentTime : null;

        var isValid = notification.TryValidate(messages, out var validated);
        // 既読日時は画面で指定された既読か否かから決めているので、そのエラーは既読に出す
        messages.As<通知SaveCommandMessages>().既読日時.MoveTo(messages.既読);
        if (!isValid) return;
        if (context.ValidationOnly) return;

        await using var tran = await BeginTransactionAsync();
        var result = await DbContext.TrySaveAsync(validated, messages);
        if (!result.Success) {
            return;
        }
        await tran.CommitAsync();
    }
}
