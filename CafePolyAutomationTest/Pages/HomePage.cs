using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CafePolyAutomationTest.Pages
{
    public class HomePage : BasePage
    {
        private static readonly By ExploreMenuBtnLocator = By.LinkText("Khám Phá Thực Đơn");
        private static readonly By BookTableBtnLocator = By.LinkText("Đặt Bàn Giữ Chỗ");
        private static readonly By NavMenuLinkLocator = By.LinkText("Thực đơn");
        private static readonly By NavBookLinkLocator = By.LinkText("Đặt bàn");
        private static readonly By NavLocationLinkLocator = By.LinkText("Địa chỉ quán");
        private static readonly By BodyLocator = By.TagName("body");

        public HomePage(IWebDriver driver, WebDriverWait wait, string baseUrl)
            : base(driver, wait, baseUrl)
        {
        }

        public bool IsExploreMenuButtonDisplayed() => Driver.FindElement(ExploreMenuBtnLocator).Displayed;

        public bool IsBookTableButtonDisplayed() => Driver.FindElement(BookTableBtnLocator).Displayed;

        public void ClickMenuNav() => Driver.FindElement(NavMenuLinkLocator).Click();

        public void ClickBookNav() => Driver.FindElement(NavBookLinkLocator).Click();

        public void ClickLocationNav() => Driver.FindElement(NavLocationLinkLocator).Click();

        public string GetBodyText() => Driver.FindElement(BodyLocator).Text;
    }
}
