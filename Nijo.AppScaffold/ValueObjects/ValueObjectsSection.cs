using Nijo.CodeGenerating;
using Nijo.Parts.JavaScript;
using Nijo.SchemaParsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Nijo.ValueObjects {
    /// <summary>
    /// ValueObjects セクション。
    /// 値オブジェクトは、識別子や複合値を表すためのオブジェクト。主に集約のキーとして使用される。
    /// </summary>
    internal sealed class ValueObjectsSection : Section {
        internal const string JSON_CONVERTER_NAME = "JsonConverter";

        public override E_Section Kind => E_Section.ValueObjects;

        public override void Render(CodeRenderingContext ctx) {
            RenderEach(ctx, ctx.Schema.GetValueObjects(), rootAggregate => RenderValueObject(ctx, rootAggregate));

            // 値オブジェクトが1個も無くても、JSONシリアライザーの一覧は生成する
            ctx.Use<ValueObjectJsonConverter>();
        }

        private static void RenderValueObject(CodeRenderingContext ctx, SectionRoot rootAggregate) {
            // 値オブジェクトクラスの生成
            ctx.CoreLibrary(dir => {
                dir.Generate(RenderCSharp(rootAggregate, ctx));
            });

            // JSONシリアライズの登録
            ctx.Use<ValueObjectJsonConverter>().Add($"{rootAggregate.PhysicalName}.{JSON_CONVERTER_NAME}");

            // TypeScript定義の生成
            ctx.ReactProject(dir => {
                dir.Directory(TypeScriptSectionRootModule.DIRECTORY, modelsDir => {
                    modelsDir.Generate(RenderTypeScript(rootAggregate));
                });
            });
        }

        private static SourceFile RenderCSharp(SectionRoot rootAggregate, CodeRenderingContext ctx) {
            var aggregateName = rootAggregate.PhysicalName;

            return new SourceFile {
                FileName = $"{rootAggregate.PhysicalName}.cs",
                Contents = $$"""
                    using System.Diagnostics.CodeAnalysis;
                    using System.Text.Json;

                    namespace {{ctx.Config.RootNamespace}};

                    /// <summary>
                    /// {{rootAggregate.DisplayName}}。
                    /// 誤って{{rootAggregate.DisplayName}}ではない文字列型の項目に代入してしまったときにエラーで気付けるよう、値オブジェクトで定義している。
                    /// stringと相互に変換するときは明示的に(string)や({{aggregateName}})でキャストする。
                    /// </summary>
                    public partial class {{aggregateName}} : IEquatable<{{aggregateName}}> {
                        private readonly string _value;

                        public {{aggregateName}}(string value) {
                            _value = value;
                        }

                        public override bool Equals(object? obj) {
                            return obj is {{aggregateName}} other && Equals(other);
                        }

                        public bool Equals({{aggregateName}}? other) {
                            if (other is null) return false;
                            return _value == other._value;
                        }

                        public override int GetHashCode() {
                            return _value?.GetHashCode() ?? 0;
                        }

                        public static bool operator ==({{aggregateName}}? left, {{aggregateName}}? right) {
                            return EqualityComparer<{{aggregateName}}>.Default.Equals(left, right);
                        }
                        public static bool operator !=({{aggregateName}}? left, {{aggregateName}}? right) {
                            return !(left == right);
                        }

                        // {{aggregateName}}型の変数を (string) でキャストできるようにする
                        [return: NotNullIfNotNull(nameof(value))]
                        public static explicit operator string?({{aggregateName}}? value) {
                            return value?._value;
                        }
                        // string型の変数を ({{aggregateName}}) でキャストできるようにする
                        [return: NotNullIfNotNull(nameof(value))]
                        public static explicit operator {{aggregateName}}?(string? value) {
                            return value == null ? null : new {{aggregateName}}(value);
                        }

                        public override string ToString() {
                            return _value;
                        }

                        #region JSONシリアライズ
                        public class {{JSON_CONVERTER_NAME}} : System.Text.Json.Serialization.JsonConverter<{{aggregateName}}?> {
                            public override {{aggregateName}}? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) {
                                var strValue = reader.GetString();
                                if (strValue == null) {
                                    return null;
                                } else {
                                    return new {{aggregateName}}(strValue);
                                }
                            }

                            public override void Write(Utf8JsonWriter writer, {{aggregateName}}? value, JsonSerializerOptions options) {
                                writer.WriteStringValue(value?._value);
                            }
                        }
                        #endregion JSONシリアライズ
                    }
                    """,
            };
        }

        private static SourceFile RenderTypeScript(SectionRoot rootAggregate) {
            var aggregateName = rootAggregate.PhysicalName;

            return new SourceFile {
                FileName = $"{new TypeScriptSectionRootModule(rootAggregate).FileNameWithoutExtension}.ts",
                Contents = $$"""
                    /**
                     * {{rootAggregate.DisplayName}}。
                     * 誤って{{rootAggregate.DisplayName}}ではない文字列型の項目に代入してしまったときにエラーで気付けるよう、公称型で定義している。
                     * stringと相互に変換するときは明示的に as で変換する。
                     */
                    export type {{aggregateName}} = string & { readonly __brand: unique symbol }
                    """,
            };
        }

        /// <summary>
        /// JSONコンバーター
        /// </summary>
        public class ValueObjectJsonConverter : ISharedSourceFile<CodeRenderingContext> {

            private readonly List<string> _converterClassNames = [];
            private readonly Lock _lock = new();

            public void Add(string converterClassName) {
                lock (_lock) {
                    _converterClassNames.Add(converterClassName);
                }
            }

            void ISharedSourceFile<CodeRenderingContext>.RegisterDependencies(CodeRenderingContext ctx) {
                // 特になし
            }

            void ISharedSourceFile<CodeRenderingContext>.Render(CodeRenderingContext ctx) {
                ctx.CoreLibrary(dir => {
                    dir.Directory("Util", efcoreDir => {
                        efcoreDir.Generate(Render(ctx));
                    });
                });
            }

            private SourceFile Render(CodeRenderingContext ctx) {
                // ルート集約ごとのレンダリングは並列で行われ登録順が毎回変わるので、生成のたびに順番が変わらないよう並べ替える
                var converterClassNames = _converterClassNames
                    .Order(StringComparer.Ordinal)
                    .ToArray();

                return new SourceFile {
                    FileName = "ValueObjectJsonConverters.cs",
                    Contents = $$"""
                        using System.Text.Json;
                        using System.Text.Json.Serialization;
                        using System.Collections.Generic;

                        namespace {{ctx.Config.RootNamespace}};

                        /// <summary>
                        /// 自動生成された値オブジェクトのJSONシリアライザーの一覧を返します。
                        /// </summary>
                        public static class ValueObjectJsonConverters {
                            /// <summary>
                            /// 自動生成された値オブジェクトのJSONシリアライザーの一覧を返します。
                            /// </summary>
                            public static IEnumerable<JsonConverter> GetConverters() {
                        {{converterClassNames.SelectTextTemplate(converterClassName => $$"""
                                yield return new {{converterClassName}}();
                        """)}}
                        {{If(converterClassNames.Length == 0, () => $$"""
                                yield break;
                        """)}}
                            }
                        }
                        """,
                };
            }
        }
    }
}
