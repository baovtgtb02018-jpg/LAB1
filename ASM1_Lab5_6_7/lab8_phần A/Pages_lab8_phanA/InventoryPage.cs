using Lab8Capstone.Core;
using OpenQA.Selenium;

namespace Lab8Capstone.Pages
{
    public class InventoryPage : BasePage
    {
        private readonly By _pageTitle = By.CssSelector("[data-test='title']");
        private readonly By _inventoryItems = By.CssSelector(".inventory_item");
        private readonly By _cartLink = By.CssSelector("[data-test='shopping-cart-link']");

        public InventoryPage(IWebDriver driver) : base(driver)
        {
        }

        public bool IsLoaded()
        {
            return WaitForUrlContains("inventory.html") && IsElementDisplayed(_pageTitle);
        }

        public string GetTitle()
        {
            return GetText(_pageTitle);
        }

        public int GetProductCount()
        {
            return FindElements(_inventoryItems).Count;
        }

        public bool IsCartIconDisplayed()
        {
            return IsElementDisplayed(_cartLink);
        }
    }
}
