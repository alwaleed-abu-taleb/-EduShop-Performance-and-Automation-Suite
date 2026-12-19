using EduShopSeleniumTests.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTests.TestMethods;

public abstract class BaseTest
{
    public TestContext TestContext { get; set; } = null!;
    protected IWebDriver Driver => DriverManager.Driver;

    [TestInitialize]
    public void TestInit()
    {
        DriverManager.ResetBrowserState();
        ExtentReportManager.StartTest(TestContext.TestName ?? GetType().Name);
        ExtentReportManager.LogInfo("Browser cookies and localStorage cleared; test started.");
    }

    [TestCleanup]
    public void TestCleanup()
    {
        var outcome = TestContext.CurrentTestOutcome;
        if (outcome == UnitTestOutcome.Passed)
        {
            ExtentReportManager.PassTest($"Test passed: {TestContext.TestName}");
        }
        else
        {
            ExtentReportManager.FailTest(
                Driver,
                TestContext.TestName ?? "UnknownTest",
                $"Test ended with status: {outcome}");
        }
    }
}
