using Microsoft.EntityFrameworkCore;

namespace MyApp.UnitTest;

partial class DB接続あり_更新あり {

    [Test]
    [Category("DB接続あり（更新あり）")]
    public async Task 並び順の値が同じデータはキーの順に並びページを切り替えても重複や抜けがない() {
        var scope = TestUtilImpl.Instance.CreateScope(nameof(並び順の値が同じデータはキーの順に並びページを切り替えても重複や抜けがない));
        // 登録した順とキーの順を変えて、たまたま登録した順に返ってきただけの結果と区別する
        foreach (var 従業員番号 in new[] { "USER_C", "USER_A", "USER_D", "USER_B" }) {
            await Add従業員Async(scope.App.DbContext, 従業員番号);
        }
        await scope.App.DbContext.従業員DbSet.ExecuteUpdateAsync(e => e.SetProperty(x => x.氏名, "同姓同名"));

        await using var request = await NewRequestAsAsync(scope, "USER_A");
        var loaded = new List<string?>();
        for (var page = 0; page < 4; page++) {
            var condition = new 従業員RefSearchCondition { Sort = ["従業員Ref.氏名（降順）"], Skip = page, Take = 1 };
            var result = await request.Value.LoadAsync(condition, new 従業員RefSearchConditionMessages([], new()), new OperationContext { ValidationOnly = false });
            loaded.AddRange(result!.CurrentPageItems.Select(x => x.従業員番号));
        }

        Assert.That(loaded, Is.EqualTo(new[] { "USER_A", "USER_B", "USER_C", "USER_D" }));
    }
}
