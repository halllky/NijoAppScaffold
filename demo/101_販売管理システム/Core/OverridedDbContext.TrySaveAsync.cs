using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MyApp;

/// <summary>
/// データの保存処理。
/// 保存時に行うべきことはシステムの要件によって大きく異なるので自動生成せず、ここに記述している。
/// 以下はあくまで既定の実装であり、実際のアプリケーションの要件に応じて自由に書き換えてよい。
/// </summary>
partial class OverridedDbContext {

    /// <summary>
    /// 検証済みの新規登録または更新を、1件保存します。
    /// </summary>
    /// <remarks>
    /// <para>
    /// 検証時点の値で変更追跡を開始して <see cref="DbContext.SaveChangesAsync"/> を実行し、
    /// 成否にかかわらず、終了時に変更追跡を終了します。
    /// 更新日時や更新者といった監査項目と、更新後の楽観排他のバージョンの指定はこの中で行われます。
    /// </para>
    /// <para>
    /// トランザクションの開始、コミット、ロールバックは行いません。
    /// 失敗しても同じトランザクションはそのまま使えるので、コミットするか否かは呼び出し側で判断してください。
    /// </para>
    /// <para>
    /// 一度このメソッドの引数に渡した検証済みコマンドと、同じコマンドから作成された別の検証済みコマンドは、
    /// 成否にかかわらず再度このメソッドの引数として渡すことはできません。
    /// </para>
    /// <para>
    /// 保存時に発生したエラーは、例外ではなく戻り値で失敗を返します。エラーメッセージの書き込み先は、引数 messages の説明を参照してください。
    /// キー重複を項目ごとに見せたいなどの場合は、検証の際に独自に確認してください。
    /// </para>
    /// </remarks>
    /// <param name="messages">保存できなかった場合のエラーメッセージの書き込み先</param>
    /// <returns>
    /// 保存の成否と保存後のデータ。
    /// 保存後のデータは検証前のコマンドとは別のインスタンスです。
    /// 保存時に採番されたシーケンスの参照や、続けて別の更新を行なうときに使えます。
    /// </returns>
    /// <exception cref="InvalidOperationException">トランザクションが開始されていない場合、保存処理の前に別の変更が行なわれている場合、および使用済みのコマンドを渡した場合</exception>
    public async Task<SaveResult<TUpdateCommand>> TrySaveAsync<TUpdateCommand>(ValidatedCommand<TUpdateCommand> command, IMessageSetter messages, CancellationToken ct = default) where TUpdateCommand : class {
        var result = await TrySaveCoreAsync([command], ct).ConfigureAwait(false);
        if (result.Failure != null) {
            messages.AddError(result.Failure.Message);
            return SaveResult<TUpdateCommand>.Failed(result.Failure.Kind);
        }
        return SaveResult<TUpdateCommand>.Succeeded(result.Updated[0]);
    }

    /// <summary>
    /// 検証済みの削除を、1件保存します。
    /// 物理削除か論理削除かはスキーマ定義に従います。
    /// </summary>
    /// <remarks>
    /// 処理内容と、失敗時や例外時の挙動は新規登録・更新の場合と同じです。
    /// <inheritdoc cref="TrySaveAsync{TUpdateCommand}(ValidatedCommand{TUpdateCommand}, IMessageSetter, CancellationToken)" path="/remarks/*"/>
    /// </remarks>
    /// <param name="messages">保存できなかった場合のエラーメッセージの書き込み先</param>
    /// <returns>保存の成否</returns>
    /// <exception cref="InvalidOperationException">トランザクションが開始されていない場合、保存処理の前に別の変更が行なわれている場合、および使用済みのコマンドを渡した場合</exception>
    public async Task<SaveResult> TrySaveAsync<TUpdateCommand>(ValidatedDeleteCommand<TUpdateCommand> command, IMessageSetter messages, CancellationToken ct = default) where TUpdateCommand : class {
        var result = await TrySaveCoreAsync([command], ct).ConfigureAwait(false);
        if (result.Failure != null) {
            messages.AddError(result.Failure.Message);
            return SaveResult.Failed(result.Failure.Kind);
        }
        return SaveResult.Succeeded();
    }

    /// <summary>
    /// 検証済みの複数の新規登録・更新・削除を、1回の SaveChangesAsync で一括保存します。
    /// 1件でも失敗すると、このメソッドによる変更はすべて保存されません。
    /// </summary>
    /// <remarks>
    /// <para>
    /// 失敗の原因になったコマンドが1つに特定できた場合、エラーメッセージはそのコマンドの <see cref="ValidatedCommand.ErrorDestination"/>
    /// （検証エラーの書き込み先）に書き込みます。特定できない場合は <paramref name="messages"/> に書き込みます。
    /// 同時に保存するコマンドの中でキーが重複した場合は、後ろにあるコマンドの書き込み先に書き込みます。
    /// </para>
    /// <para>
    /// 一部が失敗しても他はコミットさせたい場合は、コマンドの数だけループで回してこのメソッドを呼び、都度コミットしてください。
    /// </para>
    /// <para>
    /// 引数のコマンドの中でキーが重複している場合は <see cref="SaveFailureKind.UniqueConstraint"/> の失敗になります。
    /// 同じキーの削除と新規登録を同時に行なうこともできないので、その場合はこのメソッドを2回に分けて呼んでください。
    /// </para>
    /// 処理内容と、失敗時や例外時の挙動は1件ずつ保存する場合と同じです。
    /// <inheritdoc cref="TrySaveAsync{TUpdateCommand}(ValidatedCommand{TUpdateCommand}, IMessageSetter, CancellationToken)" path="/remarks/*"/>
    /// </remarks>
    /// <param name="messages">保存できなかった原因のコマンドが特定できない場合の、エラーメッセージの書き込み先</param>
    /// <returns>
    /// 保存の成否と保存後のデータ。
    /// 保存後のデータの順番は引数の順番と対応します。削除されたものは含まれないので、削除を含む場合は要素の位置がその分ずれます。
    /// シーケンスが主キーの新規データは、保存前にはキーが決まっていないので、キーではなく順番で引き当ててください。
    /// </returns>
    /// <exception cref="InvalidOperationException">トランザクションが開始されていない場合、保存処理の前に別の変更が行なわれている場合、および使用済みのコマンドを渡した場合</exception>
    public async Task<SaveResult<IList<TUpdateCommand>>> TrySaveAsync<TUpdateCommand>(IReadOnlyList<ValidatedCommand<TUpdateCommand>> commands, IMessageSetter messages, CancellationToken ct = default) where TUpdateCommand : class {
        var result = await TrySaveCoreAsync(commands, ct).ConfigureAwait(false);
        if (result.Failure != null) {
            (result.Failure.Command?.ErrorDestination ?? messages).AddError(result.Failure.Message);
            return SaveResult<IList<TUpdateCommand>>.Failed(result.Failure.Kind);
        }
        return SaveResult<IList<TUpdateCommand>>.Succeeded(result.Updated);
    }

    /// <summary>保存処理の本体。エラーメッセージをどこに書き込むかは呼び出し元が決める</summary>
    private async Task<(IList<TUpdateCommand> Updated, SaveFailure? Failure)> TrySaveCoreAsync<TUpdateCommand>(IReadOnlyList<ValidatedCommand<TUpdateCommand>> commands, CancellationToken ct) where TUpdateCommand : class {
        if (Database.CurrentTransaction == null) throw new InvalidOperationException("トランザクションが開始されていません。");

        // このメソッドの外で何らかのエンティティが変更されており、かつまだ SaveChanges が呼ばれていない場合、
        // このメソッドの保存によってそれらも巻き添えで保存されてしまう。そういった変更が無いかを調べる。
        if (ChangeTracker.HasChanges()) throw new InvalidOperationException("保存処理の前に別の変更が行なわれています。");

        // 引数のコマンド内部でキー重複していないかを調べる。
        // 変更追跡を開始するとEFCoreの例外になってしまうので、その前に検出する
        var keys = new HashSet<object>();
        foreach (var command in commands) {
            var key = command.GetKeyForDuplicateCheck();
            if (key == null || keys.Add(key)) continue;

            _logger.LogWarning("同時に保存しようとしたデータのキーが重複しています: {command}", ToLogString(command));
            return ([], new(SaveFailureKind.UniqueConstraint, MSG.UniqueConstraintError(), command));
        }

        // 例外の原因のエンティティから、どのコマンドで失敗したかを引き当てるため、コマンドごとに持つ
        var trackedByCommand = new List<(ValidatedCommand Command, IReadOnlyList<object> Entities)>();
        var tracked = new List<object>();
        try {
            // 変更追跡を開始し、更新日時・更新者・更新後楽観排他バージョンを設定する
            foreach (var command in commands) {
                var entities = command.StartTracking();
                trackedByCommand.Add((command, entities));
                tracked.AddRange(entities);
            }

            // 添付されたファイルを確かめ、一時保存や参照なしのファイルを確定の状態にする。
            // 業務のデータと同じ SaveChanges で保存するので、業務のデータの保存が失敗すればファイルの状態も変わらない
            var attachments = await Track添付ファイルの確定Async(ct).ConfigureAwait(false);
            if (attachments == null) {
                _logger.LogWarning("添付できないファイルが指定されました: {commands}", ToLogString(commands));
                return ([], new(SaveFailureKind.AttachmentNotAvailable, MSG.AttachmentNotAvailableError(), null));
            }
            tracked.AddRange(attachments);

            // 保存実行
            await SaveChangesAsync(ct).ConfigureAwait(false);

        } catch (DbUpdateConcurrencyException ex) {
            // 楽観排他エラー
            _logger.LogWarning(ex, "楽観排他エラーが発生しました: {commands}", ToLogString(commands));
            return ([], new(SaveFailureKind.Concurrency, GetConcurrencyErrorMessage(), FindFailedCommand(ex)));

        } catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex)) {
            // 一意制約違反。
            // 他ユーザーとの操作競合の可能性が高いため、ハンドリング内容は楽観排他に準ずる。
            _logger.LogWarning(ex, "一意制約違反が発生しました: {commands}", ToLogString(commands));
            return ([], new(SaveFailureKind.UniqueConstraint, MSG.UniqueConstraintError(), FindFailedCommand(ex)));

        } catch (DbUpdateException ex) {
            // 一般DBエラー。接続が切れた場合など色々。
            // 例外の内容は利用者に見せず、ログにだけ出す
            _logger.LogError(ex, "保存処理でエラーが発生しました: {commands}", ToLogString(commands));
            return ([], new(SaveFailureKind.DatabaseError, MSG.UnknownUpdateError(), FindFailedCommand(ex)));

        } finally {
            // 後続処理に影響が出るのを防ぐためエンティティを解放
            foreach (var entity in tracked) {
                Entry(entity).State = EntityState.Detached;
            }
        }

        _logger.LogInformation("データを保存しました: {commands}", ToLogString(commands));

        // 後続処理で使えるようにするために保存後データを返す
        var updated = commands
            .Select(command => command.ToSavedCommand())
            .OfType<TUpdateCommand>()
            .ToList();
        return (updated, null);

        // 例外の原因のエンティティがすべて同じコマンドのものなら、そのコマンドを返す。
        // データベースによっては一括で送った行がすべて原因として報告されるので、複数のコマンドにまたがる場合は特定できないものとする
        ValidatedCommand? FindFailedCommand(DbUpdateException ex) {
            var failed = ex.Entries
                .Select(entry => trackedByCommand.FirstOrDefault(x => x.Entities.Contains(entry.Entity)).Command)
                .Distinct()
                .ToArray();
            return failed.Length == 1 ? failed[0] : null;
        }
    }

    /// <summary>保存処理の失敗の内容</summary>
    /// <param name="Command">失敗の原因になったコマンド。特定できない場合は null</param>
    private sealed record SaveFailure(SaveFailureKind Kind, string Message, ValidatedCommand? Command);

    /// <summary>
    /// 楽観排他エラーのメッセージ。
    /// 保存時の例外のほか、自動生成された更新・削除コマンドが、読み込んだ後のバージョンの変化を検出したときにも使われる。
    /// </summary>
    public override string GetConcurrencyErrorMessage() {
        return MSG.ConcurrencyError();
    }

    /// <summary>
    /// 一意制約違反か否かを判定します。RDBMSの種類に依存します。
    /// ここでは SQLite にあわせています。
    /// </summary>
    private static bool IsUniqueConstraintViolation(DbUpdateException ex) {
        const int SQLITE_CONSTRAINT = 19;
        const int SQLITE_CONSTRAINT_PRIMARYKEY = 1555;
        const int SQLITE_CONSTRAINT_UNIQUE = 2067;

        return ex.InnerException is SqliteException {
            SqliteErrorCode: SQLITE_CONSTRAINT,
            SqliteExtendedErrorCode: SQLITE_CONSTRAINT_PRIMARYKEY or SQLITE_CONSTRAINT_UNIQUE,
        };
    }

    private static string ToLogString(ValidatedCommand command) {
        return command.ToLogJson().ToJsonString(LOG_JSON_OPTIONS);
    }
    private static string ToLogString(IEnumerable<ValidatedCommand> commands) {
        return string.Join(", ", commands.Select(ToLogString));
    }
    private static readonly JsonSerializerOptions LOG_JSON_OPTIONS = new() {
        // Unicode文字のエスケープを抑制
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };
}

/// <summary>
/// 保存処理の結果
/// </summary>
public class SaveResult {
    protected SaveResult(bool success, SaveFailureKind? failureKind) {
        Success = success;
        FailureKind = failureKind;
    }

    /// <summary>保存に成功したか否か</summary>
    public bool Success { get; }
    /// <summary>失敗の種類。成功した場合は null</summary>
    public SaveFailureKind? FailureKind { get; }

    internal static SaveResult Succeeded() => new(true, null);
    internal static SaveResult Failed(SaveFailureKind failureKind) => new(false, failureKind);
}

/// <summary>
/// 保存処理の結果と保存後のデータ
/// </summary>
public sealed class SaveResult<T> : SaveResult {
    private SaveResult(bool success, SaveFailureKind? failureKind, T? updated) : base(success, failureKind) {
        _updated = updated;
    }
    private readonly T? _updated;

    /// <summary>
    /// 保存後のデータ。検証前のコマンドとは別のインスタンスです。
    /// 保存時に採番されたシーケンスの参照や、続けて別の更新を行なうときに使用します。
    /// </summary>
    /// <exception cref="InvalidOperationException">保存に失敗している場合</exception>
    public T Updated => Success
        ? _updated!
        : throw new InvalidOperationException("保存に失敗しているので保存後のデータはありません。");

    internal static SaveResult<T> Succeeded(T updated) => new(true, null, updated);
    internal static new SaveResult<T> Failed(SaveFailureKind failureKind) => new(false, failureKind, default);
}

/// <summary>
/// 保存処理の失敗の種類
/// </summary>
public enum SaveFailureKind {
    /// <summary>楽観排他エラー</summary>
    Concurrency,
    /// <summary>一意制約違反</summary>
    UniqueConstraint,
    /// <summary>その他のデータベースのエラー</summary>
    DatabaseError,
    /// <summary>存在しないファイルや、他のユーザーが一時保存したファイルが添付されていた</summary>
    AttachmentNotAvailable,
}
