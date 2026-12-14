using CsharpStore.Utils;
using NUnit.Framework;

namespace CsharpStore.Tests
{
    /// <summary>
    /// Runs once per test run (not per test). NUnit applies a SetUpFixture to every
    /// test in the same namespace, which is all of them. It writes the Extent HTML
    /// report to disk after the last test.
    /// </summary>
    [SetUpFixture]
    public class GlobalTestSetup
    {
        [OneTimeSetUp]
        public void BeforeAllTests()
        {
            ExtentManager.GetExtent();
        }

        [OneTimeTearDown]
        public void AfterAllTests()
        {
            ExtentManager.FlushReport();
        }
    }
}
