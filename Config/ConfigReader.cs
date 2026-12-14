using Newtonsoft.Json.Linq;

namespace CsharpStore.Config
{
    /// <summary>
    /// Reads config.json once. The HEADLESS environment variable overrides
    /// the "headless" value, so CI can run without a window and without editing the file.
    /// </summary>
    public static class ConfigReader
    {
        private static readonly JObject Config = Load();

        private static JObject Load()
        {
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");
            return JObject.Parse(File.ReadAllText(path));
        }

        public static string BaseUrl =>
            Config["baseUrl"]?.ToString()
            ?? throw new InvalidOperationException("config.json has no baseUrl");

        public static string Browser => Config["browser"]?.ToString() ?? "chrome";

        public static bool Headless
        {
            get
            {
                var fromEnv = Environment.GetEnvironmentVariable("HEADLESS");
                if (!string.IsNullOrEmpty(fromEnv))
                    return fromEnv.Equals("true", StringComparison.OrdinalIgnoreCase);
                return Config["headless"]?.Value<bool>() ?? false;
            }
        }

        public static TimeSpan Timeout =>
            TimeSpan.FromSeconds(Config["timeoutSeconds"]?.Value<int>() ?? 10);
    }
}
