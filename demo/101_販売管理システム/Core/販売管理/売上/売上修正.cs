using Microsoft.EntityFrameworkCore;

namespace MyApp;

partial class OverridedApplicationService {
    protected override async Task OnExecute売上修正Async(売上詳細DisplayData param, 売上詳細Messages messages, OperationContext context) {
        // 入力チェック
        if (param.売上SEQ == null) {
            messages.AddError(MSG_DEMO101.NotSpecifiedError("売上SEQ"));
            return;
        }

        // 既存データの読み込み
        var command = await DbContext.LoadForEdit売上Async(new 売上KeyWithVersion(param.Version) {
            売上SEQ = param.売上SEQ,
        });
        if (command == null) {
            messages.AddError(MSG.DataNotFoundError());
            return;
        }

        var allocationPlans = new List<(売上詳細の売上明細DisplayData Detail, int RowIndex, List<(string StockId, int Deduct)> Plan)>();

        // 入荷明細のキャッシュ
        var stockCache = new Dictionary<int, List<入荷明細DbEntity>>();
        var currentStockMap = new Dictionary<string, int>();

        // 新規追加明細の特定と在庫計算
        for (var i = 0; i < param.売上明細.Count; i++) {
            var detail = param.売上明細[i];
            var message = messages.売上明細[i];

            // 既存明細はスキップ
            if (detail.ExistsInDatabase) {
                // 編集されていたらエラー
                if (detail.WillBeChanged || detail.WillBeDeleted) {
                    message.AddError(MSG_DEMO101.ExistingSalesDetailNotEditableError());
                }

                continue;
            }

            var productId = detail.商品.商品SEQ;
            var quantity = detail.売上数量 ?? 0;

            if (productId == null) {
                message.商品.AddError(MSG.SelectRequiredError("商品"));
                continue;
            }
            if (detail.区分 == null) {
                message.区分.AddError(MSG.SelectRequiredError("区分"));
                continue;
            }
            // 取消は負の数量で登録する
            if (detail.区分 == 売上明細区分.売上 && quantity <= 0) {
                message.売上数量.AddError(MSG_DEMO101.SalesQuantityPositiveError());
                continue;
            }
            if (detail.区分 == 売上明細区分.取消 && quantity >= 0) {
                message.売上数量.AddError(MSG_DEMO101.CancelQuantityNegativeError());
                continue;
            }

            // 在庫取得
            if (!stockCache.TryGetValue(productId.Value, out var stocksForProduct)) {
                stocksForProduct = new List<入荷明細DbEntity>();
                stockCache[productId.Value] = stocksForProduct;
            }

            var plan = new List<(string StockId, int Deduct)>();

            if (detail.区分 == 売上明細区分.売上) {
                // 売上：在庫引当 (FIFO)
                var needed = quantity;

                while (needed > 0) {
                    // メモリ上の在庫から引当可能なものを探す
                    var availableStocks = stocksForProduct
                        .Where(x => (currentStockMap.ContainsKey(x.入荷明細ID!) ? currentStockMap[x.入荷明細ID!] : 0) > 0)
                        .OrderBy(x => x.CreatedAt)
                        .ToList();

                    foreach (var stock in availableStocks) {
                        var currentAmount = currentStockMap.TryGetValue(stock.入荷明細ID!, out var value) ? value : 0;
                        if (currentAmount <= 0) continue;

                        var deduct = Math.Min(currentAmount, needed);
                        plan.Add((stock.入荷明細ID!, deduct));
                        currentStockMap[stock.入荷明細ID!] = currentAmount - deduct;
                        needed -= deduct;
                        if (needed == 0) break;
                    }

                    if (needed == 0) break;

                    // 不足分をDBから追加取得
                    var loadedIds = stocksForProduct.Select(x => x.入荷明細ID).ToList();
                    var newStocks = await DbContext.入荷明細DbSet
                        .Include(x => x.入荷)
                        .Where(x => x.商品_商品SEQ == productId.Value)
                        .Where(x => !loadedIds.Contains(x.入荷明細ID))
                        .OrderBy(x => x.CreatedAt) // FIFO
                        .Take(10) // 10件ずつ取得
                        .ToListAsync();

                    if (newStocks.Count == 0) {
                        // これ以上在庫がない
                        var totalAvailable = stocksForProduct.Sum(x => currentStockMap.TryGetValue(x.入荷明細ID!, out var value) ? value : 0);
                        message.売上数量.AddError(MSG_DEMO101.InsufficientStockError(totalAvailable.ToString()));
                        break;
                    }

                    // キャッシュに追加
                    foreach (var s in newStocks) {
                        stocksForProduct.Add(s);
                        if (!currentStockMap.ContainsKey(s.入荷明細ID!)) {
                            currentStockMap[s.入荷明細ID!] = s.残数量 ?? 0;
                        }
                    }
                }
            } else {
                // 取消：在庫戻し (LIFO)
                var needed = -quantity; // 正の値

                while (needed > 0) {
                    // メモリ上の在庫から戻し可能なものを探す
                    var returnableStocks = stocksForProduct
                        .Where(x => (x.入荷数量 ?? 0) - (currentStockMap.TryGetValue(x.入荷明細ID!, out var value) ? value : 0) > 0)
                        .OrderByDescending(x => x.CreatedAt) // LIFO
                        .ToList();

                    foreach (var stock in returnableStocks) {
                        var currentAmount = currentStockMap.TryGetValue(stock.入荷明細ID!, out var value) ? value : 0;
                        var maxReturn = (stock.入荷数量 ?? 0) - currentAmount;
                        if (maxReturn <= 0) continue;

                        var deduct = -Math.Min(maxReturn, needed); // 負の値（在庫を増やす）
                        plan.Add((stock.入荷明細ID!, deduct));

                        currentStockMap[stock.入荷明細ID!] = currentAmount - deduct; // マイナスを引く＝足す
                        needed += deduct; // neededは正、deductは負
                        if (needed == 0) break;
                    }

                    if (needed == 0) break;

                    // 不足分をDBから追加取得
                    var loadedIds = stocksForProduct.Select(x => x.入荷明細ID).ToList();
                    var newStocks = await DbContext.入荷明細DbSet
                        .Include(x => x.入荷)
                        .Where(x => x.商品_商品SEQ == productId.Value)
                        .Where(x => !loadedIds.Contains(x.入荷明細ID))
                        .OrderByDescending(x => x.CreatedAt) // LIFO
                        .Take(10) // 10件ずつ取得
                        .ToListAsync();

                    if (newStocks.Count == 0) {
                        // これ以上戻せる在庫がない
                        var totalReturnable = stocksForProduct.Sum(x => (x.入荷数量 ?? 0) - (currentStockMap.TryGetValue(x.入荷明細ID!, out var value) ? value : 0));
                        message.売上数量.AddError(MSG_DEMO101.InsufficientReturnableStockError(totalReturnable.ToString()));
                        break;
                    }

                    // キャッシュに追加
                    foreach (var s in newStocks) {
                        stocksForProduct.Add(s);
                        if (!currentStockMap.ContainsKey(s.入荷明細ID!)) {
                            currentStockMap[s.入荷明細ID!] = s.残数量 ?? 0;
                        }
                    }
                }
            }

            if (message.HasError()) continue;

            allocationPlans.Add((detail, i, plan));
        }

        if (messages.HasError()) {
            return;
        }

        // 念のため自動計算分の売上総額を再計算しておく
        Simulate(param);

        // 備考の更新
        command.備考 = param.備考;

        // 新規明細の追加
        var addedRows = new List<(int CommandIndex, int RowIndex)>();
        foreach (var (detail, rowIndex, plan) in allocationPlans) {
            addedRows.Add((command.売上明細.Count, rowIndex));
            command.売上明細.Add(new() {
                明細ID = Guid.NewGuid().ToString(),
                商品 = new() { 商品SEQ = detail.商品.商品SEQ },
                区分 = detail.区分,
                売上数量 = detail.売上数量,

                // 手修正があればそちらを優先
                売上総額_税込 = detail.売上総額_税込_手修正 ?? detail.売上総額_税込_自動計算,

                引当明細 = plan.Select(p => new 引当明細UpdateCommand {
                    入荷 = new() { 入荷明細ID = p.StockId },
                    引当数量 = p.Deduct,
                }).ToList(),
            });
        }

        // コマンドの明細の並び（既存の明細、追加した明細の順）は画面と違うので、
        // 検証エラーはいったん画面に無い場所に書き込んでから、画面の同じ明細の行へ移す
        var errors = messages.Child($"売上({param.売上SEQ})").As<売上SaveCommandMessages>();
        command.TryValidate(errors, out var validated);
        var addedRowIndexes = addedRows.ToDictionary(x => x.CommandIndex, x => x.RowIndex);
        for (var commandIndex = 0; commandIndex < command.売上明細.Count; commandIndex++) {
            if (!addedRowIndexes.TryGetValue(commandIndex, out var rowIndex)) {
                var 明細ID = command.売上明細[commandIndex].明細ID;
                rowIndex = param.売上明細.FindIndex(x => x.ExistsInDatabase && x.明細ID == 明細ID);
            }
            var error = errors.売上明細[commandIndex];
            if (rowIndex == -1) {
                // 画面に無い明細（画面を表示した後に追加されたものなど）は、明細全体のエラーとして見せる
                error.MoveTo(messages.売上明細);
                continue;
            }
            // 金額を利用者が入力できるのは手修正の列だけなので、金額のエラーはそこに出す
            var rowMessages = messages.売上明細[rowIndex];
            error.売上総額_税込.MoveTo(rowMessages.売上総額_税込_手修正);
            error.MoveTo(rowMessages);
        }
        // 残り（ヘッダの項目や、楽観排他など売上全体に対するエラー）は、画面の同じ名前の項目と画面全体へ移す
        errors.MoveTo(messages);

        foreach (var (commandIndex, rowIndex) in addedRows) {
            var detail = command.売上明細[commandIndex];
            var amountMessages = messages.売上明細[rowIndex].売上総額_税込_手修正;

            // 金額は、売上なら0以上、取消なら0以下
            if (detail.区分 == 売上明細区分.売上 && detail.売上総額_税込 < 0) {
                amountMessages.AddError(MSG_DEMO101.SalesAmountNegativeError());
            }
            if (detail.区分 == 売上明細区分.取消 && detail.売上総額_税込 > 0) {
                amountMessages.AddError(MSG_DEMO101.CancelAmountPositiveError());
            }
        }

        // 入荷明細の残数量更新
        // 読込時点から他者による更新がないことを保証するため、stockCacheにあるVersionを使用する。
        var stockCommands = await LoadForEdit入荷明細の残数量Async(
            stockCache.Values.SelectMany(x => x),
            allocationPlans.SelectMany(x => x.Plan),
            messages);

        if (validated == null || messages.HasError()) {
            return;
        }
        if (context.ValidationOnly) {
            context.Confirms.Add(MSG_DEMO101.SalesUpdateConfirm());
            return;
        }

        // 保存処理
        await using var tran = await BeginTransactionAsync();

        var updateResult = await DbContext.TrySaveAsync(validated, messages);
        if (!updateResult.Success) {
            return;
        }

        var stockResult = await DbContext.TrySaveAsync(stockCommands, messages);
        if (!stockResult.Success) {
            return;
        }
        await Notify在庫数量Async(stockResult.Updated.Select(x => x.商品?.商品SEQ));
        await Create担当者への売上修正の通知Async(param.売上SEQ.Value, updateResult.Updated.担当者?.従業員番号);

        await tran.CommitAsync();
        messages.AddInfo(MSG_DEMO101.SalesUpdatedInfo());
    }

    /// <summary>
    /// 担当者以外の人が売上を修正したら、担当者に知らせる。
    /// </summary>
    private async Task Create担当者への売上修正の通知Async(int 売上SEQ, string? 担当者) {
        if (LoginUser == null || 担当者 == null || 担当者 == LoginUser.従業員番号) return;

        await Create通知Async(
            [担当者],
            MSG_DEMO101.SalesUpdatedNotification(売上SEQ.ToString(), LoginUser.氏名),
            PAGES_URL_DEMO101.P101(売上SEQ.ToString()));
    }
}
