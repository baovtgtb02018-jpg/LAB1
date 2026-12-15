using System;
using System.IO;
using Microsoft.Extensions.Configuration;

namespace Lab5.Config
{
    public static class ConfigReader
    {
        private static readonly Lazy<TestConfig> _configInstance = new Lazy<TestConfig>(LoadConfig);

        public static TestConfig Config => _configInstance.Value;

        private static TestConfig LoadConfig()
        {
            // Bẫy số 4 trong đề: Dùng AppContext.BaseDirectory để luôn trỏ đúng bin/Debug/...
            // KHÔNG dùng Directory.GetCurrentDirectory() vì sẽ lệch khi chạy bằng Test Explorer / terminal / CI
            string basePath = AppContext.BaseDirectory;

            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("Config/appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // Yêu cầu NuGet: Microsoft.Extensions.Configuration.Binder để dùng Get<TestConfig>()
            TestConfig? testConfig = configuration.GetSection("TestConfig").Get<TestConfig>();

            if (testConfig == null)
            {
                throw new InvalidOperationException("Không thể đọc cấu hình 'TestConfig' từ file Config/appsettings.json.");
            }

            return testConfig;
        }
    }
}
