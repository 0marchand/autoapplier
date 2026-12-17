using ModelContextProtocol.Client;

namespace AutoApplier.Server.Tests;

internal static class TestServer
{
    public static readonly string ServerDll = Path.Combine(AppContext.BaseDirectory, "AutoApplier.Server.dll");

    // A fresh database file under bin, so tests never share rows. Nothing deletes them: dotnet clean does.
    public static string NewDatabasePath()
    {
        var folder = Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "databases"));
        return Path.Combine(folder.FullName, $"{Guid.NewGuid()}.db");
    }

    // Starts the built server as its own process and connects over stdio, as the desktop app does.
    public static Task<McpClient> ConnectAsync(string? databasePath = null)
    {
        var transport = new StdioClientTransport(new StdioClientTransportOptions
        {
            Name = "AutoApplier.Server",
            Command = "dotnet",
            Arguments = [ServerDll, "--DatabasePath", databasePath ?? NewDatabasePath()],
        });
        return McpClient.CreateAsync(transport, cancellationToken: TestContext.Current.CancellationToken);
    }
}
