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

        private void WaitDocumentReady()
        {
            var js = (IJavaScriptExecutor)Driver;
            Wait.Until(d => Equals(js.ExecuteScript(
                "return document.readyState === 'complete' && (!window.jQuery || window.jQuery.active === 0);"), true));
        }

        private void ClickSubmitSafe(By locator)
        {
            var js = (IJavaScriptExecutor)Driver;
            var btn = WaitVisible(locator);
            js.ExecuteScript("arguments[0].scrollIntoView({block:'center'}); arguments[0].click();", btn);
        }

        private void TypeSafe(By locator, string text)
        {
            WaitDocumentReady();
            var el = WaitVisible(locator);
            var js = (IJavaScriptExecutor)Driver;
            el.Click();
            el.SendKeys(Keys.Control + "a");
            el.SendKeys(Keys.Delete);
            el.Clear();
            if (!string.IsNullOrEmpty(text))
            {
                el.SendKeys(text);
            }

            if ((el.GetAttribute("value") ?? string.Empty) != text)
            {
                js.ExecuteScript(
                    "arguments[0].value = arguments[1]; " +
                    "arguments[0].dispatchEvent(new Event('input', { bubbles: true })); " +
                    "arguments[0].dispatchEvent(new Event('change', { bubbles: true })); " +
                    "arguments[0].dispatchEvent(new Event('blur', { bubbles: true }));",
                    el,
                    text);
            }
        }

        public void OpenForgotPassword()
        {
            GoToPath("/Account/ForgotPassword");
            WaitDocumentReady();
        }

        public bool IsForgotPasswordFormReady()
        {
            var emailEl = WaitVisible(ForgotEmailLocator);
            var lockedExists = Driver.FindElements(LockedLoginEmailLocator).Count > 0;
            var submitVisible = WaitVisible(ForgotSubmitLocator).Displayed;
            return emailEl.Displayed && lockedExists && submitVisible;
        }

        public void SubmitEmptyForgotPassword()
        {
            TypeSafe(ForgotEmailLocator, string.Empty);
            ClickSubmitSafe(ForgotSubmitLocator);
        }

        public string GetForgotEmailValidationMessage() =>
            Driver.FindElements(ForgotEmailErrorLocator).FirstOrDefault()?.Text.Trim() ?? string.Empty;

        public void OpenChangePassword()
        {
            GoToPath("/Account/ChangePassword");
            WaitDocumentReady();
        }

        public bool IsChangePasswordFormReady() =>
            WaitVisible(CurrentPwdLocator).Displayed &&
            WaitVisible(NewPwdLocator).Displayed &&
            WaitVisible(ConfirmPwdLocator).Displayed;

        public void SubmitMismatchChangePassword(string currentPwd, string newPwd, string mismatchConfirm)
        {
            TypeSafe(CurrentPwdLocator, currentPwd);
            TypeSafe(NewPwdLocator, newPwd);
            TypeSafe(ConfirmPwdLocator, mismatchConfirm);
            ClickSubmitSafe(ChangePwdSubmitLocator);
        }

        public string GetConfirmPasswordValidationMessage()
        {
            Wait.Until(d =>
                !string.IsNullOrWhiteSpace(d.FindElements(ConfirmPwdErrorLocator).FirstOrDefault()?.Text));
            return Driver.FindElements(ConfirmPwdErrorLocator).FirstOrDefault()?.Text.Trim() ?? string.Empty;
        }

        public void OpenProfile()
        {
            GoToPath("/Account/Profile");
            WaitDocumentReady();
        }

        public string GetProfileFullName() => WaitVisible(FullNameLocator).GetAttribute("value")?.Trim() ?? string.Empty;

        public string GetProfileEmail() => WaitVisible(ProfileEmailLocator).GetAttribute("value")?.Trim() ?? string.Empty;

        public void SubmitEmptyProfileFullName()
        {
            TypeSafe(FullNameLocator, string.Empty);
            ClickSubmitSafe(ProfileSubmitLocator);
        }

        public string GetFullNameValidationMessage()
        {
            Wait.Until(d =>
            {
                var spanMsg = d.FindElements(FullNameErrorLocator).FirstOrDefault()?.Text;
                if (!string.IsNullOrWhiteSpace(spanMsg))
                {
                    return true;
                }

                var js = (IJavaScriptExecutor)d;
                var inputEl = d.FindElements(FullNameLocator).FirstOrDefault();
                var nativeMsg = inputEl == null
                    ? string.Empty
                    : js.ExecuteScript("return arguments[0].validationMessage || '';", inputEl)?.ToString();
                return !string.IsNullOrWhiteSpace(nativeMsg);
            });

            var msg = Driver.FindElements(FullNameErrorLocator).FirstOrDefault()?.Text.Trim();
            if (!string.IsNullOrWhiteSpace(msg))
            {
                return msg;
            }

            var input = Driver.FindElements(FullNameLocator).FirstOrDefault();
            return input == null
                ? string.Empty
                : ((IJavaScriptExecutor)Driver).ExecuteScript("return arguments[0].validationMessage || '';", input)?.ToString()?.Trim() ?? string.Empty;
        }

        public bool IsAccessDeniedDisplayed() =>
            CurrentUrl.Contains("/Account/AccessDenied") || PageSource.Contains("403 - Quyền Truy Cập Bị Từ Chối");
    }
}
