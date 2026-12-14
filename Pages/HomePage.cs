using OpenQA.Selenium;

namespace CsharpStore.Pages
{
    public class HomePage : BasePage
    {
        private readonly By _products = By.CssSelector(".products.row .product-miniature");
        private readonly By _productTitles = By.CssSelector(".products.row .product-miniature .product-title a");
        private readonly By _logo = By.CssSelector("#_desktop_logo a");

        public HomePage(IWebDriver driver) : base(driver) { }

        public void Open()
        {
            base.Open();
        }

        public int ProductCount => Driver.FindElements(_products).Count;

        /// <summary>Opens the product at the given position and returns its name as shown on the home page.</summary>
        public string OpenProduct(int index)
        {
            WaitUntil(() => Driver.FindElements(_productTitles).Count > index,
                $"The home page has no product at position {index}");
            var link = Driver.FindElements(_productTitles)[index];
            var name = link.Text.Trim();
            link.Click();
            WaitUntil(() => Driver.Url.Contains("id_product"), "Product page did not open");
            WaitForPageLoad();
            return name;
        }

        public void ClickLogo()
        {
            Click(_logo);
            WaitForPageLoad();
        }
    }
}
