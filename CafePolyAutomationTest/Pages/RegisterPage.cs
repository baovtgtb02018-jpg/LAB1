using System;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CafePolyAutomationTest.Pages
{
    public class RegisterPage : BasePage
    {
        private static readonly By FullNameInputLocator = By.Id("FullName");
        private static readonly By PhoneInputLocator = By.Id("Phone");
        private static readonly By EmailInputLocator = By.Id("Email");
        private static readonly By PasswordInputLocator = By.Id("Password");
        private static readonly By ConfirmPasswordInputLocator = By.Id("ConfirmPassword");
        private static readonly By SubmitBtnLocator = By.CssSelector("form[action='/Account/Register'] button[type='submit']");
        private static readonly By ErrorLocator = By.CssSelector(".validation-summary-errors, .alert-danger, span.field-validation-error");

        public RegisterPage(IWebDriver driver, WebDriverWait wait, string baseUrl)
            : base(driver, wait, baseUrl)
        {
        }

        public void Open() => GoToPath("/Account/Register");

        public void Register(string fullName, string phone, string email, string password, string confirmPassword)
        {
            FillField(FullNameInputLocator, fullName);
            FillField(PhoneInputLocator, phone);
            FillField(EmailInputLocator, email);
            FillField(PasswordInputLocator, password);
            FillField(ConfirmPasswordInputLocator, confirmPassword);

            var submitBtn = Wait.Until(d => d.FindElement(SubmitBtnLocator));
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", submitBtn);
            submitBtn.Click();
        }

        public bool IsErrorDisplayed()
        {
            var shortWait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
            shortWait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            return shortWait.Until(d =>
                d.FindElements(ErrorLocator).Any(e => e.Displayed && !string.IsNullOrWhiteSpace(e.Text)));
        }

        private void FillField(By locator, string value)
        {
            var el = Wait.Until(d => d.FindElement(locator));
            el.Clear();
            if (!string.IsNullOrEmpty(value))
            {
                el.SendKeys(value);
            }
        }
    }
}
