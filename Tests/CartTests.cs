using CsharpStore.Pages;
using NUnit.Framework;

namespace CsharpStore.Tests
{
    /// <summary>
    /// Because of BUG-002 the store puts extra products in the cart on every Add to cart.
    /// So each test finds the line it added (by product name and size) and checks that line,
    /// instead of assuming the cart holds only what the test added.
    /// </summary>
    [TestFixture]
    public class CartTests : BaseTest
    {
        private HomePage _home = null!;
        private ProductPage _product = null!;
        private CartPage _cart = null!;

        [SetUp]
        public void CreatePages()
        {
            _home = new HomePage(Driver);
            _product = new ProductPage(Driver);
            _cart = new CartPage(Driver);
        }

        /// <summary>Adds the home-page product at the given position in the given size, opens the cart and returns the product name.</summary>
        private string AddProductAndOpenCart(int index = 0, string size = "L")
        {
            Step("Open the home page");
            _home.Open();
            Step($"Open product {index + 1}");
            _home.OpenProduct(index);
            var name = _product.Name;
            Step($"Choose size {size} and add to cart");
            _product.SelectSize(size);
            _product.AddToCart();
            Step("Go to the cart");
            _product.ProceedToCheckoutFromModal();
            _cart.WaitUntilLoaded();
            return name;
        }

        [Test]
        [Category("Smoke")]
        [Description("A new visitor starts with an empty cart")]
        public void Cart_NewSession_IsEmpty()
        {
            Step("Open the cart");
            _cart.Open();

            Assert.Multiple(() =>
            {
                Assert.That(_cart.LineCount, Is.EqualTo(0));
                Assert.That(_cart.EmptyMessage, Is.EqualTo("There are no more items in your cart"));
            });
        }

        [Test]
        [Category("Smoke")]
        [Description("A product added from its page appears in the cart in the chosen size")]
        public void AddToCart_Product_AppearsInCartWithChosenSize()
        {
            var name = AddProductAndOpenCart(size: "L");

            Assert.That(_cart.FindLine(name, "L"), Is.Not.Null,
                $"The cart should have {name} size L. Cart: {string.Join("; ", _cart.Lines)}");
        }

        [Test]
        [Category("Regression")]
        [Ignore("BUG-002: Add to cart also puts products the visitor did not choose in the cart. Remove this line when fixed.")]
        [Description("One Add to cart puts exactly that product, size and quantity 1 in the cart, and nothing else")]
        public void AddToCart_OneClick_AddsOnlyThatProduct()
        {
            var name = AddProductAndOpenCart(size: "L");

            Assert.That(_cart.Lines, Has.Count.EqualTo(1), $"Cart: {string.Join("; ", _cart.Lines)}");
            Assert.That(_cart.Lines.Single().Is(name, "L"), Is.True);
            Assert.That(_cart.Lines.Single().Quantity, Is.EqualTo(1));
        }

        [Test]
        [Category("Regression")]
        [Description("Two different products both appear in the cart")]
        public void AddToCart_TwoProducts_BothAppearInCart()
        {
            Step("Open the home page");
            _home.Open();
            Step("Open product 1, choose size L and add to cart");
            _home.OpenProduct(0);
            var first = _product.Name;
            _product.SelectSize("L");
            _product.AddToCart();
            _product.ContinueShoppingFromModal();

            Step("Go back home");
            _home.ClickLogo();
            Step("Open product 2, choose size XL and add to cart");
            _home.OpenProduct(1);
            var second = _product.Name;
            _product.SelectSize("XL");
            _product.AddToCart();
            _product.ProceedToCheckoutFromModal();
            _cart.WaitUntilLoaded();

            var cart = string.Join("; ", _cart.Lines);
            Assert.Multiple(() =>
            {
                Assert.That(_cart.FindLine(first, "L"), Is.Not.Null, $"{first} size L missing. Cart: {cart}");
                Assert.That(_cart.FindLine(second, "XL"), Is.Not.Null, $"{second} size XL missing. Cart: {cart}");
            });
        }

        [Test]
        [Category("Regression")]
        [Description("The trash button removes that product line")]
        public void RemoveLine_RemovesThatProduct()
        {
            var name = AddProductAndOpenCart();

            Step("Remove the line");
            _cart.RemoveLine(name, "L");

            Assert.That(_cart.FindLine(name, "L"), Is.Null);
        }

        [Test]
        [Category("Regression")]
        [Description("Typing a new quantity updates the line")]
        public void SetQuantity_To3_UpdatesLine()
        {
            var name = AddProductAndOpenCart();

            Step("Type quantity 3");
            _cart.SetQuantity(name, "L", 3);

            Assert.That(_cart.FindLine(name, "L")?.Quantity, Is.EqualTo(3));
        }

        [Test]
        [Category("Regression")]
        [Description("Typing quantity 0 removes the product from the cart")]
        public void SetQuantity_To0_RemovesProduct()
        {
            var name = AddProductAndOpenCart();

            Step("Type quantity 0");
            _cart.SetQuantity(name, "L", 0);

            Assert.That(_cart.FindLine(name, "L"), Is.Null);
        }

        [Test]
        [Category("Regression")]
        [Description("The minus button at quantity 1 removes the product, the same as typing 0")]
        public void ClickDecrease_AtQuantity1_RemovesProduct()
        {
            var name = AddProductAndOpenCart();
            Step("Set quantity to 1");
            _cart.SetQuantity(name, "L", 1);

            Step("Click the minus button");
            _cart.ClickDecrease(name, "L");

            Assert.That(_cart.FindLine(name, "L"), Is.Null);
        }

        [Test]
        [Category("Regression")]
        [Description("The cart keeps exactly the same contents after browsing to another page")]
        public void Cart_AfterNavigatingAway_KeepsContents()
        {
            AddProductAndOpenCart();
            var before = _cart.Lines;

            Step("Go to the home page and back to the cart");
            _home.ClickLogo();
            _cart.Open();

            Assert.That(_cart.Lines, Is.EqualTo(before));
        }

    }
}
