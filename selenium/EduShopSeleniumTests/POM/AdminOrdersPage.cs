using EduShopSeleniumTests.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTests.POM;

public class AdminOrdersPage : BasePage
{
    private readonly By _allOrdersHeading = By.XPath("//app-admin-dashboard//h5[contains(.,'All Orders')]");

    public AdminOrdersPage(IWebDriver driver) : base(driver) { }

    public void WaitUntilLoaded() => WaitAndFindElement(_allOrdersHeading);

    public void UpdateOrderStatus(int orderId, string newStatus)
    {
        WaitUntilLoaded();
        var statusSelect = By.XPath(
            $"//app-admin-dashboard//tbody//tr[td[1][normalize-space(.)='{orderId}']]//select");
        SelectByText(statusSelect, newStatus);

        var statusBadge = By.XPath(
            $"//app-admin-dashboard//tbody//tr[td[1][normalize-space(.)='{orderId}']]//span[contains(@class,'order-status-')]");
        CreateWait(GlobalConstants.DefaultTimeoutSeconds).Until(d =>
        {
            var el = d.FindElements(statusBadge).FirstOrDefault(e => e.Displayed);
            return el != null && el.Text.Trim().Equals(newStatus, StringComparison.OrdinalIgnoreCase);
        });
    }
}
