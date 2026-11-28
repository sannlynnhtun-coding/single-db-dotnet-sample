namespace SingleDbDotnetSample.Storage.Records;

internal sealed class SampleTable
{
    #region Define the sample's table and column names

    private SampleTable(string name, string itemName, string valueColumn)
    {
        Name = name;
        ItemName = itemName;
        ValueColumn = valueColumn;
    }

    public static SampleTable Notes { get; } = new("notes", "note", "text");

    public static SampleTable Notebooks { get; } = new("notebooks", "notebook", "title");

    public string Name { get; }

    public string ItemName { get; }

    public string DisplayName => char.ToUpperInvariant(ItemName[0]) + ItemName[1..];

    public string ValueColumn { get; }

    #endregion
}
