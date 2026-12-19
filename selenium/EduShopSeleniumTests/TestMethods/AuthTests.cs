using EduShopSeleniumTests.Helpers;
using EduShopSeleniumTests.Data;
using EduShopSeleniumTests.POM;

namespace EduShopSeleniumTests.TestMethods;

[TestClass]
public class AuthTests : BaseTest
{
    public static IEnumerable<object[]> GetLoginTestData() =>
        ExcelHelper.ReadSheetRows(GlobalConstants.SheetSEL01Login, 6);

    [TestMethod]
    [DynamicData(nameof(GetLoginTestData), DynamicDataSourceType.Method)]
    public void SEL01_LoginDataDriven(
        string testCaseId,
        string email,
        string password,
        string expectedSuccessStr,
        string expectedRole,
        string expectedMessage)
    {
        var loginPage = new LoginPage(Driver);
        var navBar = new NavBar(Driver);
        var expectedSuccess = bool.Parse(expectedSuccessStr);

        ExtentReportManager.LogInfo($"[{testCaseId}] Navigating to login page and attempting login for '{email}'.");
        loginPage.Navigate();
        loginPage.Login(email, password);

        if (expectedSuccess)
        {
            if (expectedRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                Assert.IsTrue(loginPage.WaitForUrlContains(GlobalConstants.AdminRoute),
                    $"[{testCaseId}] Expected redirect to {GlobalConstants.AdminRoute}, got {loginPage.CurrentUrl}");
                Assert.IsTrue(navBar.IsAdminLinkVisible(), $"[{testCaseId}] Expected Admin nav link to be visible.");
            }
            else
            {
                Assert.IsTrue(loginPage.WaitForUrlExactPath(GlobalConstants.HomeRoute),
                    $"[{testCaseId}] Expected redirect to {GlobalConstants.HomeRoute}, got {loginPage.CurrentUrl}");
                Assert.IsTrue(navBar.IsUserLoggedIn(), $"[{testCaseId}] Expected user dropdown to be visible.");
            }
        }
        else
        {
            var actualMessage = loginPage.GetErrorOrValidationMessage();
            Assert.IsTrue(actualMessage.Contains(expectedMessage, StringComparison.OrdinalIgnoreCase),
                $"[{testCaseId}] Expected message containing '{expectedMessage}', actual: '{actualMessage}'.");
        }
    }

    [TestMethod]
    public void SEL02_RegisterAndLogin()
    {
        var registerPage = new RegisterPage(Driver);
        var loginPage = new LoginPage(Driver);
        var navBar = new NavBar(Driver);

        var uniqueEmail = $"seluser_{Guid.NewGuid():N}@test.com";
        var model = new RegisterModel
        {
            FirstName = "Selenium",
            LastName = "Tester",
            Email = uniqueEmail,
            Password = GlobalConstants.DefaultCustomerPassword,
            ConfirmPassword = GlobalConstants.DefaultCustomerPassword
        };

        ExtentReportManager.LogInfo($"Registering new account '{uniqueEmail}'.");
        registerPage.Navigate();
        registerPage.Register(model);

        Assert.IsTrue(registerPage.WaitForUrlExactPath(GlobalConstants.HomeRoute),
            $"Expected redirect to Home after registration, got {registerPage.CurrentUrl}");
        Assert.IsTrue(navBar.IsUserLoggedIn(), "Expected registered user to be logged in.");

        ExtentReportManager.LogInfo("Logging out and signing back in with newly registered credentials.");
        navBar.Logout();
        loginPage.Login(model.Email, model.Password);

        Assert.IsTrue(loginPage.WaitForUrlExactPath(GlobalConstants.HomeRoute),
            $"Expected redirect to Home after re-login, got {loginPage.CurrentUrl}");
        Assert.IsTrue(navBar.IsUserLoggedIn(), "Expected user to be logged in after re-login.");
    }
}
