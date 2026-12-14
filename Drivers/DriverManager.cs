using CsharpStore.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace CsharpStore.Drivers
{
    /// <summary>
    /// Creates one browser per test and closes it afterwards.
    /// Selenium Manager (built into Selenium 4) downloads the right ChromeDriver.
    /// </summary>
    public static class DriverManager
    {
        [ThreadStatic]
        private static IWebDriver? _driver;

        public static IWebDriver GetDriver()
        {
            return _driver ??= CreateDriver();
        }

        private static IWebDriver CreateDriver()
        {
            if (!ConfigReader.Browser.Equals("chrome", StringComparison.OrdinalIgnoreCase))
                throw new NotSupportedException($"Browser not supported yet: {ConfigReader.Browser}");

            var options = new ChromeOptions();
            options.AddArgument("--window-size=1920,1080");
            options.AddUserProfilePreference("credentials_enable_service", false);
            options.AddUserProfilePreference("profile.password_manager_enabled", false);
            if (ConfigReader.Headless)
                options.AddArgument("--headless=new");

            var driver = new ChromeDriver(options);

            // No implicit wait on purpose: every wait in this framework is explicit
            // (see BasePage). Mixing implicit and explicit waits makes timing unpredictable.
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(30);
            return driver;
        }

        public static void QuitDriver()
        {
            try
            {
                _driver?.Quit();
            }
            finally
            {
                _driver = null;
            }
        }
    }
}
