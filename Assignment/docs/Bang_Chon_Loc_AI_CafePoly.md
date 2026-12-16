# 🤖 BẢNG CHỌN LỌC & THẨM ĐỊNH ĐẦU RA AI — DỰ ÁN CAFÉ NHÓM 6 (`CafePolyAutomationTest`)

> **Môn học:** Kiểm thử phần mềm / Tự động hóa kiểm thử (`SOF3091` / `LAB1`)  
> **Đối tượng kiểm thử (SUT):** Hệ thống Quản lý & Đặt món Café Nhóm 6 (`http://cafepoly.runasp.net/`)  
> **Phạm vi:** 25 Use Case (`UC01`–`UC25`), 55 Test Case NUnit (`54` tự động + `TC23` `[Explicit]`), 25 sơ đồ Workflow Positive/Negative, hệ thống báo cáo HTML/PDF/Excel và GitHub Actions CI.

---

## 1. Prompt gốc đặt cho AI (Prompt Context)

```text
Bạn là QA Automation Engineer sử dụng .NET 10, NUnit 4.3.2 và Selenium WebDriver 4.54.0.
Hãy thiết kế và hoàn thiện bộ kiểm thử E2E theo mô hình Page Object Model (POM) cho web Café Nhóm 6 (http://cafepoly.runasp.net/) gồm:
1. Tách riêng Config (appsettings.json / CAFE_CONNECTION_STRING), DriverFactory, BasePage và DatabaseHelper kiểm tra SQL Server (db85539).
2. Bổ sung đầy đủ Test Case bao phủ toàn bộ 25 Use Case nghiệp vụ (UC01 -> UC25) gồm cả luồng Positive và Negative.
3. Khắc phục triệt để test flaky trên môi trường headless Ubuntu (GitHub Actions CI) và Visual Studio Test Explorer trên Windows.
4. Xuất báo cáo tổng hợp HTML, PDF và Excel (.xlsx) đính kèm ảnh chụp màn hình và tích hợp workflow CI/CD tự động (.github/workflows/ci-tests.yml).
```

---

## 2. Bảng chọn lọc đầu ra AI (`GIỮ / SỬA / BỎ`)

| STT | Thành phần / Hạng mục AI đề xuất | Nội dung gốc AI gợi ý | Quyết định | Lý do chọn lọc & Chỉnh sửa thực tế trong dự án | Minh chứng File / Test ID |
| :-: | :--- | :--- | :---: | :--- | :--- |
| **1** | **Kiến trúc Page Object Model (POM) & `BasePage`** | Tách `BasePage`, `DriverFactory`, `BaseTest` và các Page Object theo từng trang chức năng | **GIỮ** | Đúng chuẩn bảo trì dài hạn; giúp tái sử dụng wait, chụp ảnh khi fail và tách biệt locator khỏi Test Script. | `Pages/BasePage.cs`, `Tests/BaseTest.cs` |
| **2** | **Đọc ConnectionString qua Biến môi trường & Secret CI** | Đọc `CAFE_CONNECTION_STRING` từ Environment Variable trước khi đọc JSON | **GIỮ** | An toàn bảo mật, tránh đẩy mật khẩu SQL Server (`db85539`) lên GitHub; hỗ trợ GitHub Secrets trên CI. | `Config/TestConfig.cs`, `.github/workflows/ci-tests.yml` |
| **3** | **Khung Test Data & Báo cáo ClosedXML (`Export-TestReportExcel.ps1`)** | Sinh báo cáo HTML, PDF và file `.xlsx` nhiều cột nhúng ảnh chụp kết quả test | **GIỮ** | Tự động hóa toàn bộ quy trình chấm bài/bảo vệ; xuất 1 lệnh ra đủ bằng chứng trực quan. | `Export-TestReportExcel.ps1`, `RUN_TESTS.bat` |
| **4** | **Dùng `Thread.Sleep` cố định & khởi tạo `new ChromeDriver()` trong từng Test** | Chèn `Thread.Sleep(3000)` sau mỗi thao tác và tự `new ChromeDriver()` ở mỗi file test | **BỎ** | Gây chậm bộ test, dễ flaky khi mạng chậm hoặc CI chạy tải cao. Đã thay hoàn toàn bằng `WebDriverWait` và `DriverFactory` dùng chung từ `BaseTest`. | `Pages/BasePage.cs`, `Tests/BaseTest.cs` |
| **5** | **Ép xanh CI bằng `continue-on-error: true` / bỏ qua test lỗi** | Cho job GitHub Actions trả mã thoát `0` dù vẫn còn test thất bại để lấy dấu tích xanh | **BỎ** | Sai nguyên tắc CI ("xanh giả"); giảng viên yêu cầu CI xanh thực chất khi toàn bộ test pass thật. Đã gỡ ép xanh và sửa dứt điểm nguyên nhân lỗi. | `.github/workflows/ci-tests.yml` |
| **6** | **Tự động chạy test tạo tài khoản thật `TC23` trên môi trường chung** | Chạy `TC23_DangKy_ThongTinHopLe` mỗi lần CI chạy | **BỎ** *(đặt `[Explicit]`)* | Mỗi lần chạy sẽ sinh dữ liệu rác vào database `db85539` chung và dễ xung đột email trùng. Chuyển sang gắn `[Explicit]` và chỉ chạy khi cần kiểm thử thủ công. | `Tests/DangKyTests.cs` (`TC23`), `Export-TestReportExcel.ps1` |
| **7** | **Route URL & Locator cho nhóm trang Quản trị (`UC05`–`UC24`)** | AI đoán tên route `/DrinkManage`, `/StaffManage`, `/TableManage`, `/RecipeManage`, `/PromotionManage`, `/BookingManage`, `/InventoryManage` và `By.Id("FromDate")` | **SỬA** | Inspect thực tế DOM & routing web `cafepoly.runasp.net` phát hiện route thật là `/Drink`, `/Staff`, `/Table`, `/Recipe`, `/Promotion`, `/Reservation/Manage`, `/Ingredient` và các bộ lọc `FromDate`, `Status`, `keyword` dùng thuộc tính `name=`. | `Tests/NghiepVuQuayVaQuanTriTests.cs` (`TC33`–`TC52`) |
| **8** | **Test dữ liệu vượt sức chứa đặt bàn (`TC11`)** | AI đề xuất nhập `12` khách để kiểm tra cảnh báo vượt sức chứa bàn | **SỬA** | Thực tế bàn trên hệ thống chứa được >= 12 khách nên không bật cảnh báo -> Test Fail. Đã sửa dữ liệu đầu vào thành `50` khách để kích hoạt đúng validation. | `Tests/DatBanTests.cs` (`TC11`) |
| **9** | **Module Trợ lý AI tĩnh `.ai-suggest-item` tại `/CustomerOrder/Menu`** | AI thiết kế Page Object cũ bám selector `.ai-suggest-item` trên trang Thực đơn | **SỬA** | Web thật đã nâng cấp thành bong bóng **ChatBot CSKH Google Gemini** (`/ChatBot/Ask`) hiển thị xuyên suốt các trang khách. Đã sửa lại toàn bộ POM và `TroLyAiTests.cs` (`TC12`–`TC17`, `TC28`, `TC53`) cho khớp 100% web thật. | `Tests/TroLyAiTests.cs` |
| **10** | **Thao tác nhập liệu `el.Clear()` & `SendKeys()` trực tiếp (`TC31`, `TC32`)** | Chỉ gọi `element.Clear(); element.SendKeys(val);` rồi bấm Submit | **SỬA** | Trên Ubuntu headless (GitHub Actions), trang chưa tải xong DOM hoặc thiếu sự kiện JS `input`/`change`/`blur` nên form giữ giá trị cũ. Đã bổ sung chờ `readyState == 'complete'` + đồng bộ nhập an toàn. | `Tests/TaiKhoanBaoMatTests.cs` (`TC31`, `TC32`) |
| **11** | **Click trực tiếp không xử lý Toast & vị trí cuộn (`TC09`, `TC27`)** | Gọi `.Click()` mặc định của Selenium lên link Footer / nút Đăng xuất | **SỬA** | `TC27` bị Toast thông báo màu nâu (`.toast`, `.toast-container`) che nút Đăng xuất; `TC09` bị `ElementClickInterceptedException` tại tọa độ ngoài khung nhìn (`y = -2368`). Đã viết `DismissToastsAndClick` (`LoginPage.cs`), `ClickNavLink` (`HomePage.cs`) và `BasePage.Click` fallback JS click. | `Pages/BasePage.cs`, `Pages/HomePage.cs`, `Pages/LoginPage.cs` |
| **12** | **Đọc cấu hình SQL khi chạy Visual Studio Test Explorer (`appsettings.Local.json`)** | Chỉ đọc biến môi trường PowerShell hoặc bắt sửa trực tiếp `CafePoly.runsettings` (dễ lộ secret lên Git) | **SỬA** | Giữ `.runsettings` là placeholder (`YOUR_SERVER`), đồng thời nâng cấp `TestConfig.cs` + `HasRealValue()` hỗ trợ `appsettings.Local.json` đã đưa vào `.gitignore` giúp F5/Run All trong Visual Studio đạt `Passed` mà không lộ chuỗi kết nối lên GitHub. | `Config/TestConfig.cs`, `.gitignore`, `CafePolyAutomationTest.csproj` |

---

## 3. Quy trình kiểm chứng 6 bước trước khi chấp nhận đầu ra AI

| Bước | Tiêu chí thẩm định | Cách nhóm thực hiện kiểm chứng | Kết quả áp dụng |
| :---: | :--- | :--- | :--- |
| **B1** | **Đúng Route & DOM thực tế** | Kiểm tra URL thực tế, Inspect DOM (`name`, `id`, CSS selector) trên `http://cafepoly.runasp.net/` | Loại bỏ 7 route đoán sai và sửa toàn bộ locator sai (`FromDate`, `Status`, `keyword`, ChatBot). |
| **B2** | **Đúng nghiệp vụ 25 Use Case** | Đối chiếu bảng đặc tả `UC01`–`UC25` (Positive + Negative) và xác minh dữ liệu SQL DB `db85539` | Phủ đủ 25 UC qua 55 Test Case (`54` auto + `1` `[Explicit]`) và 25 sơ đồ Workflow PNG/Mermaid. |
| **B3** | **Không Flaky (Desktop + CI)** | Chạy lặp lại trên cả Windows Headed/Headless (Visual Studio / PowerShell) và Ubuntu CI Headless | Loại bỏ `Thread.Sleep`, xử lý Toast overlay (`.toast`), `scrollTo(0,0)` và `readyState == 'complete'`. |
| **B4** | **Bảo mật thông tin nhạy cảm** | Quét toàn bộ file chuẩn bị commit, đưa `appsettings.Local.json` vào `.gitignore`, dùng GitHub Secrets | Không có chuỗi kết nối thật, mật khẩu SQL, SMTP hay API Key nào bị đẩy lên Git. |
| **B5** | **CI Xanh thực chất (Không ép xanh)** | Gỡ bỏ cờ cho qua lỗi trên YAML, kiểm tra exit code `0` từ `dotnet test` trên `.github/workflows/ci-tests.yml` | Đạt `Succeeded` thật kèm artifact báo cáo `cafepoly-test-results`. |
| **B6** | **Đối chiếu tài liệu & báo cáo** | Mở kiểm tra chéo HTML, PDF, Excel, `README.md` và Workflow PNG không cắt chữ | Tất cả file tài liệu liên kết khớp 100% đường dẫn trong repository. |

---

## 4. Nhật ký 5 lần "Bắt AI trả lời sai / thiếu sót" & Cách khắc phục thực tế

1. **Lỗi #1 — AI đoán mò Route Quản trị (`/DrinkManage`, `/StaffManage`, ...) & Selector `id` thay vì `name`:**
   - **Biểu hiện:** Hàng loạt test `NghiepVuQuayVaQuanTriTests` gặp 404 hoặc `NoSuchElementException`.
   - **Phát hiện & Sửa:** Kiểm tra trực tiếp web thực tế thấy route chuẩn là `/Drink`, `/Staff`, `/Table`, `/Recipe`, `/Promotion`, `/Reservation/Manage`, `/Ingredient`, các input lọc dùng `name="FromDate"`, `name="Status"`, `name="keyword"`.

2. **Lỗi #2 — AI chọn dữ liệu test biên sai cho `TC11_DatBan_SoKhachVuotSucChua`:**
   - **Biểu hiện:** AI sinh test nhập `12` khách nhưng hệ thống vẫn nhận vì bàn tối đa của quán >= 12 chỗ, khiến assert cảnh báo bị Fail.
   - **Phát hiện & Sửa:** Nâng số khách lên `50` để chắc chắn vượt sức chứa bàn, giúp kịch bản Negative `TC11` bắt đúng thông báo chặn.

3. **Lỗi #3 — AI bấm `.Click()` thô gây lỗi che khuất trên `TC27` và ngoài màn hình trên `TC09`:**
   - **Biểu hiện:** Visual Studio Test Explorer báo `ElementClickInterceptedException` (tại nút Đăng xuất do `.toast-header` màu nâu che, và tại `TC09` ở tọa độ `(952, -2368)`).
   - **Phát hiện & Sửa:** Viết `DismissToastsAndClick` trong `Pages/LoginPage.cs` để ẩn `.toast, .toast-container` và cập nhật `ClickNavLink` (`Pages/HomePage.cs`) + `BasePage.Click` (`scrollIntoView` + JS fallback).

4. **Lỗi #4 — AI hướng dẫn dùng `Thread.Sleep` & `el.Clear()` thiếu chờ DOM gây chết `TC31`, `TC32` trên Linux CI:**
   - **Biểu hiện:** Chạy máy Windows đôi lúc qua, nhưng lên runner Ubuntu headless thì gõ nhầm/không xóa kịp giá trị cũ.
   - **Phát hiện & Sửa:** Chờ `document.readyState === 'complete'`, chuẩn hóa nhập liệu an toàn và kích hoạt đầy đủ event cho form.

5. **Lỗi #5 — AI gợi ý dùng cờ "ép xanh" CI & bỏ qua cấu hình `appsettings.Local.json` cho Visual Studio:**
   - **Biểu hiện:** Log GitHub Actions vẫn có Annotation exit code `1` dù workflow báo xanh, đồng thời chạy trực tiếp trong Visual Studio Test Explorer báo lỗi `ConnectionString chưa được cấu hình (đang là placeholder)`.
   - **Phát hiện & Sửa:** Gỡ triệt để cơ chế ép xanh CI để đạt pass thật; bổ sung cơ chế ưu tiên `CAFE_CONNECTION_STRING` > `appsettings.Local.json` (git-ignored) > `.runsettings` với hàm kiểm tra `HasRealValue()` để chạy ổn định ở cả VS IDE lẫn CI.
