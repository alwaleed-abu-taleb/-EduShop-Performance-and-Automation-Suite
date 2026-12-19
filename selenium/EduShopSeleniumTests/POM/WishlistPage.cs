using EduShopSeleniumTests.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTests.POM;

public class WishlistPage : BasePage
{
    private readonly By _pageHeader = By.CssSelector("app-wishlist h2.page-header");
    private readonly By _loadingSpinner = By.CssSelector("div.spinner-overlay");
    private readonly By _wishlistCards = By.CssSelector("app-wishlist div.product-card h6.card-title");

    public WishlistPage(IWebDriver driver) : base(driver) { }

    public void Navigate()
    {
        Driver.Navigate().GoToUrl($"{GlobalConstants.BaseUrl}{GlobalConstants.WishlistRoute}");
        WaitAndFindElement(_pageHeader);
        WaitUntilInvisible(_loadingSpinner);
    }

    public bool ContainsProduct(string productName)
    {
        WaitUntilInvisible(_loadingSpinner);
        return Driver.FindElements(_wishlistCards)
            .Any(e => e.Displayed && e.Text.Contains(productName, StringComparison.OrdinalIgnoreCase));
    }
}
