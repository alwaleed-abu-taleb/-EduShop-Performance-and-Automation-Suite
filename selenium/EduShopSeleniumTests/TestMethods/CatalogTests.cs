using EduShopSeleniumTests.Helpers;
using EduShopSeleniumTests.POM;

namespace EduShopSeleniumTests.TestMethods;

[TestClass]
public class CatalogTests : BaseTest
{
    public static IEnumerable<object[]> GetSearchTestData() =>
        ExcelHelper.ReadSheetRows(GlobalConstants.SheetSEL03Search, 4);

    [TestMethod]
    [DynamicData(nameof(GetSearchTestData), DynamicDataSourceType.Method)]
    public void SEL03_SearchByKeyword(
        string testCaseId,
        string keyword,
        string expectedMinResultsStr,
        string expectedProductContains)
    {
        var homePage = new HomePage(Driver);
        var productListPage = new ProductListPage(Driver);
        var expectedMinResults = int.Parse(expectedMinResultsStr);

        ExtentReportManager.LogInfo($"[{testCaseId}] Searching catalog for keyword '{keyword}'.");
        homePage.Navigate();
        homePage.SearchFor(keyword);
        productListPage.WaitForProductsLoaded();

        var displayedNames = productListPage.GetDisplayedProductNames();
        if (expectedMinResults == 0)
        {
            Assert.AreEqual(0, displayedNames.Count,
                $"[{testCaseId}] Expected 0 products for '{keyword}', found {displayedNames.Count}.");
        }
        else
        {
            Assert.IsTrue(displayedNames.Count >= expectedMinResults,
                $"[{testCaseId}] Expected at least {expectedMinResults} product(s) for '{keyword}', found {displayedNames.Count}.");
            Assert.IsTrue(displayedNames.Any(n => n.Contains(expectedProductContains, StringComparison.OrdinalIgnoreCase)),
                $"[{testCaseId}] Expected at least one product containing '{expectedProductContains}'.");
        }
    }

    [TestMethod]
    public void SEL04_FilterByCategory()
    {
        var homePage = new HomePage(Driver);
        var productListPage = new ProductListPage(Driver);

        ExtentReportManager.LogInfo($"Filtering catalog by category '{GlobalConstants.SeededCategoryElectronics}'.");
        homePage.Navigate();
        productListPage.FilterByCategory(GlobalConstants.SeededCategoryElectronics);

        var badges = productListPage.GetDisplayedCategoryBadges();
        Assert.IsTrue(badges.Count > 0, "Expected at least one product in selected category.");
        Assert.IsTrue(badges.All(b => b.Equals(GlobalConstants.SeededCategoryElectronics, StringComparison.OrdinalIgnoreCase)),
            $"Expected all displayed cards to have category '{GlobalConstants.SeededCategoryElectronics}', got: {string.Join(", ", badges)}");
    }
}
