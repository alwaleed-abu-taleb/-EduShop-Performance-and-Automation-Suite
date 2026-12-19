using EduShopSeleniumTests.Helpers;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace EduShopSeleniumTests.Helpers;

public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected BasePage(IWebDriver driver)
    {
        Driver = driver;
        Wait = CreateWait(GlobalConstants.DefaultTimeoutSeconds);
    }

    protected WebDriverWait CreateWait(int timeoutSeconds)
    {
        var wait = new WebDriverWait(new SystemClock(), Driver, TimeSpan.FromSeconds(timeoutSeconds),
            TimeSpan.FromMilliseconds(GlobalConstants.PollingIntervalMs));
        wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException),
            typeof(ElementClickInterceptedException));
        return wait;
    }

    protected IWebElement WaitAndFindElement(By locator, int timeoutSeconds = GlobalConstants.DefaultTimeoutSeconds)
    {
        return CreateWait(timeoutSeconds).Until(d =>
        {
            var elements = d.FindElements(locator);
            var visible = elements.FirstOrDefault(e => e.Displayed);
            return visible;
        }) ?? throw new WebDriverTimeoutException($"Element not visible: {locator}");
    }

    protected IWebElement WaitForElementPresent(By locator, int timeoutSeconds = GlobalConstants.DefaultTimeoutSeconds)
    {
        return CreateWait(timeoutSeconds).Until(d =>
        {
            var elements = d.FindElements(locator);
            return elements.Count > 0 ? elements[0] : null;
        }) ?? throw new WebDriverTimeoutException($"Element not present: {locator}");
    }

    protected void WaitAndClick(By locator, int timeoutSeconds = GlobalConstants.DefaultTimeoutSeconds)
    {
        CreateWait(timeoutSeconds).Until(d =>
        {
            var el = d.FindElements(locator).FirstOrDefault(e => e.Displayed && e.Enabled);
            if (el == null) return false;
            try
            {
                ((IJavaScriptExecutor)d).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", el);
                el.Click();
                return true;
            }
            catch (ElementClickInterceptedException)
            {
                return false;
            }
            catch (StaleElementReferenceException)
            {
                return false;
            }
        });
    }

    protected void WaitAndType(By locator, string text, int timeoutSeconds = GlobalConstants.DefaultTimeoutSeconds)
    {
        var el = WaitAndFindElement(locator, timeoutSeconds);
        el.Clear();
        if (!string.IsNullOrEmpty(text))
        {
            el.SendKeys(text);
        }
    }

    protected void WaitUntilInvisible(By locator, int timeoutSeconds = GlobalConstants.DefaultTimeoutSeconds)
    {
        CreateWait(timeoutSeconds).Until(d =>
        {
            var elements = d.FindElements(locator);
            return elements.Count == 0 || elements.All(e => !e.Displayed);
        });
    }

    protected bool IsElementVisible(By locator, int timeoutSeconds = GlobalConstants.ShortTimeoutSeconds)
    {
        try
        {
            WaitAndFindElement(locator, timeoutSeconds);
            return true;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    protected void SelectByValue(By locator, string value)
    {
        var el = WaitAndFindElement(locator);
        var select = new SelectElement(el);
        select.SelectByValue(value);
    }

    protected void SelectByText(By locator, string text)
    {
        var el = WaitAndFindElement(locator);
        var select = new SelectElement(el);
        select.SelectByText(text);
    }

    public bool WaitForUrlContains(string fragment, int timeoutSeconds = GlobalConstants.DefaultTimeoutSeconds)
    {
        try
        {
            return CreateWait(timeoutSeconds).Until(d =>
                d.Url.Contains(fragment, StringComparison.OrdinalIgnoreCase));
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public bool WaitForUrlExactPath(string path, int timeoutSeconds = GlobalConstants.DefaultTimeoutSeconds)
    {
        try
        {
            return CreateWait(timeoutSeconds).Until(d =>
            {
                var uri = new Uri(d.Url);
                return uri.AbsolutePath.Equals(path, StringComparison.OrdinalIgnoreCase);
            });
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public string CurrentUrl => Driver.Url;
}
