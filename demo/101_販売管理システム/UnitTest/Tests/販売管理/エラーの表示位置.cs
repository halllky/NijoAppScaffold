using Microsoft.EntityFrameworkCore;

namespace MyApp.UnitTest;

/// <summary>
/// 保存するデータの検証エラーが、画面のどの項目に付くかのテスト
/// </summary>
partial class DB接続あり_更新あり {

    [Test]
    [Category("DB接続あり（更新あり）")]
    public async Task 売上修正で追加した明細の金額のエラーは画面の同じ行の手修正に付く() {
        var scope = TestUtilImpl.Instance.CreateScope(nameof(売上修正で追加した明細の金額のエラーは画面の同じ行の手修正に付く));
        await new DummyDataGeneratorInUnitTest(new OperationContext { ValidationOnly = false }).GenerateAsync(scope.App);
        var sales = await scope.App.DbContext.売上DbSet.AsNoTracking().FirstAsync();

        await using var request = await NewRequestAsAsync(scope, sales.担当者_従業員番号!);
        var context = new OperationContext { ValidationOnly = true };
        var detail = await Load売上詳細Async(request.Value, sales.売上SEQ!.Value, context);

        // 画面の先頭に明細を追加する。保存するコマンドでは、追加した明細は既存の明細の後ろに並ぶので、画面とコマンドで行の位置が食い違う
        detail.売上明細.Insert(0, new() {
            商品 = detail.売上明細[0].商品,
            区分 = 売上明細区分.売上,
            売上数量 = 1,
            売上総額_税込_手修正 = -100,
        });
        var messages = new 売上詳細Messages([], new());
        await request.Value.Execute売上修正Async(detail, messages, context);

        Assert.Multiple(() => {
            Assert.That(messages.売上明細[0].売上総額_税込_手修正.HasError(), Is.True, TestFailureMessage.Build("先頭の行の手修正にエラーが付きませんでした。", context, messages));
            Assert.That(messages.売上明細.Skip(1).Any(row => row.HasError()), Is.False);
        });
    }

    [Test]
    [Category("DB接続あり（更新あり）")]
    public async Task 売上修正で読み込んだ後に他者が更新していたらエラーは画面全体に付く() {
        var scope = TestUtilImpl.Instance.CreateScope(nameof(売上修正で読み込んだ後に他者が更新していたらエラーは画面全体に付く));
        await new DummyDataGeneratorInUnitTest(new OperationContext { ValidationOnly = false }).GenerateAsync(scope.App);
        var db = scope.App.DbContext;
        var sales = await db.売上DbSet.AsNoTracking().FirstAsync();

        await using var request = await NewRequestAsAsync(scope, sales.担当者_従業員番号!);
        var context = new OperationContext { ValidationOnly = true };
        var detail = await Load売上詳細Async(request.Value, sales.売上SEQ!.Value, context);
        await db.売上DbSet
            .Where(x => x.売上SEQ == sales.売上SEQ)
            .ExecuteUpdateAsync(x => x.SetProperty(e => e.Version, e => e.Version + 1));

        var messages = new 売上詳細Messages([], new());
        await request.Value.Execute売上修正Async(detail, messages, context);

        Assert.That(messages.GetState()?.Errors, Is.Not.Empty, TestFailureMessage.Build("画面全体にエラーが付きませんでした。", context, messages));
    }

    [Test]
    [Category("DB接続あり（更新あり）")]
    public async Task 従業員一括更新で読み込んだ後に他者が更新していた行のエラーはその行に付く() {
        var scope = TestUtilImpl.Instance.CreateScope(nameof(従業員一括更新で読み込んだ後に他者が更新していた行のエラーはその行に付く));
        await new DummyDataGeneratorInUnitTest(new OperationContext { ValidationOnly = false }).GenerateAsync(scope.App);
        foreach (var 従業員番号 in new[] { "E1", "E2" }) {
            await Execute従業員一括更新Async(scope.App, new 更新対象従業員一覧DisplayData {
                ExistsInDatabase = false,
                従業員 = new() { 従業員番号 = 従業員番号, 氏名 = "氏名", 権限 = [] },
            });
        }
        var db = scope.App.DbContext;
        var versions = await db.従業員DbSet
            .AsNoTracking()
            .Where(e => e.従業員番号 == "E1" || e.従業員番号 == "E2")
            .ToDictionaryAsync(e => e.従業員番号!, e => e.Version);

        // 2行目だけ、画面に表示した後に他者が更新した
        var rows = new[] { "E1", "E2" }.Select(従業員番号 => new 更新対象従業員一覧DisplayData {
            ExistsInDatabase = true,
            WillBeChanged = true,
            従業員 = new() { 従業員番号 = 従業員番号, 氏名 = "変更後", Version = versions[従業員番号], 権限 = [] },
        }).ToList();
        await db.従業員DbSet
            .Where(e => e.従業員番号 == "E2")
            .ExecuteUpdateAsync(x => x.SetProperty(e => e.Version, e => e.Version + 1));

        var messages = new 従業員一括更新ParameterMessages([], new());
        var context = new OperationContext { ValidationOnly = true };
        await scope.App.Execute従業員一括更新Async(new() { 更新対象従業員一覧 = rows }, messages, context);

        Assert.Multiple(() => {
            Assert.That(messages.更新対象従業員一覧[1].従業員.GetState()?.Errors, Is.Not.Empty, TestFailureMessage.Build("2行目にエラーが付きませんでした。", context, messages));
            Assert.That(messages.更新対象従業員一覧[0].HasError(), Is.False);
        });
    }
}
