using AventStack.ExtentReports;

namespace CsharpStore.Utils
{
    /// <summary>Keeps the Extent test of the current thread, so steps go to the right test.</summary>
    public static class ExtentTestManager
    {
        private static readonly Dictionary<int, ExtentTest> Tests = new();
        private static readonly object Lock = new();

        private static int ThreadId => Environment.CurrentManagedThreadId;

        public static void CreateTest(string name, string description)
        {
            lock (Lock)
            {
                Tests[ThreadId] = ExtentManager.GetExtent().CreateTest(name, description);
            }
        }

        public static ExtentTest? GetTest()
        {
            lock (Lock)
            {
                return Tests.GetValueOrDefault(ThreadId);
            }
        }

        public static void RemoveTest()
        {
            lock (Lock)
            {
                Tests.Remove(ThreadId);
            }
        }

        public static void LogStep(string message) => GetTest()?.Info(message);
        public static void LogPass(string message) => GetTest()?.Pass(message);
        public static void LogFail(string message) => GetTest()?.Fail(message);
        public static void LogSkip(string message) => GetTest()?.Skip(message);
    }
}
