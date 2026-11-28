namespace SingleDbDotnetSample.Tests;

internal static class SampleCli
{
    public static async Task<string> Run(TestDirectory directory, string provider, params string[] arguments)
    {
        #region Launch the real CLI against the isolated database directory

        var testFiles = Path.Combine(AppContext.BaseDirectory, "SingleDbDotnetSample.Tests");
        var start = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = directory.Path,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        start.ArgumentList.Add("exec");
        start.ArgumentList.Add("--runtimeconfig");
        start.ArgumentList.Add(testFiles + ".runtimeconfig.json");
        start.ArgumentList.Add("--depsfile");
        start.ArgumentList.Add(testFiles + ".deps.json");
        start.ArgumentList.Add(typeof(DatabaseClient).Assembly.Location);
        start.ArgumentList.Add(provider);
        foreach (var argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }

        using var process = new Process
        {
            StartInfo = start
        };
        Assert.True(process.Start());

        #endregion

        #region Capture the output and check the command succeeded

        var outputTask = process.StandardOutput.ReadToEndAsync();
        var errorTask = process.StandardError.ReadToEndAsync();

        await process.WaitForExitAsync();

        var output = await outputTask;
        var error = await errorTask;
        Assert.True(process.ExitCode == 0, $"CLI exit code {process.ExitCode}. {error}");

        return output.TrimEnd();

        #endregion
    }
}
