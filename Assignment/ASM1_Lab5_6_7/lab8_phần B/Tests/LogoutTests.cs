using Lab8Capstone.Core;
using Lab8Capstone.Data;
using Lab8Capstone.Pages;

namespace Lab8Capstone.Tests
{
    [TestFixture]
    public class LogoutTests : BaseTest
    {
        [Test]
        public void Logout_FromInventory_ShouldReturnToLogin()
        {
            var u = TestDataReader.Data.ValidUser;
            new LoginPage(Driver).LoginAs(u.Username, u.Password);
            new MenuComponent(Driver).Logout();
            Assert.That(Driver.Url, Does.Contain("saucedemo.com").And.Not.Contain("inventory"));
        }

        [Test]
        public void Logout_ThenAccessInventory_ShouldRedirectToLogin()
        {
            var u = TestDataReader.Data.ValidUser;
            new LoginPage(Driver).LoginAs(u.Username, u.Password);
            new MenuComponent(Driver).Logout();
            Driver.Navigate().GoToUrl(Config.BaseUrl + "/inventory.html");
            Assert.That(Driver.Url, Does.Contain("saucedemo.com"));
        }
    }
}