using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CafePolyAutomationTest.Pages
{
    public class HomePage : BasePage
    {
        private static readonly By ExploreMenuBtnLocator = By.LinkText("Xem thực đơn");
        private static readonly By BookTableBtnLocator = By.LinkText("Đặt bàn trước");
        private static readonly By NavMenuLinkLocator = By.LinkText("Thực đơn");
        private static readonly By NavBookLinkLocator = By.LinkText("Đặt bàn");
        private static readonly By NavLocationLinkLocator = By.LinkText("Địa chỉ quán");
        private static readonly By BodyLocator = By.TagName("body");

        public HomePage(IWebDriver driver, WebDriverWait wait, string baseUrl)
            : base(driver, wait, baseUrl)
        {
        }

        public bool IsExploreMenuButtonDisplayed() => WaitForDisplayed(ExploreMenuBtnLocator);

        public bool IsBookTableButtonDisplayed() => WaitForDisplayed(BookTableBtnLocator);

        private bool WaitForDisplayed(By locator)
        {
            return Wait.Until(d =>
            {
                var el = d.FindElements(locator).FirstOrDefault();
                return el != null && el.Displayed;
            });
        }

        public void ClickMenuNav() => Driver.FindElement(NavMenuLinkLocator).Click();

        public void ClickBookNav() => Driver.FindElement(NavBookLinkLocator).Click();

        public void ClickLocationNav() => Driver.FindElement(NavLocationLinkLocator).Click();

        public string GetBodyText() => Driver.FindElement(BodyLocator).Text;
    }
}
