using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CafePolyAutomationTest.Pages
{
    public class MenuPage : BasePage
    {
        private static readonly By MenuCountChipLocator = By.CssSelector(".menu-count-chip");
        private static readonly By SearchBoxLocator = By.Name("keyword");
        private static readonly By HeaderCartBtnLocator = By.Id("headerCartBtn");

        public MenuPage(IWebDriver driver, WebDriverWait wait, string baseUrl)
            : base(driver, wait, baseUrl)
        {
        }

        public void Open() => GoToPath("/CustomerOrder/Menu");

        public string GetMenuCountText() => Driver.FindElement(MenuCountChipLocator).Text;

        public bool IsSearchBoxDisplayed() => Driver.FindElement(SearchBoxLocator).Displayed;

        public void ClickHeaderCartButton() => Driver.FindElement(HeaderCartBtnLocator).Click();

        public bool WaitForLoginRedirectOrModal()
        {
            return Wait.Until(d =>
                d.Url.Contains("/Account/Login") ||
                d.PageSource.Contains("Đăng nhập"));
        }
    }
}
