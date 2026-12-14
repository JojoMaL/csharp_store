using OpenQA.Selenium;

namespace CsharpStore.Pages
{
    public class SearchPage : BasePage
    {
        private readonly By _searchInput = By.CssSelector("#search_widget input[name='s']");
        private readonly By _results = By.CssSelector("#js-product-list .product-miniature");
        private readonly By _resultTitles = By.CssSelector("#js-product-list .product-miniature .product-title a");
        private readonly By _noMatches = By.Id("product-search-no-matches");

        public SearchPage(IWebDriver driver) : base(driver) { }

        public bool IsSearchBoxVisible => IsVisible(_searchInput);

        /// <summary>Types the term in the header search box, presses Enter and waits for the results page.</summary>
        public void Search(string term)
        {
            var input = WaitForVisible(_searchInput);
            input.Clear();
            input.SendKeys(term + Keys.Enter);
            WaitUntil(() =>
                    Driver.Url.Contains("controller=search")
                    && Driver.Url.Contains("s=" + Uri.EscapeDataString(term).Replace("%20", "+"))
                    && (Driver.FindElements(_results).Count > 0 || Driver.FindElements(_noMatches).Count > 0),
                $"Search results for '{term}' did not load");
        }

        public int ResultCount => Driver.FindElements(_results).Count;

        public List<string> ResultNames =>
            Driver.FindElements(_resultTitles).Select(t => t.Text.Trim()).ToList();

        public bool IsNoMatchesMessageVisible => IsVisible(_noMatches);

        public string NoMatchesMessage => TextOf(_noMatches);

        /// <summary>Opens the result at the given position and returns its name as listed.</summary>
        public string OpenResult(int index)
        {
            var link = Driver.FindElements(_resultTitles)[index];
            var name = link.Text.Trim();
            link.Click();
            WaitUntil(() => Driver.Url.Contains("id_product"), "Product page did not open");
            WaitForPageLoad();
            return name;
        }
    }
}
