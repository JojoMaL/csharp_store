using OpenQA.Selenium;

namespace CsharpStore.Pages
{
    public class CategoryPage : BasePage
    {
        private readonly By _topMenuLinks = By.CssSelector("#top-menu > li > a");
        private readonly By _title = By.CssSelector("#main h1.h1");
        private readonly By _products = By.CssSelector(".products .product-miniature");
        private readonly By _productTitles = By.CssSelector(".products .product-miniature .product-title a");
        private readonly By _breadcrumbItems = By.CssSelector(".breadcrumb li");

        public CategoryPage(IWebDriver driver) : base(driver) { }

        public List<string> TopMenuCategories =>
            Driver.FindElements(_topMenuLinks).Select(l => l.Text.Trim()).ToList();

        /// <summary>Clicks a category in the top menu. The menu shows names in capitals, so the match ignores case.</summary>
        public void OpenFromMenu(string category)
        {
            var link = Driver.FindElements(_topMenuLinks)
                .FirstOrDefault(l => l.Text.Trim().Equals(category, StringComparison.OrdinalIgnoreCase))
                ?? throw new NoSuchElementException($"No category '{category}' in the top menu");
            link.Click();
            WaitUntil(() => Driver.Url.Contains("controller=category"), $"Category page '{category}' did not open");
            WaitForPageLoad();
        }

        public string Title => TextOf(_title);

        public int ProductCount => Driver.FindElements(_products).Count;

        public List<string> Breadcrumbs =>
            Driver.FindElements(_breadcrumbItems).Select(e => e.Text.Trim()).ToList();

        /// <summary>Opens the product at the given position and returns its name as listed.</summary>
        public string OpenProduct(int index)
        {
            WaitUntil(() => Driver.FindElements(_productTitles).Count > index,
                $"The category has no product at position {index}");
            var link = Driver.FindElements(_productTitles)[index];
            var name = link.Text.Trim();
            link.Click();
            WaitUntil(() => Driver.Url.Contains("id_product"), "Product page did not open");
            WaitForPageLoad();
            return name;
        }
    }
}
