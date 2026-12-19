using EduShopSeleniumTests.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTests.POM;

public class ReviewSection : BasePage
{
    private readonly By _ratingSelect = By.CssSelector("select[formControlName='rating']");
    private readonly By _commentTextarea = By.CssSelector("textarea[formControlName='comment']");
    private readonly By _submitReviewButton = By.XPath("//button[@type='submit' and contains(.,'Submit Review')]");
    private readonly By _reviewCards = By.CssSelector("app-product-detail div.card.mb-2.p-3");
    private readonly By _successAlert = By.CssSelector("app-product-detail div.alert.alert-success");

    public ReviewSection(IWebDriver driver) : base(driver) { }

    public int GetReviewCount()
    {
        return Driver.FindElements(_reviewCards).Count(e => e.Displayed);
    }

    public void SubmitReview(int rating, string comment)
    {
        SelectByValue(_ratingSelect, rating.ToString());
        WaitAndType(_commentTextarea, comment);
        WaitAndClick(_submitReviewButton);
    }

    public bool WaitForReviewWithText(string expectedText, int timeoutSeconds = GlobalConstants.DefaultTimeoutSeconds)
    {
        try
        {
            return CreateWait(timeoutSeconds).Until(d =>
                d.FindElements(_reviewCards).Any(c =>
                    c.Displayed && c.Text.Contains(expectedText, StringComparison.OrdinalIgnoreCase)));
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public string GetSuccessAlertText()
    {
        return IsElementVisible(_successAlert, GlobalConstants.ShortTimeoutSeconds)
            ? WaitAndFindElement(_successAlert).Text.Trim()
            : string.Empty;
    }
}
