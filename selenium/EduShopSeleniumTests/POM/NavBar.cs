using EduShopSeleniumTests.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTests.POM;

public class NavBar : BasePage
{
    private readonly By _brandLink = By.CssSelector("a.navbar-brand");
    private readonly By _loginLink = By.CssSelector("a[href='/login']");
    private readonly By _registerLink = By.CssSelector("a[href='/register']");
    private readonly By _wishlistLink = By.CssSelector("a[href='/wishlist']");
    private readonly By _cartLink = By.CssSelector("a[href='/cart']");
    private readonly By _cartBadge = By.CssSelector("a[href='/cart'] span.badge");
    private readonly By _ordersLink = By.CssSelector("a[href='/orders']");
    private readonly By _adminLink = By.CssSelector("a[href='/admin']");
    private readonly By _userDropdownToggle = By.CssSelector("a.nav-link.dropdown-toggle");
    private readonly By _logoutItem = By.XPath("//a[contains(@class,'dropdown-item') and contains(.,'Logout')]");

    public NavBar(IWebDriver driver) : base(driver) { }

    public void ClickHome() => WaitAndClick(_brandLink);
    public void ClickLogin() => WaitAndClick(_loginLink);
    public void ClickRegister() => WaitAndClick(_registerLink);
    public void ClickWishlist() => WaitAndClick(_wishlistLink);
    public void ClickCart() => WaitAndClick(_cartLink);
    public void ClickOrders() => WaitAndClick(_ordersLink);
    public void ClickAdmin() => WaitAndClick(_adminLink);

    public bool IsUserLoggedIn() => IsElementVisible(_userDropdownToggle, GlobalConstants.ShortTimeoutSeconds);
    public bool IsAdminLinkVisible() => IsElementVisible(_adminLink, GlobalConstants.ShortTimeoutSeconds);
    public bool IsLoginLinkVisible() => IsElementVisible(_loginLink, GlobalConstants.ShortTimeoutSeconds);

    public int GetCartBadgeCount()
    {
        if (!IsElementVisible(_cartBadge, GlobalConstants.ShortTimeoutSeconds)) return 0;
        var text = WaitAndFindElement(_cartBadge).Text.Trim();
        return int.TryParse(text, out var count) ? count : 0;
    }

    public void Logout()
    {
        WaitAndClick(_userDropdownToggle);
        WaitAndClick(_logoutItem);
        WaitForUrlContains(GlobalConstants.LoginRoute);
    }
}
