# Giao diện mobile theo mẫu kỹ thuật viên

Giữ bảng màu nâu/vàng, nền tối và thẻ kem của khu vực kỹ thuật viên. Thống nhất header 64dp, thanh điều hướng 72dp, khoảng lề 20dp, góc thẻ 18dp, nút tối thiểu 48dp, ô nhập 52dp và chữ nhập liệu 16sp. `layout_system.xml` chứa các kiểu chữ, tiêu đề, nút chính/phụ; `colors.xml` dùng chung các màu ngữ nghĩa.

## Phân khu công việc

| Actor | Trọng tâm | Điều hướng và màn chức năng |
| --- | --- | --- |
| Khách hàng | Tìm dịch vụ và theo dõi sửa chữa | Trang chủ mới, tìm kiếm, cửa hàng gần đây, yêu cầu của tôi, lịch hẹn, báo giá, thanh toán, đánh giá, hội thoại, tài khoản/địa chỉ |
| Quản lý | Vận hành và điều phối | Tổng quan mới, yêu cầu chờ tiếp nhận/đang xử lý, lịch, tìm công việc, dịch vụ/giá, nhân sự và hội thoại; có lối tắt trực tiếp từ trang chủ |
| Chủ cửa hàng | Sở hữu và hồ sơ nghiệp vụ | Trang chủ và thanh điều hướng riêng; đăng ký/sửa hồ sơ cửa hàng, phân trang cửa hàng, yêu cầu xác minh, thay đổi hoạt động, chuyển nhượng/đóng cửa hàng |
| Kỹ thuật viên | Thực hiện công việc sửa chữa | Giữ hệ thống công việc, lọc trạng thái, lịch, khảo sát, báo giá, tiến độ/linh kiện, hóa đơn/thanh toán, đánh giá và hồ sơ; chuẩn hóa thẻ/nút/chữ cùng các actor khác |

Các trang chức năng hiện có được giữ kết nối nghiệp vụ và binding/ID. Đã áp dụng cùng quy tắc thẻ, màu, input và button cho 79 layout; đây không đồng nghĩa mọi trang đều được xóa và dựng lại hierarchy. Trang chủ khách hàng/quản lý và khung chủ cửa hàng được dựng lại rõ ràng theo vai trò.

Đã chuyển padding nội dung của 15 trang phụ vào container bên trong để system insets không làm mất lề trên Android mới. Màn yêu cầu khách hàng không hiện nút tải thêm khi tải thất bại; thông báo hết phiên/mất kết nối dùng ngôn ngữ người dùng.

## Bổ sung Partner

- Danh sách yêu cầu có phân trang; mở chi tiết, xem trạng thái và phản hồi xét duyệt.
- Chủ thể phù hợp có thể bổ sung tài liệu PDF/PNG/JPEG tối đa 5 MB, chọn một trong tám loại tài liệu backend hỗ trợ; tải tài liệu về vị trí người dùng chọn qua trình chọn tệp Android.
- Gửi/hủy hồ sơ và chấp nhận/từ chối chuyển nhượng; có xác nhận trước thao tác. Backend là nơi kiểm tra quyền cuối cùng.
- Mở hồ sơ đang xử lý từ cửa hàng để tránh tạo hồ sơ xác minh trùng; sửa hồ sơ đăng ký chưa duyệt theo điều kiện backend.
- Thêm quản lý qua luồng owner-create, nhập OTP/mật khẩu để kích hoạt và gửi lại mã.
- Các thao tác cửa hàng được thu gọn theo nhóm để tránh một danh sách nút dài trên mỗi thẻ.

Thông báo lỗi nghiệp vụ 400/409/422 được lấy từ message hoặc validation errors của backend. Không đưa lỗi nội bộ 5xx hoặc HTML vào giao diện. Số đếm kỹ thuật viên chưa tải/lỗi hiển thị “—”, tránh hiểu nhầm là đã tải được 0 công việc.

## Kiểm tra và giới hạn

Kết quả bản hiện tại: build APK debug thành công; 48 unit test đạt, không có thất bại; lint 0 lỗi (còn 1.729 cảnh báo cần xử lý tiếp); smoke test trên emulator mở đủ 8 màn đạt. Test chờ cửa sổ accessibility của Android ổn định trước khi kiểm tra, không bỏ qua trường hợp màn bị che.

Đã có smoke test instrumented `ActorScreenSmokeTest`, chạy chỉ trên emulator, tạm dùng token không hợp lệ rồi khôi phục session cũ. Test mở màn hình và chụp ảnh để rà layout/nhánh lỗi. Test không chứng minh các thao tác thay đổi dữ liệu, chuyển nhượng, OTP/email hoặc thanh toán đã đạt end-to-end với tài khoản thật.

Ảnh preview ở `previews/ui-previews/`. Dữ liệu “Bản xem trước” và thông báo hết phiên là có chủ ý; không gán dữ liệu cửa hàng/số lượng giả. Lần chụp đầu bị System UI của emulator che; đã đóng hộp thoại hệ thống, chụp lại và thêm kiểm tra cửa sổ đang hoạt động thuộc ứng dụng.

### Ảnh màn hình

| Khách hàng | Quản lý |
| --- | --- |
| ![Khách hàng](previews/ui-previews/customer.png) | ![Quản lý](previews/ui-previews/manager.png) |

| Chủ cửa hàng | Kỹ thuật viên |
| --- | --- |
| ![Chủ cửa hàng](previews/ui-previews/partner.png) | ![Kỹ thuật viên](previews/ui-previews/technician.png) |

Các luồng cần nghiệm thu thêm trên tài khoản thử nghiệm hợp lệ: hồ sơ xác minh với tài liệu thật, chuyển nhượng giữa hai đối tác, kích hoạt quản lý bằng email/OTP, một quy trình sửa chữa hoàn chỉnh và thanh toán. Cần tiếp tục rà chữ lớn, màn nhỏ và các trạng thái dữ liệu dài; không suy ra tất cả nghiệp vụ đã kiểm thử chỉ từ APK build hoặc smoke test.
