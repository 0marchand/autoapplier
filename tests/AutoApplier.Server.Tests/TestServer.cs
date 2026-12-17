using ModelContextProtocol.Client;

namespace AutoApplier.Server.Tests;

internal static class TestServer
{
    // Starts the built server as its own process and connects over stdio, as the desktop app does.
    public static Task<McpClient> ConnectAsync()
    {
        var serverDll = Path.Combine(AppContext.BaseDirectory, "AutoApplier.Server.dll");
        var transport = new StdioClientTransport(new StdioClientTransportOptions
        {
            Name = "AutoApplier.Server",
            Command = "dotnet",
            Arguments = [serverDll],
        });
        return McpClient.CreateAsync(transport, cancellationToken: TestContext.Current.CancellationToken);
    }
}
