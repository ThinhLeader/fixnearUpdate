# Lịch hẹn, phí đặt yêu cầu và đồng bộ navigation — 14/12/2026

## Thay đổi

| Phản hồi | Xử lý |
| --- | --- |
| Lịch phân công lỗi ký tự / trạng thái số | Bỏ ký tự mũi tên giữa hai mốc; hiển thị Bắt đầu / Kết thúc thành hai dòng, quy đổi UTC sang giờ Việt Nam ở cả lịch quản lý và khách hàng, kể cả JSON DateTime không có hậu tố Z. Nhãn theo RepairScheduleStatus: đề xuất / đổi lịch / hoàn thành / hủy; lịch đang giữ chỗ phân biệt chờ khách xác nhận / đã xác nhận. |
| Thiếu thông tin lịch | Backend bổ sung TechnicianName, CustomerName, Description từ các quan hệ thật; không suy ra tên từ identity. |
| Đặt yêu cầu HTTP 400 | Mobile thiếu ExpectedTravelFee và ExpectedPlatformFee trong khi backend bắt buộc xác nhận snapshot phí. Thêm GET api/fees/preview, hiển thị phụ phí và checkbox xác nhận; gửi đúng hai giá trị decimal. Đổi hình thức sửa chữa phải xác nhận phí lại. Backend vẫn kiểm tra phí tại thời điểm gửi; lỗi nghiệp vụ được hiển thị cụ thể. |
| Khách xác nhận lịch | Ngay trong chi tiết yêu cầu, nhóm lịch hiện tại tự mở khi có đề xuất; có Xác nhận hoặc Từ chối kèm lý do. Gửi đúng request/schedule đã xem qua API respond, tải lại khi thành công hoặc xung đột. |
| Quản lý đề xuất lịch | Chỉ hiện sau khi kỹ thuật viên nhận phân công và chưa có lịch hiện hành; chọn ngày/giờ bằng picker, gửi DateTimeOffset giờ Việt Nam. Có hủy lịch kèm lý do trước khi đề xuất lại; backend kiểm tra trạng thái, trùng lịch và quyền cửa hàng. |
| Chi tiết quản lý sơ sài | Dùng cùng RepairDetailSections và tiến trình dọc của khách hàng; các nhóm thu gọn về thông tin, dịch vụ, ảnh, thời gian, phân công và lịch. Nút tiếp nhận / từ chối / phân công / đề xuất / xem-gửi báo giá / nghiệm thu-thanh toán theo vòng đời. |
| Lịch sử trạng thái bị trùng | Bỏ nhóm này khỏi chi tiết khách hàng; giữ dữ liệu lịch sử phục vụ tiến trình dọc. |
| Dịch vụ cửa hàng bị thiếu | Tự tải toàn bộ các trang dịch vụ đang hoạt động, mỗi trang tối đa 50; giữ dịch vụ đã chọn khi nó nằm sau trang đầu. |
| Navigation chưa đồng bộ | Các thanh cũ dùng cùng cỡ icon 22dp, chữ 11sp và chiều cao 64dp với thanh ở tài khoản. Tab kỹ thuật viên dùng chung text appearance. |
| Tab cấu hình bảo hành phóng chữ | Tắt autosize, giữ nhãn 14sp một dòng, ellipsis khi hẹp; đổi màu và độ đậm khi chọn. |
| Trang chủ đối tác | Chuông thông báo trên header; hai mục Trợ lý / Tất cả; thêm Tin nhắn tại tài khoản qua hộp hội thoại API dùng chung. |
| Thông báo chưa đọc | Nút Đọc & xem hồ sơ màu cam; thông báo đã đọc giữ màu kem. |
| Chưa nhận push | Chưa có google-services.json/Firebase project. Trang cài đặt phân biệt thiếu cấu hình / đang đăng ký / đã đăng ký thay vì coi quyền điện thoại là đã hoạt động. Hướng dẫn từng bước ở FIREBASE_SETUP.md. |

## Kiểm tra và giới hạn

Đã đối chiếu web localhost:5150 và mã nguồn luồng web về phí, lịch hẹn, hành động theo vòng đời. Không tự gửi yêu cầu, thông báo hay xác nhận tiền cho tài khoản thật để thử luồng.

Backend đã đạt 52 kiểm thử, gồm truy vấn SQL thực cho dữ liệu lịch/chi tiết mới, kiểm tra người khác không được xác nhận lịch và đối chiếu phí xem trước của hai hình thức sửa chữa. Mobile đã đạt 70 unit test và bộ regression 28 ca UI. Sau sửa giờ UTC trong formatter chi tiết khách hàng, kiểm tra lại 10 ca thuộc nhóm lịch/chi tiết/màn hình vai trò trên bản cuối: đạt, gồm kiểm tra cụ thể 02:00 UTC hiển thị thành 09:00 giờ Việt Nam. `git diff --check` đạt. Các lượt đầu bị ANR System UI của emulator đã được loại khỏi kết quả; ảnh mới có kiểm tra cửa sổ app không bị che.

Các ảnh dưới đây dùng dữ liệu mẫu hoặc phiên thử không hợp lệ để kiểm tra bố cục, không phải hồ sơ thật. Truy vấn backend về tên khách hàng/kỹ thuật viên được kiểm chứng bằng kiểm thử đọc DB riêng. Chưa chạy toàn bộ vòng đời qua trình duyệt với thao tác gửi yêu cầu, gửi thông báo và xác nhận tiền thật; chưa nghiệm thu trên điện thoại vật lý.

**Cần khởi động lại backend từ source mới** để API lịch và chi tiết quản lý có các trường vừa bổ sung. Không đổi schema DB. Chưa thể nghiệm thu FCM cloud khi chưa tạo Firebase và cung cấp cấu hình thật; [hướng dẫn cấu hình](FIREBASE_SETUP.md).

## Bản cài

[APK debug 14/12](../../artifacts/mobile/FixNear-Mobile-Schedule-Parity-2026-12-14-debug.apk)

SHA256: `85AAE893DE4EC91E121B99BB9CC83789252A9FC96792FEFA7DE50E5720DDEE7E`.

## Ảnh đối chiếu

| Màn hình | Ảnh |
| --- | --- |
| Chi tiết quản lý, hành động đề xuất lịch và tiến trình | [Xem](previews/schedule-parity/manager-request.png) |
| Khách hàng xác nhận / từ chối lịch | [Xem](previews/schedule-parity/customer-schedule.png) |
| Thẻ lịch độc lập: tên, trạng thái chữ, hai dòng thời gian | [Xem](previews/schedule-parity/schedule-card.png) |
| Tab bảo hành giữ cùng cỡ chữ khi chọn | [Xem](previews/schedule-parity/warranty-tabs.png) |
| Chủ cửa hàng: chuông, hai lối tắt và navigation | [Xem](previews/schedule-parity/partner.png) |
| Tìm kiếm khách hàng và navigation | [Xem](previews/schedule-parity/customer-catalog.png) |
| Navigation kỹ thuật viên | [Xem](previews/schedule-parity/technician.png) |
