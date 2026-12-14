using OpenQA.Selenium;

namespace CsharpStore.Pages
{
    /// <summary>One product line in the cart: name, chosen options (size, colour) and quantity.</summary>
    public record CartLine(string Name, string Options, int Quantity)
    {
        public bool Is(string name, string size) =>
            Name.Equals(name, StringComparison.OrdinalIgnoreCase)
            && Options.Split(", ").Contains(size);

        public override string ToString() => $"{Name} [{Options}] x{Quantity}";
    }

    public class CartPage : BasePage
    {
        private readonly By _lines = By.CssSelector(".cart-overview .cart-item");
        private readonly By _lineName = By.CssSelector(".product-line-info a.label");
        private readonly By _lineOptions = By.CssSelector(".product-line-info span.value");
        private readonly By _lineQuantity = By.CssSelector(".js-cart-line-product-quantity");
        private readonly By _lineDecrease = By.CssSelector(".bootstrap-touchspin-down");
        private readonly By _lineRemove = By.CssSelector("a.remove-from-cart");
        private readonly By _emptyMessage = By.CssSelector(".cart-overview .no-items");

        public CartPage(IWebDriver driver) : base(driver) { }

        public void Open()
        {
            base.Open("?controller=cart&action=show");
            WaitUntilLoaded();
        }

        /// <summary>The cart is loaded when it shows either product lines or the empty-cart message.</summary>
        public void WaitUntilLoaded()
        {
            WaitUntil(() => Driver.FindElements(_lines).Count > 0 || Driver.FindElements(_emptyMessage).Count > 0,
                "Cart page did not show lines or the empty message");
        }

        public int LineCount => Driver.FindElements(_lines).Count;

        public List<CartLine> Lines =>
            Driver.FindElements(_lines).Select(line => new CartLine(
                line.FindElement(_lineName).Text.Trim(),
                string.Join(", ", line.FindElements(_lineOptions).Select(o => o.Text.Trim())),
                int.Parse(line.FindElement(_lineQuantity).GetDomProperty("value") ?? "0"))).ToList();

        /// <summary>The line for this product and size, or null if the cart does not have it.</summary>
        public CartLine? FindLine(string name, string size) => Lines.FirstOrDefault(l => l.Is(name, size));

        public bool IsEmptyMessageVisible => IsVisible(_emptyMessage);

        public string EmptyMessage => TextOf(_emptyMessage);

        /// <summary>Types a new quantity on the line for this product and size. With 0 the store removes the line.</summary>
        public void SetQuantity(string name, string size, int quantity)
        {
            var input = LineElement(name, size).FindElement(_lineQuantity);
            // Clear() does not empty this input (the store's quantity widget keeps the old value),
            // so delete the current digits with Backspace, as a user would, then type the new value.
            var current = input.GetDomProperty("value") ?? "";
            input.Click();
            input.SendKeys(Keys.End + string.Concat(Enumerable.Repeat(Keys.Backspace, current.Length)));
            input.SendKeys(quantity + Keys.Enter);
            WaitForAjax();

            if (quantity == 0)
                WaitUntil(() => FindLine(name, size) == null, "The line was not removed after setting quantity 0");
            else
                WaitUntil(() => FindLine(name, size)?.Quantity == quantity, $"Quantity did not change to {quantity}");
        }

        /// <summary>Clicks the minus button and waits until the quantity drops or the line disappears.</summary>
        public void ClickDecrease(string name, string size)
        {
            var before = FindLine(name, size)?.Quantity ?? 0;
            LineElement(name, size).FindElement(_lineDecrease).Click();
            if (before == 1)
                // From 1 the line first shows quantity 0, then the store removes it
                WaitUntil(() => FindLine(name, size) == null, "The line was not removed after minus at quantity 1");
            else
                WaitUntil(() => (FindLine(name, size)?.Quantity ?? 0) < before,
                    "The quantity did not go down after clicking minus");
        }

        public void RemoveLine(string name, string size)
        {
            LineElement(name, size).FindElement(_lineRemove).Click();
            WaitUntil(() => FindLine(name, size) == null, "The line was not removed");
        }

        private IWebElement LineElement(string name, string size)
        {
            var lines = Driver.FindElements(_lines);
            var all = Lines;
            var index = all.FindIndex(l => l.Is(name, size));
            if (index < 0)
                throw new NoSuchElementException(
                    $"No cart line for {name} size {size}. Cart: {string.Join("; ", all)}");
            return lines[index];
        }
    }
}
