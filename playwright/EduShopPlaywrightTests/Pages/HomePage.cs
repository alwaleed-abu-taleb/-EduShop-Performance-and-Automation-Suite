using System.Text.RegularExpressions;
using System.Threading.Tasks;
using EduShopPlaywrightTests.Config;
using Microsoft.Playwright;

namespace EduShopPlaywrightTests.Pages;

public class HomePage
{
    private readonly IPage _page;

    public HomePage(IPage page) => _page = page;

    public ILocator HeroHeading => _page.GetByRole(AriaRole.Heading, new() { Name = "Welcome to EduShop" });
    public ILocator SearchInput => _page.GetByPlaceholder("Search for textbooks, courses, supplies...");
    public ILocator SearchButton => _page.GetByRole(AriaRole.Button, new() { Name = "Search" });
    public ILocator ResultsCountText => _page.GetByText("products found");
    public ILocator ProductCards => _page.Locator(".card.product-card");
    public ILocator SuccessAlert => _page.Locator(".alert-success");

    public async Task GotoAsync()
    {
        await _page.GotoAsync(PlaywrightSettings.HomeRoute);
        await Assertions.Expect(ResultsCountText).ToHaveTextAsync(new Regex(@"\d+\s+products found"));
    }

    public async Task SearchAsync(string keyword)
    {
        await _page.RunAndWaitForResponseAsync(
            async () =>
            {
                await SearchInput.FillAsync(keyword);
                await SearchButton.ClickAsync();
            },
            res => res.Url.Contains("/api/product") && res.Request.Method == "GET");
    }

    public ILocator GetProductCard(string productName) =>
        ProductCards.Filter(new() { HasText = productName });

    public async Task AddProductToCartAsync(string productName)
    {
        var card = GetProductCard(productName);
        await card.GetByRole(AriaRole.Button, new() { Name = "Add" }).ClickAsync();
    }

    public async Task AddProductToWishlistAsync(string productName)
    {
        var card = GetProductCard(productName);
        await card.Locator("button.btn-outline-danger").ClickAsync();
    }
}
