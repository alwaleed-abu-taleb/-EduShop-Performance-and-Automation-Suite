using System.Threading.Tasks;
using EduShopPlaywrightTests.Config;
using Microsoft.Playwright;

namespace EduShopPlaywrightTests.Pages;

public class AdminDashboardPage
{
    private readonly IPage _page;

    public AdminDashboardPage(IPage page) => _page = page;

    public ILocator Heading => _page.GetByRole(AriaRole.Heading, new() { Name = "Admin Dashboard" });

    public async Task GotoAsync() =>
        await _page.GotoAsync(PlaywrightSettings.AdminRoute);
}
