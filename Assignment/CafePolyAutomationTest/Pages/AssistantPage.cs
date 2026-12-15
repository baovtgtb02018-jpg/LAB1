using System;
using System.Linq;
using System.Text.RegularExpressions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CafePolyAutomationTest.Pages
{
    /// <summary>
    /// Page Object của khối trợ lý "Hôm nay bạn cần gì?" (gợi ý 2-3 món theo gu).
    /// Khối này nằm ở trang /CustomerOrder/Menu.
    ///
    /// !!! CẦN ĐIỀN 2 LOCATOR (F12 trên web) !!!
    ///   LauncherCss       : nút mở khối trợ lý. Nếu khối luôn hiện sẵn thì để "".
    ///   SuggestionItemCss : mỗi món được gợi ý, ví dụ ".ai-suggest-item".
    /// </summary>
    public class AssistantPage : BasePage
    {
        public const string LauncherCss = "";
        public const string SuggestionItemCss = ".ai-suggest-item";

        public const string ChipTinhTao = "Cần tỉnh táo chạy deadline";
        public const string ChipGiaiNhiet = "Giải nhiệt thanh mát";
        public const string ChipBeoNgay = "Béo ngậy ít đắng";

        public AssistantPage(IWebDriver driver, WebDriverWait wait, string baseUrl)
            : base(driver, wait, baseUrl)
        {
        }

        public bool IsSuggestionLocatorConfigured => !string.IsNullOrWhiteSpace(SuggestionItemCss);

        public void Open()
        {
            GoToPath("/CustomerOrder/Menu");   // khối trợ lý nằm ở trang Thực đơn, không phải trang chủ
            if (!string.IsNullOrWhiteSpace(LauncherCss))
                Driver.FindElement(By.CssSelector(LauncherCss)).Click();
        }

        public bool IsTitleInPage() => PageSource.Contains("Hôm nay bạn cần gì?");

        public IWebElement Chip(string text) =>
            Wait.Until(d =>
            {
                var el = d.FindElements(By.XPath($"(//*[contains(normalize-space(text()),'{text}')])[1]"))
                          .FirstOrDefault();
                return el != null && el.Displayed ? el : null;
            })!;

        public void ChooseChip(string text) => Chip(text).Click();

        public int CountSuggestions() =>
            Driver.FindElements(By.CssSelector(SuggestionItemCss)).Count(e => e.Displayed);

        public string SuggestionSnapshot() =>
            string.Join(" | ", Driver.FindElements(By.CssSelector(SuggestionItemCss))
                                   .Where(e => e.Displayed)
                                   .Select(e => Regex.Replace(e.Text ?? string.Empty, @"\s+", " ").Trim()));

        public void WaitForSuggestions() =>
            new WebDriverWait(Driver, TimeSpan.FromSeconds(25)).Until(d => CountSuggestions() > 0);

        public void WaitForSuggestionsChangedFrom(string before) =>
            new WebDriverWait(Driver, TimeSpan.FromSeconds(25)).Until(d => SuggestionSnapshot() != before);
    }
}
