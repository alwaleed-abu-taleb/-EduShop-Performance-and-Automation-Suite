using System.Text.RegularExpressions;
using System.Threading.Tasks;
using EduShopPlaywrightTests.Config;
using EduShopPlaywrightTests.Core;
using EduShopPlaywrightTests.Pages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EduShopPlaywrightTests.Tests;

[TestClass]
[TestCategory("UI")]
public class CustomerFlowUiTests : BasePlaywrightTest
{
    protected override bool UseCustomerAuth => true;
    protected override bool SavePassingTrace => true;

    [TestMethod]
    public async Task PW_UI_03_AddToWishlist()
    {
        var homePage = new HomePage(Page);
        var navBar = new NavBar(Page);
        var wishlistPage = new WishlistPage(Page);

        await homePage.GotoAsync();
        await homePage.SearchAsync(PlaywrightSettings.WishlistProductName);
        await Expect(homePage.GetProductCard(PlaywrightSettings.WishlistProductName).First).ToBeVisibleAsync();

        await homePage.AddProductToWishlistAsync(PlaywrightSettings.WishlistProductName);
        await Expect(homePage.SuccessAlert).ToContainTextAsync("added to wishlist");

        await navBar.GoToWishlistAsync();
        await Expect(wishlistPage.Heading).ToBeVisibleAsync();
        await Expect(wishlistPage.GetWishlistItem(PlaywrightSettings.WishlistProductName).First).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task PW_UI_04_PlaceOrderEndToEnd()
    {
        var homePage = new HomePage(Page);
        var navBar = new NavBar(Page);
        var cartPage = new CartPage(Page);
        var checkoutPage = new CheckoutPage(Page);
        var ordersPage = new OrdersPage(Page);

        await homePage.GotoAsync();
        await homePage.SearchAsync(PlaywrightSettings.CheckoutProductName);
        await Expect(homePage.GetProductCard(PlaywrightSettings.CheckoutProductName).First).ToBeVisibleAsync();

        await homePage.AddProductToCartAsync(PlaywrightSettings.CheckoutProductName);
        await Expect(homePage.SuccessAlert).ToContainTextAsync("added to cart");

        await navBar.GoToCartAsync();
        await Expect(cartPage.Heading).ToBeVisibleAsync();
        await Expect(cartPage.GetCartItemText(PlaywrightSettings.CheckoutProductName).First).ToBeVisibleAsync();

        await cartPage.ProceedToCheckoutAsync();
        await Expect(checkoutPage.Heading).ToBeVisibleAsync();

        await checkoutPage.FillAndPlaceOrderAsync(
            PlaywrightSettings.CheckoutShippingAddress,
            PlaywrightSettings.CheckoutPaymentMethod);

        await Expect(checkoutPage.OrderSuccessHeading).ToBeVisibleAsync();
        await Expect(checkoutPage.OrderConfirmationText).ToBeVisibleAsync();
        string orderNumber = await checkoutPage.ExtractOrderNumberAsync();
        Assert.IsFalse(string.IsNullOrWhiteSpace(orderNumber), "Order number should be displayed after checkout.");

        await checkoutPage.GoToOrdersAsync();
        await Expect(ordersPage.Heading).ToBeVisibleAsync();
        await Expect(ordersPage.GetOrderCard(orderNumber).First).ToBeVisibleAsync();
        await Expect(ordersPage.GetOrderCard(orderNumber).First).ToContainTextAsync(PlaywrightSettings.CheckoutProductName);
    }

    [TestMethod]
    public async Task PW_UI_05_CustomerDeniedAdmin()
    {
        var adminPage = new AdminDashboardPage(Page);
        var homePage = new HomePage(Page);

        await adminPage.GotoAsync();

        await Expect(Page).Not.ToHaveURLAsync(new Regex(@"/admin"));
        await Expect(Page).ToHaveURLAsync(new Regex(@"^" + Regex.Escape(PlaywrightSettings.BaseUrl) + @"/?$"));
        await Expect(homePage.HeroHeading).ToBeVisibleAsync();
    }
}
