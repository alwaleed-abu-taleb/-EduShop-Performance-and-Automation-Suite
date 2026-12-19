using EduShopSeleniumTests.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTests.POM;

public class LoginPage : BasePage
{
    private readonly By _emailInput = By.CssSelector("input[formControlName='email']");
    private readonly By _passwordInput = By.CssSelector("input[formControlName='password']");
    private readonly By _signInButton = By.CssSelector("button[type='submit']");
    private readonly By _errorAlert = By.CssSelector("div.alert.alert-danger");
    private readonly By _invalidFeedback = By.CssSelector("div.invalid-feedback");
    private readonly By _registerLink = By.CssSelector("a[href='/register']");

    public LoginPage(IWebDriver driver) : base(driver) { }

    public void Navigate()
    {
        Driver.Navigate().GoToUrl($"{GlobalConstants.BaseUrl}{GlobalConstants.LoginRoute}");
        WaitAndFindElement(_emailInput);
    }

    public void Login(string email, string password)
    {
        WaitAndType(_emailInput, email);
        WaitAndType(_passwordInput, password);
        WaitAndClick(_signInButton);
    }

    public void LoginAsCustomer()
    {
        Navigate();
        Login(GlobalConstants.CustomerEmail, GlobalConstants.CustomerPassword);
        WaitForUrlExactPath(GlobalConstants.HomeRoute);
    }

    public void LoginAsAdmin()
    {
        Navigate();
        Login(GlobalConstants.AdminEmail, GlobalConstants.AdminPassword);
        WaitForUrlContains(GlobalConstants.AdminRoute);
    }

    public string GetErrorOrValidationMessage()
    {
        if (IsElementVisible(_errorAlert, GlobalConstants.ShortTimeoutSeconds))
        {
            return WaitAndFindElement(_errorAlert).Text.Trim();
        }
        if (IsElementVisible(_invalidFeedback, GlobalConstants.ShortTimeoutSeconds))
        {
            return string.Join(" ", Driver.FindElements(_invalidFeedback)
                .Where(e => e.Displayed).Select(e => e.Text.Trim()));
        }
        return string.Empty;
    }

    public void ClickRegisterLink() => WaitAndClick(_registerLink);
}
