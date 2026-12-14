using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CafePolyAutomationTest.Pages
{
    public class LoginPage : BasePage
    {
        private static readonly By EmailInputLocator = By.Id("Email");
        private static readonly By PasswordInputLocator = By.Id("Password");
        private static readonly By SubmitBtnLocator = By.CssSelector("form button[type='submit']");
        private static readonly By ErrorSummaryLocator = By.CssSelector(".validation-summary-errors, .alert-danger");
        private static readonly By UserDropdownLocator = By.Id("userMenuDropdown");
        private static readonly By AdminDropdownLocator = By.CssSelector("#adminDropdown, #userMenuDropdown .badge-quanly");

        public LoginPage(IWebDriver driver, WebDriverWait wait, string baseUrl)
            : base(driver, wait, baseUrl)
        {
        }

        public void Open() => GoToPath("/Account/Login");

        public void Login(string email, string password)
        {
            Driver.FindElement(EmailInputLocator).SendKeys(email);
            Driver.FindElement(PasswordInputLocator).SendKeys(password);
            Driver.FindElement(SubmitBtnLocator).Click();
        }

        public bool IsErrorMessageDisplayed()
        {
            IWebElement summaryError = Wait.Until(d => d.FindElement(ErrorSummaryLocator));
            return summaryError.Displayed;
        }

        public bool IsCustomerMenuDisplayed()
        {
            IWebElement userDropdown = Wait.Until(d => d.FindElement(UserDropdownLocator));
            return userDropdown.Displayed;
        }

        public bool IsAdminMenuDisplayed()
        {
            IWebElement adminMenu = Wait.Until(d => d.FindElement(AdminDropdownLocator));
            return adminMenu.Displayed;
        }
    }
}
