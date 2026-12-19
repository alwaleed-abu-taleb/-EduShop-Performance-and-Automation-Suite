using EduShopSeleniumTests.Helpers;
using EduShopSeleniumTests.Data;
using EduShopSeleniumTests.POM;

namespace EduShopSeleniumTests.TestMethods;

[TestClass]
public class CheckoutAndOrderTests : BaseTest
{
    public static IEnumerable<object[]> GetCheckoutValidationTestData() =>
        ExcelHelper.ReadSheetRows(GlobalConstants.SheetSEL09CheckoutValidation, 5);

    [TestMethod]
    public void SEL08_PlaceOrderEndToEnd()
    {
        var loginPage = new LoginPage(Driver);
        var homePage = new HomePage(Driver);
        var productListPage = new ProductListPage(Driver);
        var detailsPage = new ProductDetailsPage(Driver);
        var cartPage = new CartPage(Driver);
        var checkoutPage = new CheckoutPage(Driver);
        var ordersPage = new OrdersPage(Driver);

        ExtentReportManager.LogInfo("Logging in, clearing cart, and adding product for end-to-end checkout.");
        loginPage.LoginAsCustomer();
        cartPage.ClearCartIfNotEmpty();

        homePage.Navigate();
        homePage.SearchFor(GlobalConstants.SeededProductKeyboard);
        productListPage.OpenProductByName(GlobalConstants.SeededProductKeyboard);
        detailsPage.ClickAddToCart();

        cartPage.Navigate();
        cartPage.ClickProceedToCheckout();

        var addressModel = new CheckoutAddressModel
        {
            ShippingAddress = GlobalConstants.DefaultShippingAddress,
            PaymentMethod = GlobalConstants.DefaultPaymentMethod
        };

        ExtentReportManager.LogInfo("Submitting checkout form.");
        checkoutPage.FillAndSubmit(addressModel);
        Assert.IsTrue(checkoutPage.IsOrderPlacedSuccessfully(), "Expected order confirmation screen.");

        var orderId = checkoutPage.GetPlacedOrderId();
        ExtentReportManager.LogInfo($"Order #{orderId} placed successfully; verifying in My Orders.");
        checkoutPage.ClickViewOrders();

        Assert.IsTrue(ordersPage.HasOrder(orderId), $"Expected Order #{orderId} to appear in My Orders.");
    }

    [TestMethod]
    [DynamicData(nameof(GetCheckoutValidationTestData), DynamicDataSourceType.Method)]
    public void SEL09_CheckoutValidationDataDriven(
        string testCaseId,
        string shippingAddress,
        string paymentMethod,
        string expectedSuccessStr,
        string expectedMessage)
    {
        var loginPage = new LoginPage(Driver);
        var homePage = new HomePage(Driver);
        var productListPage = new ProductListPage(Driver);
        var detailsPage = new ProductDetailsPage(Driver);
        var cartPage = new CartPage(Driver);
        var checkoutPage = new CheckoutPage(Driver);

        var expectedSuccess = bool.Parse(expectedSuccessStr);

        ExtentReportManager.LogInfo($"[{testCaseId}] Preparing cart with 1 item before checkout validation.");
        loginPage.LoginAsCustomer();
        cartPage.ClearCartIfNotEmpty();

        homePage.Navigate();
        homePage.SearchFor(GlobalConstants.SeededProductKeyboard);
        productListPage.OpenProductByName(GlobalConstants.SeededProductKeyboard);
        detailsPage.ClickAddToCart();

        checkoutPage.Navigate();
        var model = new CheckoutAddressModel
        {
            ShippingAddress = shippingAddress,
            PaymentMethod = paymentMethod
        };
        checkoutPage.FillAndSubmit(model);

        if (expectedSuccess)
        {
            Assert.IsTrue(checkoutPage.IsOrderPlacedSuccessfully(),
                $"[{testCaseId}] Expected order placement to succeed.");
            Assert.IsTrue(checkoutPage.GetOrderSuccessHeading().Contains(expectedMessage, StringComparison.OrdinalIgnoreCase),
                $"[{testCaseId}] Expected success heading '{expectedMessage}'.");
        }
        else
        {
            var actualMsg = checkoutPage.GetValidationOrErrorMessage();
            Assert.IsTrue(actualMsg.Contains(expectedMessage, StringComparison.OrdinalIgnoreCase),
                $"[{testCaseId}] Expected validation message '{expectedMessage}', actual: '{actualMsg}'.");
        }
    }

    [TestMethod]
    public void SEL10_ProductReviewsPositiveAndNegative()
    {
        var registerPage = new RegisterPage(Driver);
        var homePage = new HomePage(Driver);
        var productListPage = new ProductListPage(Driver);
        var reviewSection = new ReviewSection(Driver);

        var uniqueEmail = $"reviewer_{Guid.NewGuid():N}@test.com";
        var registerModel = new RegisterModel
        {
            FirstName = "Review",
            LastName = "Author",
            Email = uniqueEmail,
            Password = GlobalConstants.DefaultCustomerPassword,
            ConfirmPassword = GlobalConstants.DefaultCustomerPassword
        };

        ExtentReportManager.LogInfo($"Registering fresh customer '{uniqueEmail}' for review test.");
        registerPage.Navigate();
        registerPage.Register(registerModel);
        Assert.IsTrue(registerPage.WaitForUrlExactPath(GlobalConstants.HomeRoute),
            "Expected redirect to Home after registration.");

        homePage.Navigate();
        homePage.SearchFor(GlobalConstants.SeededProductYogaMat);
        productListPage.OpenProductByName(GlobalConstants.SeededProductYogaMat);

        var countBefore = reviewSection.GetReviewCount();

        ExtentReportManager.LogInfo("Negative review check: submitting short comment (< 10 chars).");
        reviewSection.SubmitReview(4, GlobalConstants.ShortInvalidReviewComment);
        Assert.AreEqual(countBefore, reviewSection.GetReviewCount(),
            "Short review (< 10 chars) should be blocked by form validation and not added.");

        var validComment = $"{GlobalConstants.ValidReviewCommentPrefix}{Guid.NewGuid():N}";
        ExtentReportManager.LogInfo("Positive review check: submitting valid review (>= 10 chars).");
        reviewSection.SubmitReview(5, validComment);

        Assert.IsTrue(reviewSection.WaitForReviewWithText(validComment),
            "Expected submitted valid review to appear in Customer Reviews list.");
        Assert.IsTrue(reviewSection.GetSuccessAlertText().Contains(GlobalConstants.ReviewSuccessMessage, StringComparison.OrdinalIgnoreCase),
            $"Expected success message '{GlobalConstants.ReviewSuccessMessage}'.");
    }
}
