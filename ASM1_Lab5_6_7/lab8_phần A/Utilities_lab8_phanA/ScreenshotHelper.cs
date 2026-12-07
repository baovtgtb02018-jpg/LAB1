using OpenQA.Selenium;

namespace Lab8Capstone.Utilities
{
    public static class ScreenshotHelper
    {
        public static string? CaptureScreenshot(IWebDriver driver, string testName)
        {
            if (driver is not ITakesScreenshot takesScreenshot)
            {
                return null;
            }

            string folder = Path.Combine(AppContext.BaseDirectory, "TestResults", "screenshots");
            Directory.CreateDirectory(folder);

            string safeName = SanitizeFileName(testName);
            string fileName = $"{safeName}_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png";
            string fullPath = Path.Combine(folder, fileName);

            Screenshot screenshot = takesScreenshot.GetScreenshot();
            screenshot.SaveAsFile(fullPath);

            TestContext.AddTestAttachment(fullPath, $"Failure screenshot for {testName}");
            return fullPath;
        }

        private static string SanitizeFileName(string name)
        {
            char[] invalidChars = Path.GetInvalidFileNameChars();
            return string.Concat(name.Select(ch => invalidChars.Contains(ch) ? '_' : ch));
        }
    }
}
