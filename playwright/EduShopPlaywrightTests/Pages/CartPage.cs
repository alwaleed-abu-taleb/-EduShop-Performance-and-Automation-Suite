using System.Threading.Tasks;
using EduShopPlaywrightTests.Config;
using Microsoft.Playwright;

namespace EduShopPlaywrightTests.Pages;

public class CartPage
{
    private readonly IPage _page;

    public CartPage(IPage page) => _page = page;

    public ILocator Heading => _page.GetByRole(AriaRole.Heading, new() { Name = "Shopping Cart" });
    public ILocator ProceedToCheckoutLink => _page.GetByRole(AriaRole.Link, new() { Name = "Proceed to Checkout" });
    public ILocator EmptyCartHeading => _page.GetByRole(AriaRole.Heading, new() { Name = "Your cart is empty" });

    public async Task GotoAsync() =>
        await _page.GotoAsync(PlaywrightSettings.CartRoute);

    public ILocator GetCartItemText(string productName) =>
        _page.GetByRole(AriaRole.Heading, new() { Name = productName });

    public async Task ProceedToCheckoutAsync() =>
        await ProceedToCheckoutLink.ClickAsync();
}
