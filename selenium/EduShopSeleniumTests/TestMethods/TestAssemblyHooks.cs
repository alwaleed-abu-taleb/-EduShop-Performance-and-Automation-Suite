using EduShopSeleniumTests.Helpers;

namespace EduShopSeleniumTests.TestMethods;

[TestClass]
public class TestAssemblyHooks
{
    [AssemblyInitialize]
    public static void AssemblyInit(TestContext context)
    {
        ExtentReportManager.InitReport();
        DriverManager.InitDriver();
    }

    [AssemblyCleanup]
    public static void AssemblyCleanup()
    {
        try
        {
            ExtentReportManager.FlushReport();
        }
        finally
        {
            DriverManager.QuitDriver();
        }
    }
}
