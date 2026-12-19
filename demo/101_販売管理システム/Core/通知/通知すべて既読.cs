namespace MyApp;

partial class OverridedApplicationService {
    protected override async Task OnExecute通知すべて既読Async(MessageSetter messages, OperationContext context) {
        // 更新者・更新日時などを記録するため、DB を直接更新せず、読み込んだ通知を保存の処理に渡す。
        // 書き込むのは宛先の本人だけなので、ここで読み込んだ時点のバージョンで楽観排他をかける
        var unread = await DbContext.LoadLatestForEdit通知WhereAsync(query => Filter自分宛て(query).Where(n => n.既読日時 == null));

        var commands = new List<ValidatedCommand<通知UpdateCommand>>();
        foreach (var notification in unread) {
            notification.既読日時 = CurrentTime;
            if (!notification.TryValidate(messages, out var validated)) return;
            commands.Add(validated);
        }
        // 一覧に表示されていない通知も既読になり、まとめて未読に戻す手段もないので、確認を挟む
        if (context.ValidationOnly) {
            context.Confirms.Add(MSG.MarkAllNotificationsReadConfirm());
            return;
        }
        if (commands.Count == 0) return;

        await using var tran = await BeginTransactionAsync();
        var result = await DbContext.TrySaveAsync(commands, messages);
        if (!result.Success) {
            return;
        }
        await tran.CommitAsync();
    }
}
