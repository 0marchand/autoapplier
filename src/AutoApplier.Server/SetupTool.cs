using System.ComponentModel;
using ModelContextProtocol.Server;

namespace AutoApplier.Server;

[McpServerToolType]
public static class SetupTool
{
    // The fake currentJobId makes LinkedIn render the results list without opening a real job.
    public const string StartUrl =
        "https://www.linkedin.com/jobs/search-results/?currentJobId=2084514754&keywords=Software%20Developer%2C%20on-site%20or%20hybrid%20or%20remote";

    private static readonly string HelperCode = ReadHelper();

    [McpServerTool(Name = "get_setup", ReadOnly = true, UseStructuredContent = true)]
    [Description("Returns startUrl, the LinkedIn search results page for this run, and helperCode, the JavaScript that installs the page helper window.__ingest.")]
    public static Setup GetSetup() => new(StartUrl, HelperCode);

    private static string ReadHelper()
    {
        using var stream = typeof(SetupTool).Assembly.GetManifestResourceStream("helper.js")
            ?? throw new InvalidOperationException("The embedded resource helper.js is missing.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}

public sealed record Setup(string StartUrl, string HelperCode);
