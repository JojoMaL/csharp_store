using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports.Reporter.Configuration;
using CsharpStore.Config;

namespace CsharpStore.Utils
{
    /// <summary>Creates the Extent HTML report once per run and writes it at the end.</summary>
    public static class ExtentManager
    {
        private static ExtentReports? _extent;
        private static string _reportPath = string.Empty;

        public static ExtentReports GetExtent()
        {
            if (_extent != null)
                return _extent;

            var dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports");
            Directory.CreateDirectory(dir);
            _reportPath = Path.Combine(dir, $"TestReport_{DateTime.Now:yyyyMMdd_HHmmss}.html");

            var html = new ExtentHtmlReporter(_reportPath);
            html.Config.Theme = Theme.Dark;
            html.Config.DocumentTitle = "Test Store - Automation Report";
            html.Config.ReportName = "Test Store - Selenium C# results";
            html.Config.Encoding = "UTF-8";

            _extent = new ExtentReports();
            _extent.AttachReporter(html);
            _extent.AddSystemInfo("Base URL", ConfigReader.BaseUrl);
            _extent.AddSystemInfo("Browser", ConfigReader.Browser + (ConfigReader.Headless ? " (headless)" : ""));
            _extent.AddSystemInfo("OS", Environment.OSVersion.ToString());
            _extent.AddSystemInfo(".NET", Environment.Version.ToString());

            return _extent;
        }

        public static void FlushReport()
        {
            _extent?.Flush();
            Console.WriteLine($"Extent report: {_reportPath}");
        }
    }
}
