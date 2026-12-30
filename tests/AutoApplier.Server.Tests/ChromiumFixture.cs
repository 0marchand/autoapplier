using Microsoft.Playwright;

[assembly: AssemblyFixture(typeof(AutoApplier.Server.Tests.ChromiumFixture))]

namespace AutoApplier.Server.Tests;

// One headless Chromium for the whole test run; each test opens its own context.
// Set up before any test runs: if that fails, every test fails with the setup's error.
public sealed class ChromiumFixture : IAsyncLifetime
{
    private IPlaywright? _playwright;

    public IBrowser Browser { get; private set; } = null!;

    public async ValueTask InitializeAsync()
    {
        // Installs the Chromium build this Playwright version expects; quick when it's already there.
        // Headless runs need only the shell, not the full browser.
        var exitCode = Microsoft.Playwright.Program.Main(["install", "--only-shell", "chromium"]);
        if (exitCode != 0) throw new InvalidOperationException($"Installing Chromium failed with exit code {exitCode}.");

        _playwright = await Playwright.CreateAsync();
        Browser = await _playwright.Chromium.LaunchAsync();
    }

    public async ValueTask DisposeAsync()
    {
        // Null when the setup failed.
        if (Browser is not null) await Browser.DisposeAsync();
        _playwright?.Dispose();
    }
}
