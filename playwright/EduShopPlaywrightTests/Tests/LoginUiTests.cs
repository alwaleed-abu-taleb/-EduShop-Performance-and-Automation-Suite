using System.Text.RegularExpressions;
using System.Threading.Tasks;
using EduShopPlaywrightTests.Config;
using EduShopPlaywrightTests.Core;
using EduShopPlaywrightTests.Pages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EduShopPlaywrightTests.Tests;

[TestClass]
[TestCategory("UI")]
public class LoginUiTests : BasePlaywrightTest
{
    [DataTestMethod]
    [DataRow("TC01_ValidCustomer", PlaywrightSettings.CustomerEmail, PlaywrightSettings.CustomerPassword, true, "Customer", "")]
    [DataRow("TC02_ValidAdmin", PlaywrightSettings.AdminEmail, PlaywrightSettings.AdminPassword, true, "Admin", "")]
    [DataRow("TC03_WrongPassword", PlaywrightSettings.CustomerEmail, "WrongPass999!", false, "", "Invalid email or password")]
    [DataRow("TC04_UnknownEmail", "unknown_user99@test.com", "Pass123!", false, "", "Invalid email or password")]
    [DataRow("TC05_EmptyFields", "", "", false, "", "Valid email is required.")]
    public async Task PW_UI_01_LoginDataDriven(
        string caseName,
        string email,
        string password,
        bool expectSuccess,
        string expectedRole,
        string expectedError)
    {
        var loginPage = new LoginPage(Page);
        var navBar = new NavBar(Page);

        await loginPage.GotoAsync();
        await loginPage.LoginAsync(email, password);

        if (expectSuccess)
        {
            if (expectedRole == "Admin")
            {
                await Expect(Page).ToHaveURLAsync(new Regex(@"/admin/?$"));
                await Expect(navBar.AdminLink).ToBeVisibleAsync();
            }
            else
            {
                await Expect(Page).ToHaveURLAsync(new Regex(@"^" + Regex.Escape(PlaywrightSettings.BaseUrl) + @"/?$"));
                await Expect(navBar.WishlistLink).ToBeVisibleAsync();
            }
        }
        else if (string.IsNullOrEmpty(email))
        {
            await Expect(loginPage.ValidationError.First).ToContainTextAsync(expectedError);
            await Expect(Page).ToHaveURLAsync(new Regex(@"/login/?$"));
        }
        else
        {
            await Expect(loginPage.ErrorAlert).ToContainTextAsync(expectedError);
            await Expect(Page).ToHaveURLAsync(new Regex(@"/login/?$"));
        }
    }
}
