using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace AutoApplier.Server.Tests;

public class GetSetupTests
{
    [Fact]
    public async Task Server_lists_exactly_one_tool_get_setup()
    {
        await using var client = await ConnectAsync();

        var tools = await client.ListToolsAsync(cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(["get_setup"], tools.Select(t => t.Name));
    }

    [Fact]
    public async Task Get_setup_returns_the_start_url_constant()
    {
        var setup = await CallGetSetupAsync();

        Assert.Equal(SetupTool.StartUrl, setup.GetProperty("startUrl").GetString());
    }

    [Fact]
    public async Task Get_setup_text_carries_the_start_url_without_escaped_ampersands()
    {
        await using var client = await ConnectAsync();

        var result = await client.CallToolAsync("get_setup", cancellationToken: TestContext.Current.CancellationToken);

        // The agent reads this text; it must copy the URL, not decode & back into &.
        var text = Assert.Single(result.Content.OfType<TextContentBlock>()).Text;
        Assert.Contains(SetupTool.StartUrl, text);
    }

    [Fact]
    public async Task Get_setup_returns_helper_code_that_defines_window_ingest()
    {
        var setup = await CallGetSetupAsync();

        Assert.Contains("window.__ingest", setup.GetProperty("helperCode").GetString());
    }

    private static async Task<JsonElement> CallGetSetupAsync()
    {
        await using var client = await ConnectAsync();

        var result = await client.CallToolAsync("get_setup", cancellationToken: TestContext.Current.CancellationToken);

        Assert.NotEqual(true, result.IsError);
        Assert.NotNull(result.StructuredContent);
        return result.StructuredContent.Value;
    }

    private static Task<McpClient> ConnectAsync()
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
