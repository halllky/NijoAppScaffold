using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MyApp.Core.Authorization;

namespace MyApp;

partial class OverridedApplicationService {

    /// <summary>
    /// 初期パスワード
    /// </summary>
    private const string INIT_PASSWORD = "pass";

    protected override async Task OnExecuteパスワード再発行Async(パスワード再発行ParameterDisplayData param, パスワード再発行ParameterMessages messages, OperationContext context) {

        // 入力チェック
        if (param.対象者 == null) {
            messages.対象者.AddError(MSG.SelectRequiredError("対象者"));
            return;
        }

        // パスワードのハッシュ化
        var passwordHash = PasswordHash.Create(INIT_PASSWORD);

        // 更新。
        // 画面で編集された行ではないので読み込み時点のバージョンで楽観排他をかける。
        var employeeNumber = param.対象者.従業員番号;
        var employee = await DbContext
            .LoadLatestForEdit従業員Async(new() { 従業員番号 = employeeNumber });
        if (employee == null) {
            messages.AddError(MSG.DataNotFoundError());
            return;
        }
        employee.パスワード = passwordHash.Hash;
        employee.SALT = passwordHash.Salt;

        // 対象者のデータの検証なので、エラーは画面の対象者に出す
        if (!employee.TryValidate(messages.対象者, out var validated)) return;
        if (context.ValidationOnly) return;

        await using var tran = await BeginTransactionAsync();

        var result = await DbContext.TrySaveAsync(validated, messages.対象者);
        if (!result.Success) {
            return;
        }

        // 再発行前のパスワードでログインしている状態を残さないよう、対象者のセッションをすべて消す
        await DbContext.セッションDbSet
            .Where(s => s.ユーザ_従業員番号 == employeeNumber)
            .ExecuteDeleteAsync();

        await tran.CommitAsync();
        Log.LogInformation("パスワードを再発行しました。対象の従業員番号: {EmployeeNumber}", employeeNumber);
    }
}
