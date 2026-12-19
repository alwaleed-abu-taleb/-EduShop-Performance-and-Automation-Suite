using EduShopSeleniumTests.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTests.POM;

public class ProductListPage : BasePage
{
    private readonly By _categorySelect = By.XPath("//div[contains(@class,'filter-bar')]//select[1]");
    private readonly By _productCards = By.CssSelector("div.product-card");
    private readonly By _productTitles = By.CssSelector("div.product-card h6.card-title");
    private readonly By _productCategoryBadges = By.CssSelector("div.product-card span.category-badge");
    private readonly By _loadingSpinner = By.CssSelector("div.spinner-overlay");
    private readonly By _productsFoundCounter = By.XPath("//div[contains(@class,'filter-bar')]//*[contains(text(),'products found')]");

    public ProductListPage(IWebDriver driver) : base(driver) { }

    public void WaitForProductsLoaded()
    {
        WaitUntilInvisible(_loadingSpinner);
        WaitAndFindElement(_productsFoundCounter);
    }

    public void FilterByCategory(string categoryName)
    {
        CreateWait(GlobalConstants.DefaultTimeoutSeconds).Until(d =>
        {
            var sel = d.FindElements(_categorySelect).FirstOrDefault(e => e.Displayed);
            if (sel == null) return false;
            return sel.FindElements(By.TagName("option")).Count > 1;
        });
        SelectByValue(_categorySelect, categoryName);
        WaitUntilInvisible(_loadingSpinner);
    }

    public IReadOnlyList<string> GetDisplayedProductNames()
    {
        WaitUntilInvisible(_loadingSpinner);
        return Driver.FindElements(_productTitles)
            .Where(e => e.Displayed)
            .Select(e => e.Text.Trim())
            .ToList();
    }

    public IReadOnlyList<string> GetDisplayedCategoryBadges()
    {
        WaitUntilInvisible(_loadingSpinner);
        return Driver.FindElements(_productCategoryBadges)
            .Where(e => e.Displayed)
            .Select(e => e.Text.Trim())
            .ToList();
    }

    public int GetDisplayedProductCount()
    {
        WaitUntilInvisible(_loadingSpinner);
        return Driver.FindElements(_productCards).Count(e => e.Displayed);
    }

    public void OpenProductByName(string productName)
    {
        var viewButton = By.XPath(
            $"//div[contains(@class,'product-card')][.//h6[contains(@class,'card-title') and contains(normalize-space(.),'{productName}')]]//a[contains(@class,'btn-outline-primary')]");
        WaitAndClick(viewButton);
    }

    public void OpenFirstProduct()
    {
        var firstViewButton = By.XPath("(//div[contains(@class,'product-card')]//a[contains(@class,'btn-outline-primary')])[1]");
        WaitAndClick(firstViewButton);
    }
}
