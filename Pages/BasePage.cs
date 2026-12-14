using CsharpStore.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CsharpStore.Pages
{
    /// <summary>
    /// Shared helpers for every page object. All waiting happens here, with explicit
    /// waits that poll for a condition, so no page or test needs Thread.Sleep.
    /// </summary>
    public abstract class BasePage
    {
        protected readonly IWebDriver Driver;

        protected BasePage(IWebDriver driver)
        {
            Driver = driver;
        }

        // ========== Navigation ==========

        /// <summary>Opens the store with a query string, e.g. "?controller=cart&amp;action=show".</summary>
        protected void Open(string query = "")
        {
            Driver.Navigate().GoToUrl(ConfigReader.BaseUrl + query);
            WaitForPageLoad();
        }

        public string Url => Driver.Url;

        // ========== Waits ==========

        /// <summary>Waits until the condition is true, or fails the test with the given message.</summary>
        protected void WaitUntil(Func<bool> condition, string failureMessage, TimeSpan? timeout = null)
        {
            var wait = new WebDriverWait(Driver, timeout ?? ConfigReader.Timeout)
            {
                Message = failureMessage
            };
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            wait.Until(_ => condition());
        }

        protected IWebElement WaitForVisible(By locator)
        {
            IWebElement? found = null;
            WaitUntil(() =>
            {
                found = Driver.FindElements(locator).FirstOrDefault(e => e.Displayed);
                return found != null;
            }, $"Element not visible: {locator}");
            return found!;
        }

        protected IWebElement WaitForClickable(By locator)
        {
            IWebElement? found = null;
            WaitUntil(() =>
            {
                found = Driver.FindElements(locator).FirstOrDefault(e => e.Displayed && e.Enabled);
                return found != null;
            }, $"Element not clickable: {locator}");
            return found!;
        }

        protected void WaitForInvisible(By locator)
        {
            WaitUntil(() => !Driver.FindElements(locator).Any(e => e.Displayed),
                $"Element still visible: {locator}");
        }

        protected void WaitForPageLoad()
        {
            WaitUntil(() => Js("return document.readyState")?.ToString() == "complete",
                "Page did not finish loading");
        }

        /// <summary>The store uses jQuery for AJAX; wait until no request is running.</summary>
        protected void WaitForAjax()
        {
            WaitUntil(() => Js("return window.jQuery ? jQuery.active === 0 : true") is true,
                "AJAX requests did not finish");
        }

        // ========== Actions ==========

        protected void Click(By locator)
        {
            WaitForClickable(locator).Click();
        }

        protected void Type(By locator, string text)
        {
            var element = WaitForVisible(locator);
            element.Clear();
            element.SendKeys(text);
        }

        protected string TextOf(By locator)
        {
            return WaitForVisible(locator).Text.Trim();
        }

        /// <summary>Returns true if the element becomes visible within a short time. For checks, not for waiting.</summary>
        protected bool IsVisible(By locator, int seconds = 3)
        {
            try
            {
                WaitUntil(() => Driver.FindElements(locator).Any(e => e.Displayed),
                    "", TimeSpan.FromSeconds(seconds));
                return true;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        protected object? Js(string script, params object[] args)
        {
            return ((IJavaScriptExecutor)Driver).ExecuteScript(script, args);
        }
    }
}
