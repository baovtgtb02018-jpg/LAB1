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

        private void ClickNavLink(By locator, string expectedUrlPart)
        {
            var js = (IJavaScriptExecutor)Driver;
            Wait.Until(d => Equals(js.ExecuteScript("return document.readyState"), "complete"));
            js.ExecuteScript("window.scrollTo(0, 0);");
            WaitVisible(locator);
            Click(locator);
            Wait.Until(d => d.Url.Contains(expectedUrlPart));
        }

        public void ClickMenuNav() => ClickNavLink(NavMenuLinkLocator, "/CustomerOrder/Menu");

        public void ClickBookNav() => ClickNavLink(NavBookLinkLocator, "/Reservation/Book");

        public void ClickLocationNav() => ClickNavLink(NavLocationLinkLocator, "/Home/Location");

        public string GetBodyText() => Driver.FindElement(BodyLocator).Text;
    }
}
