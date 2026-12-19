using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using EduShopPlaywrightTests.Config;
using EduShopPlaywrightTests.Core;
using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EduShopPlaywrightTests.Tests;

[TestClass]
[TestCategory("API")]
public class ApiTests : PlaywrightTest
{
    private IAPIRequestContext _api = null!;

    [TestInitialize]
    public async Task SetUpApiAsync()
    {
        _api = await Playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
        {
            BaseURL = PlaywrightSettings.ApiBaseUrl
        });
    }

    [TestCleanup]
    public async Task TearDownApiAsync()
    {
        if (_api != null)
        {
            await _api.DisposeAsync();
        }
    }

    [TestMethod]
    public async Task PW_API_01_LoginValidAndInvalid()
    {
        // Valid login -> 200 with non-empty accessToken
        var validRes = await _api.PostAsync(PlaywrightSettings.ApiAuthLogin, new APIRequestContextOptions
        {
            DataObject = new
            {
                email = PlaywrightSettings.CustomerEmail,
                password = PlaywrightSettings.CustomerPassword
            }
        });

        Assert.AreEqual(200, validRes.Status, $"Expected 200 OK for valid login, got {validRes.Status}.");
        using var validDoc = JsonDocument.Parse(await validRes.TextAsync());
        string? token = validDoc.RootElement.GetProperty("accessToken").GetString();
        Assert.IsFalse(string.IsNullOrWhiteSpace(token), "Access token must be non-empty.");

        // Invalid password -> 401
        var invalidRes = await _api.PostAsync(PlaywrightSettings.ApiAuthLogin, new APIRequestContextOptions
        {
            DataObject = new
            {
                email = PlaywrightSettings.CustomerEmail,
                password = "WrongPassword999!"
            }
        });

        Assert.AreEqual(401, invalidRes.Status, $"Expected 401 Unauthorized for wrong password, got {invalidRes.Status}.");
    }

    [TestMethod]
    public async Task PW_API_02_GetProductList()
    {
        var response = await _api.GetAsync(PlaywrightSettings.ApiProducts);
        Assert.AreEqual(200, response.Status, $"Expected 200 OK from GET {PlaywrightSettings.ApiProducts}.");

        using var doc = JsonDocument.Parse(await response.TextAsync());
        var items = doc.RootElement.GetProperty("items");
        Assert.IsTrue(items.GetArrayLength() > 0, "Product list must not be empty.");

        foreach (var item in items.EnumerateArray())
        {
            string? name = item.GetProperty("name").GetString();
            decimal price = item.GetProperty("price").GetDecimal();
            Assert.IsFalse(string.IsNullOrWhiteSpace(name), "Every product must have a non-empty name.");
            Assert.IsTrue(price > 0m, $"Product '{name}' must have price > 0, got {price}.");
        }
    }

    [TestMethod]
    public async Task PW_API_03_AdminEndpointAuthorization()
    {
        // No token -> 401
        var unauthRes = await _api.GetAsync(PlaywrightSettings.ApiAdminDashboard);
        Assert.AreEqual(401, unauthRes.Status, $"Expected 401 without token, got {unauthRes.Status}.");

        // Customer token -> 403
        string customerToken = await AuthStateManager.LoginForTokenAsync(
            _api,
            PlaywrightSettings.CustomerEmail,
            PlaywrightSettings.CustomerPassword);

        var forbiddenRes = await _api.GetAsync(PlaywrightSettings.ApiAdminDashboard, new APIRequestContextOptions
        {
            Headers = new Dictionary<string, string>
            {
                ["Authorization"] = $"Bearer {customerToken}"
            }
        });

        Assert.AreEqual(403, forbiddenRes.Status, $"Expected 403 Forbidden for customer role, got {forbiddenRes.Status}.");
    }

    [TestMethod]
    public async Task PW_API_04_CartLifecycle()
    {
        // Register an isolated customer so cart lifecycle never collides during parallel runs
        string uniqueEmail = $"pw_cart_{Guid.NewGuid():N}@test.com";
        var regRes = await _api.PostAsync(PlaywrightSettings.ApiAuthRegister, new APIRequestContextOptions
        {
            DataObject = new
            {
                email = uniqueEmail,
                password = PlaywrightSettings.CustomerPassword,
                confirmPassword = PlaywrightSettings.CustomerPassword,
                firstName = "Playwright",
                lastName = "ApiCart"
            }
        });
        Assert.AreEqual(200, regRes.Status, $"Failed to register isolated API test user: {regRes.Status}.");

        using var regDoc = JsonDocument.Parse(await regRes.TextAsync());
        string token = regDoc.RootElement.GetProperty("accessToken").GetString()!;
        var authHeaders = new Dictionary<string, string> { ["Authorization"] = $"Bearer {token}" };

        // Pick first available product ID
        var prodRes = await _api.GetAsync(PlaywrightSettings.ApiProducts);
        using var prodDoc = JsonDocument.Parse(await prodRes.TextAsync());
        int productId = prodDoc.RootElement.GetProperty("items")[0].GetProperty("id").GetInt32();

        // 1. Add item (quantity = 2)
        var addRes = await _api.PostAsync(PlaywrightSettings.ApiCartItems, new APIRequestContextOptions
        {
            Headers = authHeaders,
            DataObject = new { productId, quantity = 2 }
        });
        Assert.AreEqual(200, addRes.Status, $"Expected 200 adding item to cart, got {addRes.Status}.");

        // 2. Read cart and verify item + quantity
        var getRes = await _api.GetAsync(PlaywrightSettings.ApiCart, new APIRequestContextOptions
        {
            Headers = authHeaders
        });
        Assert.AreEqual(200, getRes.Status, $"Expected 200 reading cart, got {getRes.Status}.");

        using var cartDoc = JsonDocument.Parse(await getRes.TextAsync());
        var cartItems = cartDoc.RootElement.GetProperty("items");
        Assert.AreEqual(1, cartItems.GetArrayLength(), "Cart should contain 1 line item.");
        int cartItemId = cartItems[0].GetProperty("id").GetInt32();
        Assert.AreEqual(productId, cartItems[0].GetProperty("productId").GetInt32());
        Assert.AreEqual(2, cartItems[0].GetProperty("quantity").GetInt32());

        // 3. Remove item and verify removed
        var delRes = await _api.DeleteAsync($"{PlaywrightSettings.ApiCartItems}/{cartItemId}", new APIRequestContextOptions
        {
            Headers = authHeaders
        });
        Assert.AreEqual(200, delRes.Status, $"Expected 200 removing cart item, got {delRes.Status}.");

        var verifyRes = await _api.GetAsync(PlaywrightSettings.ApiCart, new APIRequestContextOptions
        {
            Headers = authHeaders
        });
        using var afterDoc = JsonDocument.Parse(await verifyRes.TextAsync());
        Assert.AreEqual(0, afterDoc.RootElement.GetProperty("items").GetArrayLength(), "Cart should be empty after item removal.");
    }

    [TestMethod]
    public async Task PW_API_05_CartInvalidQuantities()
    {
        string customerToken = await AuthStateManager.LoginForTokenAsync(
            _api,
            PlaywrightSettings.CustomerEmail,
            PlaywrightSettings.CustomerPassword);

        var authHeaders = new Dictionary<string, string>
        {
            ["Authorization"] = $"Bearer {customerToken}"
        };

        var prodRes = await _api.GetAsync(PlaywrightSettings.ApiProducts);
        using var prodDoc = JsonDocument.Parse(await prodRes.TextAsync());
        int productId = prodDoc.RootElement.GetProperty("items")[0].GetProperty("id").GetInt32();

        int[] invalidQuantities = { 0, -5 };
        foreach (int qty in invalidQuantities)
        {
            var res = await _api.PostAsync(PlaywrightSettings.ApiCartItems, new APIRequestContextOptions
            {
                Headers = authHeaders,
                DataObject = new { productId, quantity = qty }
            });

            string body = await res.TextAsync();
            Assert.AreEqual(400, res.Status, $"Expected 400 Bad Request for quantity={qty}, got {res.Status}. Body: {body}");
            Assert.IsFalse(string.IsNullOrWhiteSpace(body), $"Expected clear validation error message for quantity={qty}.");
        }
    }
}
