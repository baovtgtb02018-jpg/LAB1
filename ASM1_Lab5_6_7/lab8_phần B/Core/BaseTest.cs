using Lab8Capstone.Config;
using Lab8Capstone.Utilities;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;

namespace Lab8Capstone.Core
{
    public abstract class BaseTest
    {
        protected IWebDriver Driver => DriverFactory.GetDriver();
        protected TestConfig Config => ConfigReader.Config;

        [SetUp]
        public void SetUp()
        {
            TestLogger.Info($"Starting test with browser={Config.Browser}, headless={Config.Headless}");
            IWebDriver driver = DriverFactory.InitDriver(Config);
            driver.Navigate().GoToUrl(Config.BaseUrl);
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                TestStatus status = TestContext.CurrentContext.Result.Outcome.Status;
                string testName = TestContext.CurrentContext.Test.Name;

                if (status == TestStatus.Failed)
                {
                    TestLogger.Error($"Test failed: {TestContext.CurrentContext.Result.Message}");
                    string? screenshotPath = ScreenshotHelper.CaptureScreenshot(Driver, testName);
                    if (screenshotPath != null)
                    {
                        TestLogger.Info($"Saved failure screenshot: {screenshotPath}");
                    }
                }
                else
                {
                    TestLogger.Info($"Test finished with status: {status}");
                }
            }
            finally
            {
                DriverFactory.QuitDriver();
            }
        }
    }
}
