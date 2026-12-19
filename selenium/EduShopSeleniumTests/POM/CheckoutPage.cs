using System.Text.RegularExpressions;
using EduShopSeleniumTests.Helpers;
using EduShopSeleniumTests.Data;
using OpenQA.Selenium;

namespace EduShopSeleniumTests.POM;

public class CheckoutPage : BasePage
{
    private readonly By _pageHeader = By.CssSelector("app-checkout h2.page-header");
    private readonly By _shippingAddressTextarea = By.CssSelector("textarea[formControlName='shippingAddress']");
    private readonly By _paymentMethodSelect = By.CssSelector("select[formControlName='paymentMethod']");
    private readonly By _placeOrderButton = By.XPath("//app-checkout//button[@type='submit' and contains(.,'Place Order')]");
    private readonly By _validationFeedback = By.CssSelector("app-checkout div.invalid-feedback");
    private readonly By _errorAlert = By.CssSelector("app-checkout div.alert.alert-danger");
    private readonly By _orderSuccessHeading = By.XPath("//app-checkout//h3[contains(.,'Order Placed Successfully!')]");
    private readonly By _orderConfirmationText = By.CssSelector("app-checkout p.text-muted");
    private readonly By _viewOrdersLink = By.CssSelector("app-checkout a[href='/orders']");

    public CheckoutPage(IWebDriver driver) : base(driver) { }

    public void Navigate()
    {
        Driver.Navigate().GoToUrl($"{GlobalConstants.BaseUrl}{GlobalConstants.CheckoutRoute}");
        WaitAndFindElement(_pageHeader);
        WaitAndFindElement(_shippingAddressTextarea);
    }

    public void FillAndSubmit(CheckoutAddressModel model)
    {
        WaitAndType(_shippingAddressTextarea, model.ShippingAddress);
        SelectByValue(_paymentMethodSelect, model.PaymentMethod);
        WaitAndClick(_placeOrderButton);
    }

    public bool IsOrderPlacedSuccessfully() => IsElementVisible(_orderSuccessHeading, GlobalConstants.DefaultTimeoutSeconds);

    public string GetOrderSuccessHeading() => WaitAndFindElement(_orderSuccessHeading).Text.Trim();

    public int GetPlacedOrderId()
    {
        var text = WaitAndFindElement(_orderConfirmationText).Text.Trim();
        var match = Regex.Match(text, @"#(\d+)");
        if (!match.Success)
        {
            throw new InvalidOperationException($"Could not parse order ID from confirmation text: '{text}'");
        }
        return int.Parse(match.Groups[1].Value);
    }

    public string GetValidationOrErrorMessage()
    {
        if (IsElementVisible(_validationFeedback, GlobalConstants.ShortTimeoutSeconds))
        {
            return WaitAndFindElement(_validationFeedback).Text.Trim();
        }
        if (IsElementVisible(_errorAlert, GlobalConstants.ShortTimeoutSeconds))
        {
            return WaitAndFindElement(_errorAlert).Text.Trim();
        }
        return string.Empty;
    }

    public void ClickViewOrders() => WaitAndClick(_viewOrdersLink);
}
