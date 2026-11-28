namespace SingleDbDotnetSample.Tests;

public sealed class LiteDbParameterTests
{
    [Fact]
    public void ParameterBagsBindValuesAndIgnoreCommentsAndQuotedText()
    {
        #region Prepare documents with and without a tag

        using var directory = new TestDirectory();
        var database = CreateInventory(directory);

        #endregion

        #region Bind dictionary, BSON, anonymous, and numbered parameters

        var dictionary = new Dictionary<string, string>
        {
            ["@tag"] = "wanted"
        };
        var selected = database.Query<BsonDocument>("""
            SELECT $ FROM inventory WHERE Tag = @tag -- @not_a_parameter
            """, dictionary);
        Assert.Equal(2, Assert.Single(selected)["_id"].AsInt32);

        var updated = database.Execute("UPDATE inventory SET Name = 'literal @name' WHERE _id = @id", new
        {
            id = 2
        });
        Assert.Equal(1, updated);

        var numbered = database.Query<BsonDocument>("SELECT $ FROM inventory WHERE _id = @0", new BsonDocument
        {
            ["0"] = 2
        });
        Assert.Equal("literal @name", Assert.Single(numbered)["Name"].AsString);

        var explicitNull = database.Query<BsonDocument>("SELECT $ FROM inventory WHERE Tag = @tag", new
        {
            tag = (string?)null
        });
        Assert.Equal(1, Assert.Single(explicitNull)["_id"].AsInt32);

        #endregion
    }

    [Fact]
    public void MissingParameterFailsBeforeQueryOrUpdateAndPreservesBothRows()
    {
        #region Reproduce an omitted predicate parameter against nullable data

        using var directory = new TestDirectory();
        var database = CreateInventory(directory);

        var queryError = Assert.Throws<ArgumentException>(() =>
            database.Query<BsonDocument>("SELECT $ FROM inventory WHERE Tag = @tag"));
        Assert.Contains("@tag", queryError.Message);

        var updateError = Assert.Throws<ArgumentException>(() =>
            database.Execute("UPDATE inventory SET Name = @name WHERE Tag = @tag", new
            {
                name = "Changed",
                misspelledTag = "wanted"
            }));
        Assert.Contains("@tag", updateError.Message);

        #endregion

        #region Verify that neither document was changed

        var rows = database.Query<BsonDocument>("SELECT $ FROM inventory ORDER BY _id");
        Assert.Collection(
            rows,
            row => Assert.Equal("No tag", row["Name"].AsString),
            row => Assert.Equal("Has tag", row["Name"].AsString));

        #endregion
    }

    [Fact]
    public void ParameterAfterLineCommentIsCheckedBeforeAnUpdate()
    {
        #region Exercise LiteDB's comment handling between the marker and its name

        using var directory = new TestDirectory();
        var database = CreateInventory(directory);
        const string command = """
            UPDATE inventory SET Name = @name WHERE Tag = @-- first comment
            -- second comment
            tag
            """;

        var error = Assert.Throws<ArgumentException>(() => database.Execute(command, new
        {
            name = "Changed"
        }));
        Assert.Contains("@tag", error.Message);

        #endregion

        #region Verify the failed write left both records intact and bound input still works

        var before = database.Query<BsonDocument>("SELECT $ FROM inventory ORDER BY _id");
        Assert.Collection(
            before,
            row => Assert.Equal("No tag", row["Name"].AsString),
            row => Assert.Equal("Has tag", row["Name"].AsString));

        var updated = database.Execute(command, new
        {
            name = "Changed",
            tag = "wanted"
        });
        Assert.Equal(1, updated);

        var after = database.Query<BsonDocument>("SELECT $ FROM inventory ORDER BY _id");
        Assert.Collection(
            after,
            row => Assert.Equal("No tag", row["Name"].AsString),
            row => Assert.Equal("Changed", row["Name"].AsString));

        #endregion
    }

    private static DatabaseClient CreateInventory(TestDirectory directory)
    {
        #region Seed the LiteDB fixture

        var database = new DatabaseClient(DatabaseProvider.LiteDb, Path.Combine(directory.Path, "inventory.litedb"));
        database.InsertDocument("inventory", new BsonDocument
        {
            ["_id"] = 1,
            ["Tag"] = BsonValue.Null,
            ["Name"] = "No tag"
        });
        database.InsertDocument("inventory", new BsonDocument
        {
            ["_id"] = 2,
            ["Tag"] = "wanted",
            ["Name"] = "Has tag"
        });

        return database;

        #endregion
    }
}
