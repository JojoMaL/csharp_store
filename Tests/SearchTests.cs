using CsharpStore.Pages;
using NUnit.Framework;

namespace CsharpStore.Tests
{
    [TestFixture]
    public class SearchTests : BaseTest
    {
        private const string NoMatchesText = "No matches were found for your search";

        [Test]
        [Category("Smoke")]
        [Description("Searching a product name returns only products with that name")]
        public void Search_ExistingProduct_ReturnsOnlyMatchingProducts()
        {
            var search = new SearchPage(Driver);

            Step("Open the home page");
            new HomePage(Driver).Open();
            Step("Search for 'Hummingbird'");
            search.Search("Hummingbird");

            var names = search.ResultNames;
            Assert.That(names, Is.Not.Empty, "There should be results");
            Assert.That(names, Has.All.Contains("hummingbird").IgnoreCase,
                $"Every result should contain the search term. Got: {string.Join(", ", names)}");
        }

        [TestCase("Mug")]
        [TestCase("Cushion")]
        [TestCase("Frame")]
        [Category("Regression")]
        [Description("Common product words each return at least one product named after them")]
        public void Search_CommonTerm_ReturnsAProductWithThatName(string term)
        {
            var search = new SearchPage(Driver);

            Step("Open the home page");
            new HomePage(Driver).Open();
            Step($"Search for '{term}'");
            search.Search(term);

            Assert.That(search.ResultNames, Has.Some.Contains(term).IgnoreCase,
                $"At least one result should contain '{term}'");
        }

        [Test]
        [Category("Regression")]
        [Description("A term that matches nothing shows the no-matches message and no products")]
        public void Search_NonexistentProduct_ShowsNoMatchesMessage()
        {
            var search = new SearchPage(Driver);

            Step("Open the home page");
            new HomePage(Driver).Open();
            Step("Search for 'ProductThatDoesNotExist123XYZ'");
            search.Search("ProductThatDoesNotExist123XYZ");

            Assert.Multiple(() =>
            {
                Assert.That(search.ResultCount, Is.EqualTo(0));
                Assert.That(search.NoMatchesMessage, Is.EqualTo(NoMatchesText));
            });
        }

        [Test]
        [Category("Regression")]
        [Description("An empty search shows the no-matches message and no products")]
        public void Search_EmptyTerm_ShowsNoMatchesMessage()
        {
            var search = new SearchPage(Driver);

            Step("Open the home page");
            new HomePage(Driver).Open();
            Assert.That(search.IsSearchBoxVisible, Is.True, "The search box should be visible");

            Step("Search with an empty box");
            search.Search("");

            Assert.Multiple(() =>
            {
                Assert.That(search.ResultCount, Is.EqualTo(0));
                Assert.That(search.NoMatchesMessage, Is.EqualTo(NoMatchesText));
            });
        }

        [Test]
        [Category("Regression")]
        [Description("Clicking a search result opens that product")]
        public void Search_OpenResult_ShowsThatProduct()
        {
            var search = new SearchPage(Driver);
            var product = new ProductPage(Driver);

            Step("Open the home page");
            new HomePage(Driver).Open();
            Step("Search for 'Mug'");
            search.Search("Mug");
            Step("Open the first result");
            var listedName = search.OpenResult(0);

            Assert.That(product.Name, Is.EqualTo(listedName).IgnoreCase,
                "The product page should show the product that was clicked");
        }
    }
}
