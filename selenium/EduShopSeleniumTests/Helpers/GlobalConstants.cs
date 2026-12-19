namespace EduShopSeleniumTests.Helpers;

public static class GlobalConstants
{
    // Application URLs
    public const string BaseUrl = "http://localhost:4200";
    public const string ApiBaseUrl = "http://localhost:5000";

    // Frontend Routes
    public const string HomeRoute = "/";
    public const string LoginRoute = "/login";
    public const string RegisterRoute = "/register";
    public const string CartRoute = "/cart";
    public const string WishlistRoute = "/wishlist";
    public const string CheckoutRoute = "/checkout";
    public const string OrdersRoute = "/orders";
    public const string AdminRoute = "/admin";

    // Seeded Credentials
    public const string AdminEmail = "admin@test.com";
    public const string AdminPassword = "Admin123!";
    public const string CustomerEmail = "customer@test.com";
    public const string CustomerPassword = "Customer123!";

    // Default Test User / Product Data
    public const string DefaultCustomerPassword = "TestUser123!";
    public const string SeededCategoryElectronics = "Electronics";
    public const string SeededProductKeyboard = "Mechanical Keyboard";
    public const string SeededProductHeadphones = "Wireless Bluetooth Headphones";
    public const string SeededProductYogaMat = "Yoga Mat Premium";
    public const string DefaultShippingAddress = "789 University Blvd, Amman, Jordan";
    public const string DefaultPaymentMethod = "Card";
    public const string OrderStatusProcessing = "Processing";
    public const string OrderSuccessMessage = "Order Placed Successfully!";
    public const string ReviewSuccessMessage = "Review submitted!";
    public const string ShortInvalidReviewComment = "Too short";
    public const string ValidReviewCommentPrefix = "Excellent quality product verified by Selenium automated test ";
    public const string CreatedProductNamePrefix = "Selenium Smart Tablet ";
    public const string CreatedProductDescription = "Automated test product created by Admin in SEL-11.";
    public const string CreatedProductImageUrl = "/assets/images/placeholder.jpg";

    // Timeouts
    public const int DefaultTimeoutSeconds = 15;
    public const int ShortTimeoutSeconds = 5;
    public const int PollingIntervalMs = 250;

    // Paths (resolved relative to the selenium/ root directory for portability)
    public static string SeleniumRootDir =>
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));

    public static string ExcelFilePath =>
        Path.Combine(SeleniumRootDir, "TestData", "EduShopTestData.xlsx");

    public static string ReportsDirectory =>
        Path.Combine(SeleniumRootDir, "reports");

    public static string ExtentReportPath =>
        Path.Combine(ReportsDirectory, "ExtentReport.html");

    // Excel Worksheets
    public const string SheetSEL01Login = "SEL01_Login";
    public const string SheetSEL03Search = "SEL03_Search";
    public const string SheetSEL06CartQuantity = "SEL06_CartQuantity";
    public const string SheetSEL09CheckoutValidation = "SEL09_CheckoutValidation";
}
