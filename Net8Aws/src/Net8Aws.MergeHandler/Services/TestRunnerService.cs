using System.Diagnostics;

namespace Net8Aws.MergeHandler.Services;

public class TestRunnerService
{
    public async Task<bool> RunTestsAsync(string branch)
    {
        var psi = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = "test src/Net8Aws.Tests -c Release --logger \"trx\" --collect:\"XPlat Code Coverage\"",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };

        using var proc = new Process { StartInfo = psi };
        proc.Start();
        await proc.WaitForExitAsync();

        return proc.ExitCode == 0;
    }
}