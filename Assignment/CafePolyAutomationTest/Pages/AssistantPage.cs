using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CafePolyAutomationTest.Pages
{
    /// <summary>
    /// Page Object cho Chatbox "Trợ lý Cafe Nhóm 6" (mở từ nút #cafeChatLauncher ở /CustomerOrder/Menu).
    /// </summary>
    public class AssistantPage : BasePage
    {
        public const string LauncherCss = "#cafeChatLauncher";
        public const string SuggestionItemCss = "#cafeChatMessages .cafe-chat-card";

        public const string QuickMenuNoiBat = "Xem menu nổi bật";
        public const string QuickMonMatDuoi45k = "Món mát dưới 45k";
        public const string QuickTraCuuDon = "Tra cứu đơn hàng";
        public const string QuickDiaChiMoCua = "Giờ mở cửa & Địa chỉ";

        private const string TypingPlaceholder = "Đang kiểm tra thông tin quán...";

        private static readonly By LauncherLocator = By.CssSelector(LauncherCss);
        private static readonly By PanelLocator = By.Id("cafeChatPanel");
        private static readonly By PanelTitleLocator = By.CssSelector("#cafeChatPanel .cafe-chat-header-title");
        private static readonly By QuickButtonLocator = By.CssSelector("#cafeChatPanel .cafe-chat-quick-btn");
        private static readonly By InputLocator = By.Id("cafeChatInput");
        private static readonly By SendBtnLocator = By.Id("cafeChatSendBtn");
        private static readonly By BotBubbleLocator = By.CssSelector("#cafeChatMessages .cafe-chat-msg.is-bot .cafe-chat-bubble");
        private static readonly By UserMessageLocator = By.CssSelector("#cafeChatMessages .cafe-chat-msg.is-user");
        private static readonly By CardLocator = By.CssSelector(SuggestionItemCss);
        private static readonly By CardNameLocator = By.CssSelector("#cafeChatMessages .cafe-chat-card .cafe-chat-card-name");

        private readonly WebDriverWait _aiWait;

        public AssistantPage(IWebDriver driver, WebDriverWait wait, string baseUrl)
            : base(driver, wait, baseUrl)
        {
            _aiWait = new WebDriverWait(driver, TimeSpan.FromSeconds(45));
            _aiWait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
        }

        public bool IsSuggestionLocatorConfigured => !string.IsNullOrWhiteSpace(SuggestionItemCss);

        public void Open()
        {
            GoToPath("/CustomerOrder/Menu");
            WaitVisible(LauncherLocator);
            Click(LauncherLocator);

            Wait.Until(d =>
            {
                var panel = d.FindElements(PanelLocator).FirstOrDefault();
                var input = d.FindElements(InputLocator).FirstOrDefault();
                return panel != null && panel.Displayed && input != null && input.Displayed && CountBotMessages() >= 1;
            });
        }

        public string GetPanelTitle() => WaitVisible(PanelTitleLocator).Text.Trim();

        public bool IsInputDisplayed() => WaitVisible(InputLocator).Displayed;

        public IReadOnlyList<string> GetQuickButtonTexts() =>
            Driver.FindElements(QuickButtonLocator)
                  .Where(e => e.Displayed)
                  .Select(e => NormalizeText(e.Text))
                  .ToList();

        public IWebElement QuickButton(string buttonText) =>
            Wait.Until(d =>
            {
                var el = d.FindElements(By.XPath($"//div[contains(@class,'cafe-chat-quickbar')]//button[contains(normalize-space(.),'{buttonText}')]"))
                          .FirstOrDefault();
                return el != null && el.Displayed ? el : null;
            })!;

        public void ClickQuickPrompt(string buttonText)
        {
            var beforeBotCount = CountBotMessages();
            var btn = QuickButton(buttonText);
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", btn);
            try
            {
                btn.Click();
            }
            catch (ElementClickInterceptedException)
            {
                ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", btn);
            }
            WaitForReplyAfter(beforeBotCount);
        }

        public void SendCustomMessage(string message)
        {
            var beforeBotCount = CountBotMessages();
            var inputEl = WaitVisible(InputLocator);
            inputEl.Clear();
            inputEl.SendKeys(message);
            Click(SendBtnLocator);
            WaitForReplyAfter(beforeBotCount);
        }

        public int CountBotMessages() =>
            Driver.FindElements(BotBubbleLocator).Count;

        public int CountUserMessages() =>
            Driver.FindElements(UserMessageLocator).Count;

        public int CountSuggestions() =>
            Driver.FindElements(CardLocator).Count(e => e.Displayed);

        public string LatestBotReply()
        {
            var bubbles = Driver.FindElements(BotBubbleLocator);
            return bubbles.Count == 0 ? string.Empty : NormalizeText(bubbles[^1].Text);
        }

        public List<string> SuggestionNames() =>
            Driver.FindElements(CardNameLocator)
                  .Where(e => e.Displayed)
                  .Select(e => NormalizeText(e.Text))
                  .Where(s => !string.IsNullOrEmpty(s))
                  .ToList();

        public string SuggestionSnapshot()
        {
            var names = string.Join(", ", SuggestionNames());
            var reply = LatestBotReply();
            var shortReply = reply.Length > 100 ? reply[..100] + "..." : reply;
            return string.IsNullOrEmpty(names) ? shortReply : $"Cards=[{names}] | Reply={shortReply}";
        }

        private void WaitForReplyAfter(int previousBotCount)
        {
            _aiWait.Until(d =>
            {
                var sendBtn = d.FindElements(SendBtnLocator).FirstOrDefault();
                var bubbles = d.FindElements(BotBubbleLocator);
                if (sendBtn == null || !sendBtn.Enabled || bubbles.Count <= previousBotCount)
                {
                    return false;
                }

                var latest = NormalizeText(bubbles[^1].Text);
                return !string.IsNullOrEmpty(latest) && !string.Equals(latest, TypingPlaceholder, StringComparison.Ordinal);
            });
        }

        private static string NormalizeText(string? raw) =>
            Regex.Replace(raw ?? string.Empty, @"\s+", " ").Trim();
    }
}
