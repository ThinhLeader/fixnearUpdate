# Chi tiết sửa chữa, back và đánh giá — 13/12/2026

Bản cập nhật tiếp theo: [Đồng bộ không gian cửa hàng và cấu hình bảo hành](STORE_CONFIGURATION_2026_12_13.md).

| Yêu cầu | Thay đổi |
| --- | --- |
| Back ở sửa thông tin | Hiện back trên trang sửa hồ sơ cho cả bốn vai trò, giữ navigation phía dưới. Trang tài khoản gốc giữ hành vi cũ. |
| Back ở chi tiết yêu cầu | Nút ImageButton vector 48dp, không viền, nằm ngoài vùng cuộn để luôn truy cập được. |
| Lịch sử lỗi ký tự | Không ghép mũi tên ký tự giữa hai trạng thái; tiến trình theo chín mốc nghiệp vụ hiển thị dọc với hoàn tất/hiện tại/chưa thực hiện. Từ chối và hủy là nhánh kết thúc riêng, không tô hoàn tất các bước chưa làm. |
| Gói thông tin | Tám nhóm thông tin mở/thu gọn: yêu cầu; địa chỉ/hình thức; dịch vụ/tình trạng; ảnh; thời gian mong muốn; lịch hiện tại; lịch sử lịch hẹn; lịch sử trạng thái. Giữ nhóm đang mở khi tải lại và xoay màn hình. |
| Ảnh thiết bị | Xem ảnh ngay trong nhóm và mở ảnh lớn; chỉ gắn JWT cho ảnh cùng origin backend. |
| Đơn đã đánh giá | Detail nhận HasReviews từ backend và mở Đánh giá của tôi. Các đường vào form khác có kiểm tra trước để không mở lại form của đơn đã có đánh giá. Sau gửi thành công mở lại đánh giá đã gửi. |
| Đánh giá của tôi | Trang mới trong tài khoản khách hàng và từ đơn sửa chữa, hiển thị đối tượng, điểm, dịch vụ, bình luận và phản hồi. API lọc theo người dùng trong JWT. |
| Khiếu nại | Bỏ nút Trang tiếp theo; tự tải đầy đủ các trang còn lại, không làm mất dữ liệu sau trang đầu. |

## Chạy backend

Cần khởi động lại backend bằng source mới để nhận `GET /api/customers/me/reviews` và `hasReviews` trong chi tiết đơn. Không cần đổi DB hay chạy migration. API mới không nhận UserId/CustomerId từ client, kiểm tra quyền sở hữu cả khi lọc theo yêu cầu sửa chữa.

## Kiểm thử

Backend: 47 kiểm thử đều đạt với SQL LocalDB, gồm phân quyền đánh giá của tôi và HasReviews trên dữ liệu DB. Mobile: build APK thành công, 67 unit test đạt; chín màn hình hồ sơ qua API thật đạt, có kiểm tra back của cả bốn vai trò và đã dọn sạch tài khoản tạm. Bốn kiểm thử UI mới đã đạt: quay về tài khoản bằng back, tiến trình và nhóm thu gọn, điều hướng đánh giá đã gửi, không có nút trang kế ở khiếu nại. Toàn bộ 16 kiểm thử UI liên quan đều đạt trên emulator, gồm các kiểm thử mới và hồi quy đăng nhập, bàn phím, điều hướng, danh sách cuộn, bốn trang chủ. Chưa kiểm tra trực tiếp trên điện thoại TECNO. Ảnh mẫu UI dùng dữ liệu trong bộ nhớ, không gửi đánh giá hoặc khiếu nại thật.


APK: [FixNear-Mobile-Repair-Experience-2026-12-13-debug.apk](../../artifacts/mobile/FixNear-Mobile-Repair-Experience-2026-12-13-debug.apk).

SHA-256: `1058558C64E5A108092B117D8F30C2D8B6C2F51FDA577E2E0213F66E74469490`.


## Ảnh giao diện

![Tiến trình dọc](previews/repair-experience/repair-progress.png)
![Các nhóm thu gọn](previews/repair-experience/repair-groups.png)
![Khiếu nại không có nút trang kế](previews/repair-experience/complaints.png)
![Back trang sửa hồ sơ qua API](previews/ui-previews/edit-customer-live.png)



