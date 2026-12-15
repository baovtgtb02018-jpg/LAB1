using Lab8Capstone.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;

namespace Lab8Capstone.Core
{
    public static class DriverFactory
    {
        // ThreadLocal đảm bảo mỗi luồng chạy song song sở hữu một IWebDriver riêng biệt
        private static readonly ThreadLocal<IWebDriver?> _driver = new();

        public static IWebDriver GetDriver()
        {
            return _driver.Value
                ?? throw new InvalidOperationException("WebDriver has not been initialized for the current thread.");
        }

        public static IWebDriver InitDriver(TestConfig config)
        {
            IWebDriver driver = CreateDriver(config);
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(Math.Max(config.TimeoutSeconds * 3, 30));

            if (!config.Headless)
            {
                driver.Manage().Window.Size = new System.Drawing.Size(config.WindowWidth, config.WindowHeight);
            }

            _driver.Value = driver;
            return driver;
        }

        public static void QuitDriver()
        {
            IWebDriver? driver = _driver.Value;
            if (driver == null)
            {
                return;
            }

            try
            {
                driver.Quit();
            }
            finally
            {
                driver.Dispose();
                _driver.Value = null;
            }
        }

        private static IWebDriver CreateDriver(TestConfig config)
        {
            string browser = config.Browser.Trim().ToLowerInvariant();
            return browser switch
            {
                "chrome" => CreateChromeDriver(config),
                "edge" => CreateEdgeDriver(config),
                "firefox" => CreateFirefoxDriver(config),
                _ => throw new NotSupportedException($"Browser '{config.Browser}' is not supported. Use Chrome, Edge, or Firefox.")
            };
        }

        private static ChromeDriver CreateChromeDriver(TestConfig config)
        {
            ChromeOptions options = new();
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--disable-gpu");
            options.AddArgument($"--window-size={config.WindowWidth},{config.WindowHeight}");
            options.AddUserProfilePreference("credentials_enable_service", false);
            options.AddUserProfilePreference("profile.password_manager_enabled", false);

            if (config.Headless)
            {
                options.AddArgument("--headless=new");
            }

            return new ChromeDriver(options);
        }

        private static EdgeDriver CreateEdgeDriver(TestConfig config)
        {
            EdgeOptions options = new();
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument($"--window-size={config.WindowWidth},{config.WindowHeight}");

            if (config.Headless)
            {
                options.AddArgument("--headless=new");
            }

            return new EdgeDriver(options);
        }

        private static FirefoxDriver CreateFirefoxDriver(TestConfig config)
        {
            FirefoxOptions options = new();
            if (config.Headless)
            {
                options.AddArgument("--headless");
            }
            options.AddArgument($"--width={config.WindowWidth}");
            options.AddArgument($"--height={config.WindowHeight}");

            return new FirefoxDriver(options);
        }
    }
}
