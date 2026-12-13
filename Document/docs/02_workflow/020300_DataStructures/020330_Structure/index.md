---
sidebar_label: 構造体（属性なし）
sidebar_position: 3
---

# 構造体（IsStored も IsQueryable も指定しないデータ構造）

サーバーとクライアントで共有するデータ構造を定義します。
DB への永続化やキーは不要で、**C# と TypeScript のデータクラスだけを生成**します。

スキーマ定義ファイル (`nijo.xml`) での指定方法: `DataStructures` セクションのルート集約に `IsStored` も `IsQueryable` も指定しません。

## 自動生成されるモジュール

構造体からは、どこから参照されているかに関係なく、次のものが常に生成されます（理由は [DTO と編集用DTO](../020340_DtoAndEditDto.md) を参照）。

| モジュール       | C#                            | TypeScript                                          |
| ---------------- | ----------------------------- | --------------------------------------------------- |
| DTO              | `{Name}Dto` クラス            | `Dto` 型、`createNewDto()` 関数                     |
| 編集用DTO        | `{Name}EditDto` クラス        | `EditDto` 型、`createNewEditDto()` 関数、`deepEqual` 関数 |
| メッセージ       | `{Name}Messages` クラス       | -                                                   |
| メタデータ       | -                             | `metadata` 定数                                     |

Child, Children のクラスは `{子の名前}Dto`, `{子の名前}EditDto` の形で生成されます。

## IsStored, IsQueryable 属性を指定する場合との使い分け

| 属性                     | DB 永続化            | キー | 用途                                               |
| ------------------------ | -------------------- | ---- | -------------------------------------------------- |
| **IsStored**             | あり                 | 必須 | 登録・更新・削除するマスタ・トランザクションデータ |
| **IsQueryable**          | なし（読み取り専用） | あり | 一覧検索・フィルタリング                           |
| **なし（構造体）**       | なし                 | 不要 | コマンドの入出力・画面間のデータ転送               |

構造体は **DB とは関係ない任意のデータ構造** を定義するときに使います。

## XML 定義例

```xml
<!-- 単純な構造 -->
<MailSendParam DisplayName="メール送信パラメータ">
  <ToAddress   IsNotNull="true" DisplayName="宛先" />
  <Subject     IsNotNull="true" DisplayName="件名" />
  <Body        IsNotNull="true" DisplayName="本文" />
</MailSendParam>

<!-- ネストした構造（Child / Children も使用可能） -->
<OrderForm DisplayName="受注フォーム">
  <OrderDate  IsNotNull="true" DisplayName="受注日" />
  <Customer   Type="ref-to:Customer" RefToObject="Dto" DisplayName="得意先" />
  <Details Type="children" DisplayName="明細">
    <ProductId IsNotNull="true" DisplayName="商品コード" />
    <Quantity  IsNotNull="true" DisplayName="数量" />
  </Details>
</OrderForm>
```

## 生成される C# クラス

```csharp
// Dto: データだけ
public partial class OrderFormDto {
    public DateTime? OrderDate { get; set; }
    public CustomerDto Customer { get; set; } = new();
    public List<DetailsDto> Details { get; set; } = new();
}

// EditDto: データに加えて、画面で編集するための状態を持つ
public partial class OrderFormEditDto {
    public string InstanceId { get; set; } = Guid.NewGuid().ToString();
    public DateTime? OrderDate { get; set; }
    public CustomerDto Customer { get; set; } = new();
    public List<DetailsEditDto> Details { get; set; } = new();
    public bool ExistsInDatabase { get; set; }
    public bool WillBeChanged { get; set; }
    public bool WillBeDeleted { get; set; }
}
```

外部参照のメンバーの型は、`RefToObject` 属性の指定だけで決まります。
上の例では `RefToObject="Dto"` なので、DTO でも編集用DTOでも `CustomerDto` になります。

## コマンドの引数・戻り値にする場合

コマンドの `Parameter`, `ReturnValue` 属性に `構造体名:Dto` または `構造体名:EditDto` と書きます。
画面のフォームから呼ぶコマンドなら編集用DTO（`EditDto`）を、外部システムやバッチから呼ぶコマンドなら DTO（`Dto`）を選びます。

詳細は [引数・戻り値の型定義](../../020500_Commands/020501_Parameters.md) を参照してください。

## 制約

- キー（`IsKey`）は指定できますが、DB のキー制約としては機能しません
- 外部参照（`ref-to`）には `RefToObject` 属性が必須です。外部キー制約は生成されません
- 構造体の子孫（Child, Children）は参照できません。参照できるのはルートだけです
- 外部参照を循環させることはできません

各制約の理由は [外部参照のルール](../020350_RefRules.md) を参照してください。
