using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using EduShopPlaywrightTests.Config;
using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EduShopPlaywrightTests.Core;

public abstract class BasePlaywrightTest : BrowserTest
{
    protected IBrowserContext Context { get; private set; } = null!;
    protected IPage Page { get; private set; } = null!;

    protected virtual bool UseCustomerAuth => false;
    protected virtual bool UseAdminAuth => false;
    protected virtual bool SavePassingTrace => false;

    [TestInitialize]
    public async Task BaseSetUpAsync()
    {
        SetDefaultExpectTimeout(PlaywrightSettings.ExpectTimeoutMs);
        Directory.CreateDirectory(PlaywrightSettings.TracesDir);

        string? storageStatePath = null;
        if (UseCustomerAuth || UseAdminAuth)
        {
            await AuthStateManager.EnsureAuthStatesAsync(Playwright, Browser);
            storageStatePath = UseAdminAuth
                ? PlaywrightSettings.AdminStatePath
                : PlaywrightSettings.CustomerStatePath;
        }

        Context = await Browser.NewContextAsync(new BrowserNewContextOptions
        {
            BaseURL = PlaywrightSettings.BaseUrl,
            StorageStatePath = storageStatePath,
            ViewportSize = new ViewportSize { Width = 1440, Height = 900 }
        });

        await Context.RouteAsync("**/*", async route =>
        {
            string url = route.Request.Url;
            if (url.Contains("images.unsplash.com") ||
                url.Contains("fonts.googleapis.com") ||
                url.Contains("fonts.gstatic.com"))
            {
                await route.AbortAsync();
            }
            else
            {
                await route.ContinueAsync();
            }
        });

        await Context.Tracing.StartAsync(new TracingStartOptions
        {
            Screenshots = true,
            Snapshots = true,
            Sources = true
        });

        Page = await Context.NewPageAsync();
        Page.SetDefaultTimeout(PlaywrightSettings.DefaultTimeoutMs);
        Page.SetDefaultNavigationTimeout(PlaywrightSettings.NavigationTimeoutMs);
    }

    [TestCleanup]
    public async Task BaseTearDownAsync()
    {
        if (Context == null)
        {
            return;
        }

        bool failed = TestContext.CurrentTestOutcome != UnitTestOutcome.Passed;
        string safeName = Regex.Replace(TestContext.TestName ?? "UnknownTest", @"[^a-zA-Z0-9_\-]", "_");
        string browser = string.IsNullOrWhiteSpace(BrowserName) ? "browser" : BrowserName;

        try
        {
            if (failed)
            {
                if (Page != null && !Page.IsClosed)
                {
                    string screenshotPath = Path.Combine(
                        PlaywrightSettings.TracesDir,
                        $"{safeName}_{browser}_FAIL.png");
                    await Page.ScreenshotAsync(new PageScreenshotOptions
                    {
                        Path = screenshotPath,
                        FullPage = true
                    });
                }

                string failTracePath = Path.Combine(
                    PlaywrightSettings.TracesDir,
                    $"{safeName}_{browser}_FAIL_trace.zip");
                await Context.Tracing.StopAsync(new TracingStopOptions
                {
                    Path = failTracePath
                });
            }
            else if (SavePassingTrace)
            {
                string passTracePath = Path.Combine(
                    PlaywrightSettings.TracesDir,
                    $"{safeName}_{browser}_PASS_trace.zip");
                await Context.Tracing.StopAsync(new TracingStopOptions
                {
                    Path = passTracePath
                });
            }
            else
            {
                await Context.Tracing.StopAsync();
            }
        }
        finally
        {
            await Context.CloseAsync();
        }
    }
}
