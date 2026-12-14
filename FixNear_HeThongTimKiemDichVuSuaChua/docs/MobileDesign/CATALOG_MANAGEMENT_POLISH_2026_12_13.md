> Cập nhật mới nhất: [Chi tiết sửa chữa, back và đánh giá](REPAIR_EXPERIENCE_2026_12_13.md).

# Sửa danh mục, chuyên môn và giao diện quản lý — 13/12/2026

Đợt này xử lý trực tiếp sáu ảnh phản hồi mới.

| Phản hồi | Kết quả trong mã nguồn |
| --- | --- |
| PageSize và bộ chọn không mở | Hai màn hình dùng chung ServiceCatalogRepository, tải từng trang tối đa 50 đúng hợp đồng backend; bộ chọn chuyên môn mở ngay, báo loading/lỗi, có tìm theo tên và giữ lựa chọn khi lọc. |
| Trạng thái lời mời còn là số | DTO backend thêm StatusName từ TechnicianShopInvitationStatus. Mobile ưu tiên StatusName, dự phòng ánh xạ enum số cho backend cũ. Accepted = 2 hiển thị Đã chấp nhận. |
| Kỹ thuật viên / Lịch sử | Viết lại màn hình bằng khung FeatureScreen; hai tab tách biệt, có nút Mời kỹ thuật viên và popup kem nhập email; API kiểm tra quyền Owner/Manager. |
| Hạng mục / Linh kiện | Hai tab riêng dùng SectionTabs chung; bỏ selector Phạm vi. Thêm hạng mục/linh kiện mở popup chọn tên danh mục và nhập giá. Điều chỉnh giá cũng mở popup. Tự tải các trang danh mục, giữ nguyên API phân quyền. |
| Kỹ năng hiện có | Thẻ kem với từng chip chuyên môn thay chuỗi tên dài nối nhau. ID vẫn chỉ dùng nội bộ khi gửi hồ sơ xét duyệt. |
| Khám phá cửa hàng | Bỏ nhãn và ô nhập tên cửa hàng/dịch vụ; sửa tải đủ danh mục; bốn nút vị trí màu kem có khoảng cách; lỗi tải không để spinner ở trạng thái loading vô hạn. |
| Ngày bảo hành | Tăng khoảng cách trên/dưới cả hàng và giữa hai nút ngày. |
| Nhãn vai trò / back | Gỡ caption khỏi layout, bỏ dòng chưa xác định quyền; giữ tên nghiệp vụ và bộ chọn đăng ký tài khoản. Các trang quản lý viết lại có back thống nhất từ FeatureScreen, không viền. Các trang gốc có navigation tiếp tục dùng navigation. Bộ lọc runtime chỉ tác động đúng ô caption quyền, không ẩn tên tab hoặc nút nghiệp vụ. |
| Mã nội bộ còn sót | Gỡ dòng Mã dịch vụ Shop khỏi thẻ dịch vụ/bảng giá. |

## Kiểm tra

Build Android thành công; 64 unit test mobile đạt. Chín màn hình hồ sơ qua API thật đã đạt trên APK cuối; bốn tài khoản tạm đã được xóa sạch. 19 kiểm thử UI đều đạt trên APK cuối, gồm bộ mở 26 màn hình nghiệp vụ, kiểm tra cả hai tab quản lý hiển thị, trạng thái lời mời từ số sang chữ, mở/chọn chuyên môn và tải dịch vụ qua API thật. Backend: 46 kiểm thử đã đạt, không bỏ qua test SQL LocalDB. Có kiểm thử nhãn trạng thái theo đủ năm enum; kiểm thử mới trên Android đọc danh mục qua API thật, mở/chọn chuyên môn, kiểm tra tab/back và kết xuất trạng thái số 2 thành chữ.

Ảnh lịch sử lời mời trong bộ kiểm thử dùng snapshot minh họa, không gửi lời mời thật hay sửa dữ liệu cửa hàng của người dùng. Các ảnh smoke không đăng nhập có thể hiển thị phiên hết hạn do token test cố ý không hợp lệ; ảnh hồ sơ live dùng tài khoản tạm qua API thật.

Backend cần chạy source mới để trả thêm StatusName. Mobile có dự phòng với API cũ nên không còn hiển thị số trong thời gian chờ khởi động lại backend.

## Ảnh kiểm thử

![Dịch vụ tải thành công và nút vị trí](previews/catalog-polish/nearby-loaded.png)
![Bộ chọn chuyên môn](previews/catalog-polish/skills-selector.png)
![Hai tab danh mục](previews/catalog-polish/catalog-tabs.png)
![Lịch sử lời mời minh họa](previews/catalog-polish/members-history.png)



APK: [FixNear-Mobile-Catalog-Polish-2026-12-13-debug.apk](../../artifacts/mobile/FixNear-Mobile-Catalog-Polish-2026-12-13-debug.apk).


SHA-256 APK: `AC08890D680800A2814DBD8566356A55EFD68475370AB4AC64595F074835121E`.


![Khoảng cách hai nút ngày bảo hành](previews/followup-previews/warranty-filters.png)
![Hồ sơ chuyên môn qua API](previews/ui-previews/professional-technician-live.png)




