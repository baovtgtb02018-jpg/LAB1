using Lab8Capstone.Core;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System.Collections.Generic;
using System.Linq;

namespace Lab8Capstone.Pages
{
    public class InventoryPage : BasePage
    {
        private readonly By _pageTitle = By.CssSelector("[data-test='title']");
        private readonly By _inventoryItems = By.CssSelector(".inventory_item");
        private readonly By _cartLink = By.CssSelector("[data-test='shopping-cart-link']");
        private readonly By _sortDropdown = By.CssSelector("[data-test='product-sort-container']");
        private readonly By _cartBadge = By.CssSelector("[data-test='shopping-cart-badge']");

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

        // --- CÁC HÀM MỚI THÊM CHO BÀI TEST ---

        public void SortBy(string value) // "lohi" = giá tăng, "hilo" = giá giảm, "az", "za"
        {
            var dropdown = FindClickableElement(_sortDropdown);
            new SelectElement(dropdown).SelectByValue(value);
        }

        public void AddToCart(string productName)
        {
            string slug = productName.ToLower().Replace(" ", "-");
            By addBtn = By.CssSelector($"[data-test='add-to-cart-{slug}']");
            Click(addBtn);
        }

        public string GetCartBadge()
        {
            return IsElementDisplayed(_cartBadge) ? GetText(_cartBadge) : "0";
        }

        public IReadOnlyList<string> GetAllProductNames()
        {
            return FindElements(By.CssSelector(".inventory_item_name"))
                .Select(e => e.Text.Trim()).ToList();
        }

        public IReadOnlyList<decimal> GetAllProductPrices()
        {
            return FindElements(By.CssSelector(".inventory_item_price"))
                .Select(e => decimal.Parse(e.Text.Replace("$", ""))).ToList();
        }
    }
}