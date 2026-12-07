using Lab8Capstone.Core;
using OpenQA.Selenium;

namespace Lab8Capstone.Pages
{
    public class CartPage : BasePage
    {
        private readonly By _cartItems = By.CssSelector(".cart_item");
        private readonly By _checkoutBtn = By.CssSelector("[data-test='checkout']");
        private readonly By _continueShoppingBtn = By.CssSelector("[data-test='continue-shopping']");

        public CartPage(IWebDriver driver) : base(driver) { }

        public bool IsLoaded() => WaitForUrlContains("cart.html");

        public int GetItemCount() => FindElements(_cartItems).Count;

        public void RemoveItem(string productName)
        {
            By btn = By.CssSelector($"[data-test='remove-{productName.ToLower().Replace(" ", "-")}']");
            Click(btn);
        }

        public CheckoutPage GoToCheckout()
        {
            Click(_checkoutBtn);
            return new CheckoutPage(Driver);
        }

        public InventoryPage ContinueShopping()
        {
            Click(_continueShoppingBtn);
            return new InventoryPage(Driver);
        }
    }
}