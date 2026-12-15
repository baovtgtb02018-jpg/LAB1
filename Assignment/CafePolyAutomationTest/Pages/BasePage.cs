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
            Driver.Navigate().GoToUrl($"{BaseUrl}{relativePath}");
        }
    }
}
