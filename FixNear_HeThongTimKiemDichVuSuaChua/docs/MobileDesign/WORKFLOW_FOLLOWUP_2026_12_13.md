> Bản sửa mới nhất theo sáu ảnh: [Danh mục, chuyên môn và quản lý](CATALOG_MANAGEMENT_POLISH_2026_12_13.md).

# Hoàn thiện luồng mobile, web và backend — 13/12/2026

Giữ nâu/vàng và dùng đúng `logo_fixnear.png` của splash làm icon app. Header dùng Fix trắng, Near vàng.

| Nhóm | Đã cập nhật |
| --- | --- |
| Giao diện chung | Popup kem, nút xác nhận/hủy khác màu; mật khẩu mặc định ẩn và có bật/tắt; kiểm tra độ mạnh mật khẩu mới ở mobile và backend. |
| Điều hướng | Trang tài khoản/cập nhật thông tin dùng navigation theo vai trò, bỏ back; back các trang con không viền; ẩn navigation khi bàn phím mở bằng cả insets và visible-frame fallback. |
| Nội dung | Bỏ nhãn vai trò ở header, mã liên kết, định danh số/GUID trên phần trình bày; trạng thái lời mời có tên tiếng Việt. API vẫn dùng ID nội bộ và kiểm tra quyền. Việc ẩn ID không thay thế phân quyền backend. |
| Khách hàng | Bảo hành: hai ngày cùng hàng, Tra cứu, chỉ hiện trang kế khi còn dữ liệu. Tìm cửa hàng: từ khóa, dịch vụ, bán kính đến 100 km, GPS, địa chỉ mặc định, quản lý địa chỉ và tọa độ tùy chọn. |
| Chatbot | Có đường vào lịch sử; đọc lại tin nhắn và gợi ý đã lưu từ backend để mở lại các thao tác. |
| Kỹ thuật viên | Chữ nhập đen trên thẻ kem; chỉ hiện chuyên môn đang có, chọn dịch vụ trong popup có tìm kiếm; hồ sơ xác minh và cập nhật chuyên môn kèm minh chứng qua API xét duyệt thực. Có điều hướng tới Hồ sơ & yêu cầu. |
| Chủ cửa hàng | Các cửa hàng của bạn có navigation, bỏ nhóm hỗ trợ trùng lặp; hồ sơ xét duyệt chia thẻ, hiển thị trạng thái, hướng dẫn tài liệu và hành động theo hồ sơ. |
| Quản lý | Lối tắt lời mời/kỹ thuật viên từ tài khoản; không yêu cầu người dùng nhập mã catalog nội bộ; cải thiện thẻ hạng mục/linh kiện. |
| Tải dữ liệu | Tự tải nhóm dịch vụ, cửa hàng, địa chỉ, kỹ thuật viên, báo giá và cấu hình cần thiết khi mở form; thao tác lọc/tìm kiếm vẫn là lựa chọn của người dùng. |
| Ca làm việc | Gỡ controller, menu, trang web và kiểm tra bắt buộc ca làm việc. Kỹ thuật viên khả dụng dựa vào liên kết cửa hàng và không trùng lịch sửa chữa/bảo hành. Giữ lịch sửa chữa. |

## Cơ sở dữ liệu và chạy backend

Đã áp dụng `Infrastructure/Persistence/Scripts/20261213_RetireWorkShifts.sql` vào DB hiện tại. Giữ bảng/lịch sử WorkShift; chỉ gỡ trigger phụ thuộc ca, giữ kiểm tra phân công và trùng lịch. Script cũng có trong schema khởi tạo DB.

Tiến trình backend cũ ở cổng 5150 vẫn chạy bản trước. Cần dừng tiến trình đó và chạy lại source để nhận API/profile, quy tắc và menu web mới:

```powershell
dotnet run --project backend/FixNear/FixNear/FixNear.csproj --launch-profile http
```

## Kiểm tra

Build APK thành công. 62 unit test Android và 41 kiểm thử backend (bao gồm SQL LocalDB) đều đạt. 15 kiểm thử UI đều đạt, gồm 26 màn hình smoke bổ sung và kiểm tra bàn phím, cuộn danh sách, popup, form và điều hướng. Kiểm thử API thật đạt trên chín màn hình hồ sơ của bốn vai trò, bao gồm hồ sơ chuyên môn kỹ thuật viên. Bốn tài khoản tạm đã được xóa và kiểm tra cleanup thành công. Không gửi OTP, hồ sơ xác minh hay thay đổi nghiệp vụ của người dùng thật.

Chưa xác nhận thực tế trên điện thoại TECNO; kiểm thử tự động chạy trên emulator. Các luồng phụ thuộc OTP, xét duyệt admin, provider AI và Firebase cần môi trường/cấu hình tương ứng để kiểm thử đầu cuối.

## Ảnh giao diện

![Popup kem](previews/followup-previews/cream-popup.png)
![Thông tin tài khoản](previews/followup-previews/account-navigation.png)
![Tìm cửa hàng](previews/followup-previews/nearby-filters.png)
![Lọc bảo hành](previews/followup-previews/warranty-filters.png)
![Đề xuất catalog](previews/followup-previews/catalog-proposal.png)
![Hồ sơ kỹ thuật viên](previews/ui-previews/professional-technician-live.png)


APK: [FixNear-Mobile-Workflow-2026-12-13-debug.apk](../../artifacts/mobile/FixNear-Mobile-Workflow-2026-12-13-debug.apk).

SHA-256: `20249DAF7340B1A284A2E756A8DE3695F84D400ED9A1D62AA89D720CB7A7D874`.



