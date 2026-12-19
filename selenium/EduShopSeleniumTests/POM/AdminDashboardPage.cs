using EduShopSeleniumTests.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTests.POM;

public class AdminDashboardPage : BasePage
{
    private readonly By _dashboardHeading = By.XPath("//app-admin-dashboard//h3[contains(.,'Admin Dashboard')]");
    private readonly By _ordersTabButton = By.XPath("//nav[contains(@class,'admin-sidebar')]//button[contains(.,'Orders')]");
    private readonly By _productsTabButton = By.XPath("//nav[contains(@class,'admin-sidebar')]//button[contains(.,'Products')]");

    public AdminDashboardPage(IWebDriver driver) : base(driver) { }

    public void Navigate()
    {
        Driver.Navigate().GoToUrl($"{GlobalConstants.BaseUrl}{GlobalConstants.AdminRoute}");
    }

    public bool IsLoaded() => IsElementVisible(_dashboardHeading, GlobalConstants.ShortTimeoutSeconds);

    public void OpenOrdersTab() => WaitAndClick(_ordersTabButton);

    public void OpenProductsTab() => WaitAndClick(_productsTabButton);
}
