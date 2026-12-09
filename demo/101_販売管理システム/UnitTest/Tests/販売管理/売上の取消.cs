using Microsoft.EntityFrameworkCore;

namespace MyApp.UnitTest;

partial class DB接続あり_更新あり {

    [Test]
    [Category("DB接続あり（更新あり）")]
    public async Task 売上の取消は負の数量で登録し在庫を戻す() {
        var scope = TestUtilImpl.Instance.CreateScope(nameof(売上の取消は負の数量で登録し在庫を戻す));
        await new DummyDataGeneratorInUnitTest(new OperationContext { ValidationOnly = false }).GenerateAsync(scope.App);
        var db = scope.App.DbContext;
        var sales = await db.売上DbSet.AsNoTracking().FirstAsync();

        await using (var request = await NewRequestAsAsync(scope, sales.担当者_従業員番号!)) {
            var context = new OperationContext { ValidationOnly = false };
            var detail = await Load売上詳細Async(request.Value, sales.売上SEQ!.Value, context);
            var product = detail.売上詳細の売上明細[0].商品;
            var stockBefore = await Sum残数量Async(db, product.商品SEQ!.Value);

            detail.売上詳細の売上明細.Add(new() {
                商品 = product,
                区分 = 売上明細区分.取消,
                売上数量 = -1,
            });
            var messages = new 売上詳細Messages([], new());
            await request.Value.Execute売上修正Async(detail, messages, context);
            Assert.That(messages.HasError(), Is.False, TestFailureMessage.Build("取消の明細を追加できませんでした。", context, messages));

            Assert.That(await Sum残数量Async(db, product.商品SEQ!.Value), Is.EqualTo(stockBefore + 1));

            // 読み直すと、登録した負の金額が自動計算の金額と一致するので、手修正の金額にはならない
            var reloaded = await Load売上詳細Async(request.Value, sales.売上SEQ!.Value, context);
            var cancel = reloaded.売上詳細の売上明細.Single(d => d.区分 == 売上明細区分.取消);
            Assert.That(cancel.売上数量, Is.EqualTo(-1));
            Assert.That(cancel.売上総額_税込_自動計算, Is.LessThan(0));
            Assert.That(cancel.売上総額_税込_手修正, Is.Null);
        }
    }

    private static async Task<売上詳細DisplayData> Load売上詳細Async(OverridedApplicationService app, int 売上SEQ, OperationContext context) {
        var messages = new 売上詳細画面初期表示ParameterMessages([], new());
        var detail = await app.Execute売上詳細画面初期表示Async(new() { 売上SEQ = 売上SEQ }, messages, context);
        Assert.That(detail, Is.Not.Null, TestFailureMessage.Build("売上を読み込めませんでした。", context, messages));
        return detail!;
    }

    private static async Task<int> Sum残数量Async(OverridedDbContext db, int 商品SEQ) {
        return await db.入荷明細DbSet
            .AsNoTracking()
            .Where(x => x.商品_商品SEQ == 商品SEQ)
            .SumAsync(x => x.残数量 ?? 0);
    }
}
