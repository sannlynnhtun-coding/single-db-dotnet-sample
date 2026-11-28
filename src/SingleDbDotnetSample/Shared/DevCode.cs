namespace Shared;

public static class DevCode
{
    #region Bind a command parameter

    public static void BindParameter(this DbCommand command, string name, object value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }

    #endregion
}
