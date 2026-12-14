---

---

# 登録・更新・削除

DBに保存するデータ構造の定義から、データを保存するための部品が自動生成されます。
処理の順序（読み込み → 値の設定 → 検証 → 確認メッセージ → トランザクション → 保存）は、コマンドの `Execute{コマンド名}Async` の中に開発者が明示的に書きます。

| 部品                            | 提供元                                 | 役割                                                 |
| ------------------------------- | -------------------------------------- | ---------------------------------------------------- |
| `StartCreating{集約名}()`       | 自動生成（DbContext）                  | 新規登録コマンドの作成                               |
| `LoadForEdit{集約名}Async(...)` など | 自動生成（DbContext）             | 更新コマンドの読み込み                               |
| `TryValidate(...)`              | 自動生成（各コマンド）                 | スキーマ定義から導かれる検証と楽観排他のチェック。エラーは引数の書き込み先に書き込み、エラーが無ければ検証済みコマンドを返す |
| `ToDeleteCommand()`             | 自動生成（更新コマンド）               | 削除コマンドへの変換                                 |
| `TrySaveAsync(...)`             | `Core/OverridedDbContext.TrySaveAsync.cs` | 保存の実行。**システムごとに書き換える前提の手書き** |

## 全体の流れ

複数行を一括で更新するコマンドの例です。

```csharp
protected override async Task OnExecute売上一括更新Async(売上一括更新EditDto param, 売上一括更新Messages messages, OperationContext context) {

    // 集約単位の読み込み。AsNoTracking で読み込まれる。
    // Version には更新時ではなく画面表示時の値を渡すこと。
    var keys = param.Rows
        .Where(x => x.ExistsInDatabase && (x.WillBeChanged || x.WillBeDeleted))
        .Select(x => new 売上KeyWithVersion(x.Version) { Id = x.Id });
    var loaded = await DbContext.LoadForEdit売上ManyAsync(keys);

    // ループ後にまとめて保存するのでメモリ上に蓄積する
    var saveCommands = new List<ValidatedCommand<売上UpdateCommand>>();

    for (var i = 0; i < param.Rows.Count; i++) {
        var row = param.Rows[i];
        var message = messages.Rows[i];

        // 新規
        if (!row.ExistsInDatabase) {
            var createCommand = DbContext.StartCreating売上();
            createCommand.Id = row.Id;
            createCommand.Amount = row.Amount;

            // 検証エラーは画面の同じ行に書き込む
            if (createCommand.TryValidate(message, out var validatedCreate)) {
                saveCommands.Add(validatedCreate);
            }
            if (createCommand.Amount < 0m) message.AddError("売上は0以上");
            continue;
        }

        // 変更なし
        if (!row.WillBeChanged && !row.WillBeDeleted) continue;

        // 既存データの引当
        if (!loaded.TryGetValue(new() { Id = row.Id }, out var updateCommand)) {
            message.AddError(MSG.DataNotFoundError());
            continue;
        }

        // 削除
        if (row.WillBeDeleted) {
            if (updateCommand.ToDeleteCommand().TryValidate(message, out var validatedDelete)) {
                saveCommands.Add(validatedDelete);
            }
            continue;
        }

        // 更新
        updateCommand.Amount = row.Amount;
        if (updateCommand.TryValidate(message, out var validatedUpdate)) {
            saveCommands.Add(validatedUpdate);
        }
    }

    // いずれか1件でもエラーなら中断
    if (messages.HasError()) return;

    // 1巡目はここまで
    if (context.ValidationOnly) {
        context.Confirms.Add("更新しますか？");
        return;
    }

    // トランザクションの範囲はシステムによって異なるので明示的に書く
    await using var tran = await DbContext.Database.BeginTransactionAsync();

    // 保存に失敗したら、失敗した行が分かればその行に、分からなければ messages にエラーが書き込まれる
    var result = await DbContext.TrySaveAsync(saveCommands, messages);
    if (!result.Success) {
        return; // コミットせずにスコープを抜けるとロールバックされる
    }

    await tran.CommitAsync();
    messages.AddInfo("保存しました。");
}
```

## コマンド

集約ごとに次のクラスが生成されます。

```
売上CreateCommand … 新規登録
売上UpdateCommand … 更新
売上DeleteCommand … 削除
```

ルート集約のコマンドは `new` できず、次の方法でのみ入手できます。子孫集約のコマンド（`売上明細CreateCommand` など）は単なる値の入れ物であり、`new() { ... }` で作成します。

### 新規登録コマンド

```csharp
var command = DbContext.StartCreating売上();
command.売上日時 = DateTime.Now;
command.担当者 = new() { 従業員番号 = "E001" };
command.売上明細 = [
    new() { 明細ID = "1", 売上数量 = 3 },
];
```

シーケンス（自動採番）の項目は新規登録コマンドにはありません。保存後のデータから参照します。

### 更新コマンド

読み込み方は4通りあります。いずれも子孫集約ごと `AsNoTracking` で読み込まれます。

基本は、画面表示時のバージョンを指定して読み込む `LoadForEdit` です。

```csharp
// キーで1件。見つからなければ null
売上UpdateCommand? command = await DbContext.LoadForEdit売上Async(new(param.Version) { 売上SEQ = param.売上SEQ });

// キーで複数件。見つからなかったものは結果の辞書に含まれない
IReadOnlyDictionary<売上Key, 売上UpdateCommand> commands = await DbContext.LoadForEdit売上ManyAsync(keys);
```

画面表示時のバージョンが無い更新では `LoadLatestForEdit` を使います。
バッチ処理や、画面で編集された行ではないデータの更新がこれにあたります。
読み込んだ時点のバージョンが期待値になるので、読み込みから保存までの間に他者が更新すると楽観排他エラーになります。

```csharp
// キーで1件。見つからなければ null
売上UpdateCommand? command = await DbContext.LoadLatestForEdit売上Async(new() { 売上SEQ = 売上SEQ });

// 任意の条件。更新開始時点で対象データのキーが分からない更新で使う
IReadOnlyList<売上UpdateCommand> commands = await DbContext.LoadLatestForEdit売上WhereAsync(query => query.Where(x => x.売上日時 < threshold));
```

`売上Key` は値で比較されるので、別のインスタンスでも同じ値であれば辞書を引けます。

:::warning バージョンの渡し方
`売上KeyWithVersion` のバージョンには、**画面を初期表示したときに取得した値**を渡してください。更新直前に読み直した値を渡すと、利用者が画面を開いている間の他者の更新を黙って上書きしてしまいます。

バージョンに null を渡すと `ArgumentNullException` になります。画面からバージョンが届かなかったときに、楽観排他をかけずに更新してしまうことを防ぐためです。
:::

### 削除コマンド

削除するときもいったん読み込み、`ToDeleteCommand()` で変換します。
`UseSoftDelete` が指定された集約では論理削除になり、呼び出し側のコードは変わりません（[UseSoftDelete](./020314_UseSoftDelete.md)）。

### Child / Children の更新

`Child`（1対1の子集約）と `Children`（1対多の子集約）は、読み込み時のデータとキーで照合して保存方法が決まります。

- 読み込み時に存在し、保存時も存在する → `UPDATE`
- 読み込み時に存在せず、保存時に存在する → `INSERT`
- 読み込み時に存在し、保存時に存在しない → `DELETE`

## 検証（TryValidate）

`TryValidate` は [スキーマ定義から自動生成されるチェック](./020313_Validators.md) と、読み込み時点の楽観排他のチェックを行います。

```csharp
bool TryValidate(IMessageSetter destination, out ValidatedCommand<売上UpdateCommand>? validated);
```

- `destination`: 検証エラーの書き込み先。コマンドの各項目のエラーは、`destination` の下の、コマンドと同じ名前のパスに書き込まれます。
- `validated`: エラーが無い場合のみ得られる検証済みコマンド。`TrySaveAsync` はこれだけを受け取るので、検証していないコマンドの保存はコンパイルエラーになります。
- 戻り値: この検証でエラーが書き込まれなければ true。`destination` に元から入っていたエラーの影響は受けません。

検証済みコマンドは検証時点の値を保持します。検証後にコマンドを書き換えても保存される内容は変わりません。コマンド自身の状態は検証で変更されません。
検証済みコマンドは検証エラーの書き込み先も覚えています（`ErrorDestination`）。まとめて保存して失敗したときは、原因のコマンドのこの書き込み先にエラーが書き込まれます。

### 書き込み先の選び方

画面などに返すメッセージの入れ物のうち、コマンドと形が同じ部分があれば、そこを渡します。

```csharp
// 画面側は message.従業員.氏名 のように1階層深い場合
if (command.TryValidate(message.従業員, out var validated)) {
    saveCommands.Add(validated);
}
```

項目の名前が違うときは、検証した後で `MoveTo` で移します。
`MoveTo` は、その項目と子孫のメッセージを、移し先の項目の下の同じ名前のパスへ移します。移したメッセージは移し元から無くなり、配列の行番号はそのまま引き継がれます。

```csharp
detail.TryValidate(message, out var validated);
// 画面側とDBに保存するデータ構造で項目名が違う場合
message.As<入荷明細SaveCommandMessages>().入荷数量.MoveTo(message.数量);
```

明細の行の並びが違うなど、形が大きく違うときは、`GetChild` で画面に無い名前の項目を指して書き込み、行ごとに画面の行へ移します。
移し忘れたエラーも、その名前の項目のエラーとして画面などに届くので、消えることはありません。

```csharp
var errors = messages.GetChild($"売上({param.売上SEQ})").As<売上SaveCommandMessages>();
command.TryValidate(errors, out var validated);
// 行ごとに、コマンドの明細の位置から画面の明細の位置へ移す（commandIndex と rowIndex の対応は画面の作りによる）
errors.売上明細[commandIndex].MoveTo(messages.売上明細[rowIndex]);
// 残り（ヘッダの項目や、コマンド全体に対するエラー）は、画面の同じ名前の項目へ移す
errors.MoveTo(messages);
```

### 抜け方

1件だけを保存する場合は、エラーがあればその場で抜けると `validated` が null でないことをコンパイラが判定できます。

```csharp
if (!command.TryValidate(messages, out var validated)) return;
```

ヘッダと明細のように他の検証も続けてからまとめて抜ける場合は、抜ける箇所で `validated` の null を確認します。

```csharp
header.TryValidate(messages, out var validatedHeader);
// ...明細の検証...
if (validatedHeader == null || messages.HasError()) return;
```

## 保存（TrySaveAsync）

:::note テンプレートのコードとの版のずれ

ここで説明しているのは、nijo が生成するコードではなく、テンプレートの手書きのコードです。プロジェクトを作った後は、プロジェクトのソースのコメントを正としてください。デモ101のテンプレートから作ったプロジェクトでは、標準仕様書の「更新」の章にも説明があります。

:::

`TrySaveAsync` は `Core/OverridedDbContext.TrySaveAsync.cs` に**手書きのコードとして**置かれています。
保存時に行うべきことはシステムの要件によって大きく異なるので自動生成せず、テンプレートが提供するコードを自由に書き換えられるようにしています。

既定の実装には次のオーバーロードがあります。

```csharp
Task<SaveResult<売上UpdateCommand>> TrySaveAsync(ValidatedCommand<売上UpdateCommand>, IMessageSetter messages);
Task<SaveResult> TrySaveAsync(ValidatedDeleteCommand<売上UpdateCommand>, IMessageSetter messages);
Task<SaveResult<IList<売上UpdateCommand>>> TrySaveAsync(ValidatedCommand<売上UpdateCommand> の配列やリスト, IMessageSetter messages);
```

既定の実装は次の順に処理します。

1. トランザクションが開始されていなければ例外を送出
2. `ChangeTracker` に他の変更があれば例外を送出
3. 同時に保存するコマンド同士でキーが重複していれば失敗
4. 検証済みコマンドの `StartTracking()` で監査項目を設定して変更追跡を開始
5. `SaveChangesAsync()` を実行
6. 変更追跡を終了
7. 保存後のデータを `result.Updated` として返す

### 保存結果

| 失敗の種類                   | 原因                                                   | ログレベル |
| ---------------------------- | ------------------------------------------------------ | ---------- |
| `Concurrency`                | 楽観排他エラー                                         | Warning    |
| `UniqueConstraint`           | 一意制約違反。他ユーザーとの操作競合の可能性が高い     | Warning    |
| `DatabaseError`              | その他のデータベースのエラー                           | Error      |

DB 接続エラーなど上記以外は例外がそのまま送出されます。

運用担当者への通知は Error レベルのログとして出力されるので、通知先はログの出力先の設定で制御してください。
EF Core が既定で Error レベルで出力する DB エラーのログは `OverridedDbContext` で Warning に引き下げているので、一意制約違反などで通知が飛ぶことはありません。

保存できなかったときのエラーメッセージの書き込み先は次のとおりです。

| 保存の仕方 | 書き込み先 |
| --- | --- |
| 1件だけ保存する | 引数の `messages` |
| 複数件をまとめて保存し、失敗の原因のコマンドが1つに特定できる | そのコマンドの `ErrorDestination`（検証エラーの書き込み先） |
| 複数件をまとめて保存し、失敗の原因のコマンドが特定できない | 引数の `messages` |

同時に保存するコマンドの中でキーが重複した場合は、後ろにあるコマンドの書き込み先に書き込みます。

エラーメッセージは項目ごとではなく、コマンド全体に対するものとして書き込まれます。キー重複を項目ごとに見せたいなどの場合は、検証の際に独自に確認してください。

### 保存後のデータ

`result.Updated` は検証前のコマンドとは別の新しい更新コマンドです。保存時に採番されたシーケンスの参照や、続けて別の更新を行なうときに使えます。
一度 `TrySaveAsync` に渡した検証済みコマンドと、同じコマンドから作成された別の検証済みコマンドは再度使用できません。

```csharp
var result = await DbContext.TrySaveAsync(validated, messages);
if (!result.Success) { ... }
return new() { 売上SEQ = result.Updated.売上SEQ };
```

リストを渡した場合、`result.Updated` の順番は引数の順番と対応し、削除されたものは含まれません。

:::note 制約
- シーケンスが主キーの新規データは、保存前のキーでは `result.Updated` を引き当てられません。順番の対応で引き当ててください。
- 同じキーの削除と新規登録を同時に行なうことはできません。`TrySaveAsync` を2回に分けて呼んでください。
- 一部が失敗しても他はコミットしたい場合は、コマンドの数だけ `TrySaveAsync` とコミットを繰り返してください。
:::

## 手書きのチェック

スキーマ定義では表現できないチェックは、`TryValidate` の前後で、エラーを見せたい項目に直接書き込みます。

```csharp
command.TryValidate(messages, out var validated);
if (command.売上明細.Count == 0) {
    messages.売上明細.AddError("売上明細は1件以上必要です。");
}

if (validated == null || messages.HasError()) return;
```

独自のチェックのエラーは `TryValidate` が返す検証済みコマンドの有無に影響しません。保存を止めるには `messages.HasError()` を確認してください。

保存の後の処理（外部システムへの通知など）を自動で呼ぶ仕組みはありません。`TrySaveAsync` の成功後に呼んでください。

## 監査情報

`CreatedAt`, `UpdatedAt`, `CreateUser`, `UpdateUser` は `TrySaveAsync` の中で自動的に設定されます。
日時は DI コンテナに登録された `ICurrentTime` から、ユーザーは `ICurrentUser` から取得されます。既定の実装はそれぞれ `Core/CurrentTime.cs`, `Core/CurrentUser.cs` なので、ログインユーザーを記録する場合は `Core/CurrentUser.cs` を書き換えてください。
テンプレートの `OverridedApplicationService` の `CurrentTime` も同じ値を返します。

## `ValidationOnly` フラグ

Web アプリケーションで「更新しますか？」の確認ダイアログを挟む場合、同じコマンドが2回呼ばれます。

1. **1巡目**（`ValidationOnly = true`）: エラーチェックのみ実施。問題なければ確認メッセージを返す。
2. **2巡目**（`ValidationOnly = false`）: エラーチェック + 実際の DB 保存。

自動生成された部品は `ValidationOnly` を判定しません。冒頭の例のように、`TrySaveAsync` の前で判定して処理を抜けてください。
