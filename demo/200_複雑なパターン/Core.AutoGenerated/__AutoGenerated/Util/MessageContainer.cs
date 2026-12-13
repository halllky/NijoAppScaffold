
// このファイルは自動生成されました。このファイルの内容を直接書き換えても、次回の自動生成処理で上書きされるのでご注意ください。
// ※ このファイルを生成したクラス  : MessageContainer.cs
// ※ このファイルを生成したメソッド: RenderCSharpBaseClass
// ※ このファイルを生成した nijo のバージョン: 0.0.0-dev

using System.Collections;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MyApp;

/// <summary>
/// ユーザーの画面入力や外部システムからのデータ連携でエラーが起きた際、
/// どの項目でエラー等が発生したかの明示が要求されることがしばしばある。
/// このクラスは、エラー・警告・インフォメーションのメッセージを、
/// それがどの項目で発生したかの情報と紐づけて保持する。
/// </summary>
public sealed class MessageContainer {

    #region 外部公開API
    /// <summary>指定したパスの項目自身にエラーメッセージを追加します。祖先や子孫の項目には追加しません。</summary>
    public void AddError(IEnumerable<string> path, string message) {
        Get(path.ToArray()).Errors.Add(message);
    }
    /// <summary>指定したパスの項目自身に警告メッセージを追加します。祖先や子孫の項目には追加しません。</summary>
    public void AddWarn(IEnumerable<string> path, string message) {
        Get(path.ToArray()).Warns.Add(message);
    }
    /// <summary>指定したパスの項目自身にインフォメーションメッセージを追加します。祖先や子孫の項目には追加しません。</summary>
    public void AddInfo(IEnumerable<string> path, string message) {
        Get(path.ToArray()).Infos.Add(message);
    }

    /// <summary>
    /// 指定したパスの項目のメッセージコンテナを取得します。
    /// 戻り値からはその項目の子孫のメッセージも辿れますが、祖先のメッセージは辿れません。
    /// その項目と子孫のいずれにもメッセージが存在しない場合はnullを返します。
    /// </summary>
    public IReadOnlyMessageContainer? Find(IEnumerable<string> path) {
        return _root.Find(path);
    }
    #endregion 外部公開API

    #region 内部状態
    /// <summary>メッセージの実体はすべてこのオブジェクトが持つ</summary>
    private readonly MessageContainerStructure _root = new() {
        Path = [],
    };

    /// <summary>内部用データ保持クラス</summary>
    private class MessageContainerStructure : IReadOnlyMessageContainer {
        public required string[] Path { get; init; }
        public List<string> Errors { get; } = [];
        public List<string> Warns { get; } = [];
        public List<string> Infos { get; } = [];
        public Dictionary<string, MessageContainerStructure> Children { get; } = [];

        public IEnumerable<MessageContainerStructure> DescendantsAndSelf() {
            yield return this;
            foreach (var child in Children.Values) {
                foreach (var descendant in child.DescendantsAndSelf()) {
                    yield return descendant;
                }
            }
        }
        /// <summary>
        /// このオブジェクトを起点に、指定したパスの子孫のメッセージコンテナを取得します。
        /// その項目と子孫のいずれにもメッセージが存在しない場合はnullを返します。
        /// </summary>
        /// <param name="path">このオブジェクトから該当のインスタンスまでのパス</param>
        /// <returns>メッセージコンテナ</returns>
        public IReadOnlyMessageContainer? Find(IEnumerable<string> path) {
            var current = this;
            foreach (var p in path) {
                if (!current.Children.TryGetValue(p, out var child)) {
                    return null;
                }
                current = child;
            }
            // メッセージを移した後は、メッセージの無い項目（ルートなど）が残ることがあるので、子孫にもメッセージが無ければ見つからなかったものとして扱う
            return current.DescendantsAndSelf().Any(n => n.Errors.Count > 0 || n.Warns.Count > 0 || n.Infos.Count > 0)
                ? current
                : null;
        }

        IReadOnlyList<string> IReadOnlyMessageContainer.Errors => Errors;
        IReadOnlyList<string> IReadOnlyMessageContainer.Warns => Warns;
        IReadOnlyList<string> IReadOnlyMessageContainer.Infos => Infos;
        IReadOnlyDictionary<string, IReadOnlyMessageContainer> IReadOnlyMessageContainer.Children => Children.ToDictionary(kv => kv.Key, kv => (IReadOnlyMessageContainer)kv.Value);
        IEnumerable<IReadOnlyMessageContainer> IReadOnlyMessageContainer.DescendantsAndSelf() => DescendantsAndSelf();
    }

    /// <summary>
    /// 指定したパスのメッセージコンテナを取得する。
    /// パスに対応するノードが存在しない場合は新規作成する。
    /// </summary>
    /// <param name="path">オブジェクトルートから該当のインスタンスまでのパス</param>
    /// <returns>メッセージコンテナ</returns>
    private MessageContainerStructure Get(string[] path) {
        return GetRecursive(_root, path);

        static MessageContainerStructure GetRecursive(MessageContainerStructure current, string[] path) {
            if (path.Length == 0) return current;

            if (!current.Children.TryGetValue(path[0], out var child)) {
                child = new MessageContainerStructure {
                    Path = [.. current.Path, path[0]],
                };
                current.Children[path[0]] = child;
            }
            return GetRecursive(child, path.Skip(1).ToArray());
        }
    }

    /// <summary>
    /// 指定したパスの項目自身とその子孫のメッセージを、移動先のコンテナの指定したパスの下へ、相対的な位置を保ったまま移す。
    /// 移したメッセージはこのコンテナからは無くなる。
    /// </summary>
    internal void Move(string[] fromPath, MessageContainer target, string[] toPath) {
        // 移動先が移動元の内側にあっても、移した直後のメッセージを再び移さないよう、先にツリーから切り離す
        var detached = Detach(fromPath);
        if (detached == null) return;

        foreach (var node in detached.DescendantsAndSelf()) {
            var destination = target.Get([.. toPath, .. node.Path.Skip(fromPath.Length)]);
            destination.Errors.AddRange(node.Errors);
            destination.Warns.AddRange(node.Warns);
            destination.Infos.AddRange(node.Infos);
        }
    }

    /// <summary>
    /// 指定したパスの項目をツリーから切り離して返す。
    /// メッセージの無い項目をツリーに残さないため、切り離した結果メッセージが無くなった祖先も取り除く。
    /// </summary>
    private MessageContainerStructure? Detach(string[] path) {
        if (path.Length == 0) {
            var whole = new MessageContainerStructure { Path = [] };
            whole.Errors.AddRange(_root.Errors);
            whole.Warns.AddRange(_root.Warns);
            whole.Infos.AddRange(_root.Infos);
            foreach (var (key, child) in _root.Children) whole.Children.Add(key, child);
            _root.Errors.Clear();
            _root.Warns.Clear();
            _root.Infos.Clear();
            _root.Children.Clear();
            return whole;
        }

        var ancestors = new List<MessageContainerStructure> { _root };
        foreach (var segment in path[..^1]) {
            if (!ancestors[^1].Children.TryGetValue(segment, out var next)) return null;
            ancestors.Add(next);
        }
        if (!ancestors[^1].Children.Remove(path[^1], out var detached)) return null;

        for (var i = ancestors.Count - 1; i > 0; i--) {
            var ancestor = ancestors[i];
            if (ancestor.Errors.Count > 0 || ancestor.Warns.Count > 0 || ancestor.Infos.Count > 0 || ancestor.Children.Count > 0) break;
            ancestors[i - 1].Children.Remove(ancestor.Path[^1]);
        }
        return detached;
    }
    #endregion 内部状態
}

/// <summary>現時点で追加されているメッセージの読み取り専用インターフェース</summary>
public interface IReadOnlyMessageContainer {
    /// <summary>ルートオブジェクトからこのオブジェクトまでのパス</summary>
    string[] Path { get; }
    /// <summary>この項目自身のエラーメッセージ。子孫の項目のものは含みません。</summary>
    IReadOnlyList<string> Errors { get; }
    /// <summary>この項目自身の警告メッセージ。子孫の項目のものは含みません。</summary>
    IReadOnlyList<string> Warns { get; }
    /// <summary>この項目自身のインフォメーションメッセージ。子孫の項目のものは含みません。</summary>
    IReadOnlyList<string> Infos { get; }
    /// <summary>このオブジェクトの直近の子メッセージコンテナ。孫以下はそれぞれの子から辿ります。</summary>
    IReadOnlyDictionary<string, IReadOnlyMessageContainer> Children { get; }
    /// <summary>このオブジェクト自身とそのすべての子孫を列挙します。祖先は含みません。</summary>
    IEnumerable<IReadOnlyMessageContainer> DescendantsAndSelf();
}

#region インターフェース
/// <summary>
/// <see cref="MessageContainer"/> へのメッセージ設定を容易にするためのヘルパー
/// </summary>
public interface IMessageSetter {

    /// <summary>この項目自身にエラーメッセージを付加します。祖先や子孫の項目には付加しません。</summary>
    void AddError(string message);
    /// <summary>この項目自身に警告メッセージを付加します。祖先や子孫の項目には付加しません。</summary>
    void AddWarn(string message);
    /// <summary>この項目自身にインフォメーションメッセージを付加します。祖先や子孫の項目には付加しません。</summary>
    void AddInfo(string message);

    /// <summary>
    /// このインスタンスと同じ項目を指す、指定した型のインスタンスを返します。
    /// メッセージの実体は共有されるので、祖先・自身・子孫のメッセージはすべて戻り値からも同じパスで参照・追加できます。
    /// </summary>
    TMessage As<TMessage>() where TMessage : IMessageSetter;

    /// <summary>
    /// この項目に対して現在追加されているメッセージを取得します。
    /// 戻り値からはこの項目の子孫のメッセージも辿れますが、祖先のメッセージは辿れません。
    /// この項目と子孫のいずれにもメッセージが無い場合はnullを返します。
    /// </summary>
    IReadOnlyMessageContainer? GetState();

    /// <summary>
    /// この項目の下の、指定したパスの項目を返します。
    /// この型のメンバーに無い名前も指定できます。
    /// </summary>
    IMessageSetter GetChild(params string[] path);

    /// <summary>
    /// この項目自身とその子孫のメッセージを、引数の項目の下の同じ名前のパスへ移します。祖先のメッセージは移しません。
    /// 移したメッセージはこの項目からは無くなるので、内側の一部を先に別の場所へ移してから全体を移しても、同じメッセージが2か所に入ることはありません。
    /// 配列の行番号もそのまま引き継ぎます。移動先の型に同じ名前の項目が無くても、そのパスに移します。
    /// </summary>
    void MoveTo(IMessageSetter target);
}
/// <inheritdoc cref="IMessageSetter">
public interface IMessageSetterList<out T> : IMessageSetter, IReadOnlyList<T> where T : IMessageSetter {
}
#endregion インターフェース


#region 具象クラス
/// <inheritdoc cref="IMessageSetter">
public partial class MessageSetter : IMessageSetter {
    /// <inheritdoc cref="IMessageSetter">
    /// <param name="path">オブジェクトルートからこのインスタンスまでのパス</param>
    public MessageSetter(IEnumerable<string> path, MessageContainer underlyingContext) {
        _path = path;
        _underlyingContext = underlyingContext;
    }
    private readonly IEnumerable<string> _path;
    private readonly MessageContainer _underlyingContext;

    /// <inheritdoc />
    public virtual void AddError(string message) {
        _underlyingContext.AddError(_path, message);
    }
    /// <inheritdoc />
    public virtual void AddWarn(string message) {
        _underlyingContext.AddWarn(_path, message);
    }
    /// <inheritdoc />
    public virtual void AddInfo(string message) {
        _underlyingContext.AddInfo(_path, message);
    }

    /// <inheritdoc />
    public IReadOnlyMessageContainer? GetState() {
        return _underlyingContext.Find(_path);
    }

    /// <inheritdoc />
    public IMessageSetter GetChild(params string[] path) {
        return new MessageSetter([.. _path, .. path], _underlyingContext);
    }

    /// <inheritdoc />
    public void MoveTo(IMessageSetter target) {
        if (target is not MessageSetter targetSetter) throw new ArgumentException($"{target.GetType().Name} には移せません。", nameof(target));
        _underlyingContext.Move(_path.ToArray(), targetSetter._underlyingContext, targetSetter._path.ToArray());
    }

    /// <inheritdoc />
    public T As<T>() where T : IMessageSetter {
        return GetImpl<T>(_path, _underlyingContext);
    }

    /// <summary>
    /// 引数のメッセージのコンテナの形と対応する既定のインスタンスを作成して返します。
    /// </summary>
    public static T GetImpl<T>(IEnumerable<string> path, MessageContainer context) where T : IMessageSetter {
        return (T)GetImpl(typeof(T), path, context);
    }
    /// <summary>
    /// 引数のメッセージのコンテナの形と対応する既定のインスタンスを作成して返します。
    /// </summary>
    public static IMessageSetter GetImpl(Type type, IEnumerable<string> path, MessageContainer context) {
        if (type == typeof(IMessageSetter)) return new MessageSetter(path, context);
        if (type == typeof(MessageSetter)) return new MessageSetter(path, context);
        if (type == typeof(ログインユーザー情報Messages)) return new ログインユーザー情報Messages(path, context);
        if (type == typeof(予約Messages)) return new 予約Messages(path, context);
        if (type == typeof(予約SaveCommandMessages)) return new 予約SaveCommandMessages(path, context);
        if (type == typeof(予約SearchConditionMessages)) return new 予約SearchConditionMessages(path, context);
        if (type == typeof(供給業者マスタMessages)) return new 供給業者マスタMessages(path, context);
        if (type == typeof(供給業者マスタSaveCommandMessages)) return new 供給業者マスタSaveCommandMessages(path, context);
        if (type == typeof(供給業者マスタSearchConditionMessages)) return new 供給業者マスタSearchConditionMessages(path, context);
        if (type == typeof(保守計画Messages)) return new 保守計画Messages(path, context);
        if (type == typeof(保守計画SaveCommandMessages)) return new 保守計画SaveCommandMessages(path, context);
        if (type == typeof(保守計画SearchConditionMessages)) return new 保守計画SearchConditionMessages(path, context);
        if (type == typeof(保管庫マスタMessages)) return new 保管庫マスタMessages(path, context);
        if (type == typeof(保管庫マスタSaveCommandMessages)) return new 保管庫マスタSaveCommandMessages(path, context);
        if (type == typeof(保管庫マスタSearchConditionMessages)) return new 保管庫マスタSearchConditionMessages(path, context);
        if (type == typeof(判定根拠参照Messages)) return new 判定根拠参照Messages(path, context);
        if (type == typeof(判定根拠参照SaveCommandMessages)) return new 判定根拠参照SaveCommandMessages(path, context);
        if (type == typeof(判定根拠参照SearchConditionMessages)) return new 判定根拠参照SearchConditionMessages(path, context);
        if (type == typeof(勤務スケジュールSaveCommandMessages)) return new 勤務スケジュールSaveCommandMessages(path, context);
        if (type == typeof(医療従事者プロフィールSaveCommandMessages)) return new 医療従事者プロフィールSaveCommandMessages(path, context);
        if (type == typeof(医療従事者マスタMessages)) return new 医療従事者マスタMessages(path, context);
        if (type == typeof(医療従事者マスタSaveCommandMessages)) return new 医療従事者マスタSaveCommandMessages(path, context);
        if (type == typeof(医療従事者マスタSearchConditionMessages)) return new 医療従事者マスタSearchConditionMessages(path, context);
        if (type == typeof(医療機器マスタMessages)) return new 医療機器マスタMessages(path, context);
        if (type == typeof(医療機器マスタSaveCommandMessages)) return new 医療機器マスタSaveCommandMessages(path, context);
        if (type == typeof(医療機器マスタSearchConditionMessages)) return new 医療機器マスタSearchConditionMessages(path, context);
        if (type == typeof(医療機器管理ParameterMessages)) return new 医療機器管理ParameterMessages(path, context);
        if (type == typeof(医療機器管理ReturnValueMessages)) return new 医療機器管理ReturnValueMessages(path, context);
        if (type == typeof(患者マスタMessages)) return new 患者マスタMessages(path, context);
        if (type == typeof(患者マスタSaveCommandMessages)) return new 患者マスタSaveCommandMessages(path, context);
        if (type == typeof(患者マスタSearchConditionMessages)) return new 患者マスタSearchConditionMessages(path, context);
        if (type == typeof(措置結果Messages)) return new 措置結果Messages(path, context);
        if (type == typeof(措置結果SaveCommandMessages)) return new 措置結果SaveCommandMessages(path, context);
        if (type == typeof(措置結果SearchConditionMessages)) return new 措置結果SearchConditionMessages(path, context);
        if (type == typeof(措置評価Messages)) return new 措置評価Messages(path, context);
        if (type == typeof(措置評価SaveCommandMessages)) return new 措置評価SaveCommandMessages(path, context);
        if (type == typeof(措置評価SearchConditionMessages)) return new 措置評価SearchConditionMessages(path, context);
        if (type == typeof(機器分類マスタMessages)) return new 機器分類マスタMessages(path, context);
        if (type == typeof(機器分類マスタSaveCommandMessages)) return new 機器分類マスタSaveCommandMessages(path, context);
        if (type == typeof(機器分類マスタSearchConditionMessages)) return new 機器分類マスタSearchConditionMessages(path, context);
        if (type == typeof(機器分類別在庫集計ビューMessages)) return new 機器分類別在庫集計ビューMessages(path, context);
        if (type == typeof(機器分類別在庫集計ビューSearchConditionMessages)) return new 機器分類別在庫集計ビューSearchConditionMessages(path, context);
        if (type == typeof(機器点検報告Messages)) return new 機器点検報告Messages(path, context);
        if (type == typeof(機器点検報告SaveCommandMessages)) return new 機器点検報告SaveCommandMessages(path, context);
        if (type == typeof(機器点検報告SearchConditionMessages)) return new 機器点検報告SearchConditionMessages(path, context);
        if (type == typeof(簡易診療登録ParameterMessages)) return new 簡易診療登録ParameterMessages(path, context);
        if (type == typeof(簡易診療登録ReturnValueMessages)) return new 簡易診療登録ReturnValueMessages(path, context);
        if (type == typeof(診察記録SaveCommandMessages)) return new 診察記録SaveCommandMessages(path, context);
        if (type == typeof(診療収益分析Messages)) return new 診療収益分析Messages(path, context);
        if (type == typeof(診療収益分析SearchConditionMessages)) return new 診療収益分析SearchConditionMessages(path, context);
        if (type == typeof(診療履歴SaveCommandMessages)) return new 診療履歴SaveCommandMessages(path, context);
        if (type == typeof(診療科Messages)) return new 診療科Messages(path, context);
        if (type == typeof(診療科SaveCommandMessages)) return new 診療科SaveCommandMessages(path, context);
        if (type == typeof(診療科SearchConditionMessages)) return new 診療科SearchConditionMessages(path, context);
        if (type == typeof(診療科マスタMessages)) return new 診療科マスタMessages(path, context);
        if (type == typeof(診療科マスタSaveCommandMessages)) return new 診療科マスタSaveCommandMessages(path, context);
        if (type == typeof(診療科マスタSearchConditionMessages)) return new 診療科マスタSearchConditionMessages(path, context);
        if (type == typeof(診療科別患者統計ビューMessages)) return new 診療科別患者統計ビューMessages(path, context);
        if (type == typeof(診療科別患者統計ビューSearchConditionMessages)) return new 診療科別患者統計ビューSearchConditionMessages(path, context);
        if (type == typeof(連鎖段5Messages)) return new 連鎖段5Messages(path, context);
        if (type == typeof(連鎖段5SaveCommandMessages)) return new 連鎖段5SaveCommandMessages(path, context);
        if (type == typeof(連鎖段5SearchConditionMessages)) return new 連鎖段5SearchConditionMessages(path, context);
        if (type == typeof(連鎖段6Messages)) return new 連鎖段6Messages(path, context);
        if (type == typeof(連鎖段6SaveCommandMessages)) return new 連鎖段6SaveCommandMessages(path, context);
        if (type == typeof(連鎖段6SearchConditionMessages)) return new 連鎖段6SearchConditionMessages(path, context);
        if (type == typeof(連鎖段7Messages)) return new 連鎖段7Messages(path, context);
        if (type == typeof(連鎖段7SaveCommandMessages)) return new 連鎖段7SaveCommandMessages(path, context);
        if (type == typeof(連鎖段7SearchConditionMessages)) return new 連鎖段7SearchConditionMessages(path, context);

        // メッセージのリストの場合
        if (type.IsGenericType && (type.GetGenericTypeDefinition() == typeof(IMessageSetterList<>)
                                || type.GetGenericTypeDefinition() == typeof(MessageSetterList<>))) {
            var itemType = type.GetGenericArguments()[0];

            if (itemType == typeof(IMessageSetter)) return new MessageSetterList<IMessageSetter>(path, index => new MessageSetter([.. path, index.ToString()], context), context);
            if (itemType == typeof(MessageSetter)) return new MessageSetterList<MessageSetter>(path, index => new MessageSetter([.. path, index.ToString()], context), context);
            if (itemType == typeof(ログインユーザー情報Messages)) return new MessageSetterList<ログインユーザー情報Messages>(path, index => new ログインユーザー情報Messages([.. path, index.ToString()], context), context);
            if (itemType == typeof(予約Messages)) return new MessageSetterList<予約Messages>(path, index => new 予約Messages([.. path, index.ToString()], context), context);
            if (itemType == typeof(予約SaveCommandMessages)) return new MessageSetterList<予約SaveCommandMessages>(path, index => new 予約SaveCommandMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(予約SearchConditionMessages)) return new MessageSetterList<予約SearchConditionMessages>(path, index => new 予約SearchConditionMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(供給業者マスタMessages)) return new MessageSetterList<供給業者マスタMessages>(path, index => new 供給業者マスタMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(供給業者マスタSaveCommandMessages)) return new MessageSetterList<供給業者マスタSaveCommandMessages>(path, index => new 供給業者マスタSaveCommandMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(供給業者マスタSearchConditionMessages)) return new MessageSetterList<供給業者マスタSearchConditionMessages>(path, index => new 供給業者マスタSearchConditionMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(保守計画Messages)) return new MessageSetterList<保守計画Messages>(path, index => new 保守計画Messages([.. path, index.ToString()], context), context);
            if (itemType == typeof(保守計画SaveCommandMessages)) return new MessageSetterList<保守計画SaveCommandMessages>(path, index => new 保守計画SaveCommandMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(保守計画SearchConditionMessages)) return new MessageSetterList<保守計画SearchConditionMessages>(path, index => new 保守計画SearchConditionMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(保管庫マスタMessages)) return new MessageSetterList<保管庫マスタMessages>(path, index => new 保管庫マスタMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(保管庫マスタSaveCommandMessages)) return new MessageSetterList<保管庫マスタSaveCommandMessages>(path, index => new 保管庫マスタSaveCommandMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(保管庫マスタSearchConditionMessages)) return new MessageSetterList<保管庫マスタSearchConditionMessages>(path, index => new 保管庫マスタSearchConditionMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(判定根拠参照Messages)) return new MessageSetterList<判定根拠参照Messages>(path, index => new 判定根拠参照Messages([.. path, index.ToString()], context), context);
            if (itemType == typeof(判定根拠参照SaveCommandMessages)) return new MessageSetterList<判定根拠参照SaveCommandMessages>(path, index => new 判定根拠参照SaveCommandMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(判定根拠参照SearchConditionMessages)) return new MessageSetterList<判定根拠参照SearchConditionMessages>(path, index => new 判定根拠参照SearchConditionMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(勤務スケジュールSaveCommandMessages)) return new MessageSetterList<勤務スケジュールSaveCommandMessages>(path, index => new 勤務スケジュールSaveCommandMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(医療従事者プロフィールSaveCommandMessages)) return new MessageSetterList<医療従事者プロフィールSaveCommandMessages>(path, index => new 医療従事者プロフィールSaveCommandMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(医療従事者マスタMessages)) return new MessageSetterList<医療従事者マスタMessages>(path, index => new 医療従事者マスタMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(医療従事者マスタSaveCommandMessages)) return new MessageSetterList<医療従事者マスタSaveCommandMessages>(path, index => new 医療従事者マスタSaveCommandMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(医療従事者マスタSearchConditionMessages)) return new MessageSetterList<医療従事者マスタSearchConditionMessages>(path, index => new 医療従事者マスタSearchConditionMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(医療機器マスタMessages)) return new MessageSetterList<医療機器マスタMessages>(path, index => new 医療機器マスタMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(医療機器マスタSaveCommandMessages)) return new MessageSetterList<医療機器マスタSaveCommandMessages>(path, index => new 医療機器マスタSaveCommandMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(医療機器マスタSearchConditionMessages)) return new MessageSetterList<医療機器マスタSearchConditionMessages>(path, index => new 医療機器マスタSearchConditionMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(医療機器管理ParameterMessages)) return new MessageSetterList<医療機器管理ParameterMessages>(path, index => new 医療機器管理ParameterMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(医療機器管理ReturnValueMessages)) return new MessageSetterList<医療機器管理ReturnValueMessages>(path, index => new 医療機器管理ReturnValueMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(患者マスタMessages)) return new MessageSetterList<患者マスタMessages>(path, index => new 患者マスタMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(患者マスタSaveCommandMessages)) return new MessageSetterList<患者マスタSaveCommandMessages>(path, index => new 患者マスタSaveCommandMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(患者マスタSearchConditionMessages)) return new MessageSetterList<患者マスタSearchConditionMessages>(path, index => new 患者マスタSearchConditionMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(措置結果Messages)) return new MessageSetterList<措置結果Messages>(path, index => new 措置結果Messages([.. path, index.ToString()], context), context);
            if (itemType == typeof(措置結果SaveCommandMessages)) return new MessageSetterList<措置結果SaveCommandMessages>(path, index => new 措置結果SaveCommandMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(措置結果SearchConditionMessages)) return new MessageSetterList<措置結果SearchConditionMessages>(path, index => new 措置結果SearchConditionMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(措置評価Messages)) return new MessageSetterList<措置評価Messages>(path, index => new 措置評価Messages([.. path, index.ToString()], context), context);
            if (itemType == typeof(措置評価SaveCommandMessages)) return new MessageSetterList<措置評価SaveCommandMessages>(path, index => new 措置評価SaveCommandMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(措置評価SearchConditionMessages)) return new MessageSetterList<措置評価SearchConditionMessages>(path, index => new 措置評価SearchConditionMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(機器分類マスタMessages)) return new MessageSetterList<機器分類マスタMessages>(path, index => new 機器分類マスタMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(機器分類マスタSaveCommandMessages)) return new MessageSetterList<機器分類マスタSaveCommandMessages>(path, index => new 機器分類マスタSaveCommandMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(機器分類マスタSearchConditionMessages)) return new MessageSetterList<機器分類マスタSearchConditionMessages>(path, index => new 機器分類マスタSearchConditionMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(機器分類別在庫集計ビューMessages)) return new MessageSetterList<機器分類別在庫集計ビューMessages>(path, index => new 機器分類別在庫集計ビューMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(機器分類別在庫集計ビューSearchConditionMessages)) return new MessageSetterList<機器分類別在庫集計ビューSearchConditionMessages>(path, index => new 機器分類別在庫集計ビューSearchConditionMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(機器点検報告Messages)) return new MessageSetterList<機器点検報告Messages>(path, index => new 機器点検報告Messages([.. path, index.ToString()], context), context);
            if (itemType == typeof(機器点検報告SaveCommandMessages)) return new MessageSetterList<機器点検報告SaveCommandMessages>(path, index => new 機器点検報告SaveCommandMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(機器点検報告SearchConditionMessages)) return new MessageSetterList<機器点検報告SearchConditionMessages>(path, index => new 機器点検報告SearchConditionMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(簡易診療登録ParameterMessages)) return new MessageSetterList<簡易診療登録ParameterMessages>(path, index => new 簡易診療登録ParameterMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(簡易診療登録ReturnValueMessages)) return new MessageSetterList<簡易診療登録ReturnValueMessages>(path, index => new 簡易診療登録ReturnValueMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(診察記録SaveCommandMessages)) return new MessageSetterList<診察記録SaveCommandMessages>(path, index => new 診察記録SaveCommandMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(診療収益分析Messages)) return new MessageSetterList<診療収益分析Messages>(path, index => new 診療収益分析Messages([.. path, index.ToString()], context), context);
            if (itemType == typeof(診療収益分析SearchConditionMessages)) return new MessageSetterList<診療収益分析SearchConditionMessages>(path, index => new 診療収益分析SearchConditionMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(診療履歴SaveCommandMessages)) return new MessageSetterList<診療履歴SaveCommandMessages>(path, index => new 診療履歴SaveCommandMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(診療科Messages)) return new MessageSetterList<診療科Messages>(path, index => new 診療科Messages([.. path, index.ToString()], context), context);
            if (itemType == typeof(診療科SaveCommandMessages)) return new MessageSetterList<診療科SaveCommandMessages>(path, index => new 診療科SaveCommandMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(診療科SearchConditionMessages)) return new MessageSetterList<診療科SearchConditionMessages>(path, index => new 診療科SearchConditionMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(診療科マスタMessages)) return new MessageSetterList<診療科マスタMessages>(path, index => new 診療科マスタMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(診療科マスタSaveCommandMessages)) return new MessageSetterList<診療科マスタSaveCommandMessages>(path, index => new 診療科マスタSaveCommandMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(診療科マスタSearchConditionMessages)) return new MessageSetterList<診療科マスタSearchConditionMessages>(path, index => new 診療科マスタSearchConditionMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(診療科別患者統計ビューMessages)) return new MessageSetterList<診療科別患者統計ビューMessages>(path, index => new 診療科別患者統計ビューMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(診療科別患者統計ビューSearchConditionMessages)) return new MessageSetterList<診療科別患者統計ビューSearchConditionMessages>(path, index => new 診療科別患者統計ビューSearchConditionMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(連鎖段5Messages)) return new MessageSetterList<連鎖段5Messages>(path, index => new 連鎖段5Messages([.. path, index.ToString()], context), context);
            if (itemType == typeof(連鎖段5SaveCommandMessages)) return new MessageSetterList<連鎖段5SaveCommandMessages>(path, index => new 連鎖段5SaveCommandMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(連鎖段5SearchConditionMessages)) return new MessageSetterList<連鎖段5SearchConditionMessages>(path, index => new 連鎖段5SearchConditionMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(連鎖段6Messages)) return new MessageSetterList<連鎖段6Messages>(path, index => new 連鎖段6Messages([.. path, index.ToString()], context), context);
            if (itemType == typeof(連鎖段6SaveCommandMessages)) return new MessageSetterList<連鎖段6SaveCommandMessages>(path, index => new 連鎖段6SaveCommandMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(連鎖段6SearchConditionMessages)) return new MessageSetterList<連鎖段6SearchConditionMessages>(path, index => new 連鎖段6SearchConditionMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(連鎖段7Messages)) return new MessageSetterList<連鎖段7Messages>(path, index => new 連鎖段7Messages([.. path, index.ToString()], context), context);
            if (itemType == typeof(連鎖段7SaveCommandMessages)) return new MessageSetterList<連鎖段7SaveCommandMessages>(path, index => new 連鎖段7SaveCommandMessages([.. path, index.ToString()], context), context);
            if (itemType == typeof(連鎖段7SearchConditionMessages)) return new MessageSetterList<連鎖段7SearchConditionMessages>(path, index => new 連鎖段7SearchConditionMessages([.. path, index.ToString()], context), context);
        }

        throw new InvalidOperationException($"{type.Name} には既定のメッセージコンテナクラスが存在しません。");
    }
}

/// <inheritdoc cref="IMessageSetterList"/>
public partial class MessageSetterList<T> : MessageSetter, IMessageSetterList<T> where T : IMessageSetter {
    public MessageSetterList(IEnumerable<string> path, Func<int, T> createItem, MessageContainer context) : base(path, context) {
        _createItem = createItem;
    }

    private readonly Func<int, T> _createItem;
    private readonly Dictionary<int, T> _items = new();

    /// <summary>
    /// 指定した行のメッセージの入れ物を返します。
    /// 行が存在しなければ作成します。作成するだけではメッセージは追加されません。
    /// </summary>
    public T this[int index] {
        get {
            ArgumentOutOfRangeException.ThrowIfNegative(index);

            if (_items.TryGetValue(index, out var item)) {
                return item;
            } else {
                var newItem = _createItem(index);
                _items[index] = newItem;
                return newItem;
            }
        }
    }

    /// <summary>これまでにアクセスされた行のうち最大の添字に1を足した数。実際のデータの行数やメッセージの件数とは関係ありません。</summary>
    public int Count => _items.Keys.Count == 0
        ? 0
        : (_items.Keys.Max() + 1);

    /// <summary>先頭から、これまでにアクセスされた行のうち最大の添字までの各行を列挙します。</summary>
    public IEnumerator<T> GetEnumerator() {
        if (_items.Count == 0) yield break;

        var max = _items.Keys.Max() + 1;
        for (int i = 0; i < max; i++) {
            yield return this[i];
        }
    }
    IEnumerator IEnumerable.GetEnumerator() {
        return GetEnumerator();
    }
}
#endregion 具象クラス
