using System.Diagnostics.CodeAnalysis;

namespace MyApp;

partial class OverridedApplicationService {
    protected override async Task<入荷登録ReturnValueDisplayData?> OnExecute入荷登録Async(入荷詳細DisplayData param, 入荷詳細Messages messages, OperationContext context) {
        // 入荷ヘッダ
        var newId = $"{CurrentTime:yyyyMMdd}-{Guid.NewGuid().GetHashCode():X8}";
        var header = DbContext.StartCreating入荷();
        header.入荷ID = newId;
        header.入荷日時 = param.入荷日時;
        header.担当者 = new() { 従業員番号 = param.担当者.従業員番号 };
        header.備考 = param.備考;
        // 添付書類。ファイルは画面で選んだ時点で一時保存されており、ここで保存すると確定する
        header.添付書類 = param.添付書類.Select(x => new 入荷の添付書類CreateCommand {
            添付書類ID = Guid.NewGuid().ToString(),
            ファイル = new() { 識別子 = x.ファイル.識別子 },
            備考 = x.備考,
        }).ToList();
        header.TryValidate(messages, out var validatedHeader);

        // 明細は1件以上必須
        if (param.入荷商品一覧.Count == 0) {
            messages.入荷商品一覧.AddError(MSG_DEMO101.ArrivalItemRequiredError());
        }

        // 入荷明細
        var details = new List<ValidatedCommand<入荷明細UpdateCommand>>();
        for (var i = 0; i < param.入荷商品一覧.Count; i++) {
            var item = param.入荷商品一覧[i];
            var message = messages.入荷商品一覧[i];

            var detail = DbContext.StartCreating入荷明細();
            detail.入荷明細ID = Guid.NewGuid().ToString();
            detail.入荷 = new() { 入荷ID = newId };
            detail.在庫調整 = null;
            detail.商品 = new() { 商品SEQ = item.商品.商品SEQ };
            detail.仕入単価_税抜 = item.仕入単価_税抜;
            detail.消費税区分 = item.消費税区分;
            detail.入荷数量 = item.数量;
            detail.残数量 = item.数量; // 入荷時は残数量＝入荷数量
            detail.備考 = item.備考;

            if (TryValidate入荷明細(detail, message, out var validated)) {
                details.Add(validated);
            }
        }

        if (validatedHeader == null || messages.HasError() || context.ValidationOnly) return null;

        // ヘッダと明細で1つのトランザクション
        await using var tran = await BeginTransactionAsync();

        var headerResult = await DbContext.TrySaveAsync(validatedHeader, messages);
        if (!headerResult.Success) {
            return null;
        }

        var detailResult = await DbContext.TrySaveAsync(details, messages);
        if (!detailResult.Success) {
            return null;
        }
        await Notify在庫数量Async(detailResult.Updated.Select(x => x.商品?.商品SEQ));

        await tran.CommitAsync();
        messages.AddInfo(MSG_DEMO101.ArrivalRegisteredInfo());
        return new() { 入荷ID = newId };
    }

    /// <summary>
    /// 入荷明細のコマンドを検証し、検証エラーを画面の入荷商品一覧の行に書き込みます。入荷数量と残数量のエラーは、画面の数量に書き込みます。
    /// </summary>
    private static bool TryValidate入荷明細(
        ISaveCommand<ValidatedCommand<入荷明細UpdateCommand>> command,
        入荷商品一覧Messages rowMessages,
        [NotNullWhen(true)] out ValidatedCommand<入荷明細UpdateCommand>? validated) {

        var isValid = command.TryValidate(rowMessages, out validated);

        // 入荷数量と残数量は画面の数量から決めているので、それらのエラーは数量に出す
        var errors = rowMessages.As<入荷明細SaveCommandMessages>();
        errors.入荷数量.MoveTo(rowMessages.数量);
        errors.残数量.MoveTo(rowMessages.数量);

        return isValid;
    }
}
