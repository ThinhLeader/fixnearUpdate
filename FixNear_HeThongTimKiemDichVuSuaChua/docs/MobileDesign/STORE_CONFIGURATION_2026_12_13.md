# Đồng bộ không gian cửa hàng và cấu hình bảo hành — 13/12/2026

Bản cập nhật tiếp theo: [Lịch hẹn, phí đặt yêu cầu và navigation — 14/12](SCHEDULE_PARITY_2026_12_14.md).

| Phản hồi | Thay đổi |
| --- | --- |
| Popup thiếu khoảng cách | Các custom form của CreamDialogs tự giữ tối thiểu 12dp giữa thành phần dọc, tôn trọng margin lớn hơn đã có. |
| Dịch vụ & bảng giá | Viết lại màn hình theo FeatureScreen/SectionTabs như Hạng mục & Linh kiện: bộ lọc, nút thêm ở đầu trang, thẻ kem và thao tác điều chỉnh. Giữ các API/editor nghiệp vụ hiện có. |
| Trang chủ đối tác | Dùng chung khung màn hình và navigation Cửa hàng / Hồ sơ / Vận hành / Tài khoản. Bỏ lối tắt Bảo hành không gắn cửa hàng. Giữ đăng ký, quản lý và nghiệp vụ sở hữu trong thẻ từng cửa hàng. |
| Chữ FixNear | Header 32sp, Fix trắng và Near vàng; áp dụng cả header được nạp động. Giữ định dạng logo lớn của trang đăng nhập và splash. |
| Menu trang cá nhân | Chủ cửa hàng không còn nhóm Vận hành cửa hàng và Bảo hành & lịch hẹn. Quản lý không còn Hồ sơ & yêu cầu; các thao tác vận hành của quản lý dùng bộ chọn cửa hàng theo tên. |
| Cửa hàng của bạn | Bỏ tiêu đề lặp, bỏ nút Hồ sơ đối tác; ẩn khoảng trạng thái trống sau tải để giảm khoảng cách phía trên form tìm kiếm. |
| Cấu hình bảo hành | Trang riêng theo cửa hàng đã chọn, ba nhóm Dịch vụ / Hạng mục / Linh kiện. Xem và cập nhật ngày/điều khoản theo GET/PUT warranty-policies đang được web dùng. Danh mục tạm ngừng không cho chỉnh sửa. |
| Lịch hẹn quản lý | Dùng cùng ActorNavigation với các trang còn lại, giữ SHOP_ID trong điều hướng giữa những trang cùng cửa hàng. |
| Lời mời kỹ thuật viên | Ẩn mã lời mời và mã cửa hàng trong adapter; chỉ hiện thông tin nghiệp vụ và trạng thái. |
| Gửi chuyên môn | Sửa @Part serviceIds: List<RequestBody> bị biên dịch thành List<? extends RequestBody>, làm Retrofit lỗi trước khi gửi HTTP. Đổi sang các MultipartBody.Part lặp tên serviceIds như hợp đồng backend/web. |

## Kiểm tra

Backend: 48 kiểm thử đạt, gồm model binding multipart serviceIds, experienceYears và evidence vào đúng SpecializationChangeDto. Không gửi yêu cầu xét duyệt hay thông báo tới admin thật.

Mobile: build APK thành công; 68 unit test và 23 kiểm thử giao diện trên emulator đều đạt. Thêm một kiểm thử tích hợp đi qua 9 màn hình hồ sơ/xem và sửa thông tin của bốn vai trò với backend đang chạy; đạt và đã dọn tài khoản thử. `git diff --check` đạt.

Bộ kiểm thử payload dùng interceptor tại chỗ, không gửi HTTP ra ngoài; kiểm tra nội dung multipart thực tế và JSON trả về. Chưa gửi một hồ sơ chuyên môn thật để admin xét duyệt và chưa chỉnh chính sách bảo hành của cửa hàng thật. Các ảnh khung cấu hình bên dưới dùng phiên không hợp lệ/không chọn cửa hàng để kiểm tra bố cục; ảnh hồ sơ dùng tài khoản thử có đăng nhập backend. Chưa kiểm thử trên điện thoại vật lý.

Không đổi schema DB và không thay quy trình phê duyệt: chuyên môn mới chỉ có hiệu lực sau khi admin duyệt. Chức năng bảo hành dùng lại API hiện có, được backend kiểm tra quyền từng cửa hàng.

## Bản cài và ảnh đối chiếu

[APK debug mới](../../artifacts/mobile/FixNear-Mobile-Store-Configuration-2026-12-13-debug.apk) — SHA256 `67D18404DFDE2E42D2F4196941662EB78E8792A53ED283D6BFBE401A94082593`.

| Nội dung | Ảnh |
| --- | --- |
| Trang chủ đối tác / navigation chung | [Xem](previews/store-config/partner-home.png) |
| Khoảng cách popup | [Xem](previews/store-config/spaced-popup.png) |
| Khung dịch vụ / bảng giá | [Xem](previews/store-config/service-prices.png) |
| Khung cấu hình bảo hành | [Xem](previews/store-config/warranty-settings.png) |
| Cửa hàng của bạn | [Xem](previews/store-config/store-workspace.png) |
| Navigation lịch hẹn | [Xem](previews/store-config/manager-calendar.png) |
| Tài khoản đối tác, dữ liệu backend | [Xem](previews/store-config/profile-partner-live.png) |
| Tài khoản quản lý, dữ liệu backend | [Xem](previews/store-config/profile-manager-live.png) |
