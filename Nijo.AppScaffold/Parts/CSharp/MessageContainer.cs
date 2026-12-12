using Nijo.CodeGenerating;
using Nijo.Util.DotnetEx;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Nijo.DataStructures.Aggregates;
using Nijo.DataStructures;

namespace Nijo.Parts.CSharp {
    /// <summary>
    /// エラーメッセージなどのメッセージの入れ物。
    /// 対応するデータ構造と同じ形の構造を持つ。
    ///
    /// <code>インスタンス.プロパティ名.AddError(メッセージ)</code> のように直感的に書ける、
    /// 無駄なペイロードを避けるためにメッセージが無いときはJSON化されない、といった性質を持つ。
    /// </summary>
    /// <remarks>
    /// 目的は次の3つ。仕様を見直すときは、これを満たし続けること。
    /// <list type="bullet">
    /// <item>エラーを、どの項目で起きたかの情報（パス）付きの構造で持つ。</item>
    /// <item>必要なら、画面の任意の項目にエラーを出せる。</item>
    /// <item>サーバーの処理を普通に書けば、特に意識しなくても、エラーが消えたり、関係のない項目に出たりしない。</item>
    /// </list>
    /// </remarks>
    internal static class MessageContainer {

        /// <summary>
        /// <see cref="MessageContainer"/> へのメッセージの追加を
        /// 直感的に書けるようにするためのヘルパークラスのレンダリングをおこなう。
        /// </summary>
        internal abstract class Setter {

            protected Setter(AggregateBase aggregate) {
                _aggregate = aggregate;
            }
            protected readonly AggregateBase _aggregate;

            internal virtual string CsClassName => $"{_aggregate.TypePhysicalName}Messages";
            internal virtual string TsTypeName => $"{_aggregate.TypePhysicalName}Messages";

            /// <summary>
            /// C#クラスが何らかの基底クラスやインターフェースを実装するなら使う
            /// </summary>
            /// <returns></returns>
            protected virtual IEnumerable<string> GetCsClassImplements() {
                yield break;
            }

            /// <summary>
            /// このクラスに定義されるメンバーを列挙する。
            /// </summary>
            protected abstract IEnumerable<IMember> GetMembers();

            /// <summary>
            /// C#のクラス定義に追加で何かレンダリングが必要なコードがあればこれをオーバーライドして記載
            /// </summary>
            protected virtual string RenderCSharpAdditionalSource() {
                return SKIP_MARKER;
            }

            internal string RenderCSharp() {
                var impl = new List<string>() { SETTER_CLASS };
                impl.AddRange(GetCsClassImplements());

                var members = GetMembers().ToArray();

                return $$"""
                    /// <summary>
                    /// {{_aggregate.DisplayName}} のデータ構造と対応したメッセージの入れ物
                    /// </summary>
                    public class {{CsClassName}} : {{impl.Join(", ")}} {
                        public {{CsClassName}}(IEnumerable<string> path, {{CONTEXT_CLASS}} context) : base(path, context) {
                    {{members.SelectTextTemplate(m => $$"""
                    {{If(m.NestedObject == null, () => $$"""
                            this.{{m.PhysicalName}} = new {{SETTER_CLASS}}([.. path, {{m.GetPathSinceParent().Select(s => $"\"{s}\"").Join(", ")}}], context);
                    """).ElseIf(!m.IsArray, () => $$"""
                            this.{{m.PhysicalName}} = new {{m.NestedObject?.CsClassName}}([.. path, {{m.GetPathSinceParent().Select(s => $"\"{s}\"").Join(", ")}}], context);
                    """).Else(() => $$"""
                            this.{{m.PhysicalName}} = new {{SETTER_CONCRETE_CLASS_LIST}}<{{m.NestedObject?.CsClassName}}>([.. path, {{m.GetPathSinceParent().Select(s => $"\"{s}\"").Join(", ")}}], rowIndex => {
                                return new {{m.NestedObject?.CsClassName}}([.. path, {{m.GetPathSinceParent().Select(s => $"\"{s}\"").Join(", ")}}, rowIndex.ToString()], context);
                            }, context);
                    """)}}
                    """)}}
                        }

                    {{members.SelectTextTemplate(m => $$"""
                        /// <summary>{{m.DisplayName}}に対して発生したメッセージの入れ物</summary>
                    {{If(m.NestedObject == null, () => $$"""
                        public {{m.CsType ?? SETTER_INTERFACE}} {{m.PhysicalName}} { get; }
                    """).ElseIf(!m.IsArray, () => $$"""
                        public {{m.CsType ?? m.NestedObject?.CsClassName}} {{m.PhysicalName}} { get; }
                    """).Else(() => $$"""
                        public {{m.CsType ?? $"{SETTER_INTERFACE_LIST}<{m.NestedObject?.CsClassName}>"}} {{m.PhysicalName}} { get; }
                    """)}}
                    """)}}
                        {{WithIndent(RenderCSharpAdditionalSource())}}
                    }
                    """;
            }
        }


        #region 基底クラス
        internal const string CONTEXT_CLASS = "MessageContainer";

        internal const string SETTER_INTERFACE = "IMessageSetter";
        internal const string SETTER_INTERFACE_LIST = "IMessageSetterList";
        internal const string SETTER_CLASS = "MessageSetter";
        internal const string SETTER_CONCRETE_CLASS_LIST = "MessageSetterList";

        /// <summary>既定のクラスを探して返すstaticメソッド</summary>
        internal const string GET_IMPL = "GetImpl";

        internal class BaseClass : ISharedSourceFile<CodeRenderingContext> {

            private readonly Dictionary<string, string> _registered = new();
            private readonly Lock _lock = new();
            /// <summary>
            /// <see cref="GET_IMPL"/> の内容を登録する。
            /// </summary>
            /// <param name="interfaceName"></param>
            /// <param name="concreteClassName"></param>
            internal BaseClass Register(string interfaceName, string concreteClassName) {
                lock (_lock) {
                    _registered.Add(interfaceName, concreteClassName);
                    return this;
                }
            }

            void ISharedSourceFile<CodeRenderingContext>.RegisterDependencies(CodeRenderingContext ctx) {
                // 特になし
            }

            void ISharedSourceFile<CodeRenderingContext>.Render(CodeRenderingContext ctx) {
                ctx.CoreLibrary(autoGenerated => {
                    autoGenerated.Directory("Util", dir => {
                        dir.Generate(RenderCSharpBaseClass(ctx));
                    });
                });
            }

            /// <summary>
            /// 基底クラスのレンダリング
            /// </summary>
            private SourceFile RenderCSharpBaseClass(CodeRenderingContext ctx) {
                var registered = new Dictionary<string, string>(_registered) {
                    { SETTER_INTERFACE, SETTER_CLASS },
                    { SETTER_CLASS, SETTER_CLASS },
                };

                return new SourceFile {
                    FileName = "MessageContainer.cs",
                    Contents = $$"""
                        using System.Collections;
                        using System.Text.Json;
                        using System.Text.Json.Nodes;

                        namespace {{ctx.Config.RootNamespace}};

                        /// <summary>
                        /// ユーザーの画面入力や外部システムからのデータ連携でエラーが起きた際、
                        /// どの項目でエラー等が発生したかの明示が要求されることがしばしばある。
                        /// このクラスは、エラー・警告・インフォメーションのメッセージを、
                        /// それがどの項目で発生したかの情報と紐づけて保持する。
                        /// </summary>
                        public sealed class {{CONTEXT_CLASS}} {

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
                            internal void Move(string[] fromPath, {{CONTEXT_CLASS}} target, string[] toPath) {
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
                        /// <see cref="{{CONTEXT_CLASS}}"/> へのメッセージ設定を容易にするためのヘルパー
                        /// </summary>
                        public interface {{SETTER_INTERFACE}} {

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
                            TMessage As<TMessage>() where TMessage : {{SETTER_INTERFACE}};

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
                            {{SETTER_INTERFACE}} GetChild(params string[] path);

                            /// <summary>
                            /// この項目自身とその子孫のメッセージを、引数の項目の下の同じ名前のパスへ移します。祖先のメッセージは移しません。
                            /// 移したメッセージはこの項目からは無くなるので、内側の一部を先に別の場所へ移してから全体を移しても、同じメッセージが2か所に入ることはありません。
                            /// 配列の行番号もそのまま引き継ぎます。移動先の型に同じ名前の項目が無くても、そのパスに移します。
                            /// </summary>
                            void MoveTo({{SETTER_INTERFACE}} target);
                        }
                        /// <inheritdoc cref="{{SETTER_INTERFACE}}">
                        public interface {{SETTER_INTERFACE_LIST}}<out T> : {{SETTER_INTERFACE}}, IReadOnlyList<T> where T : {{SETTER_INTERFACE}} {
                        }
                        #endregion インターフェース


                        #region 具象クラス
                        /// <inheritdoc cref="{{SETTER_INTERFACE}}">
                        public partial class {{SETTER_CLASS}} : {{SETTER_INTERFACE}} {
                            /// <inheritdoc cref="{{SETTER_INTERFACE}}">
                            /// <param name="path">オブジェクトルートからこのインスタンスまでのパス</param>
                            public {{SETTER_CLASS}}(IEnumerable<string> path, {{CONTEXT_CLASS}} underlyingContext) {
                                _path = path;
                                _underlyingContext = underlyingContext;
                            }
                            private readonly IEnumerable<string> _path;
                            private readonly {{CONTEXT_CLASS}} _underlyingContext;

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
                            public {{SETTER_INTERFACE}} GetChild(params string[] path) {
                                return new {{SETTER_CLASS}}([.. _path, .. path], _underlyingContext);
                            }

                            /// <inheritdoc />
                            public void MoveTo({{SETTER_INTERFACE}} target) {
                                if (target is not {{SETTER_CLASS}} targetSetter) throw new ArgumentException($"{target.GetType().Name} には移せません。", nameof(target));
                                _underlyingContext.Move(_path.ToArray(), targetSetter._underlyingContext, targetSetter._path.ToArray());
                            }

                            /// <inheritdoc />
                            public T As<T>() where T : {{SETTER_INTERFACE}} {
                                return {{GET_IMPL}}<T>(_path, _underlyingContext);
                            }

                            /// <summary>
                            /// 引数のメッセージのコンテナの形と対応する既定のインスタンスを作成して返します。
                            /// </summary>
                            public static T {{GET_IMPL}}<T>(IEnumerable<string> path, {{CONTEXT_CLASS}} context) where T : {{SETTER_INTERFACE}} {
                                return (T){{GET_IMPL}}(typeof(T), path, context);
                            }
                            /// <summary>
                            /// 引数のメッセージのコンテナの形と対応する既定のインスタンスを作成して返します。
                            /// </summary>
                            public static {{SETTER_INTERFACE}} {{GET_IMPL}}(Type type, IEnumerable<string> path, {{CONTEXT_CLASS}} context) {
                        {{registered.OrderBy(kv => kv.Key, StringComparer.Ordinal).SelectTextTemplate(kv => $$"""
                                if (type == typeof({{kv.Key}})) return new {{kv.Value}}(path, context);
                        """)}}

                                // メッセージのリストの場合
                                if (type.IsGenericType && (type.GetGenericTypeDefinition() == typeof({{SETTER_INTERFACE_LIST}}<>)
                                                        || type.GetGenericTypeDefinition() == typeof({{SETTER_CONCRETE_CLASS_LIST}}<>))) {
                                    var itemType = type.GetGenericArguments()[0];

                        {{registered.OrderBy(kv => kv.Key, StringComparer.Ordinal).SelectTextTemplate(kv => $$"""
                                    if (itemType == typeof({{kv.Key}})) return new {{SETTER_CONCRETE_CLASS_LIST}}<{{kv.Key}}>(path, index => new {{kv.Value}}([.. path, index.ToString()], context), context);
                        """)}}
                                }

                                throw new InvalidOperationException($"{type.Name} には既定のメッセージコンテナクラスが存在しません。");
                            }
                        }

                        /// <inheritdoc cref="{{SETTER_INTERFACE_LIST}}"/>
                        public partial class {{SETTER_CONCRETE_CLASS_LIST}}<T> : {{SETTER_CLASS}}, {{SETTER_INTERFACE_LIST}}<T> where T : {{SETTER_INTERFACE}} {
                            public {{SETTER_CONCRETE_CLASS_LIST}}(IEnumerable<string> path, Func<int, T> createItem, {{CONTEXT_CLASS}} context) : base(path, context) {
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
                        """,
                };
            }
        }
        #endregion 基底クラス


        #region メンバー
        /// <summary>
        /// <see cref="Setter"/> のメンバーを表すインターフェース。
        /// </summary>
        internal interface IMember {
            string PhysicalName { get; }
            string DisplayName { get; }
            /// <summary>ChildまたはChildren</summary>
            Setter? NestedObject { get; }
            /// <summary>未指定の場合はデフォルトの型になる</summary>
            string? CsType { get; }
            /// <summary>このメンバーをリストとしてレンダリングするか否か</summary>
            bool IsArray { get; }

            /// <summary>
            /// 親オブジェクトからこのメンバーまでのパスを列挙する。
            /// 例えば QueryableEditDto のValueMemberの場合は [<see cref="PhysicalName"/>]、
            /// SearchCondition のValueMemberの場合は ["filter", <see cref="PhysicalName"/>]、
            /// それ以外のプレーンな構造のオブジェクトの場合は単に [<see cref="PhysicalName"/>] となる。
            /// </summary>
            IEnumerable<string> GetPathSinceParent();
        }
        #endregion メンバー
    }
}
