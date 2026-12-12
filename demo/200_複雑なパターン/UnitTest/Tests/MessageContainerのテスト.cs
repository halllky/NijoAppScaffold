using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace MyApp.UnitTest;


[Category("MessageContainerのテスト")]
internal class MessageContainerのテスト {

    [Test]
    public void ToJsonObjectの基本的なテスト() {
        // パスを意味のある値で初期化
        var context = new MessageContainer();
        var container = new 医療機器マスタSaveCommandMessages(new List<string> { }, context);

        // ---------------------
        // Arrange
        // 子オブジェクトの、さらに子配列の要素のプロパティにエラーを追加
        container.機器詳細.付属品[3].付属品名.AddError("付属品名が記載されていません。");
        container.AddError("ルートのエラー");

        // ---------------------
        // Act
        var json = ToJsonObject(context.Find([])!);

        // ---------------------
        // Assert
        Logout(json);

        // ルートレベルのエラーを確認
        Assert.That(json.ContainsKey("error"), Is.True, "ルートのエラーメッセージが存在しません");
        Assert.That((string)json["error"]![0]!, Is.EqualTo("ルートのエラー"));

        // 子オブジェクトのキーが存在することを確認
        Assert.That(json["children"]!.AsObject().ContainsKey("機器詳細"), Is.True, "機器詳細キーが存在しません");
        var 機器詳細Json = json["children"]!.AsObject()["機器詳細"]!.AsObject();

        // 子配列のキーが存在することを確認
        Assert.That(機器詳細Json["children"]!.AsObject().ContainsKey("付属品"), Is.True, "付属品キーが存在しません");
        var 付属品Json = 機器詳細Json["children"]!.AsObject()["付属品"]!.AsObject(); // 配列もJsonObjectとして扱われる

        Assert.That(付属品Json["children"]!.AsObject().ContainsKey("3"), Is.True, "付属品[3]が存在しません");
        var 付属品3Json = 付属品Json["children"]!.AsObject()["3"]!.AsObject();

        Assert.That(付属品3Json["children"]!.AsObject().ContainsKey("付属品名"), Is.True, "付属品[3].付属品名が存在しません");
        var 付属品名Json = 付属品3Json["children"]!.AsObject()["付属品名"]!.AsObject();

        Assert.That(付属品名Json.ContainsKey("error"), Is.True, "付属品[3].付属品名.errorが存在しません");
        var エラー配列 = 付属品名Json["error"]!.AsArray();
        Assert.That(エラー配列.Count, Is.EqualTo(1), "エラーメッセージ数が一致しません");
        Assert.That((string)エラー配列[0]!, Is.EqualTo("付属品名が記載されていません。"));
    }

    [Test]
    public void メッセージがないときは取得結果がnullになること() {
        var context = new MessageContainer();
        var container = new 医療機器マスタSaveCommandMessages(new List<string> { "医療機器マスタ" }, context);

        // メッセージを追加しない場合と、追加したメッセージをすべて移した後の場合
        var empty = context.Find([]);
        container.機器名.AddError("エラー");
        container.MoveTo(new MessageSetter([], new MessageContainer()));

        Assert.Multiple(() => {
            Assert.That(empty, Is.Null);
            Assert.That(context.Find([]), Is.Null);
            Assert.That(container.GetState(), Is.Null);
        });
    }

    [Test]
    public void HasErrorで子孫のエラーが検出できること() {
        // ---------------------
        // Arrange
        var context = new MessageContainer();
        var container = new 医療機器マスタSaveCommandMessages(new List<string> { "医療機器マスタ" }, context);

        // 直接コンテナにエラーを追加
        container.AddError("直接のエラー");

        // 深いネストの子要素にエラーを追加
        container.機器詳細.付属品[3].付属品名.AddError("付属品名が記載されていません。");

        // ---------------------
        // Act & Assert
        Assert.That(container.HasError(), Is.True);
    }

    [Test]
    public void 異なる添字の配列要素にメッセージがある場合() {
        // ---------------------
        // Arrange
        var context = new MessageContainer();
        var container = new 医療機器マスタSaveCommandMessages(new List<string> { "ルート", "医療機器" }, context);

        // 不連続なインデックスにメッセージを追加
        container.機器詳細.付属品[1].数量.AddError("数量1のエラー");
        container.機器詳細.付属品[5].数量.AddError("数量5のエラー");

        // ---------------------
        // Act
        var json = ToJsonObject(context.Find([])!);
        Logout(json);

        // ---------------------
        // Assert
        // 機器詳細が存在することを確認
        var root = json["children"]!.AsObject()["ルート"]!.AsObject()["children"]!.AsObject()["医療機器"]!.AsObject();
        Assert.That(root["children"]!.AsObject().ContainsKey("機器詳細"), Is.True, "機器詳細キーが存在しません");
        var 機器詳細Json = root["children"]!.AsObject()["機器詳細"]!.AsObject();
        // 付属品が存在することを確認
        Assert.That(機器詳細Json["children"]!.AsObject().ContainsKey("付属品"), Is.True, "付属品キーが存在しません");
        var 付属品Json = 機器詳細Json["children"]!.AsObject()["付属品"]!.AsObject();

        // インデックス1が存在することを確認
        Assert.That(付属品Json["children"]!.AsObject().ContainsKey("1"), Is.True, "付属品[1]が存在しません");
        var 付属品1Json = 付属品Json["children"]!.AsObject()["1"]!.AsObject();
        Assert.That(付属品1Json["children"]!.AsObject().ContainsKey("数量"), Is.True, "付属品[1].数量が存在しません");
        var 数量1Json = 付属品1Json["children"]!.AsObject()["数量"]!.AsObject();
        Assert.That(数量1Json.ContainsKey("error"), Is.True, "付属品[1].数量.errorが存在しません");
        Assert.That((string)数量1Json["error"]![0]!, Is.EqualTo("数量1のエラー"));

        // インデックス5が存在することを確認
        Assert.That(付属品Json["children"]!.AsObject().ContainsKey("5"), Is.True, "付属品[5]が存在しません");
        var 付属品5Json = 付属品Json["children"]!.AsObject()["5"]!.AsObject();
        Assert.That(付属品5Json["children"]!.AsObject().ContainsKey("数量"), Is.True, "付属品[5].数量が存在しません");
        var 数量5Json = 付属品5Json["children"]!.AsObject()["数量"]!.AsObject();
        Assert.That(数量5Json.ContainsKey("error"), Is.True, "付属品[5].数量.errorが存在しません");
        Assert.That((string)数量5Json["error"]![0]!, Is.EqualTo("数量5のエラー"));

        // インデックス2は含まれていないことを確認
        Assert.That(付属品Json["children"]!.AsObject().ContainsKey("2"), Is.False, "付属品[2]が存在しています");
    }

    [Test]
    public void 複数種類のメッセージをひとつのプロパティに追加できること() {
        // ---------------------
        // Arrange
        var context = new MessageContainer();
        var container = new 医療機器マスタSaveCommandMessages(new List<string> { }, context);

        // エラー・警告・情報の3種類すべてをひとつのプロパティに追加
        container.機器名.AddError("機器名がNULLです。");
        container.機器名.AddWarn("機器名が予約語と競合しています。");
        container.機器名.AddInfo("以前の機器名は「旧機器名」でした。");

        // ---------------------
        // Act
        var json = ToJsonObject(context.Find([])!);
        Logout(json);

        // ---------------------
        // Assert
        Assert.That(json["children"]!.AsObject().ContainsKey("機器名"), Is.True, "機器名キーが存在しません");
        var 機器名Json = json["children"]!.AsObject()["機器名"]!.AsObject();

        // errorメッセージの確認
        Assert.That(機器名Json.ContainsKey("error"), Is.True, "errorメッセージが存在しません");
        Assert.That((string)機器名Json["error"]![0]!, Is.EqualTo("機器名がNULLです。"));

        // warnメッセージの確認
        Assert.That(機器名Json.ContainsKey("warn"), Is.True, "warnメッセージが存在しません");
        Assert.That((string)機器名Json["warn"]![0]!, Is.EqualTo("機器名が予約語と競合しています。"));

        // infoメッセージの確認
        Assert.That(機器名Json.ContainsKey("info"), Is.True, "infoメッセージが存在しません");
        Assert.That((string)機器名Json["info"]![0]!, Is.EqualTo("以前の機器名は「旧機器名」でした。"));
    }

    [Test]
    public void 複数のエラーメッセージを同じプロパティに追加できること() {
        // ---------------------
        // Arrange
        var context = new MessageContainer();
        var container = new 医療機器マスタSaveCommandMessages(new List<string> { }, context);

        // 複数のエラーメッセージを同じプロパティに追加
        container.単価.AddError("単価が未入力です。");
        container.単価.AddError("単価が0以下です。");
        container.単価.AddError("単価の上限を超えています。");

        // ---------------------
        // Act
        var json = ToJsonObject(context.Find([])!);
        Logout(json);

        // ---------------------
        // Assert
        Assert.That(json["children"]!.AsObject().ContainsKey("単価"), Is.True, "単価キーが存在しません");
        var 単価Json = json["children"]!.AsObject()["単価"]!.AsObject();

        // errorメッセージの確認
        Assert.That(単価Json.ContainsKey("error"), Is.True, "errorメッセージが存在しません");
        var エラー配列 = 単価Json["error"]!.AsArray();

        // 3つのエラーメッセージがあることを確認
        Assert.That(エラー配列.Count, Is.EqualTo(3), "エラーメッセージ数が一致しません");
        Assert.That((string)エラー配列[0]!, Is.EqualTo("単価が未入力です。"));
        Assert.That((string)エラー配列[1]!, Is.EqualTo("単価が0以下です。"));
        Assert.That((string)エラー配列[2]!, Is.EqualTo("単価の上限を超えています。"));
    }

    [Test]
    public void 様々な階層のオブジェクトにメッセージを追加できること() {
        // ---------------------
        // Arrange
        var context = new MessageContainer();
        var container = new 医療機器マスタSaveCommandMessages(new List<string> { }, context);

        // ルートオブジェクトにメッセージ追加
        container.AddError("全体的なエラーです。");

        // 直接の子要素にメッセージ追加
        container.機器名.AddError("機器名の値が異常です。");

        // 子の配列要素にメッセージ追加
        container.機器詳細.付属品[2].付属品名.AddError("付属品名が未入力です。");

        // さらに別の添字の配列要素にメッセージ追加
        container.機器詳細.付属品[7].数量.AddWarn("数量が標準的ではありません。");

        // ---------------------
        // Act
        var json = ToJsonObject(context.Find([])!);
        Logout(json);

        // ---------------------
        // Assert
        // ルートレベルのエラー確認
        Assert.That(json.ContainsKey("error"), Is.True, "ルートのエラーメッセージが存在しません");
        Assert.That((string)json["error"]![0]!, Is.EqualTo("全体的なエラーです。"));

        // 直接の子要素のエラー確認
        Assert.That(json["children"]!.AsObject().ContainsKey("機器名"), Is.True, "機器名キーが存在しません");
        Assert.That((string)json["children"]!["機器名"]!["error"]![0]!, Is.EqualTo("機器名の値が異常です。"));

        // 配列要素のエラー確認
        Assert.That(json["children"]!.AsObject().ContainsKey("機器詳細"), Is.True, "機器詳細キーが存在しません");
        var 機器詳細Json = json["children"]!.AsObject()["機器詳細"]!.AsObject();
        Assert.That(機器詳細Json["children"]!.AsObject().ContainsKey("付属品"), Is.True, "付属品キーが存在しません");
        var 付属品Json = 機器詳細Json["children"]!.AsObject()["付属品"]!.AsObject();

        // インデックス2の要素確認
        Assert.That(付属品Json["children"]!.AsObject().ContainsKey("2"), Is.True, "付属品[2]が存在しません");
        Assert.That((string)付属品Json["children"]!["2"]!["children"]!["付属品名"]!["error"]![0]!, Is.EqualTo("付属品名が未入力です。"));

        // インデックス7の要素確認
        Assert.That(付属品Json["children"]!.AsObject().ContainsKey("7"), Is.True, "付属品[7]が存在しません");
        Assert.That((string)付属品Json["children"]!["7"]!["children"]!["数量"]!["warn"]![0]!, Is.EqualTo("数量が標準的ではありません。"));
    }

    #region 子の項目
    [Test]
    public void Childで型のメンバーに無い名前の項目を指せること() {
        var context = new MessageContainer();
        var container = new 保守計画SaveCommandMessages([], context);

        container.GetChild("保守計画(P1)", "作業工程").AddError("エラー");
        container.GetChild("保守計画(P1)").As<保守計画SaveCommandMessages>().計画名.AddError("型を指定して書いたエラー");

        Assert.That(AllMessages(container), Is.EquivalentTo(new[] {
            "保守計画(P1)/作業工程: エラー",
            "保守計画(P1)/計画名: 型を指定して書いたエラー",
        }));
    }
    #endregion 子の項目


    #region 移動
    [Test]
    public void 移したメッセージは移し元から無くなり移し先の同じ名前のパスに入ること() {
        var context = new MessageContainer();
        var source = new 保守計画SaveCommandMessages(["移し元"], context);
        var target = new 保守計画SaveCommandMessages(["移し先"], context);
        source.AddError("自身のエラー");
        source.計画名.AddWarn("計画名の警告");
        source.作業工程[2].工程名.AddInfo("3行目の情報");

        source.MoveTo(target);

        Assert.Multiple(() => {
            Assert.That(source.GetState(), Is.Null, "移し元には何も残らない");
            Assert.That(AllMessages(target), Is.EquivalentTo(new[] {
                "移し先: 自身のエラー",
                "移し先/計画名: 計画名の警告",
                "移し先/作業工程/2/工程名: 3行目の情報",
            }), "行番号も含めて同じ位置に入る");
        });
    }

    [Test]
    public void 名前の違う項目へ移せること() {
        var context = new MessageContainer();
        var source = new 保守計画SaveCommandMessages(["移し元"], context);
        var target = new 医療機器マスタSaveCommandMessages(["移し先"], context);
        source.作業工程[1].工程名.AddError("エラー");

        source.作業工程[1].工程名.MoveTo(target.機器詳細.付属品[4].付属品名);

        Assert.That(AllMessages(target), Is.EqualTo(new[] { "移し先/機器詳細/付属品/4/付属品名: エラー" }));
    }

    [Test]
    public void 移し先の型に無い名前の項目もそのパスに移ること() {
        var context = new MessageContainer();
        var source = new 保守計画SaveCommandMessages(["移し元"], context);
        var target = new 医療機器マスタSaveCommandMessages(["移し先"], context);
        source.計画名.AddError("エラー");

        source.MoveTo(target);

        Assert.That(AllMessages(target), Is.EqualTo(new[] { "移し先/計画名: エラー" }));
    }

    [Test]
    public void 一部を先に移してから全体を移しても同じメッセージが2か所に入らないこと() {
        var context = new MessageContainer();
        var source = new 保守計画SaveCommandMessages(["移し元"], context);
        var root = new MessageSetter([], context);
        source.計画名.AddError("計画名のエラー");
        source.作業工程[0].工程名.AddError("工程名のエラー");

        source.計画名.MoveTo(root.GetChild("別の場所"));
        source.MoveTo(root.GetChild("移し先"));

        Assert.That(AllMessages(root), Is.EquivalentTo(new[] {
            "別の場所: 計画名のエラー",
            "移し先/作業工程/0/工程名: 工程名のエラー",
        }));
    }

    [Test]
    public void 移し元の内側へ移せること() {
        var context = new MessageContainer();
        var source = new 保守計画SaveCommandMessages([], context);
        source.計画名.AddError("エラー");

        source.MoveTo(source.GetChild("内側"));

        Assert.That(AllMessages(source), Is.EqualTo(new[] { "内側/計画名: エラー" }), "移した直後のメッセージを再び移さない");
    }

    [Test]
    public void 別のコンテナへ移せること() {
        var source = new 保守計画SaveCommandMessages([], new MessageContainer());
        var target = new MessageSetter([], new MessageContainer());
        source.計画名.AddError("エラー");

        source.MoveTo(target);

        Assert.Multiple(() => {
            Assert.That(source.GetState(), Is.Null);
            Assert.That(AllMessages(target), Is.EqualTo(new[] { "計画名: エラー" }));
        });
    }

    /// <summary>メッセージを「ルートからのパス: 文言」の形で列挙する。パスは「/」でつなぐ</summary>
    private static IEnumerable<string> AllMessages(IMessageSetter messages) {
        var state = messages.GetState();
        if (state == null) yield break;
        foreach (var node in state.DescendantsAndSelf()) {
            foreach (var text in node.Errors.Concat(node.Warns).Concat(node.Infos)) {
                yield return $"{string.Join("/", node.Path)}: {text}";
            }
        }
    }
    #endregion 移動


    /// <summary>
    /// メッセージの木構造を、確認しやすいように JSON に変換する。
    /// 各要素はメッセージがある種類（error, warn, info）と、子要素（children）だけを持つ。
    /// </summary>
    private static JsonObject ToJsonObject(IReadOnlyMessageContainer messageContainer) {
        var result = new JsonObject();
        if (messageContainer.Errors.Any()) result["error"] = new JsonArray([.. messageContainer.Errors.Select(x => JsonValue.Create(x))]);
        if (messageContainer.Warns.Any()) result["warn"] = new JsonArray([.. messageContainer.Warns.Select(x => JsonValue.Create(x))]);
        if (messageContainer.Infos.Any()) result["info"] = new JsonArray([.. messageContainer.Infos.Select(x => JsonValue.Create(x))]);

        var children = new JsonObject();
        foreach (var child in messageContainer.Children) {
            children[child.Key] = ToJsonObject(child.Value);
        }
        if (children.Count > 0) result["children"] = children;

        return result;
    }

    private static void Logout(JsonObject jsonObject) {
        var options = new JsonSerializerOptions {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            WriteIndented = true,
        };
        TestContext.Out.WriteLine($"実際の値: {JsonSerializer.Serialize(jsonObject, options)}");
    }
}
