using Microsoft.Playwright;

namespace AutoApplier.Server.Tests;

public class SnapshotTests(ChromiumFixture chromium)
{
    private static readonly string Snapshots = Path.Combine(AppContext.BaseDirectory, "Snapshots");

    [Fact]
    public async Task Helper_installs_in_the_results_page_snapshot()
    {
        await using var context = await NewContextAsync();
        var page = await OpenSnapshotAsync(context, "results-page.html");

        await page.EvaluateAsync(SetupTool.GetSetup().HelperCode);

        Assert.Equal("object", await page.EvaluateAsync<string>("typeof window.__ingest"));
    }

    [Fact]
    public async Task Results_page_snapshot_renders_the_text_captured_live()
    {
        await using var context = await NewContextAsync();
        var page = await OpenSnapshotAsync(context, "results-page.html");

        var text = await page.EvaluateAsync<string>("document.body.innerText");

        Assert.Equal(await ReadSnapshotAsync("results-page.txt"), text);
    }

    // LinkedIn's own scripts stay off; code we evaluate still runs.
    // The window is set explicitly: LinkedIn's layout changes below about 576 pixels wide.
    private Task<IBrowserContext> NewContextAsync() =>
        chromium.Browser.NewContextAsync(new()
        {
            JavaScriptEnabled = false,
            ViewportSize = new() { Width = 1280, Height = 720 },
        });

    // Serves the snapshot at the start URL, and LinkedIn's stylesheets from the snapshot folder.
    // Every other request is aborted, so nothing reaches the network.
    private static async Task<IPage> OpenSnapshotAsync(IBrowserContext context, string file)
    {
        // outerHTML leaves out the doctype; without it the page would render in quirks mode.
        var html = "<!DOCTYPE html>" + await ReadSnapshotAsync(file);
        await context.RouteAsync("**/*", route =>
        {
            if (route.Request.Url == SetupTool.StartUrl)
                return route.FulfillAsync(new() { ContentType = "text/html; charset=utf-8", Body = html });

            var url = new Uri(route.Request.Url);
            var stylesheet = Path.Combine(Snapshots, Path.GetFileName(url.AbsolutePath));
            if (url.Host == "static.licdn.com" && stylesheet.EndsWith(".css") && File.Exists(stylesheet))
                return route.FulfillAsync(new() { ContentType = "text/css", Path = stylesheet });

            return route.AbortAsync();
        });

        var page = await context.NewPageAsync();
        await page.GotoAsync(SetupTool.StartUrl);
        return page;
    }

    private static Task<string> ReadSnapshotAsync(string file) =>
        File.ReadAllTextAsync(Path.Combine(Snapshots, file), TestContext.Current.CancellationToken);
}
