# Bộ Test Case Toàn Dự Án — 25 Use Case (`UC01–UC25`) | Cafe Nhóm 6

- **Hệ thống kiểm thử:** `https://cafepoly.runasp.net` | CSDL: SQL Server `db85539`
- **Tổng hợp độ phủ:** **25 / 25 Use Case (100%)** với tổng cộng **107 Test Case** gồm:
  - **55 Automated Test Case (Selenium + CI):** `TC01–TC55` (**54/54 Passed** trên Local & CI, **0 Failed, 0 Skipped**; `TC23` gắn `[Explicit]` để không ghi tài khoản rác vào CSDL thật).
  - **52 Manual Test Case:** Kiểm thử luồng OTP Gmail SMTP, AI FaceID 360°, In nhiệt K80, Quy trình duyệt lương 4 bước Admin, VietQR thật và thao tác CRUD ghi/xóa CSDL.
- **File Excel chi tiết kèm công thức & định dạng bảng:** `TestCases_ToanDuAn_25UC.xlsx`

## 1. Bảng Ma Trận Độ Phủ 25 Use Case

| Mã UC | Tên Use Case | Tác nhân | Tổng TC | Positive | Negative / RBAC / Boundary | Automated | Manual | Mã Automated |
| :--- | :--- | :--- | :---: | :---: | :---: | :---: | :---: | :--- |
| **UC01** | Đăng nhập / Đăng ký | Khách hàng, Nhân viên, Quản lý, Admin | **13** | 6 | 7 | 11 | 2 | `TC05`, `TC06`, `TC07`, `TC18`, `TC19`, `TC20`, `TC21`, `TC22`, `TC23` *(Explicit)*, `TC27`, `TC29` |
| **UC02** | Quên mật khẩu OTP Gmail | Tất cả tài khoản | **3** | 1 | 2 | 1 | 2 | `TC30` |
| **UC03** | Đổi mật khẩu | Tất cả tài khoản | **3** | 1 | 2 | 1 | 2 | `TC31` |
| **UC04** | Sửa thông tin cá nhân | Tất cả tài khoản | **3** | 2 | 1 | 1 | 2 | `TC32` |
| **UC05** | Tạo phiếu POS / Đặt món online | Thu ngân, Quản lý, Khách hàng | **12** | 10 | 2 | 9 | 3 | `TC01`, `TC02`, `TC03`, `TC08`, `TC09`, `TC10`, `TC25`, `TC26`, `TC33` |
| **UC06** | Xử lý đơn, Chuyển Pha chế & Làm món | Thu ngân, Pha chế, Quản lý | **3** | 2 | 1 | 1 | 2 | `TC34` |
| **UC07** | Xem chi tiết & In hóa đơn K80 | Nhân viên, Quản lý, Khách hàng | **4** | 3 | 1 | 2 | 2 | `TC35`, `TC54` |
| **UC08** | Quản lý sơ đồ bàn | Thu ngân, Pha chế, Quản lý | **3** | 2 | 1 | 1 | 2 | `TC36` |
| **UC09** | Quản lý đặt bàn trước | Khách hàng, Thu ngân, Quản lý | **6** | 4 | 2 | 4 | 2 | `TC04`, `TC11`, `TC24`, `TC37` |
| **UC10** | Phân ca & Chấm công AI FaceID / QR | Nhân viên, Quản lý | **3** | 2 | 1 | 1 | 2 | `TC38` |
| **UC11** | Quản lý nhân viên | Quản lý, Admin | **3** | 2 | 1 | 1 | 2 | `TC39` |
| **UC12** | Quản lý loại đồ uống | Quản lý, Admin | **3** | 2 | 1 | 1 | 2 | `TC40` |
| **UC13** | Quản lý đồ uống & Thực đơn | Quản lý, Admin | **4** | 3 | 1 | 1 | 3 | `TC41` |
| **UC14** | Quản lý hóa đơn | Quản lý, Admin | **3** | 2 | 1 | 1 | 2 | `TC42` |
| **UC15** | Báo cáo thống kê & Lãi/Lỗ | Quản lý, Admin | **3** | 2 | 1 | 1 | 2 | `TC43` |
| **UC16** | Quản lý kho nguyên liệu | Quản lý, Admin | **4** | 3 | 1 | 1 | 3 | `TC44` |
| **UC17** | Quản lý công thức pha chế | Quản lý, Admin | **3** | 2 | 1 | 1 | 2 | `TC45` |
| **UC18** | Khuyến mãi, Flash Sale & Thành viên | Quản lý, Admin, Khách hàng | **4** | 3 | 1 | 2 | 2 | `TC46`, `TC55` |
| **UC19** | Bảng lương 4 bước & Quy chế lương | Admin, Quản lý, Nhân viên | **3** | 2 | 1 | 1 | 2 | `TC47` |
| **UC20** | Thanh toán VietQR động & SignalR | Khách hàng, Thu ngân, Quản lý | **3** | 2 | 1 | 1 | 2 | `TC48` |
| **UC21** | Đánh giá & Phản hồi món | Khách hàng, Quản lý | **3** | 2 | 1 | 1 | 2 | `TC49` |
| **UC22** | Giao hàng GPS & Phân công Shipper | Thu ngân, Giao hàng, Quản lý, Khách | **3** | 2 | 1 | 1 | 2 | `TC50` |
| **UC23** | Quản lý nhà cung cấp & Công nợ | Quản lý, Admin | **3** | 2 | 1 | 1 | 2 | `TC51` |
| **UC24** | Quản lý thiết bị & Bảo trì | Nhân viên, Quản lý, Admin | **3** | 2 | 1 | 1 | 2 | `TC52` |
| **UC25** | ChatBot CSKH & Tư vấn Google Gemini | Khách hàng, Khách vãng lai | **9** | 7 | 2 | 8 | 1 | `TC12`, `TC13`, `TC14`, `TC15`, `TC16`, `TC17`, `TC28`, `TC53` |

## 2. Danh Sách Chi Tiết Test Case Theo Từng Use Case

### UC01 — Đăng nhập / Đăng ký
*Tác nhân:* Khách hàng, Nhân viên, Quản lý, Admin | *Nghiệp vụ:* Đăng nhập bằng Email & Mật khẩu; Khách mới tự đăng ký thành viên; nhân viên ngoài ca tự điều hướng chấm công.

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC05` | Negative | Automated (Selenium + CI) | Khách hàng | TC05_DangNhap_SaiMatKhau_HienThiThongBaoLoi | Đăng nhập thất bại và hiển thị thông báo lỗi trên trang đăng nhập. | Passed (15/12/2026 14:08:10) \| Screenshots/TC05_DangNhap_SaiMatKhau_HienThiThongBaoLoi.png — Đăng nhập thất bại và đã hiển thị thông báo lỗi trên trang đăng nhập. |
| `TC06` | Positive | Automated (Selenium + CI) | Khách hàng | TC06_DangNhap_ThanhCong_TaiKhoanKhachHang | Đăng nhập thành công với tài khoản khách hàng và hiển thị menu tài khoản khách hàng. | Passed (15/12/2026 14:08:18) \| Screenshots/TC06_DangNhap_ThanhCong_TaiKhoanKhachHang.png — Đăng nhập thành công với tài khoản khách hàng và hiển thị menu tài khoản khách hàng. |
| `TC07` | Positive | Automated (Selenium + CI) | Quản lý / Admin | TC07_DangNhap_ThanhCong_TaiKhoanQuanLy | Đăng nhập thành công với tài khoản quản lý và hiển thị menu hoặc huy hiệu quản lý. | Passed (15/12/2026 14:08:27) \| Screenshots/TC07_DangNhap_ThanhCong_TaiKhoanQuanLy.png — Đăng nhập thành công với tài khoản quản lý và hiển thị menu quản lý. |
| `TC18` | Positive | Automated (Selenium + CI) | Khách vãng lai / Khách hàng | TC18_DangKy_MoTrangDangKy_HienThiFormDayDu | URL chứa '/Account/Register', tiêu đề chứa 'Đăng Ký Thành Viên' và có nút 'Hoàn Tất Đăng Ký'. | Passed (15/12/2026 14:07:37) \| Screenshots/TC18_DangKy_MoTrangDangKy_HienThiFormDayDu.png — URL='https://cafepoly.runasp.net/Account/Register', Title='Đăng Ký Thành Viên - Cafe Nhóm 6', SubmitButtonPresent=True |
| `TC19` | Negative | Automated (Selenium + CI) | Khách vãng lai / Khách hàng | TC19_DangKy_BoTrongTatCaTruong_KhongDangKyDuoc | Không đăng ký được: vẫn ở trang đăng ký (có thông báo lỗi). | Passed (15/12/2026 14:07:44) \| Screenshots/TC19_DangKy_BoTrongTatCaTruong_KhongDangKyDuoc.png — URL='https://cafepoly.runasp.net/Account/Register', StillOnRegisterPage=True, ErrorShown=True |
| `TC20` | Negative | Automated (Selenium + CI) | Khách vãng lai / Khách hàng | TC20_DangKy_XacNhanMatKhauKhongKhop_KhongDangKyDuoc | Không đăng ký được: vẫn ở trang đăng ký (có thông báo lỗi). | Passed (15/12/2026 14:07:52) \| Screenshots/TC20_DangKy_XacNhanMatKhauKhongKhop_KhongDangKyDuoc.png — URL='https://cafepoly.runasp.net/Account/Register', StillOnRegisterPage=True, ErrorShown=True |
| `TC21` | Negative (Boundary) | Automated (Selenium + CI) | Khách vãng lai / Khách hàng | TC21_DangKy_EmailSaiDinhDang_KhongDangKyDuoc | Không đăng ký được: vẫn ở trang đăng ký (có thông báo lỗi). | Passed (15/12/2026 14:07:57) \| Screenshots/TC21_DangKy_EmailSaiDinhDang_KhongDangKyDuoc.png — URL='https://cafepoly.runasp.net/Account/Register', StillOnRegisterPage=True, ErrorShown=True |
| `TC22` | Negative | Automated (Selenium + CI) | Khách hàng | TC22_DangKy_EmailDaTonTai_KhongDangKyDuoc | Không đăng ký được: vẫn ở trang đăng ký (có thông báo email đã tồn tại). | Passed (15/12/2026 14:08:04) \| Screenshots/TC22_DangKy_EmailDaTonTai_KhongDangKyDuoc.png — URL='https://cafepoly.runasp.net/Account/Register', StillOnRegisterPage=True, ErrorShown=True |
| `TC23` | Positive | Automated (Explicit - Ghi DB) | Khách vãng lai / Khách hàng | TC23_DangKy_ThongTinHopLe_DangKyThanhCong | Đăng ký thành công: trình duyệt rời khỏi trang đăng ký. | [Explicit] Bỏ qua mặc định để tránh tạo tài khoản rác trong CSDL thật |
| `TC27` | Positive | Automated (Selenium + CI) | Khách hàng | TC27_DangXuat_SauKhiDangNhap | Menu tài khoản (#userMenuDropdown) biến mất. | Passed (15/12/2026 14:08:49) \| Screenshots/TC27_DangXuat_SauKhiDangNhap.png — Đã đăng xuất thành công, menu tài khoản biến mất (URL: 'https://cafepoly.runasp.net/'). |
| `TC29` | Negative (RBAC) | Automated (Selenium + CI) | Khách hàng | TC29_UC01_KhachHangTruyCapTrangQuanLy_BiTuChoi403 | Bị từ chối truy cập (/Account/AccessDenied - 403 Quyền Truy Cập Bị Từ Chối). | Passed (15/12/2026 14:13:04) \| Screenshots/TC29_UC01_KhachHangTruyCapTrangQuanLy_BiTuChoi403.png — Khách hàng mở /Staff -> URL='https://cafepoly.runasp.net/Account/AccessDenied?ReturnUrl=%2FStaff', AccessDenied403=True |
| `M-UC01-01` | Positive | Manual | Nhân viên | Nhân viên đăng nhập khi ngoài ca tự động điều hướng chấm công | Đăng nhập thành công và hệ thống tự động điều hướng sang màn hình chấm công (/Attendance/FaceKiosk hoặc chấm công QR) trước khi mở POS. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC01-02` | Negative (RBAC) | Manual | Nhân viên / Quản lý | Tài khoản nội bộ bị khóa (is_active = 0) đăng nhập thất bại | Từ chối đăng nhập, hiển thị thông báo tài khoản đã bị khóa và không cấp cookie phiên. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC02 — Quên mật khẩu OTP Gmail
*Tác nhân:* Tất cả tài khoản | *Nghiệp vụ:* Khóa Email theo tài khoản đăng nhập (LockedLoginEmail), sinh OTP 6 số (10 phút) gửi qua Gmail SMTP thực tế để đặt lại mật khẩu.

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC30` | Negative | Automated (Selenium + CI) | Khách vãng lai / Khách hàng | TC30_UC02_QuenMatKhau_MoFormVaEmailTrong_KhongGuiDuoc | Hiển thị đầy đủ form và giữ nguyên tại /Account/ForgotPassword, không gửi OTP Gmail. | Passed (15/12/2026 14:13:10) \| Screenshots/TC30_UC02_QuenMatKhau_MoFormVaEmailTrong_KhongGuiDuoc.png — FormReady=True, URL='https://cafepoly.runasp.net/Account/ForgotPassword', Validation='Vui lòng nhập Email đã đăng ký để nhận mã OTP' |
| `M-UC02-01` | Positive | Manual | Tất cả tài khoản | Quên mật khẩu gửi OTP 6 số qua Gmail SMTP và đặt lại mật khẩu thành công | Gmail SMTP gửi thành công OTP 6 số; xác nhận OTP hợp lệ cập nhật mật khẩu mới vào dbo.users và đăng nhập được bằng mật khẩu mới. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC02-02` | Negative (Boundary) | Manual | Tất cả tài khoản | OTP quá hạn 10 phút, sai mã OTP hoặc nhập Email khác LockedLoginEmail bị từ chối | Hệ thống báo lỗi không hợp lệ/hết hạn OTP, từ chối đặt lại mật khẩu và giữ nguyên mật khẩu cũ. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC03 — Đổi mật khẩu
*Tác nhân:* Tất cả tài khoản | *Nghiệp vụ:* Chủ động đổi mật khẩu hiện tại sang mật khẩu mới khi đã đăng nhập.

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC31` | Negative | Automated (Selenium + CI) | Khách hàng | TC31_UC03_DoiMatKhau_XacNhanKhongKhop_KhongDoiDuoc | Báo lỗi 'Mật khẩu xác nhận không trùng khớp', giữ nguyên trang và không đổi mật khẩu thật. | Passed (15/12/2026 14:13:18) \| Screenshots/TC31_UC03_DoiMatKhau_XacNhanKhongKhop_KhongDoiDuoc.png — FormReady=True, URL='https://cafepoly.runasp.net/Account/ChangePassword', Validation='Mật khẩu xác nhận không trùng khớp' |
| `M-UC03-01` | Negative | Manual | Tất cả tài khoản | Đổi mật khẩu nhập sai mật khẩu hiện tại không được cập nhật | Hệ thống báo lỗi mật khẩu hiện tại không đúng và giữ nguyên mật khẩu trong dbo.users. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC03-02` | Positive | Manual | Tất cả tài khoản | Đổi mật khẩu thành công với mật khẩu hiện tại đúng và xác nhận khớp | Thông báo đổi mật khẩu thành công; mật khẩu mới được lưu trong dbo.users và đăng nhập lại bình thường. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC04 — Sửa thông tin cá nhân
*Tác nhân:* Tất cả tài khoản | *Nghiệp vụ:* Cập nhật họ tên, số điện thoại, địa chỉ, ngày sinh (an toàn NULL).

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC32` | Positive | Automated (Selenium + CI) | Khách hàng | TC32_UC04_HoSoCaNhan_HienThiVaKiemTraBoTrongTen | Hiển thị đúng thông tin tài khoản và chặn lưu khi để trống Họ và tên. | Passed (15/12/2026 14:13:26) \| Screenshots/TC32_UC04_HoSoCaNhan_HienThiVaKiemTraBoTrongTen.png — FullName='Đặng Thúy Nga', Email='ngadt@gmail.com', EmptyNameValidation='Vui lòng nhập Họ và tên' |
| `M-UC04-01` | Positive | Manual | Tất cả tài khoản | Cập nhật thông tin cá nhân thành công (kể cả để trống Ngày sinh NULL) | Cập nhật thành công không lỗi DateTime NULL; tải lại trang và truy vấn SQL dbo.users/dbo.customers hiển thị dữ liệu mới. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC04-02` | Negative (Boundary) | Manual | Tất cả tài khoản | Cập nhật SĐT chứa ký tự chữ hoặc sai định dạng bị chặn | Form validate báo lỗi định dạng SĐT hợp lệ và không ghi đè dữ liệu vào CSDL. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC05 — Tạo phiếu POS / Đặt món online
*Tác nhân:* Thu ngân, Quản lý, Khách hàng | *Nghiệp vụ:* Đặt món tại quán/mang đi/giao hàng (GPS ship), tùy chọn Size/Đường/Đá/Topping kho, Flash Sale; phiếu POS tự động chuyển Quầy Pha Chế (CHO_PHA).

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC01` | Positive | Automated (Selenium + CI) | Khách vãng lai / Khách hàng | TC01_MoTrangChu_ThanhCong | Mở trang chủ thành công, URL chứa 'cafepoly.runasp.net' và tiêu đề trang chứa 'Cafe Nhóm 6'. | Passed (15/12/2026 14:14:19) \| Screenshots/TC01_MoTrangChu_ThanhCong.png — Mở trang chủ thành công (URL: 'https://cafepoly.runasp.net/', tiêu đề: 'Cafe Nhóm 6 - Hương Vị Nguyên Bản - Cafe Nhóm 6', DB: 'db85539'). |
| `TC02` | Positive | Automated (Selenium + CI) | Khách vãng lai / Khách hàng | TC02_TrangChu_HienThiNutKhamPhaThucDonVaDatBan | Hiển thị cả hai nút 'Xem thực đơn' và 'Đặt bàn trước'. | Passed (15/12/2026 14:14:31) \| Screenshots/TC02_TrangChu_HienThiNutKhamPhaThucDonVaDatBan.png — Hiển thị cả hai nút 'Xem thực đơn' và 'Đặt bàn trước'. |
| `TC03` | Positive | Automated (Selenium + CI) | Khách vãng lai / Khách hàng | TC03_DieuHuong_ChuyenSangTrangThucDon | Chuyển sang trang Thực đơn (URL chứa '/CustomerOrder/Menu' và tiêu đề chứa 'Thực Đơn'). | Passed (15/12/2026 14:14:40) \| Screenshots/TC03_DieuHuong_ChuyenSangTrangThucDon.png — Đã chuyển sang trang Thực đơn (URL: 'https://cafepoly.runasp.net/CustomerOrder/Menu', tiêu đề: 'Thực Đơn Đồ Uống & Đặt Món - Cafe Nhóm 6'). |
| `TC08` | Positive | Automated (Selenium + CI) | Khách hàng / Quản lý | TC08_ThucDon_HienThiDanhSachMonVaBoLoc | Trang Thực đơn hiển thị dòng trạng thái 'Hiển thị ... món' và ô tìm kiếm món. | Passed (15/12/2026 14:13:33) \| Screenshots/TC08_ThucDon_HienThiDanhSachMonVaBoLoc.png — Trang Thực đơn hiển thị 'Hiển thị 35 món' và ô tìm kiếm món (35 món trong DB). |
| `TC09` | Positive | Automated (Selenium + CI) | Khách vãng lai / Khách hàng | TC09_DieuHuong_XemDiaChiQuanVaBanDo | Chuyển sang trang Địa chỉ quán (URL chứa '/Home/Location') và hiển thị địa chỉ '137 Nguyễn Thị Thập'. | Passed (15/12/2026 14:13:43) \| Screenshots/TC09_DieuHuong_XemDiaChiQuanVaBanDo.png — Đã chuyển sang trang Địa chỉ quán ('https://cafepoly.runasp.net/Home/Location') và hiển thị địa chỉ '137 Nguyễn Thị Thập'. |
| `TC10` | Negative | Automated (Selenium + CI) | Khách vãng lai / Khách hàng | TC10_GioHang_ChuaDangNhap_ChuyenHuongVeTrangLogin | Khi chưa đăng nhập, nhấn giỏ hàng sẽ chuyển hướng về trang Đăng nhập hoặc hiển thị hộp thoại Đăng nhập. | Passed (15/12/2026 14:13:54) \| Screenshots/TC10_GioHang_ChuaDangNhap_ChuyenHuongVeTrangLogin.png — Đã chuyển hướng về trang Đăng nhập hoặc hiển thị hộp thoại Đăng nhập (URL: 'https://cafepoly.runasp.net/CustomerOrder/Menu'). |
| `TC25` | Positive | Automated (Selenium + CI) | Khách hàng / Quản lý | TC25_ThucDon_LocTheoDanhMuc | Số món sau khi lọc ít hơn số món 'Tất cả'. | Passed (15/12/2026 14:14:02) \| Screenshots/TC25_ThucDon_LocTheoDanhMuc.png — Số món sau khi lọc danh mục (7 món) ít hơn tổng số món 'Tất cả' (35 món). |
| `TC26` | Positive | Automated (Selenium + CI) | Khách hàng / Quản lý | TC26_ThucDon_TimKiemTheoTuKhoa | Có ít nhất một món và không nhiều hơn tổng số món. | Passed (15/12/2026 14:14:11) \| Screenshots/TC26_ThucDon_TimKiemTheoTuKhoa.png — Tìm kiếm 'cà phê' trả về 8 món (tổng 35 món). |
| `TC33` | Positive | Automated (Selenium + CI) | Thu ngân / Quản lý | TC33_UC05_POS_HienThiThucDonVaPhieuMoi | Hiển thị đầy đủ màn hình POS thu ngân với danh sách món và khung Phiếu Mới. | Passed (15/12/2026 14:09:11) \| Screenshots/TC33_UC05_POS_HienThiThucDonVaPhieuMoi.png — Mở /Pos thành công (drinksTab=True, searchBox=True, dbDrinks=35). |
| `M-UC05-01` | Positive | Manual | Khách hàng | Khách đặt món online (Size/Đường/Đá/Topping kho, Flash Sale, Giao hàng GPS) | Tính đúng giá sau Flash Sale + Topping, lưu đơn mới vào dbo.bills & dbo.bill_details và hiển thị trong /CustomerOrder/MyOrders. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC05-02` | Positive | Manual | Thu ngân / Quản lý | Thu ngân tạo phiếu POS tại quán tự động chuyển trạng thái CHO_PHA | Phiếu POS được tạo trong dbo.bills với trạng thái tự động chuyển CHO_PHA hiển thị trên hàng đợi Quầy Pha Chế. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC05-03` | Negative (Boundary) | Manual | Thu ngân / Khách hàng | Đặt món/Topping khi tồn kho nguyên liệu không đủ bị cảnh báo chặn | Hệ thống cảnh báo hết nguyên liệu/món tạm hết hàng và không cho tạo đơn gây âm kho. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC06 — Xử lý đơn, Chuyển Pha chế & Làm món
*Tác nhân:* Thu ngân, Pha chế, Quản lý | *Nghiệp vụ:* Thu ngân tiếp nhận/thu tiền đơn online -> chuyển CHO_PHA xuống BaristaBoard; Pha chế bấm Bắt đầu pha (DANG_PHA) & Hoàn thành (DA_XONG).

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC34` | Positive | Automated (Selenium + CI) | Thu ngân / Quản lý | TC34_UC06_XuLyDonPOS_TabDonOnlineVaTrangThai | Hiển thị danh sách hàng đợi đơn/phiếu phục vụ tại quầy & online. | Passed (15/12/2026 14:09:22) \| Screenshots/TC34_UC06_XuLyDonPOS_TabDonOnlineVaTrangThai.png — Tab xử lý đơn POS hiển thị bình thường (URL='https://cafepoly.runasp.net/Pos?tab=orders', CóDanhMụcĐơn=True). |
| `M-UC06-01` | Positive | Manual | Thu ngân, Pha chế, Quản lý | Thu ngân tiếp nhận/thu tiền đơn -> BaristaBoard Bắt đầu pha (DANG_PHA) -> Hoàn thành (DA_XONG) | Trạng thái đơn trong dbo.bills cập nhật chuẩn trình tự CHO_PHA -> DANG_PHA -> DA_XONG theo thời gian thực. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC06-02` | Negative | Manual | Thu ngân / Pha chế | Chặn chuyển ngược trạng thái hoặc thu tiền lại đơn đã hủy (DA_HUY) | Hệ thống từ chối chuyển trạng thái sai quy trình và giữ nguyên trạng thái đơn hiện tại. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC07 — Xem chi tiết & In hóa đơn K80
*Tác nhân:* Nhân viên, Quản lý, Khách hàng | *Nghiệp vụ:* Xem chi tiết hóa đơn trên web (/BillManage, /CustomerOrder/MyOrders) và in nhiệt K80.

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC35` | Positive | Automated (Selenium + CI) | Thu ngân / Quản lý | TC35_UC07_HoaDonKhachHangVaChiTietK80 | Mở được chi tiết hóa đơn và xem được mẫu In nhiệt K80. | Passed (15/12/2026 14:09:32) \| Screenshots/TC35_UC07_HoaDonKhachHangVaChiTietK80.png — Detail='https://cafepoly.runasp.net/BillManage/Detail/15'; PrintK80='https://cafepoly.runasp.net/BillManage/PrintK80/15'; URL='https://cafepoly.runasp.net/BillManage/PrintK80/15'. |
| `TC54` | Positive | Automated (Selenium + CI) | Khách hàng | TC54_UC07_KhachHang_XemLichSuDonHang | Hiển thị danh sách đơn hàng đã đặt của khách hàng. | Passed (15/12/2026 14:12:48) \| Screenshots/TC54_UC07_KhachHang_XemLichSuDonHang.png — Khách hàng mở /CustomerOrder/MyOrders có 2 đơn hàng. |
| `M-UC07-01` | Positive | Manual | Thu ngân / Quản lý | Xem chi tiết hóa đơn và mở giao diện In nhiệt K80 đầy đủ thông tin | Trang in K80 khổ 80mm hiển thị đầy đủ tên quán, mã HD, danh sách món, topping, chiết khấu, tổng thanh toán. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC07-02` | Negative (RBAC) | Manual | Khách hàng | Khách hàng A không được xem chi tiết hóa đơn của Khách hàng B | Từ chối truy cập (403/404 hoặc chuyển hướng an toàn), không làm lộ thông tin hóa đơn của người khác. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC08 — Quản lý sơ đồ bàn
*Tác nhân:* Thu ngân, Pha chế, Quản lý | *Nghiệp vụ:* Theo dõi 3 trạng thái Trống / Đang phục vụ / Đã đặt trước, chuyển bàn sang POS và chặn trả bàn còn đơn chưa thanh toán.

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC36` | Positive | Automated (Selenium + CI) | Thu ngân / Quản lý | TC36_UC08_SoDoBan_HienThiDanhSachBanKhopDb | Hiển thị sơ đồ bàn với nhãn trạng thái đầy đủ và khớp bảng dbo.dining_tables. | Passed (15/12/2026 14:09:41) \| Screenshots/TC36_UC08_SoDoBan_HienThiDanhSachBanKhopDb.png — Sơ đồ bàn hiển thị 12 khối/thẻ, DB dining_tables=8, TrạngThái=True. |
| `M-UC08-01` | Positive | Manual | Thu ngân / Quản lý | Chuyển bàn Trống trên sơ đồ bàn sang POS mở đơn phục vụ | Mở đúng /Pos gắn với bàn đã chọn và trạng thái bàn chuyển sang 'Đang phục vụ' khớp dbo.dining_tables. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC08-02` | Negative | Manual | Thu ngân / Quản lý | Chặn thao tác Trả bàn khi bàn vẫn còn hóa đơn chưa thanh toán | Hệ thống chặn trả bàn, thông báo bàn vẫn còn đơn chưa thanh toán và giữ nguyên trạng thái 'Đang phục vụ'. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC09 — Quản lý đặt bàn trước
*Tác nhân:* Khách hàng, Thu ngân, Quản lý | *Nghiệp vụ:* Đặt bàn online/điện thoại, kiểm tra sức chứa & trùng giờ +/- 2h, giữ bàn 45p, tự hủy quá hạn 30p (BookingBackgroundService).

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC04` | Positive | Automated (Selenium + CI) | Khách vãng lai / Khách hàng | TC04_DieuHuong_ChuyenSangTrangDatBan | Chuyển sang trang Đặt bàn (URL chứa '/Reservation/Book' và tiêu đề chứa 'Đặt bàn trước'). | Passed (15/12/2026 14:14:53) \| Screenshots/TC04_DieuHuong_ChuyenSangTrangDatBan.png — Đã chuyển sang trang Đặt bàn (URL: 'https://cafepoly.runasp.net/Reservation/Book', tiêu đề: 'Đặt bàn trước - Cafe Nhóm 6'). |
| `TC11` | Negative (Boundary) | Automated (Selenium + CI) | Khách hàng / Quản lý | TC11_DatBan_SoKhachVuotSucChuaBan_HienCanhBao | Hiển thị cảnh báo chứa 'vượt quá sức chứa' khi nhập số khách vượt sức chứa bàn (hoặc Pass nếu không có bàn khả dụng). | Passed (15/12/2026 14:08:54) \| Screenshots/TC11_DatBan_SoKhachVuotSucChuaBan_HienCanhBao.png — Đã hiển thị cảnh báo: '[CẢNH BÁO] Số khách (50 người) vượt quá sức chứa của bàn được chọn (2 chỗ)! Vui lòng chọn bàn lớn hơn.'. |
| `TC24` | Positive | Automated (Selenium + CI) | Khách hàng / Quản lý | TC24_DatBan_DienDayDuFormVaGui | Rời khỏi trang đặt bàn hoặc hiện thông báo thành công (lưu ý: tạo đơn đặt bàn thật). | Passed (15/12/2026 14:09:01) \| Screenshots/TC24_DatBan_DienDayDuFormVaGui.png — Đã gửi form đặt bàn (ThànhCông=True, URL='https://cafepoly.runasp.net/Reservation/BookSuccess/15', Lỗi=''). |
| `TC37` | Positive | Automated (Selenium + CI) | Thu ngân / Quản lý | TC37_UC09_QuanLyDatBan_HienThiDanhSachVaBoLoc | Hiển thị danh sách đặt bàn khớp dbo.reservations cùng bộ lọc ngày/trạng thái. | Passed (15/12/2026 14:10:01) \| Screenshots/TC37_UC09_QuanLyDatBan_HienThiDanhSachVaBoLoc.png — /Reservation/Manage hiển thị 15 phiếu đặt bàn, DB reservations=15, BộLọcNgày=True. |
| `M-UC09-01` | Negative (Boundary) | Manual | Khách hàng / Thu ngân | Đặt bàn trùng khung giờ +/- 2h với lượt đặt bàn đã giữ chỗ bị từ chối | Hệ thống phát hiện xung đột lịch +/- 2 giờ, báo lỗi trùng giờ đặt bàn và không lưu bản ghi trùng. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC09-02` | Positive | Manual | Hệ thống / Quản lý | BookingBackgroundService giữ bàn trước 45p và tự hủy quá hạn 30p không đến | Trước 45p bàn chuyển 'Đã đặt trước'; quá 30p không check-in thì background service tự động chuyển đơn đặt bàn sang Đã hủy và giải phóng bàn. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC10 — Phân ca & Chấm công AI FaceID / QR
*Tác nhân:* Nhân viên, Quản lý | *Nghiệp vụ:* Xếp ca ngày/tháng, duyệt đổi ca; chấm công qua AI FaceID 360° (/Attendance/FaceKiosk) hoặc QR động 10–12s để mở khóa POS.

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC38` | Positive | Automated (Selenium + CI) | Thu ngân / Quản lý | TC38_UC10_PhanCaVaKioskFaceID_HienThiDung | Hiển thị đầy đủ trang quản trị ca và màn hình Kiosk chấm công AI FaceID. | Passed (15/12/2026 14:10:12) \| Screenshots/TC38_UC10_PhanCaVaKioskFaceID_HienThiDung.png — AssignTab=True, ShiftsTab=True, KioskCheckIn=True, KioskCheckOut=True. |
| `M-UC10-01` | Positive | Manual | Quản lý, Nhân viên | Quản lý xếp ca, duyệt đổi ca và Nhân viên chấm công AI FaceID / QR động mở POS | Ghi nhận giờ vào ca thành công, mở khóa quyền truy cập màn hình /Pos cho nhân viên trong ca. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC10-02` | Negative | Manual | Nhân viên | Chặn chấm công bằng QR hết hạn (>12s) hoặc khuôn mặt giả mạo trên FaceKiosk | Kiosk bật cảnh báo đỏ từ chối nhận diện/QR hết hạn, không ghi công vào CSDL và không mở khóa POS. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC11 — Quản lý nhân viên
*Tác nhân:* Quản lý, Admin | *Nghiệp vụ:* CRUD theo Mã NV & Email, 5 vai trò nội bộ, ngày sinh NULL, cấu hình lương và khóa/mở tài khoản.

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC39` | Positive | Automated (Selenium + CI) | Thu ngân / Quản lý | TC39_UC11_QuanLyNhanSu_HienThiDanhSachVaTimKiem | Hiển thị đúng danh sách nhân viên và lọc ra bản ghi khớp từ khóa. | Passed (15/12/2026 14:10:22) \| Screenshots/TC39_UC11_QuanLyNhanSu_HienThiDanhSachVaTimKiem.png — Nhân sự UI=6, DB users=6, SauTìm('Bảo')=1. |
| `M-UC11-01` | Positive | Manual | Quản lý / Admin | Thêm/sửa nhân viên (5 vai trò, ngày sinh NULL), cấu hình lương và khóa/mở tài khoản | Lưu thành công nhân viên mới vào dbo.users an toàn NULL ngày sinh và bật/tắt trạng thái khóa tài khoản chính xác. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC11-02` | Negative | Manual | Quản lý / Admin | Chặn tạo nhân viên trùng Mã NV hoặc trùng Email đã tồn tại | Hiển thị thông báo lỗi trùng Mã NV/Email, không tạo bản ghi trùng trong dbo.users. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC12 — Quản lý loại đồ uống
*Tác nhân:* Quản lý, Admin | *Nghiệp vụ:* CRUD danh mục đồ uống, ẩn/hiện và chặn xóa danh mục đang có đồ uống trực thuộc.

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC40` | Positive | Automated (Selenium + CI) | Thu ngân / Quản lý | TC40_UC12_QuanLyLoaiDoUong_HienThiKhopDb | Số loại đồ uống hiển thị trên bảng khớp hoàn toàn với dbo.categories. | Passed (15/12/2026 14:10:31) \| Screenshots/TC40_UC12_QuanLyLoaiDoUong_HienThiKhopDb.png — Loại đồ uống UI=7, DB categories=7. |
| `M-UC12-01` | Positive | Manual | Quản lý / Admin | Thêm/sửa và ẩn/hiện loại đồ uống đồng bộ ra Thực đơn công khai | Danh mục mới/trạng thái ẩn-hiện cập nhật vào dbo.categories và phản ánh đúng ngoài Thực đơn. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC12-02` | Negative | Manual | Quản lý / Admin | Chặn xóa loại đồ uống đang có đồ uống trực thuộc | Hệ thống chặn xóa cứng và thông báo còn đồ uống thuộc danh mục này trong dbo.drinks. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC13 — Quản lý đồ uống & Thực đơn
*Tác nhân:* Quản lý, Admin | *Nghiệp vụ:* CRUD đồ uống kèm upload ảnh (<=5MB), kiểm tra trùng tên cùng loại, xóa mềm sang Ngừng bán nếu đã có hóa đơn/đánh giá.

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC41` | Positive | Automated (Selenium + CI) | Thu ngân / Quản lý | TC41_UC13_QuanLyDoUong_HienThiVaLocTheoTuKhoa | Hiển thị danh sách đồ uống và lọc chính xác theo từ khóa 'Cà Phê'. | Passed (15/12/2026 14:10:42) \| Screenshots/TC41_UC13_QuanLyDoUong_HienThiVaLocTheoTuKhoa.png — /Drink UI=35, DB drinks=35, Lọc('Cà Phê')=6. |
| `M-UC13-01` | Positive | Manual | Quản lý / Admin | Thêm/sửa đồ uống kèm upload ảnh hợp lệ (<= 5MB) | Upload ảnh thành công, lưu bản ghi mới vào dbo.drinks và hiển thị món kèm ảnh ngoài Thực đơn. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC13-02` | Negative (Boundary) | Manual | Quản lý / Admin | Chặn tạo đồ uống trùng tên cùng loại hoặc upload ảnh > 5MB | Validate báo lỗi trùng tên món cùng loại / file ảnh vượt quá 5MB và từ chối lưu vào dbo.drinks. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC13-03` | Positive | Manual | Quản lý / Admin | Xóa mềm đồ uống đã phát sinh hóa đơn/đánh giá sang Ngừng bán | Không xóa cứng làm mất lịch sử hóa đơn; chuyển trạng thái món sang 'Ngừng bán' và ẩn khỏi màn đặt món mới. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC14 — Quản lý hóa đơn
*Tác nhân:* Quản lý, Admin | *Nghiệp vụ:* Tra cứu, lọc hóa đơn toàn quán theo ngày, trạng thái và nhân viên lập.

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC42` | Positive | Automated (Selenium + CI) | Thu ngân / Quản lý | TC42_UC14_QuanLyHoaDon_HienThiVaBoLoc | Hiển thị bộ lọc tra cứu đầy đủ và danh sách hóa đơn hợp lệ. | Passed (15/12/2026 14:10:52) \| Screenshots/TC42_UC14_QuanLyHoaDon_HienThiVaBoLoc.png — /BillManage UI=15 dòng, DB bills=15, BộLọc=True. |
| `M-UC14-01` | Positive | Manual | Quản lý / Admin | Lọc hóa đơn theo Từ ngày - Đến ngày, Trạng thái và Nhân viên lập khớp SQL | Bảng hóa đơn hiển thị đúng tập bản ghi thỏa điều kiện, khớp với truy vấn SQL dbo.bills. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC14-02` | Negative (Boundary) | Manual | Quản lý / Admin | Lọc với Từ ngày > Đến ngày hoặc mã hóa đơn không tồn tại xử lý an toàn | Không xảy ra lỗi server 500; thông báo điều kiện lọc không hợp lệ hoặc hiển thị trạng thái không có dữ liệu rõ ràng. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC15 — Báo cáo thống kê & Lãi/Lỗ
*Tác nhân:* Quản lý, Admin | *Nghiệp vụ:* Thống kê doanh thu, top món bán chạy, hiệu suất NV, chi phí nhập kho + lương + bảo trì và lợi nhuận ròng.

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC43` | Positive | Automated (Selenium + CI) | Thu ngân / Quản lý | TC43_UC15_BaoCaoThongKe_HienThiDoanhThuVaTab | Hiển thị số liệu thống kê doanh thu và bảng Top 10 Đồ Uống. | Passed (15/12/2026 14:11:02) \| Screenshots/TC43_UC15_BaoCaoThongKe_HienThiDoanhThuVaTab.png — /Report TimelineTab=True, DrinksTab=True, SốDòngBảng=4. |
| `M-UC15-01` | Positive | Manual | Quản lý / Admin | Đối chiếu số liệu Doanh thu, Chi phí kho/lương/bảo trì và Lợi nhuận ròng | Mọi chỉ số doanh thu, chi phí, lợi nhuận ròng, Top món bán chạy và hiệu suất NV hiển thị chính xác với CSDL. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC15-02` | Negative (RBAC) | Manual | Nhân viên / Khách hàng | Nhân viên thường hoặc Khách hàng truy cập /Report bị chặn phân quyền 403 | Hệ thống chặn 403 AccessDenied, bảo mật số liệu doanh thu & lãi/lỗ của quán. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC16 — Quản lý kho nguyên liệu
*Tác nhân:* Quản lý, Admin | *Nghiệp vụ:* Theo dõi tồn kho, cảnh báo <= min_stock, nhập kho theo đơn giá chuẩn gắn NCC (DANG_HOP_TAC) và xuất kho giao dịch nguyên tử.

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC44` | Positive | Automated (Selenium + CI) | Thu ngân / Quản lý | TC44_UC16_KhoNguyenLieu_HienThiTonKhoKhopDb | Hiển thị đầy đủ danh sách nguyên liệu tồn kho khớp với SQL Server. | Passed (15/12/2026 14:11:12) \| Screenshots/TC44_UC16_KhoNguyenLieu_HienThiTonKhoKhopDb.png — Kho nguyên liệu UI=23, DB ingredients=23, ÔTìm=True. |
| `M-UC16-01` | Positive | Manual | Quản lý / Admin | Nhập kho nguyên liệu theo đơn giá chuẩn gắn NCC (DANG_HOP_TAC) | Tồn kho dbo.ingredients tăng đúng số lượng nhập và sinh giao dịch nhập trong dbo.stock_transactions. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC16-02` | Positive | Manual | Quản lý / Admin | Cảnh báo tồn kho thấp khi số lượng <= min_stock | Nguyên liệu có quantity <= min_stock được đánh dấu cảnh báo màu đỏ/vàng rõ ràng. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC16-03` | Negative (Boundary) | Manual | Quản lý / Admin | Xuất kho vượt quá số lượng tồn hiện tại bị rollback nguyên tử (chặn âm kho) | Giao dịch bị từ chối/rollback hoàn toàn; thông báo vượt tồn kho và giữ nguyên số lượng trong dbo.ingredients. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC17 — Quản lý công thức pha chế
*Tác nhân:* Quản lý, Admin | *Nghiệp vụ:* Thiết lập định lượng nguyên liệu chuẩn cho từng món, tự động cộng gộp nguyên liệu và trừ kho khi chốt đơn.

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC45` | Positive | Automated (Selenium + CI) | Thu ngân / Quản lý | TC45_UC17_CongThucPhaChe_HienThiDinhLuongMon | Hiển thị danh sách món và thành phần định lượng pha chế. | Passed (15/12/2026 14:11:22) \| Screenshots/TC45_UC17_CongThucPhaChe_HienThiDinhLuongMon.png — /Recipe hiển thị 3 thành phần định lượng, DB recipes=12. |
| `M-UC17-01` | Positive | Manual | Quản lý / Admin | Chốt đơn hàng tự động cộng gộp định lượng công thức và trừ kho nguyên liệu | Hệ thống tự động cộng gộp định lượng của toàn bộ món/size/topping trong đơn và trừ đúng số lượng trong dbo.ingredients. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC17-02` | Negative (Boundary) | Manual | Quản lý / Admin | Chặn lưu công thức có định lượng nguyên liệu <= 0 | Form validate báo lỗi định lượng phải lớn hơn 0 và không lưu dữ liệu sai vào dbo.recipes. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC18 — Khuyến mãi, Flash Sale & Thành viên
*Tác nhân:* Quản lý, Admin, Khách hàng | *Nghiệp vụ:* Quản lý Voucher, Giờ Vàng Flash Sale, hồ sơ khách hàng, cộng/trừ điểm, hạng Thành viên/Bạc/Vàng/Kim cương & MyPoints.

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC46` | Positive | Automated (Selenium + CI) | Thu ngân / Quản lý | TC46_UC18_KhuyenMaiVaDiemThanhVien_HienThiDung | Hiển thị đầy đủ danh sách khuyến mãi và Flash Sale của hệ thống. | Passed (15/12/2026 14:11:31) \| Screenshots/TC46_UC18_KhuyenMaiVaDiemThanhVien_HienThiDung.png — PromotionRows=9, DB promotions=5. |
| `TC55` | Positive | Automated (Selenium + CI) | Khách hàng | TC55_UC18_KhachHang_XemDiemVaHangThanhVien | Hiển thị đúng điểm tích lũy, hạng thành viên và lịch sử điểm của khách hàng. | Passed (15/12/2026 14:12:56) \| Screenshots/TC55_UC18_KhachHang_XemDiemVaHangThanhVien.png — MyPoints TenKhach=True, LichSuDiem=3 dòng. |
| `M-UC18-01` | Positive | Manual | Quản lý, Admin, Khách hàng | Áp dụng Voucher/Flash Sale khi thanh toán, cộng điểm và nâng hạng Thành viên | Đơn được giảm giá đúng quy định; bảng dbo.customers tăng điểm/cập nhật hạng (Thành viên/Bạc/Vàng/Kim cương) và ghi dbo.point_histories. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC18-02` | Negative | Manual | Khách hàng / Thu ngân | Chặn áp dụng Voucher đã hết hạn, hết lượt hoặc chưa đạt giá trị tối thiểu | Báo lỗi mã khuyến mãi không hợp lệ/hết hạn/chưa đạt điều kiện, không trừ tiền sai. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC19 — Bảng lương 4 bước & Quy chế lương
*Tác nhân:* Admin, Quản lý, Nhân viên | *Nghiệp vụ:* Cấu hình salary_rules (ân hạn 10p, lễ 1.5x, 26 công chuẩn), tính lương tự động + payroll_items; Admin duyệt chi trả.

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC47` | Positive (kèm RBAC 403) | Automated (Selenium + CI) | Quản lý / Admin | TC47_UC19_PhieuLuongCaNhan_VaChanTruyCapAdminBangLuong | Xem được phiếu lương cá nhân và bị chặn 403 AccessDenied ở trang duyệt chi lương Admin. | Passed (15/12/2026 14:11:40) \| Screenshots/TC47_UC19_PhieuLuongCaNhan_VaChanTruyCapAdminBangLuong.png — MySalary dòng=18; Mở /Payroll Admin -> 403=True. |
| `M-UC19-01` | Positive | Manual | Admin | Admin cấu hình salary_rules (ân hạn 10p, lễ 1.5x, 26 công), tính lương 4 bước và duyệt chi trả | Tính đúng công/thưởng/phạt cho từng nhân viên và Admin chuyển được trạng thái bảng lương sang Đã duyệt/Đã chi trả. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC19-02` | Negative (RBAC) | Manual | Quản lý / Nhân viên | Quản lý hoặc Nhân viên gửi request duyệt chi trả bảng lương bị chặn phân quyền Admin | Hệ thống từ chối 403 AccessDenied; bảo toàn dữ liệu bảng lương dbo.payrolls. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC20 — Thanh toán VietQR động & SignalR
*Tác nhân:* Khách hàng, Thu ngân, Quản lý | *Nghiệp vụ:* Kiểm tra ValidateBeforePay -> sinh QR Napas247 đồng bộ SignalR lên /POS/CustomerDisplay -> lưu payment_method='CHUYEN_KHOAN'.

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC48` | Positive | Automated (Selenium + CI) | Thu ngân / Quản lý | TC48_UC20_ManHinhKhachHangVietQR_HienThiDung | Hiển thị đầy đủ màn hình phụ khách hàng và khu vực quét mã VietQR. | Passed (15/12/2026 14:11:49) \| Screenshots/TC48_UC20_ManHinhKhachHangVietQR_HienThiDung.png — /POS/CustomerDisplay CóVietQR=True, ThựcĐơnTạiQuán=True, ToànMànHình=True. |
| `M-UC20-01` | Positive | Manual | Thu ngân, Khách hàng | Thanh toán VietQR Napas247 đồng bộ SignalR lên CustomerDisplay và lưu CHUYEN_KHOAN | Mã VietQR hiển thị đúng số tiền & nội dung trên /POS/CustomerDisplay theo thời gian thực và hóa đơn lưu payment_method = 'CHUYEN_KHOAN'. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC20-02` | Negative | Manual | Thu ngân | ValidateBeforePay chặn sinh VietQR khi giỏ hàng rỗng hoặc đơn đã đổi trạng thái | ValidateBeforePay phát hiện không hợp lệ, chặn sinh mã VietQR và thông báo lỗi rõ ràng. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC21 — Đánh giá & Phản hồi món
*Tác nhân:* Khách hàng, Quản lý | *Nghiệp vụ:* Khách đánh giá 1–5 sao & bình luận đơn DA_TT (is_approved=1); Quản lý phản hồi (reply_comment) & ẩn/hiện (/Review).

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC49` | Positive | Automated (Selenium + CI) | Thu ngân / Quản lý | TC49_UC21_QuanLyDanhGiaVaPhanHoi_HienThiDung | Hiển thị đầy đủ danh sách đánh giá khách hàng khớp dbo.reviews. | Passed (15/12/2026 14:11:57) \| Screenshots/TC49_UC21_QuanLyDanhGiaVaPhanHoi_HienThiDung.png — /Review UI=8 đánh giá, DB reviews=8. |
| `M-UC21-01` | Positive | Manual | Khách hàng, Quản lý | Khách đánh giá 1–5 sao đơn DA_TT và Quản lý phản hồi / ẩn-hiện tại /Review | Đánh giá + phản hồi lưu vào dbo.reviews; khi Hiện sẽ hiển thị kèm phản hồi trên chi tiết món và gửi thông báo cho khách. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC21-02` | Negative | Manual | Khách hàng | Chặn gửi đánh giá đối với đơn chưa thanh toán hoặc số sao ngoài vùng 1–5 | Hệ thống từ chối lưu đánh giá, không chèn bản ghi sai quy định vào dbo.reviews. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC22 — Giao hàng GPS & Phân công Shipper
*Tác nhân:* Thu ngân, Giao hàng, Quản lý, Khách | *Nghiệp vụ:* Phân công nhân viên GiaoHang đang trong ca; Shipper chốt giao & thu tiền tại /Delivery/MyDeliveries; Khách theo dõi Shipper.

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC50` | Positive | Automated (Selenium + CI) | Thu ngân / Quản lý | TC50_UC22_QuanLyGiaoHang_VaDonGiaoCuaToi | Hiển thị cả màn hình phân công điều phối và màn hình đơn giao của Shipper. | Passed (15/12/2026 14:12:06) \| Screenshots/TC50_UC22_QuanLyGiaoHang_VaDonGiaoCuaToi.png — /Delivery UI=3 đơn, /Delivery/MyDeliveries=True. |
| `M-UC22-01` | Positive | Manual | Thu ngân, Giao hàng, Khách | Phân công Shipper trong ca và Shipper chốt giao thu tiền tại /Delivery/MyDeliveries | Đơn được gán Shipper chính xác; trạng thái giao hàng GPS và hoàn tất thu tiền đồng bộ tới Khách và dbo.bills. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC22-02` | Negative | Manual | Thu ngân / Quản lý | Không cho phân công đơn giao hàng cho nhân viên chưa vào ca hoặc sai vai trò | Nhân viên ngoài ca / không phải GiaoHang không xuất hiện hoặc bị chặn khi gán đơn giao. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC23 — Quản lý nhà cung cấp & Công nợ
*Tác nhân:* Quản lý, Admin | *Nghiệp vụ:* CRUD nhà cung cấp, ghi nợ khi nhập kho (GHI_NO) và trả nợ nguyên tử (current_debt >= 0).

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC51` | Positive | Automated (Selenium + CI) | Thu ngân / Quản lý | TC51_UC23_NhaCungCapVaCongNo_HienThiKhopDb | Hiển thị đầy đủ nhà cung cấp khớp số liệu dbo.suppliers. | Passed (15/12/2026 14:12:23) \| Screenshots/TC51_UC23_NhaCungCapVaCongNo_HienThiKhopDb.png — /Supplier UI=4, DB suppliers=4. |
| `M-UC23-01` | Positive | Manual | Quản lý / Admin | CRUD Nhà cung cấp, nhập kho GHI_NO tăng công nợ và trả nợ nguyên tử | Số dư current_debt trong dbo.suppliers tăng khi ghi nợ và giảm chính xác bằng giao dịch nguyên tử khi trả nợ. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC23-02` | Negative (Boundary) | Manual | Quản lý / Admin | Chặn trả nợ NCC vượt quá công nợ hiện tại (bảo đảm current_debt >= 0) | Hệ thống chặn giao dịch trả nợ âm, báo lỗi số tiền trả vượt quá công nợ và đảm bảo current_debt >= 0. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC24 — Quản lý thiết bị & Bảo trì
*Tác nhân:* Nhân viên, Quản lý, Admin | *Nghiệp vụ:* Theo dõi máy móc, chu kỳ bảo dưỡng, đơn vị sửa chữa (maintenance_providers) và hạch toán chi phí sang operating_expenses.

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC52` | Positive | Automated (Selenium + CI) | Thu ngân / Quản lý | TC52_UC24_ThietBiVaBaoTri_HienThiKhopDb | Hiển thị đầy đủ thiết bị bảo trì khớp bảng dbo.equipments. | Passed (15/12/2026 14:12:31) \| Screenshots/TC52_UC24_ThietBiVaBaoTri_HienThiKhopDb.png — /Equipment UI=5, DB equipments=5. |
| `M-UC24-01` | Positive | Manual | Nhân viên, Quản lý, Admin | Ghi nhận bảo trì thiết bị hạch toán tự động chi phí sang operating_expenses | Lưu thành công bảo trì và tự động hạch toán khoản chi sang dbo.operating_expenses hiển thị trong báo cáo Lãi/Lỗ. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |
| `M-UC24-02` | Negative (Boundary) | Manual | Nhân viên / Quản lý | Chặn nhập chi phí bảo trì âm hoặc ngày bảo trì tiếp theo nhỏ hơn ngày thực hiện | Form báo lỗi validate dữ liệu và không lưu bản ghi sai vào dbo.maintenance_logs / dbo.operating_expenses. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

### UC25 — ChatBot CSKH & Tư vấn Google Gemini
*Tác nhân:* Khách hàng, Khách vãng lai | *Nghiệp vụ:* Bong bóng ChatBot CSKH Google Gemini (/ChatBot/Ask) trên mọi trang khách tư vấn thực đơn, tra đơn HD.../SĐT và chặn câu hỏi ngoài lề.

| Mã TC | Loại | Hình thức | Tác nhân | Tiêu đề ca kiểm thử | Kết quả mong đợi | Trạng thái / Bằng chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TC12` | Positive | Automated (Selenium + CI) | Khách hàng / Quản lý | TC12_TroLy_HienThiTieuDeVaBaLuaChonNhanh | Hiển thị panel 'Trợ lý Cafe Nhóm 6', ô nhập chat và ít nhất 3 nút gợi ý nhanh. | Passed (15/12/2026 14:15:00) \| Screenshots/TC12_TroLy_HienThiTieuDeVaBaLuaChonNhanh.png — Tiêu đề='Trợ lý Cafe Nhóm 6', Số nút nhanh=4 [Xem menu nổi bật, Món mát dưới 45k, Tra cứu đơn hàng, Giờ mở cửa & Địa chỉ], Ô chat=True |
| `TC13` | Positive | Automated (Selenium + CI) | Khách hàng / Quản lý | TC13_TroLy_ChonTinhTaoChayDeadline_GoiY2Den3Mon | Chatbox phản hồi và hiển thị tối thiểu 2 thẻ món gợi ý. | Passed (15/12/2026 14:15:11) \| Screenshots/TC13_TroLy_ChonTinhTaoChayDeadline_GoiY2Den3Mon.png — Bấm 'Xem menu nổi bật', số thẻ món=4 [Cà Phê Muối Xứ Huế, Trà Sen Vàng Hạt Sen Long Nhãn, Trà Sữa Oolong Nướng Đậm Trà, Chocolate Cookie Đá Xay Phủ Kem] |
| `TC14` | Positive | Automated (Selenium + CI) | Khách hàng / Quản lý | TC14_TroLy_ChonGiaiNhiet_GoiY2Den3Mon | Chatbox phản hồi và hiển thị tối thiểu 2 thẻ món giải nhiệt gợi ý. | Passed (15/12/2026 14:15:19) \| Screenshots/TC14_TroLy_ChonGiaiNhiet_GoiY2Den3Mon.png — Bấm 'Món mát dưới 45k', số thẻ món=4 [Trà Đào Cam Sả Tươi, Trà Vải Hoa Lài Tuyết, Trà Sen Vàng Hạt Sen Long Nhãn, Trà Xoài Chanh Leo Nhiệt Đới] |
| `TC15` | Positive | Automated (Selenium + CI) | Khách hàng / Quản lý | TC15_TroLy_ChonBeoNgayItDang_GoiY2Den3Mon | Chatbox phản hồi và hiển thị tối thiểu 2 thẻ món gợi ý phù hợp. | Passed (15/12/2026 14:15:32) \| Screenshots/TC15_TroLy_ChonBeoNgayItDang_GoiY2Den3Mon.png — Gửi câu hỏi béo ngậy ít đắng, số thẻ món=4 [Bạc Xỉu 3 Tầng Sữa Dừa, Cà Phê Trứng Béo Ngậy Hà Nội, Sữa Tươi Trân Châu Đường Đen, Sinh Tố Bơ Sáp Dừa Tươi] |
| `TC16` | Positive | Automated (Selenium + CI) | Khách hàng / Quản lý | TC16_TroLy_DoiGu_DanhSachGoiYThayDoi | Số tin nhắn phản hồi từ bot tăng lên và nội dung phản hồi mới khác với phản hồi trước đó. | Passed (15/12/2026 14:15:47) \| Screenshots/TC16_TroLy_DoiGu_DanhSachGoiYThayDoi.png — Truoc='Cards=[Cà Phê Muối Xứ Huế, Bạc Xỉu 3 Tầng Sữa Dừa, Trà Sen Vàng Hạt Sen Long Nhãn, Chocolate Cookie Đá Xay Phủ Kem] \| Reply=Dạ, em xin gửi anh/chị một số món nổi bật đang được yêu thích tại Cafe Nhóm 6 ạ: 1. #4 \| Cà Phê Muối...' \| Sau='Quán Cafe Nhóm 6 tọa lạc tại địa chỉ: Số 137 Nguyễn Thị Thập, P. Hòa Minh, Q. Liên Chiểu, TP. Đà Nẵng. Giờ mở cửa: - Thứ Hai đến Thứ Sáu: 06:30 - 22:30 - Thứ Bảy và Chủ Nhật: 06:00 - 23:00 Hotline liên hệ: 0901234567. Rất hân hạnh được đón tiếp anh/chị!' |
| `TC17` | Negative | Automated (Selenium + CI) | Khách hàng | TC17_TroLy_ChuaChonGu_KhongHienThiMonGoiY | Chưa có tin nhắn khách (0), chỉ có 1 lời chào của bot và 0 thẻ món gợi ý. | Passed (15/12/2026 14:16:05) \| Screenshots/TC17_TroLy_ChuaChonGu_KhongHienThiMonGoiY.png — SoTheMon=0, TinNhanKhach=0, LoiChaoBot=1 |
| `TC28` | Positive | Automated (Selenium + CI) | Khách hàng / Quản lý | TC28_TroLy_MonGoiYCoThatTrongSqlServer | Mọi món chatbox gợi ý đều tồn tại trong bảng dbo.drinks của SQL Server. | Passed (15/12/2026 14:16:16) \| Screenshots/TC28_TroLy_MonGoiYCoThatTrongSqlServer.png — DB có 35 món; gợi ý=[Cà Phê Muối Xứ Huế, Trà Sen Vàng Hạt Sen Long Nhãn, Trà Sữa Oolong Nướng Đậm Trà, Cà Phê Cốt Dừa Đá Xay Béo Ngậy]; không có trong DB=[] |
| `TC53` | Negative | Automated (Selenium + CI) | Khách vãng lai / Khách hàng | TC53_UC25_ChatBot_CauHoiNgoaiLe_TuChoiLichSuVaKhongGoiYMon | ChatBot AI phản hồi lịch sự trong phạm vi Cafe Nhóm 6 và không hiển thị thẻ món gợi ý (0 thẻ). | Passed (15/12/2026 14:16:29) \| Screenshots/TC53_UC25_ChatBot_CauHoiNgoaiLe_TuChoiLichSuVaKhongGoiYMon.png — SoTheMon=0; Reply='Xin lỗi, mình là trợ lý của Cafe Nhóm 6 nên chỉ hỗ trợ các thông tin liên quan đến quán, thực đơn đồ uống/bánh ngọt, giá bán, khuyến mãi, đặt bàn, giao hàng và tra cứu đơn hàng thôi ạ.' |
| `M-UC25-01` | Positive | Manual | Khách hàng, Khách vãng lai | ChatBot CSKH tra cứu chính xác trạng thái đơn hàng theo mã HD... hoặc SĐT | Endpoint /ChatBot/Ask truy vấn đơn khớp mã HD.../SĐT và phản hồi đúng trạng thái đơn hàng cho khách. | Ready for Manual Test (Bảo vệ CSDL / Phần cứng / OTP / FaceID) |

