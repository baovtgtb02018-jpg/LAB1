using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CafePolyAutomationTest.Pages
{
    public class RegisterPage : BasePage
    {
        // Id lấy từ F12 trang /Account/Register
        private static readonly By FullNameInputLocator = By.Id("FullName");
        private static readonly By PhoneInputLocator = By.Id("Phone");
        private static readonly By EmailInputLocator = By.Id("Email");
        private static readonly By PasswordInputLocator = By.Id("Password");
        private static readonly By ConfirmPasswordInputLocator = By.Id("ConfirmPassword");
        private static readonly By SubmitBtnLocator = By.XPath("//button[@type='submit' and contains(normalize-space(.),'Hoàn Tất Đăng Ký')]");
        private static readonly By ErrorLocator = By.CssSelector(".validation-summary-errors, .field-validation-error, .text-danger, .alert-danger");

        public RegisterPage(IWebDriver driver, WebDriverWait wait, string baseUrl)
            : base(driver, wait, baseUrl)
        {
        }

        public void Open() => GoToPath("/Account/Register");

        public void Register(string fullName, string phone, string email, string password, string confirmPassword)
        {
            Type(FullNameInputLocator, fullName);
            Type(PhoneInputLocator, phone);
            Type(EmailInputLocator, email);
            Type(PasswordInputLocator, password);
            Type(ConfirmPasswordInputLocator, confirmPassword);
            Click(SubmitBtnLocator);
        }

        public bool IsErrorMessageDisplayed()
        {
            try
            {
                return Wait.Until(d => d.FindElements(ErrorLocator)
                    .Any(e => e.Displayed && !string.IsNullOrWhiteSpace(e.Text)));
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        /// <summary>Tên mà DangKyTests (TC18-TC23) gọi; dùng chung logic với IsErrorMessageDisplayed().</summary>
        public bool IsErrorDisplayed() => IsErrorMessageDisplayed();
    }
}
