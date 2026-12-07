using Lab8Capstone.Core;
using OpenQA.Selenium;

namespace Lab8Capstone.Pages
{
    public class LoginPage : BasePage
    {
        private readonly By _usernameInput = By.Id("user-name");
        private readonly By _passwordInput = By.Id("password");
        private readonly By _loginButton = By.Id("login-button");
        private readonly By _errorMessage = By.CssSelector("[data-test='error']");

        public LoginPage(IWebDriver driver) : base(driver)
        {
        }

        public void EnterUsername(string username)
        {
            Type(_usernameInput, username);
        }

        public void EnterPassword(string password)
        {
            Type(_passwordInput, password);
        }

        public void ClickLogin()
        {
            Click(_loginButton);
        }

        public InventoryPage LoginAs(string username, string password)
        {
            EnterUsername(username);
            EnterPassword(password);
            ClickLogin();
            return new InventoryPage(Driver);
        }

        public string GetErrorMessage()
        {
            return GetText(_errorMessage);
        }

        public bool IsErrorDisplayed()
        {
            return IsElementDisplayed(_errorMessage);
        }
    }
}
