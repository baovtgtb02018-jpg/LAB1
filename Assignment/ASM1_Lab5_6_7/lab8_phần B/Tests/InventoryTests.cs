using Lab8Capstone.Core;
using Lab8Capstone.Data;
using Lab8Capstone.Pages;
using Lab8Capstone.Utilities;

namespace Lab8Capstone.Tests
{
    [TestFixture]
    public class InventoryTests : BaseTest
    {
        private InventoryPage LoginAndGo()
        {
            var user = TestDataReader.Data.ValidUser;
            return new LoginPage(Driver).LoginAs(user.Username, user.Password);
        }

        [Test]
        public void Inventory_ShouldDisplaySixProducts()
        {
            var inv = LoginAndGo();
            TestLogger.Info("Checking product count");
            Assert.That(inv.GetProductCount(), Is.EqualTo(6));
        }

        [Test]
        public void Inventory_SortByPriceAscending_ShouldOrderLowToHigh()
        {
            var inv = LoginAndGo();
            inv.SortBy("lohi");
            var prices = inv.GetAllProductPrices().ToList();
            Assert.That(prices, Is.Ordered);
        }

        [Test]
        public void Inventory_SortByPriceDescending_ShouldOrderHighToLow()
        {
            var inv = LoginAndGo();
            inv.SortBy("hilo");
            var prices = inv.GetAllProductPrices().ToList();
            Assert.That(prices, Is.Ordered.Descending);
        }

        [Test]
        public void Inventory_SortByNameAZ_ShouldOrderAlphabetically()
        {
            var inv = LoginAndGo();
            inv.SortBy("az");
            var names = inv.GetAllProductNames().ToList();
            Assert.That(names, Is.Ordered);
        }
    }
}