using NUnit.Framework;
using OpenQA.Selenium;

namespace Lab7SeleniumTests
{
    public class DebugLab7Tests : BaseTest
    {
        [Test]
        public void Debug_PhanD_AssertSaiSoLuongGioHang()
        {
            IWebElement usernameInput = Driver.FindElement(By.Id("user-name"));
            usernameInput.SendKeys("standard_user");

            IWebElement passwordInput = Driver.FindElement(By.Id("password"));
            passwordInput.SendKeys("secret_sauce");

            IWebElement loginButton = Driver.FindElement(By.Id("login-button"));
            loginButton.Click();

            IWebElement addBackpackButton = Driver.FindElement(By.Id("add-to-cart-sauce-labs-backpack"));
            addBackpackButton.Click();

            string badgeText = Driver.FindElement(By.ClassName("shopping_cart_badge")).Text;

            // Cố tình assert sai ("2" thay vì "1") để tạo lỗi thật cho Phần D
            Assert.That(badgeText, Is.EqualTo("1"));
        }
    }
}