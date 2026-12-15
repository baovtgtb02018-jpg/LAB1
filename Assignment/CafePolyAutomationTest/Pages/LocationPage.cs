using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CafePolyAutomationTest.Pages
{
    public class LocationPage : BasePage
    {
        public LocationPage(IWebDriver driver, WebDriverWait wait, string baseUrl)
            : base(driver, wait, baseUrl)
        {
        }

        public void Open() => GoToPath("/Home/Location");

        public bool ContainsAddress(string address) =>
            Driver.FindElement(By.TagName("body")).Text.Contains(address);
    }
}
