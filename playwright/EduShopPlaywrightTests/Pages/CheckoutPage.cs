using System.Text.RegularExpressions;
using System.Threading.Tasks;
using EduShopPlaywrightTests.Config;
using Microsoft.Playwright;

namespace EduShopPlaywrightTests.Pages;

public class CheckoutPage
{
    private readonly IPage _page;

    public CheckoutPage(IPage page) => _page = page;

    public ILocator Heading => _page.GetByRole(AriaRole.Heading, new() { Name = "Checkout" });
    public ILocator ShippingAddressInput => _page.GetByPlaceholder("Enter your full shipping address");
    public ILocator PaymentMethodSelect => _page.Locator("select[formControlName='paymentMethod']");
    public ILocator PlaceOrderButton => _page.GetByRole(AriaRole.Button, new() { Name = "Place Order" });
    public ILocator OrderSuccessHeading => _page.GetByRole(AriaRole.Heading, new() { Name = "Order Placed Successfully!" });
    public ILocator OrderConfirmationText => _page.GetByText(new Regex(@"Your order #\d+ has been placed\."));
    public ILocator ViewOrdersLink => _page.GetByRole(AriaRole.Link, new() { Name = "View Orders" });

    public async Task GotoAsync() =>
        await _page.GotoAsync(PlaywrightSettings.CheckoutRoute);

    public async Task FillAndPlaceOrderAsync(string shippingAddress, string paymentMethod)
    {
        await ShippingAddressInput.FillAsync(shippingAddress);
        await PaymentMethodSelect.SelectOptionAsync(paymentMethod);
        await PlaceOrderButton.ClickAsync();
    }

    public async Task<string> ExtractOrderNumberAsync()
    {
        var text = await OrderConfirmationText.InnerTextAsync();
        var match = Regex.Match(text, @"#(\d+)");
        return match.Success ? $"Order #{match.Groups[1].Value}" : string.Empty;
    }

    public async Task GoToOrdersAsync() =>
        await ViewOrdersLink.ClickAsync();
}
