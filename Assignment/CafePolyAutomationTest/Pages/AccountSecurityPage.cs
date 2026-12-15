using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CafePolyAutomationTest.Pages
{
    /// <summary>
    /// Page Object dùng chung cho các màn hình tài khoản & bảo mật (UC01 RBAC, UC02 Quên MK, UC03 Đổi MK, UC04 Hồ sơ).
    /// </summary>
    public class AccountSecurityPage : BasePage
    {
        private static readonly By ForgotEmailLocator = By.Id("Email");
        private static readonly By LockedLoginEmailLocator = By.Id("LockedLoginEmail");
        private static readonly By ForgotSubmitLocator = By.CssSelector("form[action*='ForgotPassword'] button[type='submit']");
        private static readonly By ForgotEmailErrorLocator = By.CssSelector("[data-valmsg-for='Email']");

        private static readonly By CurrentPwdLocator = By.Id("CurrentPassword");
        private static readonly By NewPwdLocator = By.Id("NewPassword");
        private static readonly By ConfirmPwdLocator = By.Id("ConfirmPassword");
        private static readonly By ChangePwdSubmitLocator = By.CssSelector("form[action*='ChangePassword'] button[type='submit']");
        private static readonly By ConfirmPwdErrorLocator = By.CssSelector("[data-valmsg-for='ConfirmPassword']");

        private static readonly By FullNameLocator = By.Id("FullName");
        private static readonly By ProfileEmailLocator = By.Id("Email");
        private static readonly By ProfileSubmitLocator = By.CssSelector("form[action*='Profile'] button[type='submit']");
        private static readonly By FullNameErrorLocator = By.CssSelector("[data-valmsg-for='FullName']");

        public AccountSecurityPage(IWebDriver driver, WebDriverWait wait, string baseUrl)
            : base(driver, wait, baseUrl)
        {
        }

        public void OpenForgotPassword() => GoToPath("/Account/ForgotPassword");

        public bool IsForgotPasswordFormReady()
        {
            var emailEl = WaitVisible(ForgotEmailLocator);
            var lockedExists = Driver.FindElements(LockedLoginEmailLocator).Count > 0;
            var submitVisible = WaitVisible(ForgotSubmitLocator).Displayed;
            return emailEl.Displayed && lockedExists && submitVisible;
        }

        public void SubmitEmptyForgotPassword()
        {
            var emailEl = WaitVisible(ForgotEmailLocator);
            emailEl.Clear();
            Click(ForgotSubmitLocator);
        }

        public string GetForgotEmailValidationMessage() =>
            Driver.FindElements(ForgotEmailErrorLocator).FirstOrDefault()?.Text.Trim() ?? string.Empty;

        public void OpenChangePassword() => GoToPath("/Account/ChangePassword");

        public bool IsChangePasswordFormReady() =>
            WaitVisible(CurrentPwdLocator).Displayed &&
            WaitVisible(NewPwdLocator).Displayed &&
            WaitVisible(ConfirmPwdLocator).Displayed;

        private void TypeSafe(By locator, string text)
        {
            var el = WaitVisible(locator);
            el.Click();
            el.Clear();
            el.SendKeys(text);
            if ((el.GetAttribute("value") ?? string.Empty) != text)
            {
                SetValueByJs(locator, text);
            }
        }

        public void SubmitMismatchChangePassword(string currentPwd, string newPwd, string mismatchConfirm)
        {
            var js = (IJavaScriptExecutor)Driver;
            Wait.Until(d => Equals(js.ExecuteScript("return document.readyState"), "complete"));
            TypeSafe(CurrentPwdLocator, currentPwd);
            TypeSafe(NewPwdLocator, newPwd);
            TypeSafe(ConfirmPwdLocator, mismatchConfirm);
            var btn = WaitVisible(ChangePwdSubmitLocator);
            js.ExecuteScript("arguments[0].scrollIntoView({block:'center'}); arguments[0].click();", btn);
        }

        public string GetConfirmPasswordValidationMessage()
        {
            Wait.Until(d =>
                !string.IsNullOrWhiteSpace(d.FindElements(ConfirmPwdErrorLocator).FirstOrDefault()?.Text));
            return Driver.FindElements(ConfirmPwdErrorLocator).FirstOrDefault()?.Text.Trim() ?? string.Empty;
        }

        public void OpenProfile() => GoToPath("/Account/Profile");

        public string GetProfileFullName() => WaitVisible(FullNameLocator).GetAttribute("value")?.Trim() ?? string.Empty;

        public string GetProfileEmail() => WaitVisible(ProfileEmailLocator).GetAttribute("value")?.Trim() ?? string.Empty;

        public void SubmitEmptyProfileFullName()
        {
            var nameEl = WaitVisible(FullNameLocator);
            nameEl.Clear();
            Click(ProfileSubmitLocator);
        }

        public string GetFullNameValidationMessage()
        {
            Wait.Until(d =>
                !string.IsNullOrWhiteSpace(d.FindElements(FullNameErrorLocator).FirstOrDefault()?.Text));
            return Driver.FindElements(FullNameErrorLocator).FirstOrDefault()?.Text.Trim() ?? string.Empty;
        }

        public bool IsAccessDeniedDisplayed() =>
            CurrentUrl.Contains("/Account/AccessDenied") || PageSource.Contains("403 - Quyền Truy Cập Bị Từ Chối");
    }
}
