> Bản cập nhật mới nhất: [Hoàn thiện mobile, web và backend](WORKFLOW_FOLLOWUP_2026_12_13.md).

# Mobile: nghiệp vụ web và giao diện dùng chung

Bản chỉnh sửa mới theo 13 ảnh phản hồi: [giao diện, nguyên nhân lỗi backend và ảnh sau sửa](UI_POLISH_2026_12_13.md).

Đợt này thay logic và biểu mẫu bên trong, tiếp nối đợt chuẩn hóa trang chủ. Các trang mới là Android native, gọi API hiện có; không nhúng web để thay cho triển khai mobile.

## Những phần đã triển khai

| Nhóm | Hợp đồng backend | Entry point mobile |
| --- | --- | --- |
| Đăng nhập | `api/auth/login`, phân biệt Partner bằng `isPartner` / identity | Chọn email hoặc số điện thoại, kiểm tra đầu vào, điều hướng đúng actor |
| Phiên đăng nhập | `api/auth/refresh`, `logout` | Khôi phục phiên khi mở app, xoay token khi 401, chống response cũ ghi đè đăng xuất/đổi tài khoản |
| Đăng ký | `register/customer`, `register/partner`, `register/technician` | Một hệ thống biểu mẫu theo vai trò; khách có địa chỉ, kỹ thuật viên có chuyên môn; đối tác tạo tài khoản trước khi đăng ký cửa hàng |
| Xác thực | `verify-email`, `resend-otp` | Màn OTP riêng, gửi lại có thời gian chờ; không lưu mật khẩu/OTP khi tái tạo màn |
| Hồ sơ | `api/profile/me`, `api/profile/avatar` | Cùng màn tài khoản và cập nhật cho bốn actor; ảnh PNG/JPEG tối đa 2 MB, chọn ngày sinh/giới tính |
| Bảo mật | `api/account-security` | Màn chung đổi mật khẩu, email, SĐT qua OTP |
| Địa chỉ | `api/customers/me/addresses` | Danh sách, thêm/sửa, chọn tỉnh/phường phụ thuộc nhau, đặt mặc định |
| Chẩn đoán | `api/services/suggestions` | Mô tả triệu chứng, chủ động đồng ý gửi AI, gợi ý dịch vụ và chuyển đến đặt lịch |
| Chatbot | `api/chatbot/conversations` | Tạo/mở/đổi tên/xóa hội thoại, gửi tin, lịch sử phân trang, loại tra cứu và phạm vi cửa hàng |
| Phiếu bảo hành | `api/warranties` | Danh sách, hiệu lực, chi tiết điều khoản/hạng mục, yêu cầu bảo hành theo hình thức và địa chỉ |
| Xử lý bảo hành | `api/warranty-requests` | Khách hủy/phản hồi; quản lý phân công, đề xuất/hủy lịch, nghiệm thu/từ chối; KTV bắt đầu, kiểm tra, báo hoàn thành; có lịch sử |
| Lịch bảo hành | `api/warranty-schedules` và schedules của yêu cầu | Lọc khoảng thời gian, khách xác nhận/từ chối lịch |
| Chính sách bảo hành | `api/shops/{id}/warranty-policies` | Xem/sửa theo dịch vụ, hạng mục, linh kiện; kiểm tra số ngày/điều khoản |
| Ca làm việc | `api/work-shifts` | Lịch ca và lịch sửa chữa, tạo ca theo KTV cửa hàng, hủy có xác nhận; backend kiểm tra trùng lịch |
| Khiếu nại | `api/complaints` | Tạo từ đơn sửa chữa hiện tại, xem lịch sử và gửi phản hồi; quyền giải quyết cuối cùng thuộc admin |
| Danh mục đề xuất | `api/catalog-proposals` | Tạo/xem/sửa gửi lại/hủy; chọn danh mục thực từ server và theo dõi ghi chú xét duyệt |
| Giá hạng mục/linh kiện | `api/shops/{id}/repair-items`, `repair-parts` và catalog | Chọn từ danh mục, thêm vào cửa hàng, cập nhật giá và trạng thái kinh doanh |
| Phiên bản báo giá | `api/quotes/{id}/versions` | Đọc snapshot từng phiên bản, phí và điều khoản; có lối vào từ báo giá khách/KTV |
| Tài chính | `api/revenue`, `api/fees` | Khoảng báo cáo, phí di chuyển, đối soát phí nền tảng; chủ cửa hàng thiết lập tài khoản nhận tiền |
| Hóa đơn/thanh toán | `api/invoices`, `api/payments`, `accept-completion`, `bank-transfer` | Quản lý nghiệm thu, chọn báo giá đã chấp nhận, phát hành hóa đơn, xác nhận thực nhận; khách tạo yêu cầu thanh toán và xem QR/chuyển khoản |
| Thông báo & push | `api/notifications/me`, `api/push/devices`, FCM worker | Màn chung bốn actor, cấu hình quyền, nhận token, job đồng bộ thiết bị, hủy đăng ký và mở hồ sơ có kiểm tra tài khoản |

Các luồng sửa chữa, khảo sát, báo giá, hội thoại với ảnh đính kèm, thông báo trong app, đánh giá, cửa hàng/nhân sự và hồ sơ đối tác hiện có vẫn được kết nối qua không gian làm việc. Không đồng nghĩa toàn bộ Activity cũ đã được viết lại hoặc mọi giao dịch đã được nghiệm thu E2E.

## Tổ chức giao diện và code

- `core/ui/FeatureScreen`: header, nội dung cuộn, thẻ, typography, nút, input, trạng thái lỗi và kiểm soát giao dịch.
- `AddressFields` và `DateTimeField`: chọn địa giới và thời gian dùng chung, gửi thời gian kèm offset.
- `features/shared/account`, `assistant`, `warranty`, `operations`: chia theo nghiệp vụ; bảo hành tách danh sách, chi tiết và biểu mẫu thao tác.
- API/DTO tách khỏi Activity tại `data/api/shared` và `data/dto/{profile,assistant,warranty,operations,billing}`. Số tiền nghiệp vụ dùng `BigDecimal` khi backend cho phép phần thập phân.
- Các entry point hồ sơ cũ của customer/technician chuyển sang cùng màn shared. Quản lý và Partner cũng mở màn đó; không còn popup hồ sơ riêng cho Partner.
- Bốn trang chủ có lối vào Trợ lý, Bảo hành, Tất cả chức năng; khách có thêm gợi ý chẩn đoán.

`PUT api/profile/me` được bổ sung vì web trước đây cập nhật quản lý/đối tác qua MVC. API mới lấy user từ JWT, chỉ sửa họ tên/ngày sinh/giới tính; không cho đổi email, SĐT, vai trò hoặc người dùng khác qua body. Cũng bổ sung đọc tài khoản ngân hàng chỉ cho chủ cửa hàng và đọc một thông báo chỉ cho chủ tài khoản. Cần chạy lại backend từ source mới để mobile sử dụng các endpoint mới.

## Ảnh thực tế

Ảnh nằm trong `previews/ui-previews/`. Các smoke test dùng token không hợp lệ có chủ ý: ảnh các màn cần đăng nhập có thể hiển thị hết phiên; không dùng ảnh đó để chứng minh giao dịch backend thành công.

| Đăng nhập mới | Chọn vai trò |
| --- | --- |
| ![Đăng nhập](previews/ui-previews/login-new.png) | ![Chọn vai trò](previews/ui-previews/register-roles-new.png) |

| Chẩn đoán | Bảo mật dùng chung |
| --- | --- |
| ![Chẩn đoán](previews/ui-previews/diagnosis-new.png) | ![Bảo mật](previews/ui-previews/security-new.png) |

Hồ sơ dưới đây được tải bằng bốn tài khoản thử riêng qua API thật. Test xác nhận họ tên, email và vai trò từ server; sau đó đã xóa toàn bộ tài khoản và phiên đăng nhập do test tạo khỏi DB.

| Khách hàng | Quản lý |
| --- | --- |
| ![Hồ sơ khách hàng](previews/ui-previews/profile-customer-live.png) | ![Hồ sơ quản lý](previews/ui-previews/profile-manager-live.png) |

| Chủ cửa hàng | Kỹ thuật viên |
| --- | --- |
| ![Hồ sơ chủ cửa hàng](previews/ui-previews/profile-partner-live.png) | ![Hồ sơ kỹ thuật viên](previews/ui-previews/profile-technician-live.png) |

| Cập nhật hồ sơ khách hàng | Cập nhật hồ sơ kỹ thuật viên |
| --- | --- |
| ![Sửa hồ sơ khách hàng](previews/ui-previews/edit-customer-live.png) | ![Sửa hồ sơ kỹ thuật viên](previews/ui-previews/edit-technician-live.png) |

## Kiểm chứng

- Backend build sang thư mục riêng để không dừng server người dùng đang chạy.
- Backend: 32 test đạt, gồm quyền cập nhật hồ sơ, đọc tài khoản ngân hàng, sở hữu thông báo và payload FCM. Các test nghiệp vụ SQL tự rollback. Harness tài khoản UI riêng cũng đạt và xác nhận đã dọn sạch dữ liệu thử. Có cảnh báo dependency tồn tại sẵn trong dự án.
- HTTP server thử nghiệm: chẩn đoán không dùng AI trả 200; đầu vào ngắn trả 400; đọc/sửa hồ sơ chưa đăng nhập trả 401.
- Mobile: build APK debug thành công; **60 unit test đạt**, không có lỗi. **5 instrumented test đạt** trên emulator-5554: 27 màn nghiệp vụ mới, 8 màn theo vai trò, 8 lượt mở hồ sơ/cập nhật qua API thật, local notification đúng channel/PendingIntent bất biến và biểu mẫu giữ dữ liệu thường nhưng xóa mật khẩu khi tái tạo màn. Bộ ảnh có 43 ảnh; đây không phải 43 giao dịch E2E đã được nghiệm thu.
- Lint debug: build thành công, **0 errors, 1.744 warnings** trên toàn app. Chưa coi đây là một bản đã sạch mọi cảnh báo; báo cáo tại `mobile/FixNear/app/build/reports/lint-results-debug.html`.

Cần nghiệm thu tiếp các giao dịch có email/OTP thật, chuyển nhượng giữa hai tài khoản, chẩn đoán khi nhà cung cấp AI được cấu hình, chu trình sửa chữa/bảo hành/thanh toán đầy đủ. Không tự gửi OTP, xác nhận tiền hay thay đổi hồ sơ người dùng thật để lấy ảnh preview. Tích hợp Firebase đã có code; gửi/nhận FCM thật đang chờ chủ dự án tạo Firebase project và cung cấp cấu hình. Xem [hướng dẫn Firebase](FIREBASE_SETUP.md).

