using System;
using System.IO;

namespace EduShopPlaywrightTests.Config;

public static class PlaywrightSettings
{
    // Base URLs (PW-R7)
    public static string BaseUrl =>
        Environment.GetEnvironmentVariable("EDUSHOP_BASE_URL") ?? "http://localhost:4200";

    public static string ApiBaseUrl =>
        Environment.GetEnvironmentVariable("EDUSHOP_API_URL") ?? "http://localhost:5000";

    // Seeded credentials (PW-R7)
    public const string CustomerEmail = "customer@test.com";
    public const string CustomerPassword = "Customer123!";
    public const string CustomerFirstName = "Test";

    public const string AdminEmail = "admin@test.com";
    public const string AdminPassword = "Admin123!";

    // Routes
    public const string HomeRoute = "/";
    public const string LoginRoute = "/login";
    public const string WishlistRoute = "/wishlist";
    public const string CartRoute = "/cart";
    public const string CheckoutRoute = "/checkout";
    public const string OrdersRoute = "/orders";
    public const string AdminRoute = "/admin";

    // API Endpoints
    public const string ApiAuthLogin = "/api/auth/login";
    public const string ApiAuthRegister = "/api/auth/register";
    public const string ApiProducts = "/api/product";
    public const string ApiCart = "/api/cart";
    public const string ApiCartItems = "/api/cart/items";
    public const string ApiAdminDashboard = "/api/admin/dashboard";

    // Default test data constants (zero magic strings in tests)
    public const string WishlistProductName = "Mechanical Keyboard";
    public const string CheckoutProductName = "Clean Code";
    public const string CheckoutShippingAddress = "123 University Street, Amman, Jordan";
    public const string CheckoutPaymentMethod = "Card";
    public const string HybridProductPrefix = "PW Hybrid Laptop";
    public const string HybridProductDescription = "Automated hybrid API+UI verification product.";
    public const decimal HybridProductPrice = 149.99m;
    public const int HybridProductStock = 10;
    public const int HybridProductCategoryId = 1;

    // Timeouts
    public const float DefaultTimeoutMs = 15000f;
    public const float NavigationTimeoutMs = 30000f;
    public const float ExpectTimeoutMs = 10000f;

    // Output directories (resolved cleanly relative to the playwright/ root)
    public static string PlaywrightRootDir =>
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));

    public static string TracesDir => Path.Combine(PlaywrightRootDir, "traces");
    public static string ReportsDir => Path.Combine(PlaywrightRootDir, "reports");
    public static string AuthDir => Path.Combine(AppContext.BaseDirectory, ".auth");

    public static string CustomerStatePath => Path.Combine(AuthDir, "customerState.json");
    public static string AdminStatePath => Path.Combine(AuthDir, "adminState.json");
}
