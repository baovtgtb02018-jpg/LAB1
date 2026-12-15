using Microsoft.Extensions.Configuration;

namespace Lab8Capstone.Config
{
    public static class ConfigReader
    {
        private static readonly Lazy<TestConfig> _configInstance = new(LoadConfig);

        public static TestConfig Config => _configInstance.Value;

        private static TestConfig LoadConfig()
        {
            string basePath = AppContext.BaseDirectory;

            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("Config/appsettings.json", optional: false, reloadOnChange: false)
                .Build();

            TestConfig testConfig = configuration.GetSection("TestConfig").Get<TestConfig>()
                ?? throw new InvalidOperationException("Cannot load 'TestConfig' from Config/appsettings.json.");

            // Cho phép ghi đè qua biến môi trường (hữu ích khi chạy trên CI/CD hoặc local)
            string? browserEnv = Environment.GetEnvironmentVariable("TEST_BROWSER");
            if (!string.IsNullOrWhiteSpace(browserEnv))
            {
                testConfig.Browser = browserEnv;
            }

            string? headlessEnv = Environment.GetEnvironmentVariable("TEST_HEADLESS");
            if (bool.TryParse(headlessEnv, out bool headless))
            {
                testConfig.Headless = headless;
            }
            else if (string.Equals(Environment.GetEnvironmentVariable("CI"), "true", StringComparison.OrdinalIgnoreCase))
            {
                testConfig.Headless = true;
            }

            if (string.IsNullOrWhiteSpace(testConfig.BaseUrl))
            {
                throw new InvalidOperationException("TestConfig:BaseUrl must not be empty.");
            }

            return testConfig;
        }
    }
}
