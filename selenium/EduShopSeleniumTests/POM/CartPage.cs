using EduShopSeleniumTests.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTests.POM;

public class CartPage : BasePage
{
    private readonly By _pageHeader = By.CssSelector("app-cart h2.page-header");
    private readonly By _loadingSpinner = By.CssSelector("div.spinner-overlay");
    private readonly By _emptyCartHeading = By.XPath("//app-cart//h4[contains(.,'Your cart is empty')]");
    private readonly By _cartItemRows = By.CssSelector("app-cart div.border-bottom");
    private readonly By _clearCartButton = By.XPath("//app-cart//button[contains(.,'Clear Cart')]");
    private readonly By _proceedToCheckoutLink = By.CssSelector("app-cart a[href='/checkout']");
    private readonly By _orderTotalValue = By.XPath("//app-cart//div[contains(@class,'fs-5')]//span[2]");

    public CartPage(IWebDriver driver) : base(driver) { }

    public void Navigate()
    {
        Driver.Navigate().GoToUrl($"{GlobalConstants.BaseUrl}{GlobalConstants.CartRoute}");
        WaitAndFindElement(_pageHeader);
        WaitUntilInvisible(_loadingSpinner);
    }

    public bool IsCartEmpty() => IsElementVisible(_emptyCartHeading, GlobalConstants.ShortTimeoutSeconds);

    public void ClearCartIfNotEmpty()
    {
        Navigate();
        if (!IsCartEmpty() && IsElementVisible(_clearCartButton, GlobalConstants.ShortTimeoutSeconds))
        {
            WaitAndClick(_clearCartButton);
            WaitAndFindElement(_emptyCartHeading);
        }
    }

    public bool ContainsProduct(string productName)
    {
        WaitUntilInvisible(_loadingSpinner);
        return Driver.FindElements(_cartItemRows)
            .Any(r => r.Displayed && r.Text.Contains(productName, StringComparison.OrdinalIgnoreCase));
    }

    public int GetItemQuantity(string productName)
    {
        var qtyLocator = By.XPath(
            $"//app-cart//div[contains(@class,'border-bottom')][.//h6[contains(normalize-space(.),'{productName}')]]//div[contains(@class,'gap-2')]//span[contains(@class,'fw-bold')]");
        var text = WaitAndFindElement(qtyLocator).Text.Trim();
        return int.Parse(text);
    }

    public decimal GetItemSubtotal(string productName)
    {
        var subtotalLocator = By.XPath(
            $"//app-cart//div[contains(@class,'border-bottom')][.//h6[contains(normalize-space(.),'{productName}')]]//div[contains(@class,'text-end')]//div[contains(@class,'fw-bold')]");
        var text = WaitAndFindElement(subtotalLocator).Text.Trim().Replace("$", "");
        return decimal.Parse(text, System.Globalization.CultureInfo.InvariantCulture);
    }

    public decimal GetOrderTotal()
    {
        var text = WaitAndFindElement(_orderTotalValue).Text.Trim().Replace("$", "");
        return decimal.Parse(text, System.Globalization.CultureInfo.InvariantCulture);
    }

    public void IncrementQuantity(string productName)
    {
        var currentQty = GetItemQuantity(productName);
        var plusBtn = By.XPath(
            $"//app-cart//div[contains(@class,'border-bottom')][.//h6[contains(normalize-space(.),'{productName}')]]//button[normalize-space(.)='+']");
        WaitAndClick(plusBtn);
        CreateWait(GlobalConstants.DefaultTimeoutSeconds).Until(_ => GetItemQuantity(productName) == currentQty + 1);
    }

    public void DecrementQuantity(string productName)
    {
        var currentQty = GetItemQuantity(productName);
        var minusBtn = By.XPath(
            $"//app-cart//div[contains(@class,'border-bottom')][.//h6[contains(normalize-space(.),'{productName}')]]//button[normalize-space(.)='−']");
        WaitAndClick(minusBtn);
        CreateWait(GlobalConstants.DefaultTimeoutSeconds).Until(_ => GetItemQuantity(productName) == currentQty - 1);
    }

    public void ClickProceedToCheckout() => WaitAndClick(_proceedToCheckoutLink);
}
