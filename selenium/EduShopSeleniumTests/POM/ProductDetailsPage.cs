using EduShopSeleniumTests.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTests.POM;

public class ProductDetailsPage : BasePage
{
    private readonly By _productTitle = By.CssSelector("app-product-detail h2");
    private readonly By _quantityInput = By.CssSelector("app-product-detail input[type='number']");
    private readonly By _addToCartButton = By.XPath("//button[contains(@class,'btn-primary') and contains(.,'Add to Cart')]");
    private readonly By _wishlistButton = By.XPath("//button[contains(@class,'btn-outline-danger') and contains(.,'Wishlist')]");
    private readonly By _successAlert = By.CssSelector("app-product-detail div.alert.alert-success");
    private readonly By _loadingSpinner = By.CssSelector("div.spinner-overlay");

    public ProductDetailsPage(IWebDriver driver) : base(driver) { }

    public string GetProductTitle()
    {
        WaitUntilInvisible(_loadingSpinner);
        return WaitAndFindElement(_productTitle).Text.Trim();
    }

    public void SetQuantity(int quantity)
    {
        WaitAndType(_quantityInput, quantity.ToString());
    }

    public void ClickAddToCart()
    {
        WaitAndClick(_addToCartButton);
        WaitAndFindElement(_successAlert);
    }

    public void ClickAddToWishlist()
    {
        WaitAndClick(_wishlistButton);
        WaitAndFindElement(_successAlert);
    }

    public string GetSuccessMessage()
    {
        return IsElementVisible(_successAlert, GlobalConstants.ShortTimeoutSeconds)
            ? WaitAndFindElement(_successAlert).Text.Trim()
            : string.Empty;
    }
}
