using Lab8Capstone.Core;
using OpenQA.Selenium;

namespace Lab8Capstone.Pages
{
    public class CheckoutPage : BasePage
    {
        private readonly By _firstName = By.CssSelector("[data-test='firstName']");
        private readonly By _lastName = By.CssSelector("[data-test='lastName']");
        private readonly By _postalCode = By.CssSelector("[data-test='postalCode']");
        private readonly By _continueBtn = By.CssSelector("[data-test='continue']");
        private readonly By _finishBtn = By.CssSelector("[data-test='finish']");
        private readonly By _errorMsg = By.CssSelector("[data-test='error']");
        private readonly By _completeHeader = By.CssSelector("[data-test='complete-header']");
        private readonly By _totalLabel = By.CssSelector("[data-test='total-label']");

        public CheckoutPage(IWebDriver driver) : base(driver) { }

        public void FillInfo(string first, string last, string zip)
        {
            if (!string.IsNullOrEmpty(first)) Type(_firstName, first);
            if (!string.IsNullOrEmpty(last)) Type(_lastName, last);
            if (!string.IsNullOrEmpty(zip)) Type(_postalCode, zip);
        }

        public CheckoutPage Continue()
        {
            Click(_continueBtn);
            return this;
        }

        public void Finish() => Click(_finishBtn);

        public string GetError() => GetText(_errorMsg);
        public bool IsErrorDisplayed() => IsElementDisplayed(_errorMsg);
        public string GetCompleteHeader() => GetText(_completeHeader);
        public string GetTotal() => GetText(_totalLabel);
    }
}