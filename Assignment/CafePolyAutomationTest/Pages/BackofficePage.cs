using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CafePolyAutomationTest.Pages
{
    /// <summary>
    /// Page Object cho các màn hình vận hành, quản trị & cổng khách hàng của hệ thống Cafe Nhóm 6 (UC05–UC24).
    /// </summary>
    public class BackofficePage : BasePage
    {
        private static readonly By MainHeadingLocator = By.CssSelector("h1, h2, h3, h4, h5");
        private static readonly By BodyLocator = By.TagName("body");
        private static readonly By TableRowLocator = By.CssSelector("table tbody tr");
        private static readonly By PosDrinkCardLocator = By.CssSelector(".drink-card, .pos-drink-card, #drinksGrid .card, #drinks .card");
        private static readonly By TableCardLocator = By.CssSelector(".table-card, [data-table-id], .card");
        private static readonly By SearchInputLocator = By.CssSelector("input[name='search'], input[name='keyword'], input[name='Keyword']");
        private static readonly By SearchSubmitLocator = By.CssSelector("form button[type='submit']");
        private static readonly By BillDetailLinkLocator = By.CssSelector("a[href*='/BillManage/Detail/']");
        private static readonly By BillK80LinkLocator = By.CssSelector("a[href*='/BillManage/PrintK80/']");

        public BackofficePage(IWebDriver driver, WebDriverWait wait, string baseUrl)
            : base(driver, wait, baseUrl)
        {
        }

        /// <summary>Mở một đường dẫn phân hệ và chờ trang tải hoàn tất.</summary>
        public void OpenScreen(string relativePath, string expectedTextFragment)
        {
            GoToPath(relativePath);
            Wait.Until(d =>
            {
                var ready = Equals(((IJavaScriptExecutor)d).ExecuteScript("return document.readyState"), "complete");
                if (!ready) return false;
                return d.Title.Contains(expectedTextFragment) || d.FindElement(BodyLocator).Text.Contains(expectedTextFragment);
            });
        }

        public string GetHeadingSummary() =>
            string.Join(" | ", Driver.FindElements(MainHeadingLocator)
                .Where(e => e.Displayed && !string.IsNullOrWhiteSpace(e.Text))
                .Select(e => e.Text.Trim())
                .Distinct()
                .Take(3));

        public string GetBodyText() => WaitVisible(BodyLocator).Text;

        public int CountTableRows() => Driver.FindElements(TableRowLocator).Count(r => r.Displayed);

        public int CountTableRowsContaining(string text) =>
            Driver.FindElements(TableRowLocator).Count(r => r.Displayed && r.Text.Contains(text, System.StringComparison.OrdinalIgnoreCase));

        public bool IsControlVisible(string elementIdOrName)
        {
            var els = Driver.FindElements(By.CssSelector($"#{elementIdOrName}, [name='{elementIdOrName}']"));
            return els.Any(e => e.Displayed);
        }

        public void ClickControl(string elementId)
        {
            var locator = By.Id(elementId);
            WaitVisible(locator);
            Click(locator);
        }

        public void SearchByKeyword(string keyword)
        {
            var inp = WaitVisible(SearchInputLocator);
            inp.Clear();
            inp.SendKeys(keyword);
            var btns = inp.FindElements(By.XPath("./ancestor::form[1]//button[@type='submit']"))
                .Where(b => b.Displayed)
                .ToList();
            if (btns.Count > 0)
            {
                ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", btns[0]);
            }
            else
            {
                inp.SendKeys(Keys.Enter);
            }
            Wait.Until(d => Equals(((IJavaScriptExecutor)d).ExecuteScript("return document.readyState"), "complete"));
        }

        public string GetFirstBillDetailHref() =>
            Driver.FindElements(BillDetailLinkLocator)
                .Select(a => a.GetAttribute("href") ?? string.Empty)
                .FirstOrDefault(h => h.Contains("/BillManage/Detail/")) ?? string.Empty;

        public string GetFirstBillPrintK80Href() =>
            Driver.FindElements(BillK80LinkLocator)
                .Select(a => a.GetAttribute("href") ?? string.Empty)
                .FirstOrDefault(h => h.Contains("/BillManage/PrintK80/")) ?? string.Empty;

        public int CountTableItems() => Driver.FindElements(TableCardLocator).Count(e => e.Displayed);

        public int CountPosDrinkItems() => Driver.FindElements(PosDrinkCardLocator).Count(e => e.Displayed);
    }
}
