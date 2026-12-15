using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CafePolyAutomationTest.Pages
{
    public class MenuPage : BasePage
    {
        private static readonly By MenuCountChipLocator = By.CssSelector(".menu-count-chip");
        private static readonly By SearchBoxLocator = By.Name("keyword");
        private static readonly By HeaderCartBtnLocator = By.Id("headerCartBtn");
        private static readonly By AddToCartBtnLocator = By.XPath("//*[self::a or self::button][contains(translate(normalize-space(),'THÊMVÀOGIỎ','thêmvàogiỏ'),'thêm vào giỏ')]");

        public MenuPage(IWebDriver driver, WebDriverWait wait, string baseUrl)
            : base(driver, wait, baseUrl)
        {
        }

        public void Open() => GoToPath("/CustomerOrder/Menu");

        public string GetMenuCountText() => Wait.Until(d => d.FindElement(MenuCountChipLocator)).Text;

        public bool IsSearchBoxDisplayed() => Wait.Until(d => d.FindElement(SearchBoxLocator)).Displayed;

        /// <summary>Số món đang hiển thị, đọc từ chip số lượng món.</summary>
        public int GetDisplayedItemCount()
        {
            var m = System.Text.RegularExpressions.Regex.Match(GetMenuCountText(), @"\d+");
            return m.Success ? int.Parse(m.Value) : 0;
        }

        /// <summary>Tìm món theo từ khóa (gõ vào ô keyword rồi Enter).</summary>
        public void Search(string keyword)
        {
            var box = Wait.Until(d => d.FindElement(SearchBoxLocator));
            box.Clear();
            box.SendKeys(keyword);
            box.SendKeys(Keys.Enter);
            Wait.Until(d => d.Url.Contains("keyword="));
        }

        /// <summary>Lọc theo danh mục: link dạng ?categoryId=N (1..7).</summary>
        public void FilterByCategory(int categoryId)
        {
            Wait.Until(d => d.FindElement(By.CssSelector($"a[href*='categoryId={categoryId}']"))).Click();
            Wait.Until(d => d.Url.Contains($"categoryId={categoryId}"));
        }

        /// <summary>Có món hiển thị hay không.</summary>
        public bool HasItems() => GetDisplayedItemCount() > 0;

        /// <summary>Bấm "Thêm Vào Giỏ" ở món đầu tiên.</summary>
        public void AddFirstItemToCart() => Driver.FindElements(AddToCartBtnLocator)[0].Click();

        public void ClickHeaderCartButton() => Wait.Until(d => d.FindElement(HeaderCartBtnLocator)).Click();

        public bool WaitForLoginRedirectOrModal()
        {
            return Wait.Until(d =>
                d.Url.Contains("/Account/Login") ||
                d.PageSource.Contains("Vui lòng đăng nhập"));
        }
    }
}
