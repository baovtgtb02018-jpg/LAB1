using System.Threading;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CafePolyAutomationTest.Pages
{
    public abstract class BasePage
    {
        protected readonly IWebDriver Driver;
        protected readonly WebDriverWait Wait;
        protected readonly string BaseUrl;

        protected BasePage(IWebDriver driver, WebDriverWait wait, string baseUrl)
        {
            Driver = driver;
            Wait = wait;
            BaseUrl = baseUrl.TrimEnd('/');
        }

        public string CurrentUrl => Driver.Url;
        public string PageTitle => Driver.Title;
        public string PageSource => Driver.PageSource;

        public void GoToPath(string relativePath)
        {
            var url = $"{BaseUrl}{relativePath}";
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                Driver.Navigate().GoToUrl(url);
                if (!string.IsNullOrWhiteSpace(Driver.Title) && Driver.PageSource.Length > 300)
                {
                    return;
                }

                if (attempt < 3)
                {
                    Thread.Sleep(2500);
                }
            }
        }

        // ---- Helper dùng chung cho các page ----
        protected IWebElement Find(By locator) => Driver.FindElement(locator);

        protected IWebElement WaitVisible(By locator) =>
            Wait.Until(d =>
            {
                var el = d.FindElement(locator);
                return el.Displayed ? el : null;
            })!;

        protected void Click(By locator)
        {
            var el = Find(locator);
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", el);
            try
            {
                el.Click();
            }
            catch (ElementClickInterceptedException)
            {
                ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", el);
            }
        }

        protected void Type(By locator, string text)
        {
            var el = Find(locator);
            el.Clear();
            el.SendKeys(text);
        }

        /// <summary>Tìm ô input theo nhãn hiển thị (dùng khi chưa có id ổn định).</summary>
        protected static By InputByLabel(string label) =>
            By.XPath($"//label[contains(normalize-space(),'{label}')]/following::*[self::input or self::textarea or self::select][1]");

        protected void SetValueByJs(By locator, string value) =>
            ((IJavaScriptExecutor)Driver).ExecuteScript(
                "arguments[0].value = arguments[1];" +
                "arguments[0].dispatchEvent(new Event('input', {bubbles:true}));" +
                "arguments[0].dispatchEvent(new Event('change', {bubbles:true}));",
                Find(locator), value);
    }
}
