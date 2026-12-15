using System;
using CafePolyAutomationTest.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;

namespace CafePolyAutomationTest.Core
{
    public static class DriverFactory
    {
        public static IWebDriver CreateDriver(TestConfig config)
        {
            IWebDriver driver;
            var browser = (config.Browser ?? "chrome").Trim().ToLowerInvariant();
            var commandTimeout = TimeSpan.FromSeconds(Math.Max(120, config.PageLoadTimeoutSeconds + 30));

            switch (browser)
            {
                case "edge":
                    var edgeOptions = new EdgeOptions();
                    if (config.Headless)
                    {
                        edgeOptions.AddArgument("--headless=new");
                        edgeOptions.AddArgument("--window-size=1920,1080");
                        edgeOptions.AddArgument("--no-sandbox");
                        edgeOptions.AddArgument("--disable-dev-shm-usage");
                    }
                    driver = new EdgeDriver(EdgeDriverService.CreateDefaultService(), edgeOptions, commandTimeout);
                    break;

                case "chrome":
                default:
                    var chromeOptions = new ChromeOptions();
                    if (config.Headless)
                    {
                        chromeOptions.AddArgument("--headless=new");
                        chromeOptions.AddArgument("--window-size=1920,1080");
                        chromeOptions.AddArgument("--no-sandbox");
                        chromeOptions.AddArgument("--disable-dev-shm-usage");
                    }
                    driver = new ChromeDriver(ChromeDriverService.CreateDefaultService(), chromeOptions, commandTimeout);
                    break;
            }

            if (!config.Headless)
            {
                driver.Manage().Window.Maximize();
            }

            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(config.PageLoadTimeoutSeconds);
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(config.ImplicitWaitSeconds);

            return driver;
        }
    }
}
