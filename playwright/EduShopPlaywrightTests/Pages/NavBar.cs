using System.Threading.Tasks;
using Microsoft.Playwright;

namespace EduShopPlaywrightTests.Pages;

public class NavBar
{
    private readonly IPage _page;

    public NavBar(IPage page) => _page = page;

    public ILocator HomeLink => _page.GetByRole(AriaRole.Link, new() { Name = "Home" });
    public ILocator WishlistLink => _page.GetByRole(AriaRole.Link, new() { Name = "Wishlist" });
    public ILocator CartLink => _page.GetByRole(AriaRole.Link, new() { Name = "Cart" });
    public ILocator OrdersLink => _page.GetByRole(AriaRole.Link, new() { Name = "Orders", Exact = true });
    public ILocator AdminLink => _page.Locator("nav a[href='/admin']");
    public ILocator LoginLink => _page.GetByRole(AriaRole.Link, new() { Name = "Login" });

    public async Task GoToWishlistAsync() => await WishlistLink.ClickAsync();
    public async Task GoToCartAsync() => await CartLink.ClickAsync();
    public async Task GoToOrdersAsync() => await OrdersLink.ClickAsync();
}
