using System.Threading.Tasks;
using EduShopPlaywrightTests.Config;
using Microsoft.Playwright;

namespace EduShopPlaywrightTests.Pages;

public class LoginPage
{
    private readonly IPage _page;

    public LoginPage(IPage page) => _page = page;

    public ILocator EmailInput => _page.GetByPlaceholder("you@example.com");
    public ILocator PasswordInput => _page.GetByPlaceholder("••••••••");
    public ILocator SignInButton => _page.GetByRole(AriaRole.Button, new() { Name = "Sign In" });
    public ILocator ErrorAlert => _page.Locator(".alert-danger");
    public ILocator ValidationError => _page.Locator(".invalid-feedback");

    public async Task GotoAsync()
    {
        await _page.GotoAsync(PlaywrightSettings.LoginRoute);
        await Assertions.Expect(SignInButton).ToBeVisibleAsync();
        await _page.EvaluateAsync("() => document.fonts ? document.fonts.ready : Promise.resolve()");
    }

    public async Task LoginAsync(string email, string password)
    {
        await EmailInput.FillAsync(email);
        await PasswordInput.FillAsync(password);
        await SignInButton.ClickAsync();
    }
}
