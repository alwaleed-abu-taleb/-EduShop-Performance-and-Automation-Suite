using EduShopSeleniumTests.Helpers;
using EduShopSeleniumTests.Data;
using EduShopSeleniumTests.POM;

namespace EduShopSeleniumTests.TestMethods;

[TestClass]
public class AdminTests : BaseTest
{
    [TestMethod]
    public void SEL11_AdminCreateProductCustomerFindsIt()
    {
        var loginPage = new LoginPage(Driver);
        var navBar = new NavBar(Driver);
        var adminDashboard = new AdminDashboardPage(Driver);
        var adminProducts = new AdminProductsPage(Driver);
        var homePage = new HomePage(Driver);
        var productListPage = new ProductListPage(Driver);

        var uniqueName = $"{GlobalConstants.CreatedProductNamePrefix}{DateTime.UtcNow:HHmmss}";
        var productModel = new ProductModel
        {
            Name = uniqueName,
            Description = GlobalConstants.CreatedProductDescription,
            Price = 299.99m,
            Stock = 15,
            CategoryName = GlobalConstants.SeededCategoryElectronics,
            DiscountPercentage = 10m,
            ImageUrl = GlobalConstants.CreatedProductImageUrl
        };

        ExtentReportManager.LogInfo($"Logging in as Admin and creating product '{uniqueName}'.");
        loginPage.LoginAsAdmin();
        Assert.IsTrue(adminDashboard.IsLoaded(), "Expected Admin Dashboard to load.");

        adminDashboard.OpenProductsTab();
        adminProducts.CreateProduct(productModel);

        ExtentReportManager.LogInfo("Logging out of Admin and verifying product is searchable by Customer.");
        navBar.Logout();
        homePage.Navigate();
        homePage.SearchFor(uniqueName);
        productListPage.WaitForProductsLoaded();

        var displayedNames = productListPage.GetDisplayedProductNames();
        Assert.IsTrue(displayedNames.Any(n => n.Equals(uniqueName, StringComparison.OrdinalIgnoreCase)),
            $"Expected customer search to find newly created product '{uniqueName}'.");
    }

    [TestMethod]
    public void SEL12_AdminUpdateOrderStatusCustomerVerifies()
    {
        var loginPage = new LoginPage(Driver);
        var navBar = new NavBar(Driver);
        var homePage = new HomePage(Driver);
        var productListPage = new ProductListPage(Driver);
        var detailsPage = new ProductDetailsPage(Driver);
        var cartPage = new CartPage(Driver);
        var checkoutPage = new CheckoutPage(Driver);
        var adminDashboard = new AdminDashboardPage(Driver);
        var adminOrders = new AdminOrdersPage(Driver);
        var ordersPage = new OrdersPage(Driver);

        ExtentReportManager.LogInfo("Customer placing a fresh order for admin status update verification.");
        loginPage.LoginAsCustomer();
        cartPage.ClearCartIfNotEmpty();

        homePage.Navigate();
        homePage.SearchFor(GlobalConstants.SeededProductKeyboard);
        productListPage.OpenProductByName(GlobalConstants.SeededProductKeyboard);
        detailsPage.ClickAddToCart();

        cartPage.Navigate();
        cartPage.ClickProceedToCheckout();
        checkoutPage.FillAndSubmit(new CheckoutAddressModel
        {
            ShippingAddress = GlobalConstants.DefaultShippingAddress,
            PaymentMethod = GlobalConstants.DefaultPaymentMethod
        });
        Assert.IsTrue(checkoutPage.IsOrderPlacedSuccessfully(), "Expected customer order to succeed.");
        var orderId = checkoutPage.GetPlacedOrderId();

        ExtentReportManager.LogInfo($"Order #{orderId} created. Logging in as Admin to update status to '{GlobalConstants.OrderStatusProcessing}'.");
        navBar.Logout();
        loginPage.LoginAsAdmin();
        adminDashboard.OpenOrdersTab();
        adminOrders.UpdateOrderStatus(orderId, GlobalConstants.OrderStatusProcessing);

        ExtentReportManager.LogInfo($"Logging back in as Customer to verify Order #{orderId} shows '{GlobalConstants.OrderStatusProcessing}'.");
        navBar.Logout();
        loginPage.LoginAsCustomer();
        ordersPage.Navigate();

        Assert.IsTrue(ordersPage.HasOrder(orderId), $"Expected Order #{orderId} in customer's order list.");
        Assert.AreEqual(GlobalConstants.OrderStatusProcessing, ordersPage.GetOrderStatus(orderId),
            $"Expected Order #{orderId} status to be '{GlobalConstants.OrderStatusProcessing}'.");
    }

    [TestMethod]
    public void SEL13_CustomerDeniedAdminAccess()
    {
        var loginPage = new LoginPage(Driver);
        var adminDashboard = new AdminDashboardPage(Driver);
        var homePage = new HomePage(Driver);

        ExtentReportManager.LogInfo("Logging in as Customer and attempting direct navigation to /admin.");
        loginPage.LoginAsCustomer();
        adminDashboard.Navigate();

        Assert.IsTrue(homePage.WaitForUrlExactPath(GlobalConstants.HomeRoute),
            $"Expected adminGuard to redirect customer away from /admin to /, actual URL: {adminDashboard.CurrentUrl}");
        Assert.IsFalse(adminDashboard.IsLoaded(), "Admin Dashboard must not render for a non-admin customer.");
    }
}
