using EduShopSeleniumTests.Helpers;
using EduShopSeleniumTests.Data;
using OpenQA.Selenium;

namespace EduShopSeleniumTests.POM;

public class RegisterPage : BasePage
{
    private readonly By _firstNameInput = By.CssSelector("input[formControlName='firstName']");
    private readonly By _lastNameInput = By.CssSelector("input[formControlName='lastName']");
    private readonly By _emailInput = By.CssSelector("input[formControlName='email']");
    private readonly By _passwordInput = By.CssSelector("input[formControlName='password']");
    private readonly By _confirmPasswordInput = By.CssSelector("input[formControlName='confirmPassword']");
    private readonly By _submitButton = By.CssSelector("button[type='submit']");
    private readonly By _errorAlert = By.CssSelector("div.alert.alert-danger");

    public RegisterPage(IWebDriver driver) : base(driver) { }

    public void Navigate()
    {
        Driver.Navigate().GoToUrl($"{GlobalConstants.BaseUrl}{GlobalConstants.RegisterRoute}");
        WaitAndFindElement(_firstNameInput);
    }

    public void Register(RegisterModel model)
    {
        WaitAndType(_firstNameInput, model.FirstName);
        WaitAndType(_lastNameInput, model.LastName);
        WaitAndType(_emailInput, model.Email);
        WaitAndType(_passwordInput, model.Password);
        WaitAndType(_confirmPasswordInput, model.ConfirmPassword);
        WaitAndClick(_submitButton);
    }

    public string GetErrorMessage()
    {
        return IsElementVisible(_errorAlert, GlobalConstants.ShortTimeoutSeconds)
            ? WaitAndFindElement(_errorAlert).Text.Trim()
            : string.Empty;
    }
}
