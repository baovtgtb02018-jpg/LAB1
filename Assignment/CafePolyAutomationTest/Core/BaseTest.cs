using System;
using System.IO;
using System.Linq;
using CafePolyAutomationTest.Config;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CafePolyAutomationTest.Core
{
    public abstract class BaseTest
    {
        protected IWebDriver Driver { get; private set; } = null!;
        protected WebDriverWait Wait { get; private set; } = null!;
        protected TestConfig Config { get; private set; } = null!;
        protected UsersData Users { get; private set; } = null!;

        protected virtual bool NavigateToHomeOnSetup => true;

        [SetUp]
        public virtual void Setup()
        {
            Config = TestConfig.Load();
            Users = UsersData.Load(Config.UsersDataPath);

            DatabaseHelper.LogDatabaseStatus(Config, Users.Customer.Email);

            Driver = DriverFactory.CreateDriver(Config);
            Driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(Config.PageLoadTimeoutSeconds);
            Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(Config.ImplicitWaitSeconds);

            Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(Config.ExplicitWaitSeconds));

            if (NavigateToHomeOnSetup)
            {
                for (int attempt = 1; attempt <= 3; attempt++)
                {
                    Driver.Navigate().GoToUrl(Config.BaseUrl);
                    if (!string.IsNullOrWhiteSpace(Driver.Title) && Driver.PageSource.Length > 300)
                    {
                        break;
                    }

                    if (attempt < 3)
                    {
                        System.Threading.Thread.Sleep(2500);
                    }
                }
            }
        }

        [TearDown]
        public virtual void TearDown()
        {
            EmitTestMetadata();
            CaptureScreenshot();

            if (Driver != null)
            {
                try
                {
                    Driver.Quit();
                }
                finally
                {
                    Driver.Dispose();
                }
            }
        }

        private static void EmitTestMetadata()
        {
            try
            {
                var props = TestContext.CurrentContext.Test.Properties;
                var useCase = props.ContainsKey("UseCase") ? props["UseCase"].FirstOrDefault()?.ToString() ?? "" : "";
                var testType = props.ContainsKey("TestType") ? props["TestType"].FirstOrDefault()?.ToString() ?? "" : "";
                var description = props.ContainsKey("Description") ? props["Description"].FirstOrDefault()?.ToString() ?? "" : "";

                if (!string.IsNullOrWhiteSpace(useCase) || !string.IsNullOrWhiteSpace(testType) || !string.IsNullOrWhiteSpace(description))
                {
                    TestContext.WriteLine($"META_USECASE: {useCase}");
                    TestContext.WriteLine($"META_TESTTYPE: {testType}");
                    TestContext.WriteLine($"META_DESCRIPTION: {description}");
                }
            }
            catch
            {
                // Bỏ qua nếu không đọc được metadata
            }
        }

        private void CaptureScreenshot()
        {
            if (Driver is not ITakesScreenshot screenshotDriver)
            {
                return;
            }

            try
            {
                var testName = TestContext.CurrentContext.Test.MethodName ?? TestContext.CurrentContext.Test.Name;
                var safeName = string.Concat(testName.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));

                var projectDir = ResolveProjectDirectory();
                var screenshotsDir = Path.Combine(projectDir, "TestResults", "Screenshots");
                Directory.CreateDirectory(screenshotsDir);

                var screenshotPath = Path.Combine(screenshotsDir, $"{safeName}.png");
                var screenshot = screenshotDriver.GetScreenshot();
                screenshot.SaveAsFile(screenshotPath);

                TestContext.AddTestAttachment(screenshotPath, $"Screenshot ({TestContext.CurrentContext.Result.Outcome.Status})");
                TestContext.WriteLine($"SCREENSHOT: Screenshots/{safeName}.png");
            }
            catch (Exception ex)
            {
                TestContext.WriteLine($"SCREENSHOT_ERROR: {ex.Message}");
            }
        }

        private static string ResolveProjectDirectory()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (dir.GetFiles("*.csproj").Any())
                {
                    return dir.FullName;
                }
                dir = dir.Parent;
            }
            return Directory.GetCurrentDirectory();
        }
    }
}
