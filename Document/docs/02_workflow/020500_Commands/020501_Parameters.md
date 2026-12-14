---

---

# 引数・戻り値の型定義

コマンドの引数（Parameter）と戻り値（ReturnValue）には、データ構造で定義した型を指定します。

## 指定できる型の組み合わせ

コマンドの引数・戻り値には、`データ構造名:種類` の形で、データ構造から生成されるオブジェクトを指定します。
種類は省略できません。

| 指定方法                                     | C# 型                   | 用途                                                   |
| -------------------------------------------- | ----------------------- | ------------------------------------------------------ |
| 指定なし                                     | なし                    | 引数・戻り値が不要な処理                               |
| `{構造体名}:EditDto`                         | `{Name}EditDto`         | 画面のフォームから呼ぶ処理の入力、画面に返すデータ     |
| `{構造体名}:Dto`                             | `{Name}Dto`             | 外部システムやバッチから呼ぶ処理の入出力               |
| `{画面から検索するデータ構造名}:EditDto`           | `{Name}EditDto`         | 検索結果を画面で編集する処理                           |
| `{画面から検索するデータ構造名}:Dto`               | `{Name}Dto`             | 検索結果と同じ形のデータを、編集用の状態なしで受け渡す処理 |
| `{画面から検索するデータ構造名}:SearchCondition`   | `{Name}SearchCondition` | 検索条件を引数にする処理                               |

IsStored だけが指定されたデータ構造は、画面向けのオブジェクトを持たないので指定できません。

:::note 種類を省略できない理由
構造体にも画面から検索するデータ構造にも、DTO（`Dto`）と編集用DTO（`EditDto`）の両方があります。
省略したときにどちらかを推論する仕組みは、スキーマを GUI から編集する限り書く手間をほとんど減らさず、
「何も書かないと何になるか」という暗黙の決まりを覚えることになるため、常に明示する仕様にしています。
詳細は [DTO と編集用DTO](../020300_DataStructures/020340_DtoAndEditDto.md) を参照してください。
:::

## XML での指定方法

### パターン1: 構造体を引数・戻り値に使う（最も一般的）

```xml
<!-- 構造体の定義 -->
<受注登録Form DisplayName="受注登録フォーム">
  <OrderDate  IsNotNull="true" DisplayName="受注日" />
  <CustomerId IsNotNull="true" DisplayName="得意先コード" />
  <Details Type="children" DisplayName="明細">
    <LineNo   IsKey="true"     DisplayName="行番号" />
    <ProductId IsNotNull="true" DisplayName="商品コード" />
    <Quantity  IsNotNull="true" DisplayName="数量" />
  </Details>
</受注登録Form>

<!-- コマンドで参照（Parameter はXML属性で指定する） -->
<受注登録 DisplayName="受注登録" Parameter="受注登録Form:EditDto" />
```

生成される、処理の本体を実装するメソッドのシグネチャ:
```csharp
protected abstract Task OnExecute受注登録Async(
    受注登録FormEditDto param,
    受注登録FormMessages messages,
    TOperationContext context);
```

### パターン2: 画面から検索するデータ構造の SearchCondition を引数にする

```xml
<受注一括処理 DisplayName="受注一括処理"
             Parameter="OrderQuery:SearchCondition" />
```

生成される、処理の本体を実装するメソッドのシグネチャ:
```csharp
protected abstract Task OnExecute受注一括処理Async(
    OrderQuerySearchCondition param,
    OrderQuerySearchConditionMessages messages,
    TOperationContext context);
```

### パターン3: 画面から検索するデータ構造の編集用DTOを戻り値にする

```xml
<受注詳細取得 DisplayName="受注詳細取得"
             Parameter="受注検索キー:Dto"
             ReturnValue="受注詳細Query:EditDto" />
```

生成される、処理の本体を実装するメソッドのシグネチャ:
```csharp
protected abstract Task<受注詳細QueryEditDto?> OnExecute受注詳細取得Async(
    受注検索キーDto param,
    受注検索キーMessages messages,
    TOperationContext context);
// 受注詳細QueryEditDto を戻り値として返す
```

### パターン4: 引数なし・戻り値なし

```xml
<月次集計 DisplayName="月次集計実行">
</月次集計>
```

生成される、処理の本体を実装するメソッドのシグネチャ:
```csharp
protected abstract Task OnExecute月次集計Async(
    MessageSetter messages,
    TOperationContext context);
```

## TypeScript での型情報

コマンド処理のエンドポイントとパラメータ型は、自動生成された `Operation` ネームスペースで確認できます。クエリ（一覧検索・参照検索）と同じ対応表に、コマンド名をキーにして載っています。

```typescript
// エンドポイント URL
const endpoint = Operation.Endpoint['受注登録']
// → "/api/受注登録/execute"

// パラメータ型（型安全な呼び出し）
const param: Operation.ParamType['受注登録'] = {
  orderDate: "2024-06-01",
  customerId: "C001",
  details: [
    { lineNo: 1, productId: "P001", quantity: 5 }
  ]
}

// 戻り値の型
type ReturnVal = Operation.ReturnType['受注登録']
```
