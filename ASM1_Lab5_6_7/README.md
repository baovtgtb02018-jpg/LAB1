# Framework Kiểm Thử Tự Động SauceDemo (.NET 10) — Nâng cấp Lab 5, Lab 6 & Lab 7

Dự án nâng cấp từ khung `ASM1` (`AutomationTests.csproj`, namespace `ASM.*`), đáp ứng trọn vẹn các quy chuẩn kiến trúc **Lab 5** (Config & Data-Driven, Phần B DriverFactory), **Lab 6** (Logging vào BaseTest, `[Category]`, chạy song song thread-safe), và **Lab 7** (Sinh code Giỏ hàng đúng chuẩn POM/BaseTest, bắt lỗi AI sai & thẩm định Checklist 6 điểm).

---

## 📂 Cấu trúc thư mục chuẩn

```text
ASM1_Lab5_6_7/
├── Config/
│   ├── appsettings.json      # Chứa BaseUrl, Browser, TimeoutSeconds, Headless, WindowWidth, WindowHeight
│   ├── TestConfig.cs         # POCO cấu hình (KHÔNG viết cứng URL trong .cs)
│   └── ConfigReader.cs       # Đọc Config/appsettings.json qua AppContext.BaseDirectory
├── Core/
│   ├── DriverFactory.cs      # (Lab 5 Phần B) Tạo IWebDriver đa trình duyệt (Chrome, Edge, Firefox)
│   └── BaseTest.cs           # (Lab 5 + Lab 6 Phần B) Quản lý vòng đời, Log [SetUp]/[TearDown], Screenshot, Parallel
├── Data/
│   └── users.json            # Bộ 6 dữ liệu Data-Driven (thường, nghịch & 4 ca biên)
├── Models/
│   └── UserLoginData.cs      # Model ánh xạ Username, Password, ThanhCong, GhiChu
├── Pages/
│   ├── BasePage.cs           # WebDriverWait (Ignore NoSuchElement + StaleElement), không Thread.Sleep
│   ├── LoginPage.cs          # POM trang đăng nhập
│   ├── InventoryPage.cs      # POM trang sản phẩm (DaHienThi dùng FindElements trả false khi timeout)
│   └── CartPage.cs           # (Lab 7 Phần C) POM trang giỏ hàng (/cart.html)
├── Utilities/
│   ├── Log.cs                # (Lab 6 Phần B) Info / Error kèm dấu thời gian dùng TestContext.Progress.WriteLine
│   └── ScreenshotHelper.cs   # Chụp ảnh màn hình khi test Failed
├── Tests/
│   ├── LoginTest.cs          # Data-Driven [TestCaseSource] static với tên DangNhap_01..06
│   ├── InventoryTests.cs     # Kiểm tra số lượng sản phẩm và sắp xếp giá
│   └── CartTests.cs          # (Lab 7 Phần C) Kiểm tra thêm & xóa sản phẩm trong giỏ hàng
├── Screenshots_Lab5/         # Ảnh minh chứng Lab 5 Phần B
├── Screenshots_Lab6/         # Ảnh minh chứng Lab 6 Phần B
├── Screenshots_Lab7/         # Ảnh minh chứng Lab 7 Phần C
└── AutomationTests.csproj
```

---

## ✅ Tổng hợp thực hiện theo từng Lab

### Lab 5 — Phần B: `Core/DriverFactory.cs` (Đa trình duyệt & Đa hình `IWebDriver`)
- Phương thức `public static IWebDriver Create(TestConfig cfg)` trả về `IWebDriver`.
- Hỗ trợ **Chrome** (`--headless=new`, `--window-size`), **Edge** (`--headless=new`, `--window-size`), và **Firefox** (`--headless`, `--width`/`--height`). Không dùng `Maximize()`.
- Trình duyệt gõ sai (vd `"Chromee"`) ném `ArgumentException` nêu rõ tên bị gõ sai.
- Chạy thực tế trên cùng mã nguồn (chỉ đổi `"Browser"` trong `Config/appsettings.json`):
  - `"Browser": "Chrome"` → **8/8 Passed**.
  - `"Browser": "Edge"` (`CoreCompile` skipped) → **8/8 Passed**.

### Lab 6 — Phần B: Logging vào `BaseTest` & Chạy song song Thread-Safe
- `Utilities/Log.cs` dùng `TestContext.Progress.WriteLine` ghi `[yyyy-MM-dd HH:mm:ss.fff] [INFO]` và `[ERROR]`.
- `Core/BaseTest.cs` ghi log bắt đầu ở `[SetUp]` và kết quả (`OK` / `ROT` + đường dẫn ảnh) ở `[TearDown]`. Các file test trong `Tests/` **không tự viết log**.
- Bật `[assembly: Parallelizable(ParallelScope.Fixtures)]`, `[assembly: LevelOfParallelism(3)]`, `"Headless": true`, field `driver` là biến instance (không `static`).

### Lab 7 — Phần C: Sinh code Giỏ hàng đúng chuẩn & Thẩm định AI
- **Prompt 4 thành phần** (Vai trò · Ngữ cảnh framework · Yêu cầu rõ · Định dạng đầu ra) sinh `Pages/CartPage.cs` và `Tests/CartTests.cs`.
- **Lỗi AI sai đã bắt được trước khi commit:**
  1. Bịa locator không tồn tại (`By.Id("cart-badge-count")`, `By.ClassName("cart_item_title")`) → sửa thành `By.ClassName("shopping_cart_badge")` và `By.ClassName("inventory_item_name")` theo DOM thật trên `saucedemo.com`.
  2. Dùng `Thread.Sleep(1500)` khi mở giỏ hàng → thay bằng `wait.Until(d => d.Url.Contains("cart.html"))`.
  3. Đặt `Assert` trong `CartPage` và viết `[SetUp]` trong `CartTests` → tách đúng trách nhiệm POM và kế thừa `BaseTest`.
- **Checklist 6 điểm:** Locator thật · Assert đúng nghiệp vụ · Dùng wait · Đúng chuẩn framework · Không thừa · Hiểu từng dòng (bao gồm xử lý lỗi thực tế `StaleElementReferenceException` trên React DOM khi điều hướng từ `/inventory.html` sang `/cart.html`).

---

## 🚀 Lệnh chạy kiểm thử

```bash
dotnet restore
dotnet build
dotnet test -l "console;verbosity=detailed" --logger "trx;LogFileName=TestResults.trx"
```


---

## 📦 Thư mục từng phần theo chuẩn `lab X_phần X` (`lab5_phần A`..`D`, `lab6_phần A`/`B`/`E`, `lab7_phần B`/`C`/`D`, `lab8_phần A`..`C`)

### Lab 5 — Phần A: `lab5_phần A/` (`Lab5.csproj`, `Config/`)
- Lưu trữ nguyên vẹn phần cấu hình Lab 5 Phần A (`TestConfig.cs`, `ConfigReader.cs`, `appsettings.json`, `README_PHAN_A.md`), được loại trừ khỏi compile glob của `AutomationTests.csproj` (`<Compile Remove="lab5_phần A\**" />`).

### Lab 5 — Phần B: `lab5_phần B/` (`DriverFactory` đa trình duyệt)
- Bản gói độc lập của phần đã tích hợp trong framework chính (`Core/DriverFactory.cs`, cấu hình mẫu Chrome/Edge, log chạy thực tế và 4 ảnh minh chứng). Được loại trừ khỏi compile glob của `AutomationTests.csproj` (`<Compile Remove="lab5_phần B\**" />`).

### Lab 5 — Phần C: `lab5_phần C/` (`BaseTest` & `ScreenshotHelper`)
- Thư mục `lab5_phần C/` lưu trữ nguyên vẹn bài cài đặt `SeleniumFramework.Core.BaseTest` (abstract, bọc `try/finally` cho chụp ảnh và `Quit()`/`Dispose()`) và `SeleniumFramework.Utilities.ScreenshotHelper`.
- `AutomationTests.csproj` đã cấu hình `<Compile Remove="lab5_phần C\**" />` để giữ nguyên thư mục mà không gây trùng biên dịch khi build/test project chính.

### Lab 5 — Phần D (cùng khung Lab 5): `lab5_phần D/` (`LAB5.csproj`, `Data_lab5/users.json`, `Pages_lab5/InventoryPage.cs`, `Tests_lab5/LoginTests.cs`)
- Lưu trữ nguyên vẹn bài Lab 5 của thành viên vào thư mục con `lab5_phần D/`, được loại trừ khỏi compile glob của `AutomationTests.csproj` (`<Compile Remove="lab5_phần D\**" />`).

### Lab 6 — Phần A: `lab6_phần A/Lab6SeleniumTests/` (Tổ chức `[Category]` & chạy chọn lọc `--filter`)
- Lưu trữ nguyên vẹn bài Lab 6 Phần A của thành viên vào thư mục con `lab6_phần A/Lab6SeleniumTests/` (`Lab6SeleniumTests.csproj`, `BaseTest_lab6.cs`, `LoginTests_lab6.cs`, `CartTests_lab6.cs` với `[Category("Smoke")]`, `[Category("Login")]`, `[Category("Cart")]`, `[Category("Slow")]`).
- Đã loại trừ `lab6_phần A\**` khỏi compile glob của `AutomationTests.csproj` (`<Compile Remove="lab6_phần A\**" />`).

### Lab 6 — Phần B: `lab6_phần B/` (Logging vào `BaseTest` & Song song)
- Bản gói độc lập của phần đã tích hợp trong framework chính (`Utilities/Log.cs`, `Core/BaseTest.cs`, log chạy có pass/fail `[ERROR]` và 4 ảnh minh chứng). Được loại trừ khỏi compile glob của `AutomationTests.csproj` (`<Compile Remove="lab6_phần B\**" />`).

### Lab 6 — Phần E: `lab6_phần E/README.md` (AI sinh Test Case & Thẩm định)
- Lưu đầy đủ prompt & 5 ca kiểm thử AI sinh cho ô nhập `Postal Code` trên `saucedemo.com` kèm câu `Assert.That` NUnit C# và phân tích 2 ca không dùng được (**Ca 3** kiểm tra định dạng chữ cái mà `saucedemo.com` không có validation; **Ca 5** bịa quy tắc `maxlength <= 10`).

### Lab 7 — Phần B: `lab7_phần B/README.md` (Chọn lọc & Thẩm định Test Case)
- Bảng phân loại **GIỮ / BỎ / SỬA** cho 6 test case tính năng giỏ hàng trên `saucedemo.com` và giải thích lý do loại/sửa **TC4** (nút Add to cart đổi sang Remove sau lần click đầu), **TC5** (saucedemo không có trạng thái Out of stock), **TC6** (tối đa chỉ có 6 sản phẩm, không thể thêm 99 sản phẩm).

### Lab 7 — Phần C: `lab7_phần C/` (`CartPage.cs` & `CartTests.cs`)
- Bản gói độc lập của phần đã tích hợp trong framework chính (`Pages/CartPage.cs`, `Pages/InventoryPage.cs`, `Tests/CartTests.cs`, log build/test và 4 ảnh minh chứng). Được loại trừ khỏi compile glob của `AutomationTests.csproj` (`<Compile Remove="lab7_phần C\**" />`).

### Lab 7 — Phần D (kèm Phần E): `lab7_phần D/` (`Lab7.csproj`, `BaseTest.cs`, `DebugLab7Tests.cs`, `README.md`)
- Lưu trữ nguyên vẹn project Lab 7 Phần D (`Debug_PhanD_AssertSaiSoLuongGioHang` trong `DebugLab7Tests.cs`) và tài liệu `README.md` (gồm cả mục **Phần E — Thẩm định & bắt AI trả lời sai** và **Phần D — Debug có AI**). Đã loại trừ khỏi compile glob của `AutomationTests.csproj` (`<Compile Remove="lab7_phần D\**" />`).

### Lab 8 — Phần A: `lab8_phần A/` (`Lab8Capstone.csproj`, khung POM & Báo cáo Y7 AI)
- Lưu trữ nguyên vẹn bài Lab 8 Phần A (`Config_lab8_phanA/`, `Core_lab8_phanA/`, `Data_lab8_phanA/`, `Pages_lab8_phanA/`, `Tests_lab8_phanA/`, `Utilities_lab8_phanA/`, `AssemblyInfo.cs`, `Lab8Capstone.csproj` và báo cáo thẩm định AI `readme.md`). Đã loại trừ khỏi compile glob của `AutomationTests.csproj` (`<Compile Remove="lab8_phần A\**" />`).

### Lab 8 — Phần B: `lab8_phần B/` (`Lab8Capstone.csproj`, bộ test mở rộng & `TestResults/report.html`)
- Lưu trữ nguyên vẹn bài Lab 8 Phần B của thành viên gồm 5 nhóm test (`LoginTests.cs`, `InventoryTests.cs`, `CartTests.cs`, `CheckoutTests.cs`, `LogoutTests.cs`), đầy đủ Page Objects (`CartPage`, `CheckoutPage`, `InventoryPage`, `LoginPage`, `MenuComponent`) và kết quả `.trx` / `TestResults/report.html`. Đã loại trừ khỏi compile glob của `AutomationTests.csproj` (`<Compile Remove="lab8_phần B\**" />`).

### Lab 8 — Phần C: `lab8_phần C/README.md` (Quy trình Git, Nhánh, Conventional Commits & Pull Request)
- Lưu tài liệu hướng dẫn quy trình Git thực chiến (tách nhánh `feature/lab8-phan-c` từ `main`, commit theo Conventional Commits, tạo Pull Request & xử lý conflict) và bảng lịch sử PR của repo (`#5` `feature/assignment`, `feature/lab8-phan-c` → `main`). Đã loại trừ khỏi compile glob của `AutomationTests.csproj` (`<Compile Remove="lab8_phần C\**" />`).
