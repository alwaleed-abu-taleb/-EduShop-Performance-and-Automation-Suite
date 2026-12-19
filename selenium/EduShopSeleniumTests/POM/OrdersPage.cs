using EduShopSeleniumTests.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTests.POM;

public class OrdersPage : BasePage
{
    private readonly By _pageHeader = By.CssSelector("app-orders h2.page-header");
    private readonly By _loadingSpinner = By.CssSelector("div.spinner-overlay");

    public OrdersPage(IWebDriver driver) : base(driver) { }

    public void Navigate()
    {
        Driver.Navigate().GoToUrl($"{GlobalConstants.BaseUrl}{GlobalConstants.OrdersRoute}");
        WaitAndFindElement(_pageHeader);
        WaitUntilInvisible(_loadingSpinner);
    }

    public bool HasOrder(int orderId)
    {
        var orderHeader = By.XPath($"//app-orders//div[contains(@class,'order-card')]//strong[contains(.,'Order #{orderId}')]");
        return IsElementVisible(orderHeader, GlobalConstants.DefaultTimeoutSeconds);
    }

    public string GetOrderStatus(int orderId)
    {
        var statusBadge = By.XPath(
            $"//app-orders//div[contains(@class,'order-card')][.//strong[contains(.,'Order #{orderId}')]]//span[contains(@class,'order-status-')]");
        return WaitAndFindElement(statusBadge).Text.Trim();
    }
}
