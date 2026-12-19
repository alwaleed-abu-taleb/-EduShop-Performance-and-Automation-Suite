using EduShopSeleniumTests.Data;
using EduShopSeleniumTests.Helpers;
using EduShopSeleniumTests.POM;
using OpenQA.Selenium;

namespace EduShopSeleniumTests.AssistantMethods;

public static class AuthAssistant
{
    public static void LoginAsCustomer(IWebDriver driver)
    {
        var loginPage = new LoginPage(driver);
        loginPage.Navigate();
        loginPage.Login(GlobalConstants.CustomerEmail, GlobalConstants.CustomerPassword);
    }

    public static void LoginAsAdmin(IWebDriver driver)
    {
        var loginPage = new LoginPage(driver);
        loginPage.Navigate();
        loginPage.Login(GlobalConstants.AdminEmail, GlobalConstants.AdminPassword);
    }

    public static void RegisterCustomer(IWebDriver driver, RegisterModel model)
    {
        var registerPage = new RegisterPage(driver);
        registerPage.Navigate();
        registerPage.Register(model);
    }
}
