using NUnit.Framework;

namespace Nijo.IntegrationTest.Tests;

public class RefTo属性のテスト {

    [Test]
    public async Task StoredDataStructure_から_StoredDataStructure() {
        using var project = await NijoTestUtil.CreateNewProjectAsync($$"""
            <NijoAppScaffold>
              <DataStructures>
                <Data1 IsStored="True">
                  <Id Type="int" IsKey="True" />
                </Data1>
                <Data2 IsStored="True">
                  <Id Type="int" IsKey="True" />
                  <Ref1 Type="ref-to:Data1" />
                </Data2>
              </DataStructures>
            </NijoAppScaffold>
            """);
        Assert.That(await project.EnumerateValidationErrorsAsync(), Is.Empty);
    }

    [Test]
    public async Task IsStoredかつIsQueryable_から_IsStoredのみ() {
        using var project = await NijoTestUtil.CreateNewProjectAsync($$"""
            <NijoAppScaffold>
              <DataStructures>
                <Data1 IsStored="True">
                  <Id Type="int" IsKey="True" />
                </Data1>
                <Data2 IsStored="True" IsQueryable="True">
                  <Id Type="int" IsKey="True" />
                  <Ref1 Type="ref-to:Data1" />
                </Data2>
              </DataStructures>
            </NijoAppScaffold>
            """);
        var errors = await project.EnumerateValidationErrorsAsync();
        var allErrors = errors.SelectMany(e => e.OwnErrors.Concat(e.AttributeErrors.Values.SelectMany(v => v)));
        Assert.That(allErrors, Does.Contain("IsStored属性とIsQueryable属性が両方指定されたデータ構造からは、IsStored属性のみが指定されたデータ構造を参照できません。"));
    }

    [Test]
    public async Task IsStoredかつIsQueryable_から_IsStoredかつIsQueryable() {
        using var project = await NijoTestUtil.CreateNewProjectAsync($$"""
            <NijoAppScaffold>
              <DataStructures>
                <Data1 IsStored="True" IsQueryable="True">
                  <Id Type="int" IsKey="True" />
                </Data1>
                <Data2 IsStored="True" IsQueryable="True">
                  <Id Type="int" IsKey="True" />
                  <Ref1 Type="ref-to:Data1" />
                </Data2>
              </DataStructures>
            </NijoAppScaffold>
            """);
        Assert.That(await project.EnumerateValidationErrorsAsync(), Is.Empty);
    }

    [Test]
    public async Task StoredDataStructure_から_QueryableDataStructure() {
        // 正常系: MapToView=True
        using var project1 = await NijoTestUtil.CreateNewProjectAsync($$"""
            <NijoAppScaffold>
              <DataStructures>
                <Query1 IsQueryable="True" MapToView="True">
                  <Id Type="int" IsKey="True" />
                </Query1>
                <Data1 IsStored="True">
                  <Id Type="int" IsKey="True" />
                  <Ref1 Type="ref-to:Query1" />
                </Data1>
              </DataStructures>
            </NijoAppScaffold>
            """);
        Assert.That(await project1.EnumerateValidationErrorsAsync(), Is.Empty);

        // 異常系: MapToViewなし
        using var project2 = await NijoTestUtil.CreateNewProjectAsync($$"""
            <NijoAppScaffold>
              <DataStructures>
                <Query2 IsQueryable="True">
                  <Id Type="int" />
                </Query2>
                <Data2 IsStored="True">
                  <Id Type="int" IsKey="True" />
                  <Ref1 Type="ref-to:Query2" />
                </Data2>
              </DataStructures>
            </NijoAppScaffold>
            """);
        var errors = await project2.EnumerateValidationErrorsAsync();
        var allErrors = errors.SelectMany(e => e.OwnErrors.Concat(e.AttributeErrors.Values.SelectMany(v => v)));
        Assert.That(allErrors, Does.Contain("IsStored属性が指定されたデータ構造からは、IsStored属性が指定されたデータ構造、またはビューにマッピングされるデータ構造しか参照できません。"));
    }

    [Test]
    public async Task QueryableDataStructure_から_QueryableDataStructure() {
        using var project = await NijoTestUtil.CreateNewProjectAsync($$"""
            <NijoAppScaffold>
              <DataStructures>
                <Query1 IsQueryable="True">
                  <Id Type="int" />
                </Query1>
                <Query2 IsQueryable="True">
                  <Id Type="int" />
                  <Ref1 Type="ref-to:Query1" />
                </Query2>
              </DataStructures>
            </NijoAppScaffold>
            """);
        Assert.That(await project.EnumerateValidationErrorsAsync(), Is.Empty);
    }

    [Test]
    public async Task QueryableDataStructure_から_StoredDataStructure() {
        // 正常系: IsQueryable=True
        using var project1 = await NijoTestUtil.CreateNewProjectAsync($$"""
            <NijoAppScaffold>
              <DataStructures>
                <Data1 IsStored="True" IsQueryable="True">
                  <Id Type="int" IsKey="True" />
                </Data1>
                <Query1 IsQueryable="True">
                  <Id Type="int" />
                  <Ref1 Type="ref-to:Data1" />
                </Query1>
              </DataStructures>
            </NijoAppScaffold>
            """);
        Assert.That(await project1.EnumerateValidationErrorsAsync(), Is.Empty);

        // 異常系: IsQueryableなし
        using var project2 = await NijoTestUtil.CreateNewProjectAsync($$"""
            <NijoAppScaffold>
              <DataStructures>
                <Data2 IsStored="True">
                  <Id Type="int" IsKey="True" />
                </Data2>
                <Query2 IsQueryable="True">
                  <Id Type="int" />
                  <Ref1 Type="ref-to:Data2" />
                </Query2>
              </DataStructures>
            </NijoAppScaffold>
            """);
        var errors = await project2.EnumerateValidationErrorsAsync();
        var allErrors = errors.SelectMany(e => e.OwnErrors.Concat(e.AttributeErrors.Values.SelectMany(v => v)));
        Assert.That(allErrors, Does.Contain("IsQueryable属性が指定されたデータ構造からは、同じくIsQueryable属性が指定されたデータ構造しか参照できません。"));
    }

    [Test]
    public async Task Structure_から_Structure() {
        // 正常系: RefToObject指定
        using var project1 = await NijoTestUtil.CreateNewProjectAsync($$"""
            <NijoAppScaffold>
              <DataStructures>
                <Struct1>
                  <Id Type="int" />
                </Struct1>
                <Struct2>
                  <Id Type="int" />
                  <Ref1 Type="ref-to:Struct1" RefToObject="Dto" />
                  <Ref2 Type="ref-to:Struct1" RefToObject="EditDto" />
                </Struct2>
              </DataStructures>
            </NijoAppScaffold>
            """);
        Assert.That(await project1.EnumerateValidationErrorsAsync(), Is.Empty);

        // 異常系: 参照先が構造体でもRefToObjectは必須
        using var project2 = await NijoTestUtil.CreateNewProjectAsync($$"""
            <NijoAppScaffold>
              <DataStructures>
                <Struct1>
                  <Id Type="int" />
                </Struct1>
                <Struct2>
                  <Ref1 Type="ref-to:Struct1" />
                </Struct2>
              </DataStructures>
            </NijoAppScaffold>
            """);
        Assert.That(await EnumerateErrorMessagesAsync(project2), Has.Some.StartsWith("RefToObject属性を指定してください。"));
    }

    [Test]
    public async Task 構造体の子孫は参照できない() {
        using var project = await NijoTestUtil.CreateNewProjectAsync($$"""
            <NijoAppScaffold>
              <DataStructures>
                <Struct1>
                  <Child1 Type="child">
                    <Id Type="int" />
                  </Child1>
                </Struct1>
                <Struct2>
                  <Ref1 Type="ref-to:Struct1/Child1" RefToObject="Dto" />
                </Struct2>
              </DataStructures>
            </NijoAppScaffold>
            """);
        Assert.That(await EnumerateErrorMessagesAsync(project), Has.Some.StartsWith("「Struct1」の子孫の「Child1」は参照できません。"));
    }

    [Test]
    public async Task Structure_から_QueryableDataStructure() {
        // 正常系: RefToObject指定
        using var project1 = await NijoTestUtil.CreateNewProjectAsync($$"""
            <NijoAppScaffold>
              <DataStructures>
                <Query1 IsQueryable="True">
                  <Id Type="int" />
                </Query1>
                <Struct1>
                    <Ref1 Type="ref-to:Query1" RefToObject="Dto" />
                </Struct1>
              </DataStructures>
            </NijoAppScaffold>
            """);
        Assert.That(await project1.EnumerateValidationErrorsAsync(), Is.Empty);

        // 異常系: RefToObjectなし
        using var project2 = await NijoTestUtil.CreateNewProjectAsync($$"""
            <NijoAppScaffold>
              <DataStructures>
                <Query2 IsQueryable="True">
                   <Id Type="int" />
                </Query2>
                <Struct2>
                    <Ref1 Type="ref-to:Query2" />
                </Struct2>
              </DataStructures>
            </NijoAppScaffold>
            """);
        Assert.That(await EnumerateErrorMessagesAsync(project2), Has.Some.StartsWith("RefToObject属性を指定してください。"));
    }

    [Test]
    public async Task 循環参照は種類や必須かどうかに関係なくエラーになる() {
        // 必須でない参照どうしの、DBに保存するデータ構造の循環
        using var stored = await NijoTestUtil.CreateNewProjectAsync($$"""
            <NijoAppScaffold>
              <DataStructures>
                <DataA IsStored="True">
                  <Id Type="int" IsKey="True" />
                  <RefB Type="ref-to:DataB" />
                </DataA>
                <DataB IsStored="True">
                  <Id Type="int" IsKey="True" />
                  <RefA Type="ref-to:DataA" />
                </DataB>
              </DataStructures>
            </NijoAppScaffold>
            """);
        Assert.That(await EnumerateErrorMessagesAsync(stored), Has.Some.StartsWith("外部参照が循環しています（DataA -> DataB -> DataA）。"));
        Assert.That(await EnumerateErrorMessagesAsync(stored), Has.Some.StartsWith("外部参照が循環しています（DataB -> DataA -> DataB）。"));

        // DBに保存し、画面からも検索するデータ構造の循環
        using var storedQueryable = await NijoTestUtil.CreateNewProjectAsync($$"""
            <NijoAppScaffold>
              <DataStructures>
                <DataA IsStored="True" IsQueryable="True">
                  <Id Type="int" IsKey="True" />
                  <RefB Type="ref-to:DataB" />
                </DataA>
                <DataB IsStored="True" IsQueryable="True">
                  <Id Type="int" IsKey="True" />
                  <RefA Type="ref-to:DataA" />
                </DataB>
              </DataStructures>
            </NijoAppScaffold>
            """);
        Assert.That(await EnumerateErrorMessagesAsync(storedQueryable), Has.Some.StartsWith("外部参照が循環しています（DataA -> DataB -> DataA）。"));

        // 構造体の3つ以上のデータ構造にまたがる循環
        using var structure = await NijoTestUtil.CreateNewProjectAsync($$"""
            <NijoAppScaffold>
              <DataStructures>
                <StructA>
                  <RefB Type="ref-to:StructB" RefToObject="Dto" />
                </StructA>
                <StructB>
                  <RefC Type="ref-to:StructC" RefToObject="Dto" />
                </StructB>
                <StructC>
                  <RefA Type="ref-to:StructA" RefToObject="Dto" />
                </StructC>
              </DataStructures>
            </NijoAppScaffold>
            """);
        Assert.That(await EnumerateErrorMessagesAsync(structure), Has.Some.StartsWith("外部参照が循環しています（StructA -> StructB -> StructC -> StructA）。"));
    }

    [Test]
    public async Task 複雑な参照関係_StoredDataStructure() {

        // * 参照先がルートでなく子孫集約
        // * 同じ集約を複数経路でref-toしている

        using var project = await NijoTestUtil.CreateNewProjectAsync($$"""
            <NijoAppScaffold>
              <DataStructures>
                <DataA IsStored="True" IsQueryable="True">
                  <Id Type="int" IsKey="True" />
                  <ChildA Type="children">
                    <ChildId Type="int" IsKey="True" />
                    <GrandChildA Type="children">
                      <GrandChildId Type="int" IsKey="True" />
                    </GrandChildA>
                  </ChildA>
                </DataA>

                <DataB IsStored="True" IsQueryable="True">
                  <Ref1 Type="ref-to:DataA/ChildA/GrandChildA" IsKey="True" />
                  <Ref2 Type="ref-to:DataA/ChildA/GrandChildA" IsKey="True" />
                </DataB>

                <DataC IsStored="True" IsQueryable="True">
                  <RefB1 Type="ref-to:DataB" IsKey="True" />
                  <RefB2 Type="ref-to:DataB" />
                </DataC>
              </DataStructures>
            </NijoAppScaffold>
            """);
        Assert.That(await project.EnumerateValidationErrorsAsync(), Is.Empty);

        await project.GenerateCodeAsync();

        Assert.That(await project.CheckCompileAsync(), Is.True);
    }

    [Test]
    public async Task 複雑な参照関係_QueryableDataStructureとStructure() {

        // * 構造体から、画面から検索するデータ構造のルートと子孫を DTO と編集用DTOの両方で参照している
        // * 構造体から構造体を参照している
        // * コマンドの引数・戻り値に、画面から検索するデータ構造の DTO を指定している（ほかの集約からは参照されていない）

        using var project = await NijoTestUtil.CreateNewProjectAsync($$"""
            <NijoAppScaffold>
              <DataStructures>
                <QueryA IsQueryable="True" MapToView="True">
                  <Id Type="int" IsKey="True" />
                  <ChildA Type="children">
                    <ChildId Type="int" IsKey="True" />
                    <GrandChildA Type="children">
                      <GrandChildId Type="int" IsKey="True" />
                    </GrandChildA>
                  </ChildA>
                </QueryA>

                <QueryB IsQueryable="True" MapToView="True">
                  <Ref1 Type="ref-to:QueryA/ChildA/GrandChildA" IsKey="True" />
                  <Ref2 Type="ref-to:QueryA/ChildA/GrandChildA" IsKey="True" />
                </QueryB>

                <QueryC IsQueryable="True">
                  <Id Type="int" />
                  <ChildC Type="children">
                    <ChildId Type="int" />
                  </ChildC>
                </QueryC>

                <StructC>
                  <RefB1 Type="ref-to:QueryB" RefToObject="Dto" />
                  <RefB2 Type="ref-to:QueryB" RefToObject="EditDto" />
                  <RefChildA1 Type="ref-to:QueryA/ChildA" RefToObject="Dto" />
                  <RefChildA2 Type="ref-to:QueryA/ChildA" RefToObject="EditDto" />
                </StructC>

                <StructD>
                  <RefC1 Type="ref-to:StructC" RefToObject="Dto" />
                  <RefC2 Type="ref-to:StructC" RefToObject="EditDto" />
                </StructD>
              </DataStructures>
              <Commands>
                <CommandA Parameter="StructD:Dto" ReturnValue="StructD:EditDto" />
                <CommandB Parameter="QueryC:Dto" ReturnValue="QueryC:EditDto" />
                <CommandC Parameter="QueryC:SearchCondition" ReturnValue="QueryA:Dto" />
              </Commands>
            </NijoAppScaffold>
            """);
        Assert.That(await project.EnumerateValidationErrorsAsync(), Is.Empty);

        await project.GenerateCodeAsync();

        Assert.That(await project.CheckCompileAsync(), Is.True);
    }

    [Test]
    public async Task コマンドの引数と戻り値の種類は省略できず指定できるものが決まっている() {
        using var project = await NijoTestUtil.CreateNewProjectAsync($$"""
            <NijoAppScaffold>
              <DataStructures>
                <Struct1>
                  <Id Type="int" />
                </Struct1>
              </DataStructures>
              <Commands>
                <CommandA Parameter="Struct1" />
                <CommandB Parameter="Struct1:SearchCondition" />
              </Commands>
            </NijoAppScaffold>
            """);
        var errors = await project.EnumerateValidationErrorsAsync();
        Assert.That(errors.Select(e => e.XElement.Name.LocalName), Is.SupersetOf(new[] { "CommandA", "CommandB" }));
        Assert.That(await EnumerateErrorMessagesAsync(project), Has.Some.StartsWith("「Struct1」にはIsQueryable属性が指定されていないため検索条件が自動生成されず、SearchConditionは指定できません。"));
    }

    private static async Task<IEnumerable<string>> EnumerateErrorMessagesAsync(NijoTestUtil.GeneratedProjectWithTestUtil project) {
        var errors = await project.EnumerateValidationErrorsAsync();
        return errors.SelectMany(e => e.OwnErrors.Concat(e.AttributeErrors.Values.SelectMany(v => v))).ToArray();
    }
}
