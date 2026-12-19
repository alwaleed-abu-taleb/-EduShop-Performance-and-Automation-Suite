using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using EduShopSeleniumTests.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTests.Helpers;

public static class ExtentReportManager
{
    private static ExtentReports? _extent;
    private static ExtentTest? _currentTest;

    public static void InitReport()
    {
        if (_extent != null) return;

        Directory.CreateDirectory(GlobalConstants.ReportsDirectory);
        var spark = new ExtentSparkReporter(GlobalConstants.ExtentReportPath);
        spark.Config.DocumentTitle = "EduShop Selenium Automation Report";
        spark.Config.ReportName = "EduShop Black Friday Readiness — Part 2 (Selenium WebDriver)";

        _extent = new ExtentReports();
        _extent.AttachReporter(spark);
        _extent.AddSystemInfo("Framework", ".NET 8 + MSTest + Selenium WebDriver 4");
        _extent.AddSystemInfo("Target Frontend", GlobalConstants.BaseUrl);
        _extent.AddSystemInfo("Target API", GlobalConstants.ApiBaseUrl);
    }

    public static void StartTest(string testName, string description = "")
    {
        if (_extent == null) InitReport();
        _currentTest = string.IsNullOrWhiteSpace(description)
            ? _extent!.CreateTest(testName)
            : _extent!.CreateTest(testName, description);
    }

    public static void LogInfo(string message)
    {
        _currentTest?.Info(message);
    }

    public static void PassTest(string message = "Test passed.")
    {
        _currentTest?.Pass(message);
    }

    public static void FailTest(IWebDriver driver, string testName, string failureMessage)
    {
        string? screenshotPath = null;
        try
        {
            if (driver is ITakesScreenshot ts)
            {
                Directory.CreateDirectory(GlobalConstants.ReportsDirectory);
                var safeName = string.Concat(testName.Split(Path.GetInvalidFileNameChars()));
                var fileName = $"{safeName}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                screenshotPath = Path.Combine(GlobalConstants.ReportsDirectory, fileName);
                ts.GetScreenshot().SaveAsFile(screenshotPath);
            }
        }
        catch
        {
            // Ignore screenshot capture failures if browser is unavailable
        }

        if (_currentTest == null) return;

        if (!string.IsNullOrEmpty(screenshotPath) && File.Exists(screenshotPath))
        {
            _currentTest.Fail(failureMessage,
                MediaEntityBuilder.CreateScreenCaptureFromPath(screenshotPath).Build());
        }
        else
        {
            _currentTest.Fail(failureMessage);
        }
    }

    public static void FlushReport()
    {
        _extent?.Flush();
    }
}
