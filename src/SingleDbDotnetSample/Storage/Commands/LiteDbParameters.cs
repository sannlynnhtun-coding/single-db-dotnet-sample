namespace SingleDbDotnetSample.Storage.Commands;

internal static partial class LiteDbParameters
{
    public static BsonDocument Bind(string command, object? parameters, BsonMapper mapper)
    {
        #region Bind and validate parameters before executing the command

        var values = ToDocument(parameters, mapper);
        foreach (Match token in ParameterTokens().Matches(command))
        {
            var name = token.Groups["name"];
            if (name.Success && !values.ContainsKey(name.Value))
            {
                throw new ArgumentException($"Missing LiteDB parameter '@{name.Value}'.", nameof(parameters));
            }
        }

        return values;

        #endregion
    }

    private static BsonDocument ToDocument(object? parameters, BsonMapper mapper)
    {
        #region Accept a BSON document, named entries, or public properties

        var values = new BsonDocument();
        switch (parameters)
        {
            case null:
                return values;

            case BsonDocument document:
                return document;

            case IEnumerable<KeyValuePair<string, object?>> entries:
                foreach (var (name, value) in entries)
                {
                    values[name.TrimStart('@')] = Serialize(value, mapper);
                }

                return values;

            case IDictionary dictionary:
                foreach (DictionaryEntry entry in dictionary)
                {
                    if (entry.Key is not string name)
                    {
                        throw new ArgumentException("LiteDB parameter keys must be strings.", nameof(parameters));
                    }

                    values[name.TrimStart('@')] = Serialize(entry.Value, mapper);
                }

                return values;

            default:
                foreach (var property in parameters.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
                {
                    if (property.GetMethod?.IsPublic == true && property.GetIndexParameters().Length == 0)
                    {
                        values[property.Name] = Serialize(property.GetValue(parameters), mapper);
                    }
                }

                return values;
        }

        #endregion
    }

    #region Serialize values and find named tokens outside strings and comments

    private static BsonValue Serialize(object? value, BsonMapper mapper) =>
        value is null or DBNull ? BsonValue.Null : mapper.Serialize(value.GetType(), value);

    // LiteDB skips line comments while looking for a parameter name after @.
    [GeneratedRegex("""--[^\n]*|'(?:\\[\s\S]|[^'\\])*'|"(?:\\[\s\S]|[^"\\])*"|@(?:--[^\n]*\n)*(?<name>(?:[\p{L}_]|\$(?=[\p{L}_$]))[\p{L}\p{Nd}_$]*|[0-9]+)""")]
    private static partial Regex ParameterTokens();

    #endregion
}
