using System.Text.Encodings.Web;
using System.Text.Json;
using AutoApplier.Server;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol;

var builder = Host.CreateApplicationBuilder(args);

// Standard output carries the MCP protocol: send every log level to stderr.
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

// The default encoder escapes characters such as & for HTML safety (as \u0026). Tool output goes to
// an agent that copies text exactly, never into HTML, so it must carry the characters as they are.
var toolJson = new JsonSerializerOptions(McpJsonUtilities.DefaultOptions)
{
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
};

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools([typeof(SetupTool), typeof(RegisterCardsTool)], toolJson);

await builder.Build().RunAsync();
