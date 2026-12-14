using Allure.Net.Commons;
using Allure.NUnit;
using CsharpStore.Drivers;
using CsharpStore.Utils;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;

namespace CsharpStore.Tests
{
    /// <summary>
    /// Every test class inherits from this. It opens a fresh browser before each test,
    /// closes it after, and on failure attaches a screenshot to both reports.
    /// </summary>
    [AllureNUnit]
    public abstract class BaseTest
    {
        protected IWebDriver Driver = null!;

        [SetUp]
        public void SetUp()
        {
            var test = TestContext.CurrentContext.Test;
            var categories = string.Join(", ", test.Properties["Category"]);
            ExtentTestManager.CreateTest(test.Name, $"{GetType().Name} | {categories}");

            Driver = DriverManager.GetDriver();
        }

        [TearDown]
        public void TearDown()
        {
            var result = TestContext.CurrentContext.Result;
            try
            {
                switch (result.Outcome.Status)
                {
                    case TestStatus.Failed:
                        ExtentTestManager.LogFail(result.Message ?? "Test failed");
                        TakeScreenshot();
                        break;
                    case TestStatus.Skipped:
                        ExtentTestManager.LogSkip(result.Message ?? "Test skipped");
                        break;
                    case TestStatus.Passed:
                        ExtentTestManager.LogPass("Test passed");
                        break;
                }
            }
            finally
            {
                DriverManager.QuitDriver();
                ExtentTestManager.RemoveTest();
            }
        }

        /// <summary>
        /// Records a step in the console, the Allure report and the Extent report.
        /// Use it for the actions of a test, not for every check.
        /// </summary>
        protected static void Step(string name)
        {
            TestContext.Progress.WriteLine($"  > {name}");
            AllureApi.Step(name);
            ExtentTestManager.LogStep(name);
        }

        private void TakeScreenshot()
        {
            try
            {
                var screenshot = ((ITakesScreenshot)Driver).GetScreenshot();
                var dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Screenshots");
                Directory.CreateDirectory(dir);
                var path = Path.Combine(dir, $"{TestContext.CurrentContext.Test.Name}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                screenshot.SaveAsFile(path);

                AllureApi.AddAttachment("Screenshot on failure", "image/png", screenshot.AsByteArray);
                ExtentTestManager.GetTest()?.AddScreenCaptureFromPath(path);
                TestContext.AddTestAttachment(path);
            }
            catch (WebDriverException ex)
            {
                TestContext.Progress.WriteLine($"Could not take screenshot: {ex.Message}");
            }
        }
    }
}
