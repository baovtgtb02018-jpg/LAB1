# CafePoly Automation Test Suite — Nhóm 6 (`SOF3091`)

[![CafePoly Automation Tests CI](https://github.com/baovtgtb02018-jpg/LAB1/actions/workflows/ci-tests.yml/badge.svg)](https://github.com/baovtgtb02018-jpg/LAB1/actions/workflows/ci-tests.yml)

Dự án kiểm thử tự động **End-to-End UI + SQL Server** cho hệ thống quản lý và đặt đồ uống **Cafe Nhóm 6** (`http://cafepoly.runasp.net`), xây dựng theo kiến trúc **Page Object Model (POM)** trên **.NET 10 + NUnit 4 + Selenium WebDriver**, tích hợp xuất báo cáo **HTML / PDF / Excel (ClosedXML 13 cột kèm ảnh chụp)** và chạy tự động qua **GitHub Actions CI/CD**.

---

## 1. Tổng quan độ phủ kiểm thử (25/25 Use Case — 100%)

- **Tổng Use Case bao phủ:** `UC01` – `UC25` (**25 / 25 Use Case**)
- **Tổng số Test Case thiết kế:** **107 Test Case** ([`TestCases_ToanDuAn_25UC.xlsx`](Assignment/docs/TestCases_ToanDuAn_25UC.xlsx) | [`TestCases_ToanDuAn_25UC.md`](Assignment/docs/TestCases_ToanDuAn_25UC.md)):
  - **55 Automated Test Case (`TC01–TC55`):** Chạy ổn định **54/54 Passed (0 Failed, 0 Skipped)** trên cả máy cá nhân và GitHub Actions CI (`TC23` được gắn `[Explicit]` để không tạo tài khoản rác trong CSDL thật `db85539`).
  - **52 Manual Test Case (`M-UC01-01` – `M-UC25-01`):** Bao phủ các luồng nhạy cảm/phần cứng (OTP Gmail SMTP, AI FaceID 360°, In nhiệt K80, Admin duyệt chi trả bảng lương 4 bước, VietQR chuyển khoản thật, CRUD ghi/xóa CSDL).
- **25 Sơ đồ Workflow Positive / Negative (`UC01–UC25`):** [`Workflow_Positive_Negative_25UC.md`](Assignment/docs/Workflow_Positive_Negative_25UC.md) và bộ 25 ảnh PNG tại [`Assignment/docs/Workflows_25UC/`](Assignment/docs/Workflows_25UC/).
- **Bảng chọn lọc AI có kiểm soát (`GIỮ / SỬA / BỎ` + Bắt lỗi AI):** [`Bang_Chon_Loc_AI_CafePoly.xlsx`](Assignment/docs/Bang_Chon_Loc_AI_CafePoly.xlsx) | [`Bang_Chon_Loc_AI_CafePoly.md`](Assignment/docs/Bang_Chon_Loc_AI_CafePoly.md).

---

## 2. Công nghệ & Thư viện sử dụng

| Thành phần | Công nghệ / Phiên bản | Vai trò |
| :--- | :--- | :--- |
| **Ngôn ngữ & Runtime** | C# / `.NET 10.0` | Xây dựng test framework và tool xuất báo cáo |
| **Test Framework** | `NUnit 4.3.2`, `NUnit3TestAdapter 5.0.0`, `Microsoft.NET.Test.Sdk 17.14.0` | Tổ chức TestFixture, Assert, Filter và xuất `.trx` |
| **UI Automation** | `Selenium.WebDriver 4.54.0`, `Selenium.Support 4.54.0` | Điều khiển Chrome/Edge (Headless & UI) chuẩn POM + Explicit Wait |
| **Cơ sở dữ liệu** | `Microsoft.Data.SqlClient 8.0.0` | Đối chiếu trực tiếp dữ liệu UI với SQL Server `db85539` |
| **Xuất báo cáo** | PowerShell + `ClosedXML 0.105.0` (`ReportGenerator`) | Tự động xuất HTML, PDF, XLSX (13 cột nhúng ảnh PNG) & Log |
| **CI/CD** | GitHub Actions ([`.github/workflows/ci-tests.yml`](.github/workflows/ci-tests.yml)) | Tự chạy 54 test Headless trên `ubuntu-latest` & lưu artifact `cafepoly-test-results` |

---

## 3. Cấu trúc thư mục

```text
LAB1
├── .github/workflows/
│   └── ci-tests.yml                        # Workflow CI/CD: Build, Test 54 ca, Xuất báo cáo & Upload Artifact
├── Assignment/
│   ├── CafePolyAutomationTest/             # Dự án kiểm thử chính (NUnit + Selenium + SQL)
│   │   ├── Config/TestConfig.cs            # Đọc cấu hình từ env var, appsettings.Local.json, .runsettings
│   │   ├── Core/                           # BaseTest (chụp ảnh TearDown), DriverFactory, DatabaseHelper
│   │   ├── Data/                           # users.json & test_cases.json (metadata 55 automated TC)
│   │   ├── Pages/                          # Page Objects: BasePage, HomePage, LoginPage, RegisterPage, MenuPage, AccountSecurityPage, BackofficePage, AssistantPage, LocationPage
│   │   ├── Tests/                          # TrangChuTests, DangNhapTests, DangKyTests, ThucDonTests, DatBanTests, TroLyAiTests, TaiKhoanBaoMatTests, NghiepVuQuayVaQuanTriTests
│   │   ├── appsettings.json                # Cấu hình công khai (không chứa mật khẩu/secret)
│   │   ├── CafePoly.runsettings            # Cấu hình NUnit / Headless / Timeout
│   │   └── CafePolyAutomationTest.csproj
│   ├── docs/                               # Tài liệu nộp giảng viên & minh chứng
│   │   ├── TestCases_ToanDuAn_25UC.xlsx    # Bộ 107 Test Case phủ 25/25 UC (có công thức thống kê)
│   │   ├── Bang_Chon_Loc_AI_CafePoly.xlsx  # Bảng chọn lọc AI (GIỮ/SỬA/BỎ), Checklist 6 điểm & Lỗi AI
│   │   ├── Workflow_Positive_Negative_25UC.md
│   │   └── Workflows_25UC/                 # 25 ảnh sơ đồ luồng đi PNG (UC01_Workflow.png – UC25_Workflow.png)
│   └── CafePolyAutomationTest.slnx
├── Code/
│   └── Export-TestReportExcel.ps1          # Script PowerShell xuất báo cáo HTML, PDF, XLSX & Log từ .trx
├── ReportGenerator/                        # Ứng dụng .NET xuất Excel ClosedXML 13 cột kèm ảnh PNG
├── Labs/                                   # Lưu trữ báo cáo các bài Lab1–Lab7 của nhóm
└── README.md
```

---

## 4. Hướng dẫn cài đặt & chạy kiểm thử từ repo mới clone

### Bước 1: Clone repo và build dự án
```bash
git clone https://github.com/baovtgtb02018-jpg/LAB1.git
cd LAB1
dotnet restore Assignment/CafePolyAutomationTest/CafePolyAutomationTest.csproj
dotnet build Assignment/CafePolyAutomationTest/CafePolyAutomationTest.csproj --configuration Release
```

### Bước 2: Cấu hình chuỗi kết nối SQL Server (tùy chọn bảo mật, không commit lên Git)
- **Cách A (Biến môi trường PowerShell / CI):**
  ```powershell
  $env:CAFE_CONNECTION_STRING="Server=<SERVER>; Database=<DB>; User Id=<USER>; Password=<PASSWORD>; Encrypt=True; TrustServerCertificate=True; MultipleActiveResultSets=True;"
  ```
- **Cách B (File cục bộ `appsettings.Local.json` đã được `.gitignore` chặn đẩy lên Git):**
  Tạo file `Assignment/CafePolyAutomationTest/appsettings.Local.json` với nội dung:
  ```json
  {
    "ConnectionString": "Server=<SERVER>; Database=<DB>; User Id=<USER>; Password=<PASSWORD>; Encrypt=True; TrustServerCertificate=True; MultipleActiveResultSets=True;"
  }
  ```

### Bước 3: Chạy kiểm thử tự động & xuất báo cáo
- **Chạy toàn bộ 54 ca tự động an toàn (bỏ `TC23` `[Explicit]`):**
  ```powershell
  dotnet test Assignment/CafePolyAutomationTest/CafePolyAutomationTest.csproj --no-build --configuration Release --filter "FullyQualifiedName!~TC23"
  ```
- **Chạy chế độ ẩn Chrome (`Headless=true`):**
  ```powershell
  dotnet test Assignment/CafePolyAutomationTest/CafePolyAutomationTest.csproj --no-build --configuration Release --filter "FullyQualifiedName!~TC23" -- 'TestRunParameters.Parameter(name=\"Headless\", value=\"true\")'
  ```
- **Chạy nhanh 1 nhóm kiểm thử khi demo:**
  ```powershell
  dotnet test Assignment/CafePolyAutomationTest/CafePolyAutomationTest.csproj --filter "FullyQualifiedName~TaiKhoanBaoMatTests"
  ```
- **Chạy test & tự động xuất báo cáo HTML / PDF / Excel (13 cột kèm ảnh PNG):**
  ```powershell
  ./Code/Export-TestReportExcel.ps1 -RunTest -Open
  ```

---

## 5. Minh họa trực quan Workflow & Ma trận Test Case

### Tổng quan Use Case → Test Case & Quy trình kiểm thử
![Ma trận Use Case và Test Case](Assignment/docs/UseCase_Positive_Negative.png)

![Quy trình Workflow Positive / Negative](Assignment/docs/Workflow_Positive_Negative.png)

### Ví dụ Sơ đồ Luồng đi Positive / Negative theo từng Use Case (`UC01–UC25`)
| UC01 — Đăng nhập / Đăng ký | UC10 — Chấm công QR Động & FaceID | UC25 — ChatBot Gemini & SQL |
| :---: | :---: | :---: |
| ![UC01](Assignment/docs/Workflows_25UC/UC01_Workflow.png) | ![UC10](Assignment/docs/Workflows_25UC/UC10_Workflow.png) | ![UC25](Assignment/docs/Workflows_25UC/UC25_Workflow.png) |
