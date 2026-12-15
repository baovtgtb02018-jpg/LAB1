using System;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CafePolyAutomationTest.Pages
{
    public class ReservationPage : BasePage
    {
        private static readonly By SelectBookTableLocator = By.Id("selectBookTable");
        private static readonly By GuestsInputLocator = By.Id("inputGuests");
        private static readonly By WarningSeatsLocator = By.Id("tableWarningSeats");
        private static readonly By NameInputLocator = By.Id("CustomerName");
        private static readonly By PhoneInputLocator = By.Id("Phone");
        private static readonly By ArrivalTimeInputLocator = By.Id("ArrivalTime");
        private static readonly By NoteInputLocator = By.Id("Note");
        private static readonly By ConfirmBtnLocator = By.Id("btnSubmitBook");
        private static readonly By AlertDangerLocator = By.CssSelector(".alert-danger, .validation-summary-errors");
        private static readonly By AlertSuccessLocator = By.CssSelector(".alert-success");

        public ReservationPage(IWebDriver driver, WebDriverWait wait, string baseUrl)
            : base(driver, wait, baseUrl)
        {
        }

        public void Open() => GoToPath("/Reservation/Book");

        public bool HasAvailableTable() => GetTableOptionCount() > 1;

        public int GetTableOptionCount() =>
            new SelectElement(Driver.FindElement(SelectBookTableLocator)).Options.Count;

        public void SelectFirstAvailableTable() => SelectTableByIndex(1);

        public void SelectTableByIndex(int index) =>
            new SelectElement(Driver.FindElement(SelectBookTableLocator)).SelectByIndex(index);

        public void EnterName(string name) => Type(NameInputLocator, name);

        public void EnterPhone(string phone) => Type(PhoneInputLocator, phone);

        /// <summary>Đặt giờ đến bằng JS (ô datetime-local khó nhập bằng SendKeys). Phải cách hiện tại ≥ 15 phút (giờ VN UTC+7).</summary>
        public void EnterArrivalTime(DateTime time) =>
            SetValueByJs(ArrivalTimeInputLocator, time.ToString("yyyy-MM-dd'T'HH:mm"));

        public void EnterNote(string note) => Type(NoteInputLocator, note);

        public void ClickConfirm() => Click(ConfirmBtnLocator);

        /// <summary>Điền đủ form và gửi đặt bàn.</summary>
        public void BookTable(string name, string phone, DateTime arrival, int guests, int tableIndex, string note = "")
        {
            EnterName(name);
            EnterPhone(phone);
            EnterArrivalTime(arrival);
            SelectTableByIndex(tableIndex);
            EnterGuests(guests.ToString());
            if (!string.IsNullOrEmpty(note)) EnterNote(note);
            ClickConfirm();
        }

        public bool WaitForSubmitOutcome()
        {
            return new WebDriverWait(Driver, TimeSpan.FromSeconds(10)).Until(d =>
                !d.Url.Contains("/Reservation/Book", StringComparison.OrdinalIgnoreCase) ||
                d.FindElements(AlertSuccessLocator).Any(e => e.Displayed) ||
                d.FindElements(AlertDangerLocator).Any(e => e.Displayed && !string.IsNullOrWhiteSpace(e.Text)));
        }

        public string GetErrorAlertText()
        {
            var el = Driver.FindElements(AlertDangerLocator).FirstOrDefault(e => e.Displayed && !string.IsNullOrWhiteSpace(e.Text));
            return el?.Text.Trim() ?? string.Empty;
        }

        public bool IsSuccessDisplayed() =>
            !CurrentUrl.Contains("/Reservation/Book", StringComparison.OrdinalIgnoreCase) ||
            Driver.FindElements(AlertSuccessLocator).Any(e => e.Displayed);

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
