using Lab8Capstone.Core;
using Lab8Capstone.Data;
using Lab8Capstone.Pages;
using Lab8Capstone.Utilities;

namespace Lab8Capstone.Tests
{
    [TestFixture]
    public class CartTests : BaseTest
    {
        private InventoryPage LoginAndGo()
        {
            var u = TestDataReader.Data.ValidUser;
            return new LoginPage(Driver).LoginAs(u.Username, u.Password);
        }

        [Test]
        public void Cart_AddOneProduct_ShouldShowBadgeOne()
        {
            var inv = LoginAndGo();
            inv.AddToCart("Sauce Labs Backpack");
            Assert.That(inv.GetCartBadge(), Is.EqualTo("1"));
        }

        [Test]
        public void Cart_AddTwoProducts_ShouldShowBadgeTwo()
        {
            var inv = LoginAndGo();
            inv.AddToCart("Sauce Labs Backpack");
            inv.AddToCart("Sauce Labs Bike Light");
            Assert.That(inv.GetCartBadge(), Is.EqualTo("2"));
        }

        [Test]
        public void Cart_RemoveProduct_ShouldDecreaseBadge()
        {
            var inv = LoginAndGo();
            inv.AddToCart("Sauce Labs Backpack");
            inv.AddToCart("Sauce Labs Bike Light");
            var cart = new CartPage(Driver);
            Driver.Navigate().GoToUrl(Config.BaseUrl + "/cart.html");
            cart.RemoveItem("Sauce Labs Backpack");
            Assert.That(cart.GetItemCount(), Is.EqualTo(1));
        }

        [Test]
        public void Cart_OpenCart_ShouldShowAddedItem()
        {
            var inv = LoginAndGo();
            inv.AddToCart("Sauce Labs Backpack");
            Driver.Navigate().GoToUrl(Config.BaseUrl + "/cart.html");
            var cart = new CartPage(Driver);
            Assert.That(cart.GetItemCount(), Is.EqualTo(1));
        }
    }
}