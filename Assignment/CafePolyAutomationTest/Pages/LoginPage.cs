using System;
using System.Linq;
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
        private static readonly By LogoutLinkLocator = By.XPath("//form[contains(@action,'Logout')]//button[@type='submit'] | //button[contains(@class,'dropdown-item') and contains(normalize-space(.),'Đăng xuất')]");

        public LoginPage(IWebDriver driver, WebDriverWait wait, string baseUrl)
            : base(driver, wait, baseUrl)
        {
        }

        public void Open() => GoToPath("/Account/Login");

        public void Login(string email, string password)
        {
            var js = (IJavaScriptExecutor)Driver;
            Wait.Until(d => Equals(js.ExecuteScript("return document.readyState"), "complete"));
            var emailInput = WaitVisible(EmailInputLocator);
            emailInput.Clear();
            emailInput.SendKeys(email);
            var pwdInput = WaitVisible(PasswordInputLocator);
            pwdInput.Clear();
            pwdInput.SendKeys(password);
            Click(SubmitBtnLocator);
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

        private void DismissToastsAndClick(IWebElement element)
        {
            var js = (IJavaScriptExecutor)Driver;
            js.ExecuteScript("document.querySelectorAll('.toast, .toast-container').forEach(el => el.remove());");
            try
            {
                element.Click();
            }
            catch (ElementClickInterceptedException)
            {
                js.ExecuteScript("arguments[0].click();", element);
            }
        }

        /// <summary>Mở menu người dùng rồi bấm Đăng xuất (tránh toast thông báo che nút trên màn hình nhỏ).</summary>
        public void Logout()
        {
            var js = (IJavaScriptExecutor)Driver;
            Wait.Until(d =>
                Equals(js.ExecuteScript("return document.readyState === 'complete' && typeof bootstrap !== 'undefined';"), true));

            var dropdownEl = WaitVisible(UserDropdownLocator);
            DismissToastsAndClick(dropdownEl);
            System.Threading.Thread.Sleep(250);

            var logoutBtn = Driver.FindElements(LogoutLinkLocator)
                .FirstOrDefault(e => e.Displayed && e.Enabled);
            if (logoutBtn == null)
            {
                js.ExecuteScript("bootstrap.Dropdown.getOrCreateInstance(arguments[0]).show();", dropdownEl);
                logoutBtn = WaitVisible(LogoutLinkLocator);
            }

            DismissToastsAndClick(logoutBtn);

            // Trong headless Chrome, thẻ <form class="d-inline w-100"> bên trong Popper dropdown đôi khi không nhận native click.
            var origWait = Driver.Manage().Timeouts().ImplicitWait;
            try
            {
                Driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
                var end = DateTime.UtcNow.AddSeconds(2);
                while (DateTime.UtcNow < end)
                {
                    if (Driver.FindElements(UserDropdownLocator).Count == 0)
                        return;
                    System.Threading.Thread.Sleep(200);
                }

                var retryBtn = Driver.FindElements(LogoutLinkLocator).FirstOrDefault();
                if (retryBtn != null)
                {
                    js.ExecuteScript("arguments[0].click();", retryBtn);
                }
            }
            finally
            {
                Driver.Manage().Timeouts().ImplicitWait = origWait;
            }
        }

        /// <summary>Menu người dùng biến mất sau khi đăng xuất.</summary>
        public bool IsLoggedOut() =>
            Wait.Until(d => d.FindElements(UserDropdownLocator).Count == 0);

        public bool IsAdminMenuDisplayed()
        {
            IWebElement adminMenu = Wait.Until(d => d.FindElement(AdminDropdownLocator));
            return adminMenu.Displayed;
        }
    }
}
