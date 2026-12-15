using Lab8Capstone.Core;
using OpenQA.Selenium;

namespace Lab8Capstone.Pages
{
    public class MenuComponent : BasePage
    {
        private readonly By _menuBtn = By.Id("react-burger-menu-btn");
        private readonly By _logoutLink = By.Id("logout_sidebar_link");

        public MenuComponent(IWebDriver driver) : base(driver) { }

        public LoginPage Logout()
        {
            Click(_menuBtn);
            Click(_logoutLink);
            return new LoginPage(Driver);
        }
    }
}