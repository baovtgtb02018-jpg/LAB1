using Lab8Capstone.Core;
using Lab8Capstone.Data;
using Lab8Capstone.Pages;

namespace Lab8Capstone.Tests
{
    [TestFixture]
    public class CheckoutTests : BaseTest
    {
        private CheckoutPage GoToCheckout()
        {
            var u = TestDataReader.Data.ValidUser;
            var inv = new LoginPage(Driver).LoginAs(u.Username, u.Password);
            inv.AddToCart("Sauce Labs Backpack");
            Driver.Navigate().GoToUrl(Config.BaseUrl + "/cart.html");
            return new CartPage(Driver).GoToCheckout();
        }

        [Test]
        public void Checkout_WithValidInfo_ShouldComplete()
        {
            var info = TestDataReader.Data.CheckoutInfo;
            var checkout = GoToCheckout();
            checkout.FillInfo(info.FirstName, info.LastName, info.PostalCode);
            checkout.Continue();
            checkout.Finish();
            Assert.That(checkout.GetCompleteHeader(), Does.Contain("Thank you"));
        }

        [Test]
        public void Checkout_MissingFirstName_ShouldShowError()
        {
            var info = TestDataReader.Data.CheckoutInfo;
            var checkout = GoToCheckout();
            checkout.FillInfo("", info.LastName, info.PostalCode);
            checkout.Continue();

            checkout.WaitForErrorToAppear(); // Đợi thông báo lỗi hiện ra (kế thừa từ BasePage)

            Assert.That(checkout.GetError(), Does.Contain("First Name is required"));
        }

        [Test]
        public void Checkout_MissingPostalCode_ShouldShowError()
        {
            var info = TestDataReader.Data.CheckoutInfo;
            var checkout = GoToCheckout();
            checkout.FillInfo(info.FirstName, info.LastName, "");
            checkout.Continue();

            checkout.WaitForErrorToAppear(); // Đợi thông báo lỗi hiện ra (kế thừa từ BasePage)

            Assert.That(checkout.GetError(), Does.Contain("Postal Code is required"));
        }

        [Test]
        public void Checkout_ShouldShowTotalPrice()
        {
            var info = TestDataReader.Data.CheckoutInfo;
            var checkout = GoToCheckout();
            checkout.FillInfo(info.FirstName, info.LastName, info.PostalCode);
            checkout.Continue();
            Assert.That(checkout.GetTotal(), Does.Contain("Total"));
        }
    }
}