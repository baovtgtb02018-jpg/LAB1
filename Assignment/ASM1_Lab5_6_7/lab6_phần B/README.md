# Lab 6 — Phần B: Logging vào BaseTest (`Utilities/Log.cs` & `Core/BaseTest.cs`)

## 1. Mục tiêu Phần B
- Xây dựng lớp tiện ích `ASM.Utilities.Log` (`Utilities/Log.cs`) trên nền project `AutomationTests.csproj` (`asm1`), hỗ trợ `Info` và `Error`, mỗi dòng có **dấu thời gian + mức độ** (`[yyyy-MM-dd HH:mm:ss.fff] [INFO]` / `[ERROR]`).
- Sử dụng `TestContext.Progress.WriteLine(...)` tích hợp sẵn của NUnit (hiển thị theo thời gian thực khi chạy với `-l "console;verbosity=detailed"`).
- Tích hợp logging vào lớp cha `ASM.Core.BaseTest` (`Core/BaseTest.cs`):
  - Trong `[SetUp]`: ghi mốc bắt đầu test kèm tên ca test, trình duyệt, chế độ `Headless`, và `ThreadId`.
  - Trong `[TearDown]`: ghi kết quả `OK` (`Log.Info`) khi test đạt, hoặc ghi lỗi (`Log.Error`) kèm thông báo lỗi và đường dẫn ảnh chụp màn hình khi test `Failed`.
- **Tuân thủ quy tắc tách tầng:** Các file test trong `Tests/*.cs` **tuyệt đối không tự viết log** — toàn bộ nhật ký tự động phát sinh từ `BaseTest`.
- Đảm bảo **thread-safe** khi chạy song song (`[assembly: Parallelizable(ParallelScope.Fixtures)]`, `[assembly: LevelOfParallelism(3)]`, `"Headless": true`, field `driver` là biến instance thường chứ không `static`).

---

## 2. Kiểm chứng quy tắc file test không tự viết log
Kiểm tra toàn bộ thư mục `Tests/*.cs` (`LoginTest.cs`, `InventoryTests.cs`, `CartTests.cs`):
- Không có bất kỳ lời gọi `Log.Info`, `Log.Error`, `TestContext.Progress`, hay `Console.WriteLine` nào trong các class test.
- Mọi dòng `[INFO]` và `[ERROR]` trên terminal đều xuất phát duy nhất từ `Core/BaseTest.cs` gọi qua `Utilities/Log.cs`.

---

## 3. Đoạn nhật ký thật có cả ca đậu (`[INFO]`) và ca rớt (`[ERROR]`)

Chạy bằng lệnh:
```bash
dotnet test AutomationTests.csproj --no-build -l "console;verbosity=detailed" --filter "Category=Smoke"
```
(Tạm thời kích hoạt 1 test Assert sai `MinhHoaLogLoi_ThatBai` để thu nhật ký lỗi thật và kiểm tra cơ chế chụp ảnh lỗi, sau đó gỡ bỏ để project xanh trở lại.)

Trích đoạn nhật ký thật từ `logs/nhat_ky_co_dau_va_rot_ERROR.txt`:
```text
[2026-11-23 20:38:56.620] [INFO] Bat dau: ThemSanPhamVaoGio_HienThiDungTrongGioHang | Browser=Chrome | Headless=True | Thread=15
[2026-11-23 20:38:56.620] [INFO] Bat dau: MinhHoaLogLoi_ThatBai | Browser=Chrome | Headless=True | Thread=13
[2026-11-23 20:38:56.620] [INFO] Bat dau: DangNhap_01_standard_user | Browser=Chrome | Headless=True | Thread=14
[2026-11-23 20:39:00.396] [ERROR] Ket qua ROT (FAILED): MinhHoaLogLoi_ThatBai | Chi tiet:   Co tinh Assert sai so luong san pham (99 != 6) de ghi nhan dong [ERROR] trong log Lab 6 Phan B.
Assert.That(inventoryPage.DemSoLuongSanPham(), Is.EqualTo(99))
  Expected: 99
  But was:  6

[2026-11-23 20:39:00.461] [INFO] Ket qua OK (Passed): DangNhap_01_standard_user
[2026-11-23 20:39:00.593] [INFO] Da chup anh man hinh loi: G:\Kiểm thử\ASM1_Lab5_6_7\bin\Debug\net10.0\screenshots\MinhHoaLogLoi_ThatBai_20261123_203900_398.png
```

---

## 4. Danh sách file trong gói nộp
- `Utilities/Log.cs`: Lớp helper ghi log có dấu thời gian và mức độ `[INFO]` / `[ERROR]`.
- `Core/BaseTest.cs`: Lớp cha quản lý vòng đời driver, logging `[SetUp]`/`[TearDown]`, chụp ảnh lỗi và chạy song song an toàn.
- `logs/nhat_ky_co_dau_va_rot_ERROR.txt`: Toàn văn nhật ký thật của lần chạy có cả ca đạt (`[INFO]`) và ca rớt (`[ERROR]`).
- `logs/nhat_ky_chay_xanh_song_song.txt`: Toàn văn nhật ký thật khi toàn bộ 10/10 ca test chạy song song đạt `Passed` (`38.4938 Seconds`).
- `screenshots/`: Ảnh chụp code `Log.cs` & `BaseTest.cs`, ảnh nhật ký thật có `[INFO]` & `[ERROR]`, ảnh trình duyệt thực tế tự động chụp khi ca test rớt (`PhanB_03_Anh_Chup_Khi_Test_Rot.png`), và ảnh log chạy song song xanh.
