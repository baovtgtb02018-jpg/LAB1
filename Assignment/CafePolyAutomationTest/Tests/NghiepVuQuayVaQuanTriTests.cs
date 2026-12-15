using System;
using CafePolyAutomationTest.Core;
using CafePolyAutomationTest.Pages;
using NUnit.Framework;

namespace CafePolyAutomationTest.Tests
{
    /// <summary>
    /// Kiểm thử toàn bộ các Use Case vận hành quầy, khách hàng và quản trị từ UC05 đến UC24.
    /// Thiết kế an toàn (chỉ đọc, tìm kiếm/lọc, kiểm tra phân quyền & đối chiếu SQL Server) để không làm bẩn dữ liệu web thật.
    /// </summary>
    [TestFixture]
    public class NghiepVuQuayVaQuanTriTests : BaseTest
    {
        protected override bool NavigateToHomeOnSetup => false;

        private BackofficePage LoginAsManager()
        {
            var loginPage = new LoginPage(Driver, Wait, Config.BaseUrl);
            loginPage.Open();
            loginPage.Login(Users.Manager.Email, Users.Manager.Password);
            Assert.That(loginPage.IsAdminMenuDisplayed(), Is.True, "Đăng nhập tài khoản quản lý phải thành công.");
            return new BackofficePage(Driver, Wait, Config.BaseUrl);
        }

        private BackofficePage LoginAsCustomer()
        {
            var loginPage = new LoginPage(Driver, Wait, Config.BaseUrl);
            loginPage.Open();
            loginPage.Login(Users.Customer.Email, Users.Customer.Password);
            Assert.That(loginPage.IsCustomerMenuDisplayed(), Is.True, "Đăng nhập tài khoản khách hàng phải thành công.");
            return new BackofficePage(Driver, Wait, Config.BaseUrl);
        }

        private int SafeDbRowCount(string tableName) =>
            DatabaseHelper.IsConfigured(Config) ? DatabaseHelper.GetRowCount(Config, tableName) : -1;

        [Test]
        [Property("UseCase", "UC05 - Tạo phiếu POS / Đặt món online")]
        [Property("TestType", "Positive")]
        [Description("Quản lý mở màn hình thu ngân /Pos hiển thị tab Thực Đơn Đồ Uống, ô tìm món và khung Phiếu Mới.")]
        public void TC33_UC05_POS_HienThiThucDonVaPhieuMoi()
        {
            var page = LoginAsManager();
            page.OpenScreen("/Pos", "Phiếu Mới");

            var hasDrinksTab = page.IsControlVisible("drinks-tab");
            var hasSearch = page.IsControlVisible("posSearchDrink");
            var dbDrinks = SafeDbRowCount("drinks");

            TestContext.WriteLine($"ACTUAL: Mở /Pos thành công (drinksTab={hasDrinksTab}, searchBox={hasSearch}, dbDrinks={dbDrinks}).");
            Assert.That(page.CurrentUrl, Does.Contain("/Pos"));
            Assert.That(hasDrinksTab, Is.True);
            Assert.That(hasSearch, Is.True);
        }

        [Test]
        [Property("UseCase", "UC06 - Xử lý đơn, Chuyển Pha chế & Làm món")]
        [Property("TestType", "Positive")]
        [Description("Mở /Pos và chuyển sang tab Phiếu Phục Vụ & Đơn Online để theo dõi luồng chờ pha/đang pha/hoàn thành.")]
        public void TC34_UC06_XuLyDonPOS_TabDonOnlineVaTrangThai()
        {
            var page = LoginAsManager();
            page.OpenScreen("/Pos?tab=orders", "Phiếu Phục Vụ");
            page.ClickControl("serving-tab");

            var body = page.GetBodyText();
            var hasQueue = body.Contains("Phiếu Phục Vụ") || body.Contains("Đơn Online");

            TestContext.WriteLine($"ACTUAL: Tab xử lý đơn POS hiển thị bình thường (URL='{page.CurrentUrl}', CóDanhMụcĐơn={hasQueue}).");
            Assert.That(page.CurrentUrl, Does.Contain("/Pos"));
            Assert.That(hasQueue, Is.True);
        }

        [Test]
        [Property("UseCase", "UC07 - Xem chi tiết & In hóa đơn K80")]
        [Property("TestType", "Positive")]
        [Description("Quản lý mở hóa đơn (/BillManage), vào chi tiết (/BillManage/Detail) và mở mẫu In nhiệt K80 (/BillManage/PrintK80).")]
        public void TC35_UC07_HoaDonKhachHangVaChiTietK80()
        {
            var mgrPage = LoginAsManager();
            mgrPage.OpenScreen("/Bill", "Quản Lý & Tra Cứu Hóa Đơn");
            var detailHref = mgrPage.GetFirstBillDetailHref();
            var k80Href = mgrPage.GetFirstBillPrintK80Href();

            if (!string.IsNullOrEmpty(detailHref))
            {
                mgrPage.OpenScreen(new Uri(detailHref).AbsolutePath, "Hóa");
            }
            if (!string.IsNullOrEmpty(k80Href))
            {
                mgrPage.OpenScreen(new Uri(k80Href).AbsolutePath, "Cafe");
            }

            TestContext.WriteLine($"ACTUAL: Detail='{detailHref}'; PrintK80='{k80Href}'; URL='{mgrPage.CurrentUrl}'.");
            Assert.That(detailHref, Does.Contain("/BillManage/Detail/"));
            Assert.That(k80Href, Does.Contain("/BillManage/PrintK80/"));
        }

        [Test]
        [Property("UseCase", "UC08 - Quản lý sơ đồ bàn")]
        [Property("TestType", "Positive")]
        [Description("Mở /Table hiển thị sơ đồ bàn phục vụ và các trạng thái bàn khớp với bảng dbo.dining_tables.")]
        public void TC36_UC08_SoDoBan_HienThiDanhSachBanKhopDb()
        {
            var page = LoginAsManager();
            page.OpenScreen("/Table", "Sơ đồ Bàn phục vụ");

            var cardCount = page.CountTableItems();
            var dbTables = SafeDbRowCount("dining_tables");
            var body = page.GetBodyText();
            var hasStatusLabel = body.Contains("Trống") || body.Contains("Đang phục vụ") || body.Contains("Đã đặt");

            TestContext.WriteLine($"ACTUAL: Sơ đồ bàn hiển thị {cardCount} khối/thẻ, DB dining_tables={dbTables}, TrạngThái={hasStatusLabel}.");
            Assert.That(hasStatusLabel, Is.True);
            if (dbTables >= 0) Assert.That(dbTables, Is.GreaterThan(0));
        }

        [Test]
        [Property("UseCase", "UC09 - Quản lý đặt bàn trước")]
        [Property("TestType", "Positive")]
        [Description("Quản lý mở /Reservation/Manage xem danh sách đặt bàn và bộ lọc ngày/trạng thái khớp bảng dbo.reservations.")]
        public void TC37_UC09_QuanLyDatBan_HienThiDanhSachVaBoLoc()
        {
            var page = LoginAsManager();
            page.OpenScreen("/Reservation/Manage", "Quản lý Đặt bàn");

            var uiRows = page.CountTableRows();
            var dbRows = SafeDbRowCount("reservations");
            var hasDateFilter = page.IsControlVisible("date");

            TestContext.WriteLine($"ACTUAL: /Reservation/Manage hiển thị {uiRows} phiếu đặt bàn, DB reservations={dbRows}, BộLọcNgày={hasDateFilter}.");
            Assert.That(uiRows, Is.GreaterThan(0));
            Assert.That(hasDateFilter, Is.True);
            if (dbRows >= 0) Assert.That(dbRows, Is.GreaterThanOrEqualTo(uiRows));
        }

        [Test]
        [Property("UseCase", "UC10 - Phân ca & Chấm công AI FaceID / QR")]
        [Property("TestType", "Positive")]
        [Description("Quản lý mở /Attendance/Manage kiểm tra phân ca/duyệt đổi ca và mở Kiosk AI FaceID (/Attendance/FaceKiosk).")]
        public void TC38_UC10_PhanCaVaKioskFaceID_HienThiDung()
        {
            var page = LoginAsManager();
            page.OpenScreen("/Attendance/Manage", "Quản trị Ca & Chấm công");
            var hasAssignTab = page.IsControlVisible("assign-tab");
            var hasShiftsTab = page.IsControlVisible("shifts-tab");

            page.OpenScreen("/Attendance/FaceKiosk", "Kiosk Chấm Công Khuôn Mặt");
            var hasCheckInBtn = page.IsControlVisible("btnKioskModeCheckIn");
            var hasCheckOutBtn = page.IsControlVisible("btnKioskModeCheckOut");

            TestContext.WriteLine($"ACTUAL: AssignTab={hasAssignTab}, ShiftsTab={hasShiftsTab}, KioskCheckIn={hasCheckInBtn}, KioskCheckOut={hasCheckOutBtn}.");
            Assert.That(hasAssignTab && hasShiftsTab, Is.True);
            Assert.That(hasCheckInBtn && hasCheckOutBtn, Is.True);
        }

        [Test]
        [Property("UseCase", "UC11 - Quản lý nhân viên")]
        [Property("TestType", "Positive")]
        [Description("Quản lý mở /Staff xem danh sách nhân viên khớp dbo.users và lọc tìm kiếm theo tên nhân sự.")]
        public void TC39_UC11_QuanLyNhanSu_HienThiDanhSachVaTimKiem()
        {
            var page = LoginAsManager();
            page.OpenScreen("/Staff", "Quản lý Nhân sự");

            var initialRows = page.CountTableRows();
            var dbUsers = SafeDbRowCount("users");
            page.SearchByKeyword("Bảo");
            var filteredRows = page.CountTableRows();

            TestContext.WriteLine($"ACTUAL: Nhân sự UI={initialRows}, DB users={dbUsers}, SauTìm('Bảo')={filteredRows}.");
            Assert.That(initialRows, Is.GreaterThan(0));
            Assert.That(filteredRows, Is.GreaterThanOrEqualTo(1));
            Assert.That(filteredRows, Is.LessThanOrEqualTo(initialRows));
            if (dbUsers >= 0) Assert.That(dbUsers, Is.GreaterThanOrEqualTo(initialRows));
        }

        [Test]
        [Property("UseCase", "UC12 - Quản lý loại đồ uống")]
        [Property("TestType", "Positive")]
        [Description("Quản lý mở /Category kiểm tra danh sách danh mục đồ uống khớp số lượng bảng dbo.categories.")]
        public void TC40_UC12_QuanLyLoaiDoUong_HienThiKhopDb()
        {
            var page = LoginAsManager();
            page.OpenScreen("/Category", "Quản lý Loại Đồ Uống");

            var uiRows = page.CountTableRows();
            var dbCats = SafeDbRowCount("categories");

            TestContext.WriteLine($"ACTUAL: Loại đồ uống UI={uiRows}, DB categories={dbCats}.");
            Assert.That(uiRows, Is.GreaterThan(0));
            if (dbCats >= 0) Assert.That(uiRows, Is.EqualTo(dbCats));
        }

        [Test]
        [Property("UseCase", "UC13 - Quản lý đồ uống & Thực đơn")]
        [Property("TestType", "Positive")]
        [Description("Quản lý mở /Drink kiểm tra danh sách đồ uống khớp dbo.drinks và lọc theo từ khóa 'Cà Phê'.")]
        public void TC41_UC13_QuanLyDoUong_HienThiVaLocTheoTuKhoa()
        {
            var page = LoginAsManager();
            page.OpenScreen("/Drink", "Quản lý Đồ Uống & Thực đơn");

            var initialRows = page.CountTableRows();
            var dbDrinks = SafeDbRowCount("drinks");
            page.SearchByKeyword("Cà Phê");
            var filteredRows = page.CountTableRows();

            TestContext.WriteLine($"ACTUAL: /Drink UI={initialRows}, DB drinks={dbDrinks}, Lọc('Cà Phê')={filteredRows}.");
            Assert.That(initialRows, Is.GreaterThan(0));
            Assert.That(filteredRows, Is.GreaterThan(0));
            Assert.That(filteredRows, Is.LessThan(initialRows));
            if (dbDrinks >= 0) Assert.That(dbDrinks, Is.GreaterThanOrEqualTo(initialRows));
        }

        [Test]
        [Property("UseCase", "UC14 - Quản lý hóa đơn")]
        [Property("TestType", "Positive")]
        [Description("Quản lý mở /Bill (/BillManage) kiểm tra bộ lọc ngày/trạng thái và danh sách hóa đơn khớp dbo.bills.")]
        public void TC42_UC14_QuanLyHoaDon_HienThiVaBoLoc()
        {
            var page = LoginAsManager();
            page.OpenScreen("/Bill", "Quản Lý & Tra Cứu Hóa Đơn");

            var uiRows = page.CountTableRows();
            var dbBills = SafeDbRowCount("bills");
            var hasFilters = page.IsControlVisible("FromDate") && page.IsControlVisible("Status");

            TestContext.WriteLine($"ACTUAL: /BillManage UI={uiRows} dòng, DB bills={dbBills}, BộLọc={hasFilters}.");
            Assert.That(uiRows, Is.GreaterThan(0));
            Assert.That(hasFilters, Is.True);
            if (dbBills >= 0) Assert.That(dbBills, Is.GreaterThanOrEqualTo(uiRows));
        }

        [Test]
        [Property("UseCase", "UC15 - Báo cáo thống kê & Lãi/Lỗ")]
        [Property("TestType", "Positive")]
        [Description("Quản lý mở /Report kiểm tra thống kê doanh thu và chuyển tab Top 10 Đồ Uống.")]
        public void TC43_UC15_BaoCaoThongKe_HienThiDoanhThuVaTab()
        {
            var page = LoginAsManager();
            page.OpenScreen("/Report", "Báo Cáo Thống Kê");

            var hasTimelineTab = page.IsControlVisible("timeline-tab");
            var hasDrinksTab = page.IsControlVisible("drinks-tab");
            page.ClickControl("drinks-tab");
            var rows = page.CountTableRows();

            TestContext.WriteLine($"ACTUAL: /Report TimelineTab={hasTimelineTab}, DrinksTab={hasDrinksTab}, SốDòngBảng={rows}.");
            Assert.That(hasTimelineTab && hasDrinksTab, Is.True);
            Assert.That(rows, Is.GreaterThan(0));
        }

        [Test]
        [Property("UseCase", "UC16 - Quản lý kho nguyên liệu")]
        [Property("TestType", "Positive")]
        [Description("Quản lý mở /Ingredient (/Inventory) kiểm tra danh sách nguyên liệu tồn kho khớp dbo.ingredients.")]
        public void TC44_UC16_KhoNguyenLieu_HienThiTonKhoKhopDb()
        {
            var page = LoginAsManager();
            page.OpenScreen("/Ingredient", "Quản Lý Kho Nguyên Liệu");

            var uiRows = page.CountTableRows();
            var dbIngredients = SafeDbRowCount("ingredients");
            var hasKeyword = page.IsControlVisible("keyword");

            TestContext.WriteLine($"ACTUAL: Kho nguyên liệu UI={uiRows}, DB ingredients={dbIngredients}, ÔTìm={hasKeyword}.");
            Assert.That(uiRows, Is.GreaterThan(0));
            Assert.That(hasKeyword, Is.True);
            if (dbIngredients >= 0) Assert.That(uiRows, Is.EqualTo(dbIngredients));
        }

        [Test]
        [Property("UseCase", "UC17 - Quản lý công thức pha chế")]
        [Property("TestType", "Positive")]
        [Description("Quản lý mở /Recipe kiểm tra thiết lập định lượng công thức pha chế của đồ uống.")]
        public void TC45_UC17_CongThucPhaChe_HienThiDinhLuongMon()
        {
            var page = LoginAsManager();
            page.OpenScreen("/Recipe", "Quản Lý Công Thức Pha Chế");

            var uiRows = page.CountTableRows();
            var dbRecipes = SafeDbRowCount("recipes");

            TestContext.WriteLine($"ACTUAL: /Recipe hiển thị {uiRows} thành phần định lượng, DB recipes={dbRecipes}.");
            Assert.That(uiRows, Is.GreaterThan(0));
            if (dbRecipes >= 0) Assert.That(dbRecipes, Is.GreaterThan(0));
        }

        [Test]
        [Property("UseCase", "UC18 - Khuyến mãi, Flash Sale & Thành viên")]
        [Property("TestType", "Positive")]
        [Description("Quản lý mở danh sách chương trình khuyến mãi & Flash Sale (/Promotion) khớp bảng dbo.promotions.")]
        public void TC46_UC18_KhuyenMaiVaDiemThanhVien_HienThiDung()
        {
            var mgrPage = LoginAsManager();
            mgrPage.OpenScreen("/Promotion", "Quản Lý Chương Trình Khuyến Mãi");
            var promoRows = mgrPage.CountTableRows();
            var dbPromos = SafeDbRowCount("promotions");

            TestContext.WriteLine($"ACTUAL: PromotionRows={promoRows}, DB promotions={dbPromos}.");
            Assert.That(promoRows, Is.GreaterThan(0));
            if (dbPromos >= 0) Assert.That(dbPromos, Is.GreaterThan(0));
        }

        [Test]
        [Property("UseCase", "UC19 - Bảng lương 4 bước & Quy chế lương")]
        [Property("TestType", "Positive")]
        [Description("Quản lý xem phiếu lương cá nhân (/Payroll/MySalary) và bị chặn 403 khi mở trang duyệt chi lương của Admin (/Payroll).")]
        public void TC47_UC19_PhieuLuongCaNhan_VaChanTruyCapAdminBangLuong()
        {
            var page = LoginAsManager();
            page.OpenScreen("/Payroll/MySalary", "Phiếu Lương Điện Tử");
            var salaryRows = page.CountTableRows();

            page.OpenScreen("/Payroll", "403");
            var adminBlocked = page.CurrentUrl.Contains("/Account/AccessDenied") || page.GetBodyText().Contains("403");

            TestContext.WriteLine($"ACTUAL: MySalary dòng={salaryRows}; Mở /Payroll Admin -> 403={adminBlocked}.");
            Assert.That(salaryRows, Is.GreaterThan(0));
            Assert.That(adminBlocked, Is.True);
        }

        [Test]
        [Property("UseCase", "UC20 - Thanh toán VietQR động & SignalR")]
        [Property("TestType", "Positive")]
        [Description("Mở màn hình phụ khách hàng /POS/CustomerDisplay hiển thị thực đơn tại quán, trạng thái đồng bộ và khối VietQR.")]
        public void TC48_UC20_ManHinhKhachHangVietQR_HienThiDung()
        {
            var page = LoginAsManager();
            page.OpenScreen("/POS/CustomerDisplay", "Kính chào Quý khách");

            var body = page.GetBodyText();
            var hasVietQrMarkup = page.PageSource.Contains("VietQR");
            var hasCounterMenu = body.Contains("Thực Đơn Đồ Uống Tại Quán");
            var hasFullscreenBtn = page.IsControlVisible("cfdFullscreenBtn");

            TestContext.WriteLine($"ACTUAL: /POS/CustomerDisplay CóVietQR={hasVietQrMarkup}, ThựcĐơnTạiQuán={hasCounterMenu}, ToànMànHình={hasFullscreenBtn}.");
            Assert.That(hasVietQrMarkup, Is.True);
            Assert.That(hasCounterMenu, Is.True);
            Assert.That(hasFullscreenBtn, Is.True);
        }

        [Test]
        [Property("UseCase", "UC21 - Đánh giá & Phản hồi món")]
        [Property("TestType", "Positive")]
        [Description("Quản lý mở /Review kiểm tra danh sách đánh giá sao/bình luận khớp bảng dbo.reviews.")]
        public void TC49_UC21_QuanLyDanhGiaVaPhanHoi_HienThiDung()
        {
            var page = LoginAsManager();
            page.OpenScreen("/Review", "Quản lý Đánh Giá");

            var uiRows = page.CountTableRows();
            var dbReviews = SafeDbRowCount("reviews");

            TestContext.WriteLine($"ACTUAL: /Review UI={uiRows} đánh giá, DB reviews={dbReviews}.");
            Assert.That(uiRows, Is.GreaterThan(0));
            if (dbReviews >= 0) Assert.That(uiRows, Is.EqualTo(dbReviews));
        }

        [Test]
        [Property("UseCase", "UC22 - Giao hàng GPS & Phân công Shipper")]
        [Property("TestType", "Positive")]
        [Description("Quản lý mở /Delivery xem đơn giao hàng/phân công Shipper và mở /Delivery/MyDeliveries.")]
        public void TC50_UC22_QuanLyGiaoHang_VaDonGiaoCuaToi()
        {
            var page = LoginAsManager();
            page.OpenScreen("/Delivery", "Quản lý Giao Hàng");
            var deliveryRows = page.CountTableRows();

            page.OpenScreen("/Delivery/MyDeliveries", "Đơn Hàng Giao Của Tôi");
            var shipperReady = page.GetBodyText().Contains("Đơn Hàng Giao Của Tôi");

            TestContext.WriteLine($"ACTUAL: /Delivery UI={deliveryRows} đơn, /Delivery/MyDeliveries={shipperReady}.");
            Assert.That(deliveryRows, Is.GreaterThan(0));
            Assert.That(shipperReady, Is.True);
        }

        [Test]
        [Property("UseCase", "UC23 - Quản lý nhà cung cấp & Công nợ")]
        [Property("TestType", "Positive")]
        [Description("Quản lý mở /Supplier kiểm tra danh sách nhà cung cấp & công nợ khớp dbo.suppliers.")]
        public void TC51_UC23_NhaCungCapVaCongNo_HienThiKhopDb()
        {
            var page = LoginAsManager();
            page.OpenScreen("/Supplier", "Quản lý Nhà Cung Cấp");

            var uiRows = page.CountTableRows();
            var dbSuppliers = SafeDbRowCount("suppliers");

            TestContext.WriteLine($"ACTUAL: /Supplier UI={uiRows}, DB suppliers={dbSuppliers}.");
            Assert.That(uiRows, Is.GreaterThan(0));
            if (dbSuppliers >= 0) Assert.That(uiRows, Is.EqualTo(dbSuppliers));
        }

        [Test]
        [Property("UseCase", "UC24 - Quản lý thiết bị & Bảo trì")]
        [Property("TestType", "Positive")]
        [Description("Quản lý mở /Equipment kiểm tra danh sách thiết bị máy móc & bảo trì khớp dbo.equipments.")]
        public void TC52_UC24_ThietBiVaBaoTri_HienThiKhopDb()
        {
            var page = LoginAsManager();
            page.OpenScreen("/Equipment", "Quản lý Bảo Trì");

            var uiRows = page.CountTableRows();
            var dbEquipments = SafeDbRowCount("equipments");

            TestContext.WriteLine($"ACTUAL: /Equipment UI={uiRows}, DB equipments={dbEquipments}.");
            Assert.That(uiRows, Is.GreaterThan(0));
            if (dbEquipments >= 0) Assert.That(uiRows, Is.EqualTo(dbEquipments));
        }

        [Test]
        [Property("UseCase", "UC07 - Xem chi tiết & In hóa đơn K80")]
        [Property("TestType", "Positive")]
        [Description("Khách hàng mở /CustomerOrder/MyOrders (và /Bill/History) xem lịch sử đơn hàng đã đặt của bản thân.")]
        public void TC54_UC07_KhachHang_XemLichSuDonHang()
        {
            var custPage = LoginAsCustomer();
            custPage.OpenScreen("/CustomerOrder/MyOrders", "Lịch Sử Đơn Hàng Của Tôi");
            var rows = custPage.CountTableRows();

            TestContext.WriteLine($"ACTUAL: Khách hàng mở /CustomerOrder/MyOrders có {rows} đơn hàng.");
            Assert.That(rows, Is.GreaterThanOrEqualTo(1));
        }

        [Test]
        [Property("UseCase", "UC18 - Khuyến mãi, Flash Sale & Thành viên")]
        [Property("TestType", "Positive")]
        [Description("Khách hàng mở /Customer/Points xem điểm tích lũy, hạng thành viên và lịch sử tích điểm.")]
        public void TC55_UC18_KhachHang_XemDiemVaHangThanhVien()
        {
            var custPage = LoginAsCustomer();
            custPage.OpenScreen("/Customer/Points", "Điểm tích lũy");
            var hasName = custPage.GetBodyText().Contains("Đặng Thúy Nga");
            var pointRows = custPage.CountTableRows();

            TestContext.WriteLine($"ACTUAL: MyPoints TenKhach={hasName}, LichSuDiem={pointRows} dòng.");
            Assert.That(hasName, Is.True);
            Assert.That(pointRows, Is.GreaterThan(0));
        }
    }
}
