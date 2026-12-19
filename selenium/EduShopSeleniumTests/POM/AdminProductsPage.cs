using System.Globalization;
using EduShopSeleniumTests.Helpers;
using EduShopSeleniumTests.Data;
using OpenQA.Selenium;

namespace EduShopSeleniumTests.POM;

public class AdminProductsPage : BasePage
{
    private readonly By _addProductButton = By.XPath("//app-admin-dashboard//button[contains(.,'Add Product')]");
    private readonly By _nameInput = By.CssSelector("app-admin-dashboard input[formControlName='name']");
    private readonly By _priceInput = By.CssSelector("app-admin-dashboard input[formControlName='price']");
    private readonly By _stockInput = By.CssSelector("app-admin-dashboard input[formControlName='stock']");
    private readonly By _descriptionTextarea = By.CssSelector("app-admin-dashboard textarea[formControlName='description']");
    private readonly By _categorySelect = By.CssSelector("app-admin-dashboard select[formControlName='categoryId']");
    private readonly By _discountInput = By.CssSelector("app-admin-dashboard input[formControlName='discountPercentage']");
    private readonly By _imageUrlInput = By.CssSelector("app-admin-dashboard input[formControlName='imageUrl']");
    private readonly By _saveButton = By.XPath("//app-admin-dashboard//form//button[@type='submit' and normalize-space(.)='Save']");

    public AdminProductsPage(IWebDriver driver) : base(driver) { }

    public void CreateProduct(ProductModel model)
    {
        WaitAndClick(_addProductButton);
        WaitAndType(_nameInput, model.Name);
        WaitAndType(_priceInput, model.Price.ToString(CultureInfo.InvariantCulture));
        WaitAndType(_stockInput, model.Stock.ToString(CultureInfo.InvariantCulture));
        WaitAndType(_descriptionTextarea, model.Description);

        CreateWait(GlobalConstants.DefaultTimeoutSeconds).Until(d =>
        {
            var sel = d.FindElements(_categorySelect).FirstOrDefault(e => e.Displayed);
            return sel != null && sel.FindElements(By.TagName("option")).Count > 0;
        });
        SelectByText(_categorySelect, model.CategoryName);

        WaitAndType(_discountInput, model.DiscountPercentage.ToString(CultureInfo.InvariantCulture));
        WaitAndType(_imageUrlInput, model.ImageUrl);
        WaitAndClick(_saveButton);

        var createdRow = By.XPath($"//app-admin-dashboard//table//td[normalize-space(.)='{model.Name}']");
        WaitAndFindElement(createdRow);
    }
}
