using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using EduShopPlaywrightTests.Config;
using Microsoft.Playwright;

namespace EduShopPlaywrightTests.Core;

public static class AuthStateManager
{
    private static readonly SemaphoreSlim Gate = new(1, 1);
    private static bool _initialized;

    public static async Task EnsureAuthStatesAsync(IPlaywright playwright, IBrowser browser)
    {
        if (_initialized &&
            File.Exists(PlaywrightSettings.CustomerStatePath) &&
            File.Exists(PlaywrightSettings.AdminStatePath))
        {
            return;
        }

        await Gate.WaitAsync();
        try
        {
            if (_initialized &&
                File.Exists(PlaywrightSettings.CustomerStatePath) &&
                File.Exists(PlaywrightSettings.AdminStatePath))
            {
                return;
            }

            Directory.CreateDirectory(PlaywrightSettings.AuthDir);

            await SaveRoleStorageStateAsync(
                playwright,
                browser,
                PlaywrightSettings.CustomerEmail,
                PlaywrightSettings.CustomerPassword,
                PlaywrightSettings.CustomerStatePath);

            await SaveRoleStorageStateAsync(
                playwright,
                browser,
                PlaywrightSettings.AdminEmail,
                PlaywrightSettings.AdminPassword,
                PlaywrightSettings.AdminStatePath);

            _initialized = true;
        }
        finally
        {
            Gate.Release();
        }
    }

    private static async Task SaveRoleStorageStateAsync(
        IPlaywright playwright,
        IBrowser browser,
        string email,
        string password,
        string targetPath)
    {
        var api = await playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
        {
            BaseURL = PlaywrightSettings.ApiBaseUrl
        });

        string rawJson;
        string accessToken;
        string refreshToken;

        try
        {
            var response = await api.PostAsync(PlaywrightSettings.ApiAuthLogin, new APIRequestContextOptions
            {
                DataObject = new { email, password }
            });

            if (response.Status != 200)
            {
                var body = await response.TextAsync();
                throw new InvalidOperationException(
                    $"AuthStateManager login failed for {email}: HTTP {response.Status} - {body}");
            }

            rawJson = await response.TextAsync();
            using var doc = JsonDocument.Parse(rawJson);
            accessToken = doc.RootElement.GetProperty("accessToken").GetString()
                          ?? throw new InvalidOperationException("Missing accessToken in login response.");
            refreshToken = doc.RootElement.GetProperty("refreshToken").GetString() ?? string.Empty;
        }
        finally
        {
            await api.DisposeAsync();
        }

        await using var context = await browser.NewContextAsync(new BrowserNewContextOptions
        {
            BaseURL = PlaywrightSettings.BaseUrl
        });

        var page = await context.NewPageAsync();
        await page.GotoAsync(PlaywrightSettings.LoginRoute, new PageGotoOptions
        {
            WaitUntil = WaitUntilState.DOMContentLoaded
        });

        await page.EvaluateAsync(
            @"([token, refresh, user]) => {
                localStorage.setItem('access_token', token);
                localStorage.setItem('refresh_token', refresh);
                localStorage.setItem('user_data', user);
            }",
            new[] { accessToken, refreshToken, rawJson });

        await context.StorageStateAsync(new BrowserContextStorageStateOptions
        {
            Path = targetPath
        });
    }

    public static async Task<string> LoginForTokenAsync(IAPIRequestContext api, string email, string password)
    {
        var response = await api.PostAsync(PlaywrightSettings.ApiAuthLogin, new APIRequestContextOptions
        {
            DataObject = new { email, password }
        });

        if (response.Status != 200)
        {
            var body = await response.TextAsync();
            throw new InvalidOperationException($"API login failed for {email}: HTTP {response.Status} - {body}");
        }

        using var doc = JsonDocument.Parse(await response.TextAsync());
        return doc.RootElement.GetProperty("accessToken").GetString()
               ?? throw new InvalidOperationException("Access token was null.");
    }
}
