using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyApp.Core.Authorization;
using MyApp.Core.ジョブ;

namespace MyApp;

partial class OverridedApplicationService {

    /// <summary>
    /// 終了したジョブの記録とスプールフォルダの保存期間。これを過ぎたものはクリーンナップで削除する。
    /// </summary>
    public static readonly TimeSpan 終了したジョブの保存期間 = TimeSpan.FromDays(90);

    /// <summary>
    /// ジョブを登録する。登録したジョブは、後からサーバーのプロセス内で登録順に実行される。
    /// 業務データと一緒に確定させるため、トランザクションの中で呼ぶこと。業務の処理がロールバックされれば、ジョブも登録されない。
    /// ログインユーザーがいれば画面から起動したジョブとみなし、そのユーザーを起動したユーザーとして記録する。
    /// </summary>
    /// <param name="種類">引数をとらないジョブの種類</param>
    /// <param name="起動したユーザーを記録する">
    /// false にすると、ログインユーザーがいても起動したユーザーを記録しない。そのジョブは、定期実行のジョブと同じく、起動したユーザーのいないジョブとして扱われる。
    /// 業務処理の中で、利用者の操作とは関係なく登録するジョブで false にする。
    /// true のままだと、たまたまその業務処理を動かした利用者が、そのジョブを起動したことになってしまう。
    /// </param>
    /// <returns>登録したジョブの ID</returns>
    /// <exception cref="InvalidOperationException">トランザクションが開始されていない場合</exception>
    public Task<long> RegisterジョブAsync(ジョブの種類 種類, bool 起動したユーザーを記録する = true) {
        if (種類.Has引数) throw new ArgumentException($"ジョブの種類「{種類.Name}」には引数を渡してください。", nameof(種類));
        return RegisterジョブAsync(種類.Name, 引数: null, 起動したユーザーを記録する);
    }

    /// <inheritdoc cref="RegisterジョブAsync(ジョブの種類, bool)"/>
    /// <param name="種類">引数をとるジョブの種類</param>
    /// <param name="引数">ジョブの本体に渡す引数</param>
    public Task<long> RegisterジョブAsync<TArgument>(ジョブの種類<TArgument> 種類, TArgument 引数, bool 起動したユーザーを記録する = true) {
        return RegisterジョブAsync(種類.Name, ジョブの種類<TArgument>.SerializeArgument(引数), 起動したユーザーを記録する);
    }

    private async Task<long> RegisterジョブAsync(string 種類, string? 引数, bool 起動したユーザーを記録する) {
        var command = DbContext.StartCreatingジョブ();
        command.種類 = 種類;
        command.引数 = 引数;
        command.状態 = ジョブの状態.待機;
        command.起動したユーザー = 起動したユーザーを記録する ? LoginUser?.従業員番号 : null;

        // 登録内容は利用者の入力ではなくプログラムが決めるので、保存できない内容はプログラムの誤りとして例外にする
        var errors = new MessageSetter([], new MessageContainer());
        if (!command.TryValidate(errors, out var validated)) {
            throw new InvalidOperationException($"ジョブを登録できません: {string.Join(", ", errors.GetAllMessages())}");
        }
        var result = await DbContext.TrySaveAsync(validated, errors);
        if (!result.Success) {
            throw new InvalidOperationException($"ジョブを登録できませんでした: {string.Join(", ", errors.GetAllMessages())}");
        }
        return result.Updated.ジョブID!.Value;
    }

    /// <summary>
    /// ジョブを、ログインユーザーに閲覧権限があるものに絞り込む。システム管理者は全員のジョブを、それ以外のユーザーは自分が起動したジョブだけを閲覧できる。
    /// 利用者の操作でジョブを参照する処理（一覧、スプールのダウンロード）は、必ずこれで絞り込むこと。
    /// </summary>
    /// <exception cref="InvalidOperationException">ログインしていない場合</exception>
    private IQueryable<ジョブDbEntity> Filter閲覧できるジョブ(IQueryable<ジョブDbEntity> query) {
        var loginUser = LoginUser ?? throw new InvalidOperationException("ログインしていない状態で、ジョブが参照されました。");
        if (loginUser.Isシステム管理者) return query;
        return query.Where(j => j.起動したユーザー == loginUser.従業員番号);
    }

    /// <summary>
    /// この DI スコープ内の処理を、指定したジョブの処理として扱うようにする。
    /// ログインユーザーは、画面から起動したジョブなら起動したユーザーとし、定期実行のジョブや、起動したユーザーが削除済みの場合はなしとする。
    /// 作成者・更新者には、ログインユーザーがいればそのユーザーを、いなければジョブの種類を記録する。
    /// </summary>
    internal async Task ActAsジョブAsync(string 種類, string? 起動したユーザー) {
        LoginUser? loginUser = null;
        if (起動したユーザー != null) {
            var employee = await DbContext.従業員DbSet
                .Include(e => e.権限)
                .SingleOrDefaultAsync(e => e.従業員番号 == 起動したユーザー);
            if (employee != null) loginUser = LoginUser.From(employee);
        }
        ServiceProvider.GetRequiredService<LoginUserProvider>().SetWithoutSession(loginUser, 種類);
    }

    /// <summary>
    /// 待機中のジョブのうち最も早く登録されたものを、実行中に更新して返す。
    /// ほかのスレッドが先に取り出したジョブは楽観排他エラーで更新に失敗するので、その場合は次のジョブを探す。
    /// </summary>
    /// <returns>取り出したジョブ。待機中のジョブが無ければ null</returns>
    internal async Task<取り出したジョブ?> Take次のジョブAsync() {
        while (true) {
            var candidate = (await DbContext.LoadLatestForEditジョブWhereAsync(query => query
                .Where(j => j.状態 == ジョブの状態.待機)
                .OrderBy(j => j.ジョブID)
                .Take(1)))
                .SingleOrDefault();
            if (candidate == null) return null;

            await ActAsジョブAsync(candidate.種類!, candidate.起動したユーザー);
            candidate.状態 = ジョブの状態.実行中;
            candidate.開始日時 = CurrentTime;
            candidate.実行したサーバー = Environment.MachineName;
            var errors = new MessageSetter([], new MessageContainer());
            if (!candidate.TryValidate(errors, out var validated)) {
                throw new InvalidOperationException($"ジョブを実行中にできません: {string.Join(", ", errors.GetAllMessages())}");
            }

            await using var tran = await BeginTransactionAsync();
            var result = await DbContext.TrySaveAsync(validated, errors);
            if (result.FailureKind == SaveFailureKind.Concurrency) continue;
            if (!result.Success) {
                throw new InvalidOperationException($"ジョブを実行中にできませんでした: {string.Join(", ", errors.GetAllMessages())}");
            }
            await tran.CommitAsync();

            return new(candidate.ジョブID!.Value, candidate.種類!, candidate.引数, candidate.起動したユーザー);
        }
    }

    /// <summary>
    /// 取り出したジョブの本体を実行する。作業フォルダとスプールフォルダは実行前に作成し、作業フォルダは実行後に削除する。
    /// 本体が例外を投げたら、Error レベルでログを出力し、異常終了とする。
    /// 起動したユーザーが削除されていたら、本体を実行せずに異常終了とする。ログインユーザーなしで実行すると、起動したユーザーとは違う権限で動いてしまうため。
    /// </summary>
    /// <returns>終了時の状態と、利用者向けの結果のメッセージ</returns>
    internal async Task<(ジョブの状態 状態, string? 結果メッセージ)> Executeジョブの本体Async(取り出したジョブ taken, ジョブの種類 種類, CancellationToken cancellationToken) {
        if (taken.起動したユーザー != null && LoginUser == null) {
            Log.LogError("ジョブを起動したユーザー「{User}」が削除されているため、実行しません。", taken.起動したユーザー);
            return (ジョブの状態.異常終了, MSG.JobFailedResult());
        }

        var job = new 実行中のジョブ(taken.ジョブID, taken.引数, Settings.Job.Get作業フォルダ(taken.ジョブID), Settings.Job.Getスプールフォルダ(taken.ジョブID), cancellationToken);
        try {
            Directory.CreateDirectory(job.作業フォルダ);
            Directory.CreateDirectory(job.スプールフォルダ);
            await 種類.ExecuteAsync(this, job);
            return (ジョブの状態.正常終了, job.結果メッセージ);

        } catch (Exception ex) when (ex is OperationCanceledException && cancellationToken.IsCancellationRequested) {
            Log.LogError(ex, "サーバーの停止により、ジョブを中断しました。");
            return (ジョブの状態.異常終了, job.結果メッセージ ?? MSG.JobInterruptedResult());

        } catch (Exception ex) {
            Log.LogError(ex, "ジョブが異常終了しました。");
            return (ジョブの状態.異常終了, job.結果メッセージ ?? MSG.JobFailedResult());

        } finally {
            Delete作業フォルダ(job.作業フォルダ);
        }
    }

    /// <summary>
    /// 作業フォルダを削除する。使用中のファイルがあるなどで削除できなかった場合は、クリーンナップで改めて削除を試みる。
    /// </summary>
    private void Delete作業フォルダ(string path) {
        try {
            if (Directory.Exists(path)) Directory.Delete(path, recursive: true);
        } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) {
            Log.LogWarning(ex, "ジョブの作業フォルダを削除できませんでした: {Directory}", path);
        }
    }

    /// <summary>
    /// 種類が定義されていないジョブを異常終了とする。
    /// ジョブの登録後に、その種類を削除したバージョンのプログラムをリリースした場合などに起きる。
    /// </summary>
    internal (ジョブの状態 状態, string? 結果メッセージ) Fail定義されていない種類のジョブ(string 種類) {
        Log.LogError("ジョブの種類「{Kind}」が定義されていません。", 種類);
        return (ジョブの状態.異常終了, MSG.JobKindUndefinedResult());
    }

    /// <summary>
    /// ジョブの結果を記録する。画面から起動したジョブなら、起動したユーザーに終了を通知する。
    /// 通知は結果の記録とは別のトランザクションで作る。起動したユーザーが削除されているなどで通知を作れなくても、結果の記録まで取り消されないようにするため。
    /// </summary>
    internal async Task Recordジョブの結果Async(long ジョブID, ジョブの状態 状態, string? 結果メッセージ) {
        var job = await DbContext
            .LoadLatestForEditジョブAsync(new() { ジョブID = ジョブID })
            ?? throw new InvalidOperationException($"ジョブ {ジョブID} が見つかりません。");
        job.状態 = 状態;
        job.終了日時 = CurrentTime;
        job.結果メッセージ = 結果メッセージ;
        var errors = new MessageSetter([], new MessageContainer());
        if (!job.TryValidate(errors, out var validated)) {
            throw new InvalidOperationException($"ジョブの結果を記録できません: {string.Join(", ", errors.GetAllMessages())}");
        }

        await using (var tran = await BeginTransactionAsync()) {
            var result = await DbContext.TrySaveAsync(validated, errors);
            if (!result.Success) {
                throw new InvalidOperationException($"ジョブの結果を記録できませんでした: {string.Join(", ", errors.GetAllMessages())}");
            }
            await tran.CommitAsync();
        }

        // 起動したユーザーがいない場合や、ジョブの実行中にそのユーザーが削除された場合は、通知しない
        if (job.起動したユーザー == null) return;
        if (!await DbContext.従業員DbSet.AnyAsync(e => e.従業員番号 == job.起動したユーザー)) return;
        try {
            await using var tran = await BeginTransactionAsync();
            var 本文 = 状態 == ジョブの状態.正常終了
                ? MSG.JobSucceededNotification(job.種類!)
                : MSG.JobFailedNotification(job.種類!);
            await Create通知Async([job.起動したユーザー], 本文, PAGES_URL.P004());
            await tran.CommitAsync();
        } catch (Exception ex) {
            // 起動したユーザーがいることを調べてから通知を作るまでの間に、そのユーザーが削除されると、ここで例外になる。
            // 結果は記録済みなので、例外は投げ直さずにログに残すだけにして、ジョブの状態は変えない
            Log.LogError(ex, "ジョブ {JobId} の終了を通知できませんでした。", ジョブID);
        }
    }

    /// <summary>
    /// 実行中のまま残っているジョブの ID を返す。
    /// ジョブを実行するサーバーは1台だけなので、そのサーバーの起動時点で実行中のジョブは、前回の停止で中断されたものである。
    /// 実行したサーバーでは絞り込まない。実行役を別のサーバーに変えたときや、サーバーの名前が変わったときにも、中断されたジョブを見つけられるようにするため。
    /// </summary>
    internal async Task<long[]> Load中断されたジョブIDAsync() {
        return await DbContext.ジョブDbSet
            .Where(j => j.状態 == ジョブの状態.実行中)
            .Select(j => j.ジョブID!.Value)
            .ToArrayAsync();
    }

    /// <summary>
    /// 終了から保存期間が過ぎたジョブの記録を削除する。クリーンナップで呼ぶ。
    /// あわせて、次のフォルダを削除する。
    /// <list type="bullet">
    /// <item>記録が無いジョブのスプールフォルダ</item>
    /// <item>作業フォルダのうち、実行中のジョブのもの以外（ジョブの終了時に削除できずに残ったもの）</item>
    /// </list>
    /// </summary>
    /// <returns>削除した記録の件数</returns>
    private async Task<int> Delete保存期間を過ぎたジョブAsync() {
        var threshold = CurrentTime - 終了したジョブの保存期間;
        var deletedCount = await DbContext.ジョブDbSet
            .Where(j => (j.状態 == ジョブの状態.正常終了 || j.状態 == ジョブの状態.異常終了) && j.終了日時 < threshold)
            .ExecuteDeleteAsync();

        // フォルダの一覧は、ジョブの記録を読む前に取る。
        // 記録を読んだ後に一覧を取ると、その間に実行を始めたジョブのフォルダが一覧に入り、実行中に削除してしまうため。
        var spoolFolders = Getジョブごとのフォルダ(Settings.Job.SpoolDirectory);
        var workFolders = Getジョブごとのフォルダ(Settings.Job.WorkDirectory);

        var existingIds = await DbContext.ジョブDbSet
            .Select(j => j.ジョブID!.Value)
            .ToArrayAsync();
        Deleteフォルダ(spoolFolders, existingIds);

        var runningIds = await DbContext.ジョブDbSet
            .Where(j => j.状態 == ジョブの状態.実行中)
            .Select(j => j.ジョブID!.Value)
            .ToArrayAsync();
        Deleteフォルダ(workFolders, runningIds);

        return deletedCount;
    }

    /// <summary>
    /// 指定したフォルダの直下にあるジョブごとのフォルダ（名前はジョブ ID）を返す。
    /// </summary>
    private static string[] Getジョブごとのフォルダ(string parent) {
        return Directory.Exists(parent) ? Directory.GetDirectories(parent) : [];
    }

    /// <summary>
    /// ジョブごとのフォルダのうち、残すジョブ以外のものをすべて削除する。
    /// 名前が数値でないフォルダも削除する。
    /// </summary>
    private void Deleteフォルダ(string[] folders, IEnumerable<long> 残すジョブID) {
        var keep = 残すジョブID.Select(id => id.ToString()).ToHashSet();
        foreach (var folder in folders.Where(f => !keep.Contains(Path.GetFileName(f)))) {
            try {
                // 一覧を取った後に、ジョブの終了時の削除で消えていることがある
                if (!Directory.Exists(folder)) continue;
                Directory.Delete(folder, recursive: true);
            } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) {
                // 使用中のファイルがあると削除できない。次回のクリーンナップで改めて削除を試みる
                Log.LogWarning(ex, "ジョブのフォルダを削除できませんでした: {Directory}", folder);
            }
        }
    }
}
