using System;
using System.IO;
using System.Text.Json;
using NUnit.Framework;

namespace CafePolyAutomationTest.Config
{
    public class TestConfig
    {
        public string BaseUrl { get; set; } = "http://cafepoly.runasp.net";
        public string Browser { get; set; } = "chrome";
        public bool Headless { get; set; } = false;
        public int PageLoadTimeoutSeconds { get; set; } = 90;
        public int ImplicitWaitSeconds { get; set; } = 5;
        public int ExplicitWaitSeconds { get; set; } = 15;
        public string Environment { get; set; } = "cafepoly.runasp.net";
        public string ProjectName { get; set; } = "CafePolyAutomationTest";
        public string GroupName { get; set; } = "Cafe Nhóm 6";
        public string ConnectionString { get; set; } = string.Empty;
        public string UsersDataPath { get; set; } = "Data/users.json";

        private static int ReadInt(string name, int fallback)
        {
            var raw = TestContext.Parameters.Get(name);
            return int.TryParse(raw, out var value) && value > 0 ? value : fallback;
        }

        private static bool HasRealValue(string? value) =>
            !string.IsNullOrWhiteSpace(value) &&
            !value.Contains("YOUR_SERVER", StringComparison.OrdinalIgnoreCase);

        public static TestConfig Load()
        {
            var configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            var config = File.Exists(configPath)
                ? JsonSerializer.Deserialize<TestConfig>(File.ReadAllText(configPath), new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new TestConfig()
                : new TestConfig();

            var localConfigPath = Path.Combine(AppContext.BaseDirectory, "appsettings.Local.json");
            var localConnStr = File.Exists(localConfigPath)
                ? (JsonSerializer.Deserialize<TestConfig>(File.ReadAllText(localConfigPath), new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                })?.ConnectionString ?? string.Empty)
                : string.Empty;

            // Ưu tiên đọc từ TestContext.Parameters (.runsettings / CLI override) trước
            var runUrl = TestContext.Parameters.Get("BaseUrl");
            if (!string.IsNullOrWhiteSpace(runUrl))
            {
                config.BaseUrl = runUrl.TrimEnd('/');
            }

            var runBrowser = TestContext.Parameters.Get("Browser");
            if (!string.IsNullOrWhiteSpace(runBrowser))
            {
                config.Browser = runBrowser;
            }

            var runHeadless = TestContext.Parameters.Get("Headless");
            if (!string.IsNullOrWhiteSpace(runHeadless) && bool.TryParse(runHeadless, out var isHeadless))
            {
                config.Headless = isHeadless;
            }

            config.PageLoadTimeoutSeconds = ReadInt("PageLoadTimeoutSeconds", config.PageLoadTimeoutSeconds);
            config.ImplicitWaitSeconds = ReadInt("ImplicitWaitSeconds", config.ImplicitWaitSeconds);
            config.ExplicitWaitSeconds = ReadInt("ExplicitWaitSeconds", config.ExplicitWaitSeconds);

            var runEnv = TestContext.Parameters.Get("Environment");
            if (!string.IsNullOrWhiteSpace(runEnv))
            {
                config.Environment = runEnv;
            }

            var envConnStr = System.Environment.GetEnvironmentVariable("CAFE_CONNECTION_STRING");
            var runConnStr = TestContext.Parameters.Get("ConnectionString");
            if (HasRealValue(envConnStr))
            {
                config.ConnectionString = envConnStr!;
            }
            else if (HasRealValue(localConnStr))
            {
                config.ConnectionString = localConnStr;
            }
            else if (HasRealValue(runConnStr))
            {
                config.ConnectionString = runConnStr!;
            }

            var runUsersPath = TestContext.Parameters.Get("UsersDataPath");
            if (!string.IsNullOrWhiteSpace(runUsersPath))
            {
                config.UsersDataPath = runUsersPath;
            }

            return config;
        }
    }

    public class UserCredential
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class UsersData
    {
        public UserCredential Customer { get; set; } = new();
        public UserCredential Manager { get; set; } = new();
        public UserCredential InvalidLogin { get; set; } = new();

        public static UsersData Load(string? usersDataPath = null)
        {
            var relativePath = string.IsNullOrWhiteSpace(usersDataPath) ? Path.Combine("Data", "users.json") : usersDataPath;
            var normalizedRelative = relativePath.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
            var dataPath = Path.IsPathRooted(normalizedRelative)
                ? normalizedRelative
                : Path.Combine(AppContext.BaseDirectory, normalizedRelative);

            UsersData users;
            if (File.Exists(dataPath))
            {
                users = JsonSerializer.Deserialize<UsersData>(File.ReadAllText(dataPath), new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new UsersData();
            }
            else
            {
                users = new UsersData();
            }

            // Override tài khoản nếu được cấu hình trong .runsettings / CLI
            var customerEmail = TestContext.Parameters.Get("CustomerEmail");
            var customerPassword = TestContext.Parameters.Get("CustomerPassword");
            if (!string.IsNullOrWhiteSpace(customerEmail))
            {
                users.Customer.Email = customerEmail;
            }
            if (!string.IsNullOrWhiteSpace(customerPassword))
            {
                users.Customer.Password = customerPassword;
            }

            var managerEmail = TestContext.Parameters.Get("ManagerEmail");
            var managerPassword = TestContext.Parameters.Get("ManagerPassword");
            if (!string.IsNullOrWhiteSpace(managerEmail))
            {
                users.Manager.Email = managerEmail;
            }
            if (!string.IsNullOrWhiteSpace(managerPassword))
            {
                users.Manager.Password = managerPassword;
            }

            return users;
        }
    }
}
