using CafePolyAutomationTest.Core;
using CafePolyAutomationTest.Pages;
using NUnit.Framework;

namespace CafePolyAutomationTest.Tests
{
    /// <summary>
    /// Test trợ lý gợi ý món (UC07). Kế thừa Core.BaseTest của nhóm:
    /// tự mở trình duyệt, tự chụp ảnh PNG, tự ghi UseCase/TestType vào báo cáo.
    /// Chưa điền locator trong AssistantPage thì các test cần nó ở trạng thái Ignored.
    /// </summary>
    [TestFixture]
    public class TroLyAiTests : BaseTest
    {
        private const string UC = "UC07 - Trợ lý gợi ý món";

        private AssistantPage OpenAssistant()
        {
            var page = new AssistantPage(Driver, Wait, Config.BaseUrl);
            page.Open();
            return page;
        }

        private static void RequireLocator(AssistantPage page)
        {
            if (!page.IsSuggestionLocatorConfigured)
                Assert.Ignore("Chưa điền SuggestionItemCss trong Pages/AssistantPage.cs (lấy bằng F12).");
        }

        private void KiemTraGoiYTheoGu(string chip)
        {
            var page = OpenAssistant();
            RequireLocator(page);

            page.ChooseChip(chip);
            page.WaitForSuggestions();

            var n = page.CountSuggestions();
            TestContext.WriteLine($"ACTUAL: Gu='{chip}', SoMonGoiY={n}");
            Assert.That(n, Is.InRange(2, 3), "Trợ lý phải gợi ý 2-3 món");
        }

        [Test]
        [Property("UseCase", UC)]
        [Property("TestType", "Positive")]
        [Description("Hiển thị tiêu đề 'Hôm nay bạn cần gì?' và đủ 3 lựa chọn nhanh.")]
        public void TC12_TroLy_HienThiTieuDeVaBaLuaChonNhanh()
        {
            var page = OpenAssistant();

            var title = page.IsTitleInPage();
            var c1 = page.Chip(AssistantPage.ChipTinhTao).Displayed;
            var c2 = page.Chip(AssistantPage.ChipGiaiNhiet).Displayed;
            var c3 = page.Chip(AssistantPage.ChipBeoNgay).Displayed;

            TestContext.WriteLine($"ACTUAL: Title={title}, Chip1={c1}, Chip2={c2}, Chip3={c3}");
            Assert.That(title, Is.True);
            Assert.That(c1 && c2 && c3, Is.True);
        }

        [Test]
        [Property("UseCase", UC)]
        [Property("TestType", "Positive")]
        [Description("Chọn 'Cần tỉnh táo chạy deadline' thì hiển thị 2-3 món gợi ý.")]
        public void TC13_TroLy_ChonTinhTaoChayDeadline_GoiY2Den3Mon() =>
            KiemTraGoiYTheoGu(AssistantPage.ChipTinhTao);

        [Test]
        [Property("UseCase", UC)]
        [Property("TestType", "Positive")]
        [Description("Chọn 'Giải nhiệt thanh mát' thì hiển thị 2-3 món gợi ý.")]
        public void TC14_TroLy_ChonGiaiNhiet_GoiY2Den3Mon() =>
            KiemTraGoiYTheoGu(AssistantPage.ChipGiaiNhiet);

        [Test]
        [Property("UseCase", UC)]
        [Property("TestType", "Positive")]
        [Description("Chọn 'Béo ngậy ít đắng' thì hiển thị 2-3 món gợi ý.")]
        public void TC15_TroLy_ChonBeoNgayItDang_GoiY2Den3Mon() =>
            KiemTraGoiYTheoGu(AssistantPage.ChipBeoNgay);

        [Test]
        [Property("UseCase", UC)]
        [Property("TestType", "Positive")]
        [Description("Chọn một gu rồi đổi sang gu khác thì danh sách gợi ý thay đổi.")]
        public void TC16_TroLy_DoiGu_DanhSachGoiYThayDoi()
        {
            var page = OpenAssistant();
            RequireLocator(page);

            page.ChooseChip(AssistantPage.ChipTinhTao);
            page.WaitForSuggestions();
            var truoc = page.SuggestionSnapshot();

            page.ChooseChip(AssistantPage.ChipGiaiNhiet);
            page.WaitForSuggestionsChangedFrom(truoc);
            var sau = page.SuggestionSnapshot();

            TestContext.WriteLine($"ACTUAL: Truoc='{truoc}' | Sau='{sau}'");
            Assert.That(sau, Is.Not.EqualTo(truoc));
            Assert.That(page.CountSuggestions(), Is.InRange(2, 3));
        }

        [Test]
        [Property("UseCase", UC)]
        [Property("TestType", "Negative")]
        [Description("Chưa chọn gu nào thì không hiển thị món gợi ý.")]
        public void TC17_TroLy_ChuaChonGu_KhongHienThiMonGoiY()
        {
            var page = OpenAssistant();
            RequireLocator(page);

            var n = page.CountSuggestions();
            TestContext.WriteLine($"ACTUAL: SoMonGoiY={n}");
            Assert.That(n, Is.EqualTo(0), "Chưa chọn gu thì không được hiện món gợi ý");
        }
    }
}
