using Lab8Capstone.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace Lab8Capstone.Core
{
    public abstract class BasePage
    {
        protected readonly IWebDriver Driver;
        protected readonly WebDriverWait Wait;

        protected BasePage(IWebDriver driver)
        {
            Driver = driver ?? throw new ArgumentNullException(nameof(driver));
            TimeSpan timeout = TimeSpan.FromSeconds(ConfigReader.Config.TimeoutSeconds);
            Wait = new WebDriverWait(driver, timeout);
        }

        protected IWebElement FindElement(By locator)
        {
            return Wait.Until(ExpectedConditions.ElementIsVisible(locator));
        }

        protected IWebElement FindClickableElement(By locator)
        {
            return Wait.Until(ExpectedConditions.ElementToBeClickable(locator));
        }

        protected IReadOnlyCollection<IWebElement> FindElements(By locator)
        {
            Wait.Until(d => d.FindElements(locator).Count > 0);
            return Driver.FindElements(locator);
        }

        protected void Click(By locator)
        {
            FindClickableElement(locator).Click();
        }

        protected void Type(By locator, string text)
        {
            IWebElement element = FindElement(locator);
            element.Clear();
            element.SendKeys(text);
        }

        protected string GetText(By locator)
        {
            return FindElement(locator).Text.Trim();
        }

        protected bool IsElementDisplayed(By locator)
        {
            try
            {
                return FindElement(locator).Displayed;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        protected bool WaitForUrlContains(string fraction)
        {
            return Wait.Until(ExpectedConditions.UrlContains(fraction));
        }

        // --- HÀM MỚI THÊM ĐỂ CHỜ THÔNG BÁO LỖI ---
        public void WaitForErrorToAppear()
        {
            Wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("[data-test='error']")));
        }
    }
}