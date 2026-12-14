using CsharpStore.Pages;
using NUnit.Framework;

namespace CsharpStore.Tests
{
    [TestFixture]
    public class NavigationTests : BaseTest
    {
        [Test]
        [Category("Smoke")]
        [Description("The top menu lists the three store categories")]
        public void TopMenu_ListsAllCategories()
        {
            Step("Open the home page");
            new HomePage(Driver).Open();

            Assert.That(new CategoryPage(Driver).TopMenuCategories,
                Is.EqualTo(new[] { "CLOTHES", "ACCESSORIES", "ART" }));
        }

        [TestCase("Clothes")]
        [TestCase("Accessories")]
        [TestCase("Art")]
        [Category("Regression")]
        [Description("Each category in the top menu opens its own page with products and a breadcrumb")]
        public void Category_FromTopMenu_OpensItsPage(string name)
        {
            var category = new CategoryPage(Driver);

            Step("Open the home page");
            new HomePage(Driver).Open();
            Step($"Click '{name}' in the top menu");
            category.OpenFromMenu(name);

            Assert.Multiple(() =>
            {
                Assert.That(Driver.Url, Does.Contain("id_category"));
                Assert.That(category.Title, Is.EqualTo(name).IgnoreCase);
                Assert.That(category.ProductCount, Is.GreaterThan(0), "The category should list products");
                Assert.That(category.Breadcrumbs, Is.EqualTo(new[] { "Home", name }));
            });
        }

        [Test]
        [Category("Regression")]
        [Description("Going from one category to another through the menu changes the page")]
        public void Category_ToAnotherCategory_ChangesPage()
        {
            var category = new CategoryPage(Driver);

            Step("Open the home page");
            new HomePage(Driver).Open();
            Step("Open Clothes");
            category.OpenFromMenu("Clothes");
            var clothesUrl = Driver.Url;

            Step("Open Accessories from the Clothes page");
            category.OpenFromMenu("Accessories");

            Assert.Multiple(() =>
            {
                Assert.That(Driver.Url, Is.Not.EqualTo(clothesUrl));
                Assert.That(category.Title, Is.EqualTo("Accessories").IgnoreCase);
            });
        }

        [Test]
        [Category("Regression")]
        [Description("A product page breadcrumb shows Home, the category path and the product")]
        public void Breadcrumb_OnProductPage_ShowsFullPath()
        {
            var category = new CategoryPage(Driver);
            var product = new ProductPage(Driver);

            Step("Open the home page");
            new HomePage(Driver).Open();
            Step("Open Clothes");
            category.OpenFromMenu("Clothes");
            Step("Open the first product");
            category.OpenProduct(0);

            var breadcrumbs = product.Breadcrumbs;
            Assert.Multiple(() =>
            {
                Assert.That(breadcrumbs.First(), Is.EqualTo("Home"));
                Assert.That(breadcrumbs, Does.Contain("Clothes"));
                Assert.That(breadcrumbs.Last(), Is.EqualTo(product.Name).IgnoreCase,
                    "The last breadcrumb should be the product name");
            });
        }

        [Test]
        [Category("Regression")]
        [Description("The Home breadcrumb on a product page goes back to the home page")]
        public void Breadcrumb_HomeLink_ReturnsToHomePage()
        {
            var home = new HomePage(Driver);
            var product = new ProductPage(Driver);

            Step("Open the home page");
            home.Open();
            Step("Open the first product");
            home.OpenProduct(0);
            Step("Click the Home breadcrumb");
            product.ClickBreadcrumb("Home");

            Assert.Multiple(() =>
            {
                Assert.That(Driver.Url, Does.Not.Contain("id_product"));
                Assert.That(home.ProductCount, Is.GreaterThan(0), "The home page should list products again");
            });
        }
    }
}
