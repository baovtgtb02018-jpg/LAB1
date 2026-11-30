# Lab 5 — Phần B: Driver Factory (`Core/DriverFactory.cs`)

## 1. Mục tiêu Phần B
- Xây dựng lớp `ASM.Core.DriverFactory` (`Core/DriverFactory.cs`) trên nền project `AutomationTests.csproj` (`asm1`).
- Đảm bảo **tính đa hình**: phương thức `Create(TestConfig cfg)` trả về kiểu `IWebDriver` (không trả về `ChromeDriver`).
- Hỗ trợ tối thiểu 2 trình duyệt (**Chrome**, **Edge**, và **Firefox**).
- Hỗ trợ chế độ `Headless` và kích thước cửa sổ (`WindowWidth` x `WindowHeight`) cho **mọi** trình duyệt với cú pháp tham số riêng của từng trình duyệt.
- Khi cấu hình nhập sai tên trình duyệt, ném ngoại lệ kèm thông báo rõ ràng nêu đúng tên bị gõ sai.
- Chứng minh đổi trình duyệt chỉ bằng cách sửa **1 giá trị** trong `Config/appsettings.json` mà **không sửa bất kỳ file `.cs` nào**.

> **Lưu ý môi trường thực thi:** Máy thực hành hiện cài đặt sẵn **Google Chrome** và **Microsoft Edge** (chưa cài Mozilla Firefox). Mã nguồn `DriverFactory.cs` vẫn cài đặt đầy đủ cho cả 3 trình duyệt (`Chrome`, `Edge`, `Firefox`), và phần chạy kiểm chứng thực tế được thực hiện trên **Chrome** và **Edge**.

---

## 2. Thiết kế `Core/DriverFactory.cs`

| Thành phần | Chi tiết |
|---|---|
| Kiểu trả về | `public static IWebDriver Create(TestConfig cfg)` |
| Trình duyệt hỗ trợ | `"chrome"` -> `new ChromeDriver(ChromeOpts(cfg))`<br>`"edge"` -> `new EdgeDriver(EdgeOpts(cfg))`<br>`"firefox"` -> `new FirefoxDriver(FirefoxOpts(cfg))` |
| Tham số Chrome / Edge | Headless: `--headless=new`<br>Kích thước: `--window-size={cfg.WindowWidth},{cfg.WindowHeight}`<br>Ổn định CI/Container: `--no-sandbox`, `--disable-dev-shm-usage` |
| Tham số Firefox | Headless: `--headless` (không dùng `=new`)<br>Kích thước: `--width={cfg.WindowWidth}`, `--height={cfg.WindowHeight}` |
| Kích thước non-headless | Gán tường minh `driver.Manage().Window.Size = new Size(...)`, **không** dùng `Maximize()` |
| Xử lý lỗi tên sai | Ném `ArgumentException($"Trinh duyet '{rawBrowser}' khong duoc ho tro. Vui long chon: Chrome, Edge hoac Firefox.", nameof(cfg))` |

---

## 3. Kết quả chạy thực tế trên `AutomationTests.csproj`

### 3.1. Chạy với `"Browser": "Chrome"`
- Cấu hình: `Config/appsettings.Chrome.json` (`"Browser": "Chrome"`, `"Headless": true`)
- Kết quả (`logs/run_chrome.txt`): **8/8 Passed** (`DangNhap_01`..`DangNhap_06`, `SapXepGia_ThapDenCao_TangDan`, `Test_GetProducts_And_Assert`), tổng thời gian `39.9255 Seconds`.
- Ảnh minh chứng: `screenshots/PhanB_02_Chay_Chrome.png`.

### 3.2. Đổi sang `"Browser": "Edge"` (0 dòng `.cs` bị sửa)
- Cấu hình: `Config/appsettings.Edge.json` (`"Browser": "Edge"`, `"Headless": true`)
- Log biên dịch cho thấy MSBuild bỏ qua `CoreCompile` (`Skipping target "CoreCompile" because all output files are up-to-date`), chỉ copy lại `Config\appsettings.json`.
- Kết quả (`logs/run_edge.txt`): **8/8 Passed**, tổng thời gian `47.8183 Seconds`.
- Ảnh minh chứng: `screenshots/PhanB_03_Chay_Edge.png`.

### 3.3. Kiểm tra trình duyệt không hỗ trợ (`"Browser": "Chromee"`)
- Khi đổi `Browser` thành `"Chromee"`, `ASM.Core.DriverFactory.Create` ném đúng ngoại lệ:
  `System.ArgumentException : Trinh duyet 'Chromee' khong duoc ho tro. Vui long chon: Chrome, Edge hoac Firefox. (Parameter 'cfg')`
- Log chi tiết: `logs/invalid_browser_error.txt` | Ảnh minh chứng: `screenshots/PhanB_04_Loi_Trinh_Duyet_Sai.png`.

---

## 4. Danh sách file trong gói nộp
- `Core/DriverFactory.cs`: Mã nguồn DriverFactory đa trình duyệt (`namespace ASM.Core`).
- `Config/appsettings.Chrome.json`, `Config/appsettings.Edge.json`: Hai cấu hình mẫu khi chạy đối chiếu.
- `logs/`: Log chạy thực tế `run_chrome.txt`, `run_edge.txt`, `invalid_browser_error.txt`.
- `screenshots/`: Ảnh chụp mã nguồn và kết quả thực thi trên Chrome, Edge và trường hợp báo lỗi trình duyệt sai.
