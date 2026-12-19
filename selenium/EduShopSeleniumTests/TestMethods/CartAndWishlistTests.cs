using EduShopSeleniumTests.Helpers;
using EduShopSeleniumTests.POM;

namespace EduShopSeleniumTests.TestMethods;

[TestClass]
public class CartAndWishlistTests : BaseTest
{
    public static IEnumerable<object[]> GetCartQuantityTestData() =>
        ExcelHelper.ReadSheetRows(GlobalConstants.SheetSEL06CartQuantity, 4);

    [TestMethod]
    public void SEL05_AddToCart()
    {
        var loginPage = new LoginPage(Driver);
        var homePage = new HomePage(Driver);
        var productListPage = new ProductListPage(Driver);
        var detailsPage = new ProductDetailsPage(Driver);
        var cartPage = new CartPage(Driver);
        var navBar = new NavBar(Driver);

        ExtentReportManager.LogInfo("Logging in as customer and clearing existing cart.");
        loginPage.LoginAsCustomer();
        cartPage.ClearCartIfNotEmpty();

        ExtentReportManager.LogInfo($"Searching and adding '{GlobalConstants.SeededProductKeyboard}' to cart.");
        homePage.Navigate();
        homePage.SearchFor(GlobalConstants.SeededProductKeyboard);
        productListPage.OpenProductByName(GlobalConstants.SeededProductKeyboard);
        detailsPage.ClickAddToCart();

        Assert.IsTrue(navBar.GetCartBadgeCount() >= 1, "Expected cart badge count >= 1 after adding item.");

        cartPage.Navigate();
        Assert.IsTrue(cartPage.ContainsProduct(GlobalConstants.SeededProductKeyboard),
            $"Expected cart to contain '{GlobalConstants.SeededProductKeyboard}'.");
    }

    [TestMethod]
    [DynamicData(nameof(GetCartQuantityTestData), DynamicDataSourceType.Method)]
    public void SEL06_ChangeCartQuantity(
        string testCaseId,
        string productName,
        string startQtyStr,
        string targetQtyStr)
    {
        var loginPage = new LoginPage(Driver);
        var homePage = new HomePage(Driver);
        var productListPage = new ProductListPage(Driver);
        var detailsPage = new ProductDetailsPage(Driver);
        var cartPage = new CartPage(Driver);

        var startQty = int.Parse(startQtyStr);
        var targetQty = int.Parse(targetQtyStr);

        ExtentReportManager.LogInfo($"[{testCaseId}] Preparing cart with {startQty}x '{productName}'.");
        loginPage.LoginAsCustomer();
        cartPage.ClearCartIfNotEmpty();

        homePage.Navigate();
        homePage.SearchFor(productName);
        productListPage.OpenProductByName(productName);
        detailsPage.SetQuantity(startQty);
        detailsPage.ClickAddToCart();

        cartPage.Navigate();
        Assert.AreEqual(startQty, cartPage.GetItemQuantity(productName), $"[{testCaseId}] Unexpected initial cart quantity.");

        while (cartPage.GetItemQuantity(productName) < targetQty)
        {
            cartPage.IncrementQuantity(productName);
        }
        while (cartPage.GetItemQuantity(productName) > targetQty)
        {
            cartPage.DecrementQuantity(productName);
        }

        Assert.AreEqual(targetQty, cartPage.GetItemQuantity(productName),
            $"[{testCaseId}] Expected final cart quantity {targetQty}.");
        Assert.IsTrue(cartPage.GetItemSubtotal(productName) > 0, $"[{testCaseId}] Expected positive item subtotal.");
        Assert.IsTrue(cartPage.GetOrderTotal() > 0, $"[{testCaseId}] Expected positive order total.");
    }

    [TestMethod]
    public void SEL07_AddToWishlist()
    {
        var loginPage = new LoginPage(Driver);
        var homePage = new HomePage(Driver);
        var productListPage = new ProductListPage(Driver);
        var detailsPage = new ProductDetailsPage(Driver);
        var wishlistPage = new WishlistPage(Driver);

        ExtentReportManager.LogInfo($"Logging in and adding '{GlobalConstants.SeededProductHeadphones}' to wishlist.");
        loginPage.LoginAsCustomer();
        homePage.Navigate();
        homePage.SearchFor(GlobalConstants.SeededProductHeadphones);
        productListPage.OpenProductByName(GlobalConstants.SeededProductHeadphones);
        detailsPage.ClickAddToWishlist();

        wishlistPage.Navigate();
        Assert.IsTrue(wishlistPage.ContainsProduct(GlobalConstants.SeededProductHeadphones),
            $"Expected wishlist to contain '{GlobalConstants.SeededProductHeadphones}'.");
    }
}
