using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Threading.Tasks;
using EduShopPlaywrightTests.Config;
using EduShopPlaywrightTests.Core;
using EduShopPlaywrightTests.Pages;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EduShopPlaywrightTests.Tests;

[TestClass]
[TestCategory("Hybrid")]
public class HybridTests : BasePlaywrightTest
{
    protected override bool UseCustomerAuth => true;
    protected override bool SavePassingTrace => true;

    [TestMethod]
    public async Task PW_HYB_01_CreateSearchDeleteProduct()
    {
        var api = await Playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
        {
            BaseURL = PlaywrightSettings.ApiBaseUrl
        });

        int? createdProductId = null;
        string adminToken = string.Empty;

        try
        {
            // Step 1: Create unique product via API as Admin
            adminToken = await AuthStateManager.LoginForTokenAsync(
                api,
                PlaywrightSettings.AdminEmail,
                PlaywrightSettings.AdminPassword);

            var adminHeaders = new Dictionary<string, string>
            {
                ["Authorization"] = $"Bearer {adminToken}"
            };

            string uniqueName = $"{PlaywrightSettings.HybridProductPrefix} {Guid.NewGuid().ToString("N")[..8]}";
            var createRes = await api.PostAsync(PlaywrightSettings.ApiProducts, new APIRequestContextOptions
            {
                Headers = adminHeaders,
                DataObject = new
                {
                    name = uniqueName,
                    description = PlaywrightSettings.HybridProductDescription,
                    price = PlaywrightSettings.HybridProductPrice,
                    stock = PlaywrightSettings.HybridProductStock,
                    imageUrl = string.Empty,
                    categoryId = PlaywrightSettings.HybridProductCategoryId,
                    discountPercentage = 0
                }
            });

            Assert.AreEqual(201, createRes.Status, $"Expected 201 Created from POST {PlaywrightSettings.ApiProducts}, got {createRes.Status}.");
            using var createdDoc = JsonDocument.Parse(await createRes.TextAsync());
            createdProductId = createdDoc.RootElement.GetProperty("id").GetInt32();

            // Step 2: Open UI as authenticated Customer, search product, verify exact name & price
            var homePage = new HomePage(Page);
            await homePage.GotoAsync();
            await homePage.SearchAsync(uniqueName);

            string expectedPrice = "$" + PlaywrightSettings.HybridProductPrice.ToString("F2", CultureInfo.InvariantCulture);
            var productCard = homePage.GetProductCard(uniqueName).First;
            await Expect(productCard).ToBeVisibleAsync();
            await Expect(productCard).ToContainTextAsync(uniqueName);
            await Expect(productCard).ToContainTextAsync(expectedPrice);

            // Step 3: Delete product via API as Admin & verify deleted
            var deleteRes = await api.DeleteAsync($"{PlaywrightSettings.ApiProducts}/{createdProductId.Value}", new APIRequestContextOptions
            {
                Headers = adminHeaders
            });
            Assert.AreEqual(200, deleteRes.Status, $"Expected 200 OK deleting hybrid product, got {deleteRes.Status}.");

            var verifyDeletedRes = await api.GetAsync($"{PlaywrightSettings.ApiProducts}/{createdProductId.Value}");
            Assert.AreEqual(404, verifyDeletedRes.Status, "Deleted hybrid product should return 404.");
            createdProductId = null;
        }
        finally
        {
            if (createdProductId.HasValue && !string.IsNullOrWhiteSpace(adminToken))
            {
                await api.DeleteAsync($"{PlaywrightSettings.ApiProducts}/{createdProductId.Value}", new APIRequestContextOptions
                {
                    Headers = new Dictionary<string, string>
                    {
                        ["Authorization"] = $"Bearer {adminToken}"
                    }
                });
            }

            await api.DisposeAsync();
        }
    }
}
