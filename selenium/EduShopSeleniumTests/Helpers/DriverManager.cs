using EduShopSeleniumTests.Helpers;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace EduShopSeleniumTests.Helpers;

public static class DriverManager
{
    private static IWebDriver? _driver;

    public static IWebDriver Driver =>
        _driver ?? throw new InvalidOperationException("WebDriver is not initialized. Ensure AssemblyInitialize ran.");

    public static void InitDriver()
    {
        if (_driver != null) return;

        var options = new ChromeOptions();
        options.AddArgument("--start-maximized");
        options.AddArgument("--window-size=1920,1080");
        options.AddArgument("--disable-notifications");
        options.AddArgument("--disable-popup-blocking");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");

        _driver = new ChromeDriver(options);
        _driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(GlobalConstants.DefaultTimeoutSeconds * 2);
    }

    public static void ResetBrowserState()
    {
        Driver.Navigate().GoToUrl(GlobalConstants.BaseUrl);
        Driver.Manage().Cookies.DeleteAllCookies();
        var js = (IJavaScriptExecutor)Driver;
        js.ExecuteScript("window.localStorage.clear(); window.sessionStorage.clear();");
        Driver.Navigate().Refresh();
    }

    public static void QuitDriver()
    {
        if (_driver == null) return;
        try
        {
            _driver.Quit();
            _driver.Dispose();
        }
        finally
        {
            _driver = null;
        }
    }
}
