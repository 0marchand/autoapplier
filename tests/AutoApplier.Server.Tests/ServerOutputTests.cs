using System.Diagnostics;
using System.Text;

namespace AutoApplier.Server.Tests;

public class ServerOutputTests
{
    [Fact]
    public void Server_writes_logs_to_stderr_and_nothing_to_stdout()
    {
        var serverDll = Path.Combine(AppContext.BaseDirectory, "AutoApplier.Server.dll");
        var stdout = new StringBuilder();
        var started = new ManualResetEventSlim();

        using var server = new Process
        {
            StartInfo = new ProcessStartInfo("dotnet", $"\"{serverDll}\"")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
            },
        };
        server.OutputDataReceived += (_, e) => { if (e.Data is not null) lock (stdout) stdout.AppendLine(e.Data); };
        server.ErrorDataReceived += (_, e) => { if (e.Data?.Contains("Application started") == true) started.Set(); };

        server.Start();
        server.BeginOutputReadLine();
        server.BeginErrorReadLine();

        var sawStartupLog = started.Wait(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
        server.Kill(entireProcessTree: true);
        server.WaitForExit();

        Assert.True(sawStartupLog, "The host's startup log never appeared on stderr.");
        Assert.Equal("deliberately broken", stdout.ToString());
    }
}
