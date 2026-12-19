using System.Threading.Tasks;
using EduShopPlaywrightTests.Config;
using Microsoft.Playwright;

namespace EduShopPlaywrightTests.Pages;

public class WishlistPage
{
    private readonly IPage _page;

    public WishlistPage(IPage page) => _page = page;

    public ILocator Heading => _page.GetByRole(AriaRole.Heading, new() { Name = "My Wishlist" });
    public ILocator WishlistCards => _page.Locator(".card.product-card");

    public async Task GotoAsync() =>
        await _page.GotoAsync(PlaywrightSettings.WishlistRoute);

    public ILocator GetWishlistItem(string productName) =>
        WishlistCards.Filter(new() { HasText = productName });
}
