using System.Text.Json;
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

    [Fact]
    public async Task ListCards_reads_every_card_in_the_results_page_snapshot()
    {
        await using var context = await NewContextAsync();
        var page = await OpenSnapshotAsync(context, "results-page.html");
        await page.EvaluateAsync(SetupTool.GetSetup().HelperCode);

        // Playwright can't build a positional record; System.Text.Json can.
        var result = await page.EvaluateAsync<JsonElement>("window.__ingest.listCards()");
        var cards = result.Deserialize<Card[]>(JsonSerializerOptions.Web);

        // Written out by hand from results-page.txt; job IDs from each card's componentkey.
        // Cards 1 and 3 to 6 are verified: their text shows "(Verified job)", their titles here don't.
        Card[] expected =
        [
            new("4501845795", "Développeur logiciel natif d'IA", "Ericsson"),
            new("4501732764", "Software Developer", "Disco AI"),
            new("4501851348", "Software Developer", "Plusgrade"),
            new("4503700314", "Développeur.euse full stack senior", "Thirdbridge"),
            new("4475451414", "Software Developer, Applications", "Nakisa"),
            new("4472989378", "Senior Software Engineer – Data & ML Platform", "GoMaterials"),
            new("4496217269", "Python Developer/Ai", "Capgemini"),
            new("4464222665", "Python Full-Stack Developer", "Genpact"),
            new("4313077674", "Python Developer", "Synechron"),
            new("4488411529", "Senior Software Engineer", "FDM Group"),
            new("4324746601", "Java Developer", "Synechron"),
            new("4502366500", "FULL-STACK DEVELOPER", "Chrome Technologies"),
            new("4485263591", "Fullstack developer, agentic specialist", "Osedea"),
            new("4496925291", "Java Full Stack Developer", "Tata Consultancy Services"),
            new("4467131961", "Software Engineer, Business Systems & Integrations (Remote)", "Frank Darling - We're Hiring!"),
            new("4487929384", "Senior Software Developer - Canada", "Clover Health"),
            new("4490912868", "Full Stack Developer", "Miebach"),
            new("4443427867", "Software Engineer", "Inspire Labs"),
            new("4486085682", "Software Developer, Platform", "Nakisa"),
            new("4444610490", "AI Augmented Developer (Full Stack - Innovation Team)", "LGI Healthcare Solutions"),
            new("4488989845", "AI Software Developer", "Stingray"),
            new("4501591167", "Software Developer", "Solen Software Group"),
            new("4479794987", "Développeur·euse IA appliquée", "LG2"),
            new("4459887414", "Senior Software Engineer, Agents", "Replicant"),
            new("4447162595", "AI Augmented Developer II (Espresso)", "LGI Healthcare Solutions"),
        ];
        Assert.Equal(expected, cards);
    }

    [Fact]
    public async Task ListCards_throws_anchor_missing_on_a_page_without_cards()
    {
        await using var context = await NewContextAsync();
        var page = await context.NewPageAsync();
        await page.SetContentAsync("<p>No jobs here</p>");
        await page.EvaluateAsync(SetupTool.GetSetup().HelperCode);

        var error = await Assert.ThrowsAsync<PlaywrightException>(
            () => page.EvaluateAsync("window.__ingest.listCards()"));

        Assert.Contains("anchor_missing: no job cards on the page", error.Message);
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
