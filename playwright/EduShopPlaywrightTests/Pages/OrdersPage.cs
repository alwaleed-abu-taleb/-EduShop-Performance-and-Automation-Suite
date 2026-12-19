using System.Threading.Tasks;
using EduShopPlaywrightTests.Config;
using Microsoft.Playwright;

namespace EduShopPlaywrightTests.Pages;

public class OrdersPage
{
    private readonly IPage _page;

    public OrdersPage(IPage page) => _page = page;

    public ILocator Heading => _page.GetByRole(AriaRole.Heading, new() { Name = "My Orders" });
    public ILocator OrderCards => _page.Locator(".order-card");

    public async Task GotoAsync() =>
        await _page.GotoAsync(PlaywrightSettings.OrdersRoute);

    public ILocator GetOrderCard(string orderNumberText) =>
        OrderCards.Filter(new() { HasText = orderNumberText });
}
