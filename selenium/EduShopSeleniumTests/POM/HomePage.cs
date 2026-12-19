using EduShopSeleniumTests.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTests.POM;

public class HomePage : BasePage
{
    private readonly By _heroTitle = By.CssSelector("h1.hero-title");
    private readonly By _searchInput = By.CssSelector("div.hero-search input[type='text']");
    private readonly By _searchButton = By.XPath("//div[contains(@class,'hero-search')]//button[contains(.,'Search')]");
    private readonly By _loadingSpinner = By.CssSelector("div.spinner-overlay");

    public HomePage(IWebDriver driver) : base(driver) { }

    public void Navigate()
    {
        Driver.Navigate().GoToUrl($"{GlobalConstants.BaseUrl}{GlobalConstants.HomeRoute}");
        WaitAndFindElement(_heroTitle);
        WaitUntilInvisible(_loadingSpinner);
    }

    public bool IsLoaded() => IsElementVisible(_heroTitle, GlobalConstants.ShortTimeoutSeconds);

    public void SearchFor(string keyword)
    {
        WaitAndType(_searchInput, keyword);
        WaitAndClick(_searchButton);
        WaitUntilInvisible(_loadingSpinner);
    }
}
