using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CsharpStore.Pages
{
    public class ProductPage : BasePage
    {
        private readonly By _name = By.CssSelector("#main h1.h1");
        private readonly By _sizeDropdown = By.Id("group_1");
        private readonly By _addToCart = By.CssSelector("button.add-to-cart");
        private readonly By _cartModal = By.Id("blockcart-modal");
        private readonly By _modalCheckout = By.CssSelector("#blockcart-modal .cart-content-btn a.btn-primary");
        private readonly By _modalContinue = By.CssSelector("#blockcart-modal .cart-content-btn button.btn-secondary");
        private readonly By _breadcrumbItems = By.CssSelector(".breadcrumb li");
        private readonly By _breadcrumbLinks = By.CssSelector(".breadcrumb li a");

        public ProductPage(IWebDriver driver) : base(driver) { }

        public string Name => TextOf(_name);

        public void SelectSize(string size)
        {
            new SelectElement(WaitForVisible(_sizeDropdown)).SelectByText(size);
            // Changing the size reloads the product block by AJAX and puts the size in the URL
            WaitUntil(() => Driver.Url.Contains($"size-{size.ToLower()}"), $"Size {size} was not applied");
            WaitForAjax();
        }

        public void AddToCart()
        {
            Click(_addToCart);
            WaitForVisible(_cartModal);
        }

        public bool IsAddedToCartModalVisible => IsVisible(_cartModal);

        public void ProceedToCheckoutFromModal()
        {
            Click(_modalCheckout);
            WaitUntil(() => Driver.Url.Contains("controller=cart"), "Cart page did not open");
            WaitForPageLoad();
        }

        public void ContinueShoppingFromModal()
        {
            Click(_modalContinue);
            WaitForInvisible(_cartModal);
        }

        public List<string> Breadcrumbs =>
            Driver.FindElements(_breadcrumbItems).Select(e => e.Text.Trim()).ToList();

        public void ClickBreadcrumb(string text)
        {
            var link = Driver.FindElements(_breadcrumbLinks)
                .FirstOrDefault(l => l.Text.Trim().Equals(text, StringComparison.OrdinalIgnoreCase))
                ?? throw new NoSuchElementException($"No breadcrumb link named '{text}'");
            link.Click();
            WaitForPageLoad();
        }
    }
}
