using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CafePolyAutomationTest.Pages
{
    public class ReservationPage : BasePage
    {
        private static readonly By SelectBookTableLocator = By.Id("selectBookTable");
        private static readonly By GuestsInputLocator = By.Id("inputGuests");
        private static readonly By WarningSeatsLocator = By.Id("tableWarningSeats");

        public ReservationPage(IWebDriver driver, WebDriverWait wait, string baseUrl)
            : base(driver, wait, baseUrl)
        {
        }

        public void Open() => GoToPath("/Reservation/Book");

        public bool HasAvailableTable()
        {
            var tableSelect = new SelectElement(Driver.FindElement(SelectBookTableLocator));
            return tableSelect.Options.Count > 1;
        }

        public void SelectFirstAvailableTable()
        {
            var tableSelect = new SelectElement(Driver.FindElement(SelectBookTableLocator));
            tableSelect.SelectByIndex(1);
        }

        public void EnterGuests(string guestsCount)
        {
            IWebElement guestsInput = Driver.FindElement(GuestsInputLocator);
            guestsInput.Clear();
            guestsInput.SendKeys(guestsCount);
        }

        public bool IsCapacityWarningDisplayed() => Driver.FindElement(WarningSeatsLocator).Displayed;

        public string GetCapacityWarningText() => Driver.FindElement(WarningSeatsLocator).Text;
    }
}
