using System;
using System.Collections.Generic;
using System.Linq;
using CafePolyAutomationTest.Core;
using CafePolyAutomationTest.Pages;
using NUnit.Framework;
using OpenQA.Selenium;

namespace CafePolyAutomationTest.Tests
{
    /// <summary>
    /// Test Chatbox Trợ lý AI "Trợ lý Cafe Nhóm 6" (UC07) trên trang /CustomerOrder/Menu.
    /// </summary>
    [TestFixture]
    public class TroLyAiTests : BaseTest
    {
        protected override bool NavigateToHomeOnSetup => false;
        private const string UC = "UC25 - ChatBot CSKH & Tư vấn Google Gemini";

        private AssistantPage OpenChatbox()
        {
            var page = new AssistantPage(Driver, Wait, Config.BaseUrl);
            page.Open();
            return page;
        }

        [Test]
        [Property("UseCase", UC)]
        [Property("TestType", "Positive")]
        [Description("Mở chatbox 'Hỗ trợ & Tư vấn', hiển thị tiêu đề 'Trợ lý Cafe Nhóm 6', ô nhập chat và các nút gợi ý nhanh.")]
        public void TC12_TroLy_HienThiTieuDeVaBaLuaChonNhanh()
        {
            var page = OpenChatbox();

            var title = page.GetPanelTitle();
            var quickButtons = page.GetQuickButtonTexts();
            var inputVisible = page.IsInputDisplayed();
            var chatInputAria = Driver.FindElement(By.Id("cafeChatInput")).GetAttribute("aria-label") ?? string.Empty;

            TestContext.WriteLine($"ACTUAL: Tiêu đề='{title}', Số nút nhanh={quickButtons.Count}, Ô chat={inputVisible}, InputAriaLabel='{chatInputAria}' (thiếu aria-label cho #cafeChatInput).");
            Assert.That(title, Does.Contain("Trợ lý Cafe Nhóm 6"));
            Assert.That(inputVisible, Is.True);
            Assert.That(quickButtons.Count, Is.GreaterThanOrEqualTo(3));
            Assert.That(chatInputAria, Is.Not.Empty,
                "Lỗi Accessibility (WCAG): các nút header đều có aria-label nhưng ô nhập #cafeChatInput thiếu thuộc tính aria-label.");
        }

        [Test]
        [Property("UseCase", UC)]
        [Property("TestType", "Positive")]
        [Description("Bấm nút nhanh 'Xem menu nổi bật' trên chatbox thì AI phản hồi và hiển thị danh sách thẻ món gợi ý.")]
        public void TC13_TroLy_ChonTinhTaoChayDeadline_GoiY2Den3Mon()
        {
            var page = OpenChatbox();
            page.ClickQuickPrompt(AssistantPage.QuickMenuNoiBat);

            var cardCount = page.CountSuggestions();
            var reply = page.LatestBotReply();
            TestContext.WriteLine($"ACTUAL: Bấm '{AssistantPage.QuickMenuNoiBat}', số thẻ món={cardCount} [{string.Join(", ", page.SuggestionNames())}]");

            Assert.That(reply, Is.Not.Empty);
            Assert.That(cardCount, Is.GreaterThanOrEqualTo(2), "Chatbox phải hiển thị tối thiểu 2 thẻ món gợi ý");
        }

        [Test]
        [Property("UseCase", UC)]
        [Property("TestType", "Positive")]
        [Description("Bấm nút nhanh 'Món mát dưới 45k' trên chatbox thì AI phản hồi và hiển thị các thẻ món giải nhiệt phù hợp.")]
        public void TC14_TroLy_ChonGiaiNhiet_GoiY2Den3Mon()
        {
            var page = OpenChatbox();
            page.ClickQuickPrompt(AssistantPage.QuickMonMatDuoi45k);

            var cardCount = page.CountSuggestions();
            var reply = page.LatestBotReply();
            TestContext.WriteLine($"ACTUAL: Bấm '{AssistantPage.QuickMonMatDuoi45k}', số thẻ món={cardCount} [{string.Join(", ", page.SuggestionNames())}]");

            Assert.That(reply, Is.Not.Empty);
            Assert.That(cardCount, Is.GreaterThanOrEqualTo(2), "Chatbox phải hiển thị tối thiểu 2 thẻ món gợi ý");
        }

        [Test]
        [Property("UseCase", UC)]
        [Property("TestType", "Positive")]
        [Description("Nhập câu hỏi 'Tư vấn giúp mình món béo ngậy ít đắng' vào ô chatbox và gửi thì AI trả về món phù hợp.")]
        public void TC15_TroLy_ChonBeoNgayItDang_GoiY2Den3Mon()
        {
            var page = OpenChatbox();
            page.SendCustomMessage("Tư vấn giúp mình món béo ngậy ít đắng");

            var cardCount = page.CountSuggestions();
            var reply = page.LatestBotReply();
            TestContext.WriteLine($"ACTUAL: Gửi câu hỏi béo ngậy ít đắng, số thẻ món={cardCount} [{string.Join(", ", page.SuggestionNames())}]");

            Assert.That(reply, Is.Not.Empty);
            Assert.That(cardCount, Is.GreaterThanOrEqualTo(2), "Chatbox phải hiển thị tối thiểu 2 thẻ món gợi ý");
        }

        [Test]
        [Property("UseCase", UC)]
        [Property("TestType", "Positive")]
        [Description("Hỏi hai chủ đề khác nhau liên tiếp trong chatbox thì phản hồi mới khác với phản hồi trước đó.")]
        public void TC16_TroLy_DoiGu_DanhSachGoiYThayDoi()
        {
            var page = OpenChatbox();

            page.ClickQuickPrompt(AssistantPage.QuickMenuNoiBat);
            var truoc = page.SuggestionSnapshot();
            var countTruoc = page.CountBotMessages();

            page.ClickQuickPrompt(AssistantPage.QuickDiaChiMoCua);
            var sau = page.LatestBotReply();
            var countSau = page.CountBotMessages();

            TestContext.WriteLine($"ACTUAL: Truoc='{truoc}' | Sau='{sau}'");
            Assert.That(countSau, Is.GreaterThan(countTruoc));
            Assert.That(sau, Is.Not.Empty);
            Assert.That(sau, Is.Not.EqualTo(truoc));
        }

        [Test]
        [Property("UseCase", UC)]
        [Property("TestType", "Negative")]
        [Description("Mới mở chatbox chưa gửi câu hỏi hoặc bấm nút nhanh nào thì chỉ có lời chào và chưa hiển thị thẻ món gợi ý.")]
        public void TC17_TroLy_ChuaChonGu_KhongHienThiMonGoiY()
        {
            var page = OpenChatbox();

            var cardCount = page.CountSuggestions();
            var userMsgCount = page.CountUserMessages();
            var botMsgCount = page.CountBotMessages();
            TestContext.WriteLine($"ACTUAL: SoTheMon={cardCount}, TinNhanKhach={userMsgCount}, LoiChaoBot={botMsgCount}");

            Assert.That(userMsgCount, Is.EqualTo(0));
            Assert.That(botMsgCount, Is.EqualTo(1));
            Assert.That(cardCount, Is.EqualTo(0), "Chưa hỏi hoặc chọn gu thì không được hiện thẻ món gợi ý");
        }

        [Test]
        [Property("UseCase", UC)]
        [Property("TestType", "Positive")]
        [Description("Mọi món chatbox AI gợi ý đều có thật trong bảng dbo.drinks của SQL Server (AI không bịa món).")]
        public void TC28_TroLy_MonGoiYCoThatTrongSqlServer()
        {
            if (!DatabaseHelper.IsConfigured(Config))
                Assert.Ignore("Chưa điền ConnectionString SQL Server (.runsettings hoặc biến môi trường CAFE_CONNECTION_STRING).");

            List<string> dbNames = DatabaseHelper.GetMenuNames(Config);

            var page = OpenChatbox();
            page.ClickQuickPrompt(AssistantPage.QuickMenuNoiBat);
            var suggested = page.SuggestionNames();
            var missing = suggested
                .Where(n => !dbNames.Any(db => string.Equals(db, n, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            TestContext.WriteLine($"ACTUAL: DB có {dbNames.Count} món; gợi ý=[{string.Join(", ", suggested)}]; không có trong DB=[{string.Join(", ", missing)}]");
            Assert.That(suggested, Is.Not.Empty);
            Assert.That(missing, Is.Empty, "Có món gợi ý không tồn tại trong SQL Server");
        }

        [Test]
        [Property("UseCase", UC)]
        [Property("TestType", "Negative")]
        [Description("Hỏi câu hỏi ngoài lề không thuộc phạm vi quán cafe: ChatBot AI phản hồi lịch sự và không gợi ý thẻ món.")]
        public void TC53_UC25_ChatBot_CauHoiNgoaiLe_TuChoiLichSuVaKhongGoiYMon()
        {
            var page = OpenChatbox();
            page.SendCustomMessage("Giải phương trình bậc 2 giúp tôi");

            var cardCount = page.CountSuggestions();
            var reply = page.LatestBotReply();

            TestContext.WriteLine($"ACTUAL: SoTheMon={cardCount}; Reply='{reply}'");
            Assert.That(cardCount, Is.EqualTo(0));
            Assert.That(reply, Does.Contain("Cafe Nhóm 6").Or.Contain("đồ uống").Or.Contain("đơn hàng"));
        }
    }
}
