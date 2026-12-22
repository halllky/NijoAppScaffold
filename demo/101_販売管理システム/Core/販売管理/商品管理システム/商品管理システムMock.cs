using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace MyApp.Core.外部システム.商品管理システム;

public class 商品管理システムMock : I商品管理システム {

    public 商品管理システムMock(OverridedApplicationService app) {
        _app = app;
    }

    private readonly OverridedApplicationService _app;

    public IEnumerable<商品管理システムの商品Dto> Enumerate商品データ() {
        var mockDataPath = ResolveMockJsonPath();

        // モックファイルが無い場合はサンプルを作成
        if (!File.Exists(mockDataPath)) {
            File.WriteAllText(mockDataPath, JsonSerializer.Serialize(new MockJsonDataType {
                Read = [
                    new() {
                        外部システム側ID = "EX12345",
                        商品名 = "サンプル商品A",
                        売値単価_税抜 = 1000,
                        消費税区分 = "課税対象",
                    },
                    new() {
                        外部システム側ID = "EX67890",
                        商品名 = "サンプル商品B",
                        売値単価_税抜 = 2000,
                        消費税区分 = "非課税",
                    },
                ],
                Write = new() {
                    { "EX12345", new() { 外部システム側ID = "EX12345", 在庫数量 = 50, 更新日時 = _app.CurrentTime } },
                    { "EX67890", new() { 外部システム側ID = "EX67890", 在庫数量 = 30, 更新日時 = _app.CurrentTime } },
                },
            }, new JsonSerializerOptions {
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                WriteIndented = true,
            }));
        }

        _app.Log.LogInformation("商品データ取込を開始します。読み込み元: {mockDataPath}", mockDataPath);

        // JSONファイルを読み込む
        var jsonString = File.ReadAllText(mockDataPath);
        var externalData = JsonSerializer.Deserialize<MockJsonDataType>(jsonString)
            ?? throw new InvalidOperationException("モックデータが空、または不正なフォーマットです。");

        return externalData.Read;
    }

    public void Update在庫数量(商品管理システムの在庫数量Dto 在庫) {

        if (_app.CurrentTransaction == null) {
            throw new InvalidOperationException("外部リソース更新はトランザクションスコープ内でのみ実行可能です。");
        }

        _app.CurrentTransaction.Prepare($"商品管理システム（モック） 在庫数更新 ID={在庫.外部システム側ID}", async cancellationToken => {
            var mockDataPath = ResolveMockJsonPath();

            // ファイルが無い場合は新規作成
            if (!File.Exists(mockDataPath)) {
                await File.WriteAllTextAsync(mockDataPath, JsonSerializer.Serialize(new MockJsonDataType(), new JsonSerializerOptions {
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                    WriteIndented = true,
                }), cancellationToken);
            }

            // JSONファイルに在庫数を書き込む。JSON内部の最終更新時刻の方が新しい場合は上書きしない。
            // 実際の外部システムではAPIコールなどを行う想定。
            // 並列での更新に備えて数回のリトライを行う。
            const int MAX_RETRY = 5;
            for (int i = 0; i < MAX_RETRY; i++) {
                try {
                    // 読み書きモードで開く
                    using var fs = new FileStream(mockDataPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
                    using var reader = new StreamReader(fs); // Leave stream open for writing sequence

                    var jsonString = await reader.ReadToEndAsync(cancellationToken);
                    var externalData = JsonSerializer.Deserialize<MockJsonDataType>(jsonString) ?? new MockJsonDataType();

                    if (externalData.Write.TryGetValue(在庫.外部システム側ID!, out var existing) && existing.更新日時 > 在庫.更新日時) {
                        // より新しいデータがある場合はスキップ
                        _app.Log.LogWarning("商品管理システム（モック） より新しいデータがあるので更新をスキップ: ID={externalProductId}, Current={currentTime}, Existing={existingUpdatedAt}",
                            在庫.外部システム側ID,
                            在庫.更新日時,
                            existing.更新日時);
                        return;
                    }
                    externalData.Write[在庫.外部システム側ID!] = 在庫;

                    // 先頭に戻して書き込み
                    fs.Seek(0, SeekOrigin.Begin);
                    fs.SetLength(0);

                    await JsonSerializer.SerializeAsync(fs, externalData, new JsonSerializerOptions {
                        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                        WriteIndented = true,
                    }, cancellationToken);

                    _app.Log.LogInformation("商品管理システム（モック） 在庫数を更新しました: ID={externalProductId}, NewQuantity={newStockQuantity}, UpdatedAt={currentTime}",
                        在庫.外部システム側ID,
                        在庫.在庫数量,
                        在庫.更新日時);

                    return;

                } catch (IOException) {
                    if (i == MAX_RETRY - 1) throw;
                    await Task.Delay(100, cancellationToken);
                }
            }
        });
    }

    /// <summary>
    /// 設定ファイルからモックJSONデータの絶対パスを取得する。
    /// 格納先のフォルダが無い場合は作成する。
    /// </summary>
    private string ResolveMockJsonPath() {
        var mockDataPath = _app.Settings.商品管理システム.MockJsonPath;
        if (string.IsNullOrWhiteSpace(mockDataPath)) {
            throw new InvalidOperationException("商品データ取込のモックデータパスが設定されていません。");
        }

        // 相対パスの場合はログ出力先ディレクトリを基準とする。
        // ユニットテストではログ出力先がテストケースごとに分かれるため、モックデータもテストケースごとに独立する。
        if (!Path.IsPathRooted(mockDataPath)) {
            mockDataPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), _app.Settings.LogDirectory, mockDataPath));
        }

        Directory.CreateDirectory(Path.GetDirectoryName(mockDataPath)!);

        return mockDataPath;
    }

    private class MockJsonDataType {
        /// <summary>
        /// 参照側IF
        /// </summary>
        public List<商品管理システムの商品Dto> Read { get; set; } = [];
        /// <summary>
        /// 更新側IF。辞書のキーは外部システム側の商品ID。
        /// </summary>
        public Dictionary<string, 商品管理システムの在庫数量Dto> Write { get; set; } = [];
    }
}
