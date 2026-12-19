using System.Threading.Tasks;
using EduShopPlaywrightTests.Core;
using EduShopPlaywrightTests.Pages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EduShopPlaywrightTests.Tests;

[TestClass]
[TestCategory("UI")]
public class CatalogUiTests : BasePlaywrightTest
{
    [DataTestMethod]
    [DataRow("TC01_SearchLaptop", "Laptop", 1, "Laptop")]
    [DataRow("TC02_SearchHeadphones", "Headphones", 1, "Headphones")]
    [DataRow("TC03_SearchCleanCode", "Clean Code", 1, "Clean Code")]
    [DataRow("TC04_SearchNoMatch", "NonExistentXYZ99", 0, "")]
    public async Task PW_UI_02_SearchDataDriven(
        string caseName,
        string keyword,
        int minExpectedCount,
        string expectedMatchText)
    {
        var homePage = new HomePage(Page);

        await homePage.GotoAsync();
        await Expect(homePage.HeroHeading).ToBeVisibleAsync();

        await homePage.SearchAsync(keyword);

        if (minExpectedCount == 0)
        {
            await Expect(homePage.ResultsCountText).ToContainTextAsync("0 products found");
            await Expect(homePage.ProductCards).ToHaveCountAsync(0);
        }
        else
        {
            var matchingCards = homePage.GetProductCard(expectedMatchText);
            await Expect(matchingCards.First).ToBeVisibleAsync();
            int actualCount = await matchingCards.CountAsync();
            Assert.IsTrue(
                actualCount >= minExpectedCount,
                $"[{caseName}] Expected at least {minExpectedCount} product(s) matching '{expectedMatchText}', found {actualCount}.");
        }
    }
}
