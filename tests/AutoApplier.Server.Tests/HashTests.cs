using System.Text.Json;

namespace AutoApplier.Server.Tests;

public class HashTests(ChromiumFixture chromium)
{
    // Both tests read the same file, so the two implementations can't drift apart.
    public static TheoryData<string, string> Cases()
    {
        var json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "hash-cases.json"));
        var data = new TheoryData<string, string>();
        foreach (var hashCase in JsonSerializer.Deserialize<HashCase[]>(json, JsonSerializerOptions.Web)!)
            data.Add(hashCase.Input, hashCase.Expected);
        return data;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Server_hash_matches_the_shared_cases(string input, string expected) =>
        Assert.Equal(expected, TextHash.Compute(input));

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task Helper_hash_matches_the_shared_cases(string input, string expected)
    {
        await using var context = await chromium.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.EvaluateAsync(SetupTool.GetSetup().HelperCode);

        Assert.Equal(expected, await page.EvaluateAsync<string>("text => window.__ingest.hash(text)", input));
    }

    private sealed record HashCase(string Input, string Expected);
}
