using Microsoft.Playwright;

[assembly: AssemblyFixture(typeof(AutoApplier.Server.Tests.ChromiumFixture))]

namespace AutoApplier.Server.Tests;

// One headless Chromium for the whole test run; each test opens its own context.
public sealed class ChromiumFixture : IAsyncLifetime
{
    private IPlaywright? _playwright;

    public IBrowser Browser { get; private set; } = null!;

    public async ValueTask InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        Browser = await _playwright.Chromium.LaunchAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await Browser.DisposeAsync();
        _playwright?.Dispose();
    }
}
