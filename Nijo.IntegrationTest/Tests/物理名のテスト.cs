using System.Linq;
using System.Xml.Linq;
using Nijo.DataStructures.Aggregates;
using Nijo.SchemaParsing;
using NUnit.Framework;

namespace Nijo.IntegrationTest.Tests;

public class 物理名のテスト {

    /// <summary>
    /// 別々の集約に同じ名前の子集約がある場合、項目名は要素名のまま、型名だけが一意になること。
    /// </summary>
    [Test]
    public async Task 子集約の項目名は要素名のままで型名だけに親の名前が付くこと() {
        using var project = await NijoTestUtil.CreateNewProjectAsync($$"""
            <NijoAppScaffold>
              <DataStructures>
                <売上 IsStored="True">
                  <売上ID Type="int" IsKey="True" />
                  <明細 Type="children">
                    <明細ID Type="int" IsKey="True" />
                    <数量 Type="int" />
                  </明細>
                </売上>
                <売上詳細 IsQueryable="True">
                  <売上ID Type="int" />
                  <明細 Type="children">
                    <明細ID Type="int" />
                    <数量 Type="int" />
                  </明細>
                </売上詳細>
              </DataStructures>
            </NijoAppScaffold>
            """);

        var errors = await project.EnumerateValidationErrorsAsync();
        Assert.That(errors, Is.Empty);

        var schema = await BuildSchemaAsync(project.Project.SchemaXmlPath);
        var 売上の明細 = schema.GetDataStructures().Single(root => root.PhysicalName == "売上").GetMembers().OfType<ChildrenAggregate>().Single();
        var 売上詳細の明細 = schema.GetDataStructures().Single(root => root.PhysicalName == "売上詳細").GetMembers().OfType<ChildrenAggregate>().Single();

        Assert.Multiple(() => {
            Assert.That(売上の明細.PhysicalName, Is.EqualTo("明細"));
            Assert.That(売上詳細の明細.PhysicalName, Is.EqualTo("明細"));
            Assert.That(売上の明細.TypePhysicalName, Is.EqualTo("売上の明細"));
            Assert.That(売上詳細の明細.TypePhysicalName, Is.EqualTo("売上詳細の明細"));
        });

        Assert.That(await project.GenerateCodeAsync(), Is.True);
        Assert.That(await project.CheckCompileAsync(), Is.True);
    }

    private static async Task<SchemaParseContext> BuildSchemaAsync(string schemaXmlPath) {
        await using var stream = File.OpenRead(schemaXmlPath);
        var document = await XDocument.LoadAsync(stream, LoadOptions.None, CancellationToken.None);
        var rule = SchemaParseRule.Default();
        var parseContext = new SchemaParseContext(document, rule, GeneratedProjectOptions.Parse(document, true));

        var success = parseContext.TryValidate(out var errors);
        Assert.That(success, Is.True, string.Join(Environment.NewLine, errors.SelectMany(error => error.OwnErrors)));

        return parseContext;
    }
}
