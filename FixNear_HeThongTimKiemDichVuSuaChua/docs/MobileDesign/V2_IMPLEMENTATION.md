# Triển khai cấu trúc mobile V2 — 13/12/2026

> Báo cáo này ghi nhận giai đoạn chuyển cấu trúc. Các bổ sung giao diện, hồ sơ/tài liệu và quản lý của Partner sau đó được ghi trong [UI_REFRESH.md](UI_REFRESH.md); phần giới hạn Partner bên dưới là trạng thái ở thời điểm V2.

Đối chiếu `FixNear_Mobile_Refactoring_Plan_V2.txt` của người dùng. Phạm vi "chỉ lập kế hoạch, không sửa UI/source" là mô tả của tài liệu gốc; yêu cầu triển khai mới của người dùng cho phép di chuyển source và thay đổi giao diện.

## Đã triển khai

- Di chuyển 229 file theo bảng V2: `data/model → data/dto`, API theo nhóm actor, payload và repository theo nghiệp vụ, UI vào `features`.
- Chuyển ba object trạng thái vào `core/constants`; đổi tên file `PasswordValidator.kt`; không đổi giá trị trạng thái hay field JSON.
- Chuyển logic từ `domain` vào feature tương ứng, chat dùng chung ở `features/shared/chat`.
- Cập nhật import, tham chiếu Intent, manifest và XML context. Đã đăng ký đủ 51 Activity, gồm màn Partner mới.
- Format Kotlin và Gradle Kotlin bằng ktfmt 0.54 (Kotlin style). Formatter nằm trong cache `.gradle`, không đưa JAR vào source.
- Giữ các repository, ViewModel, renderer, editor và test đã có. Việc di chuyển không đồng nghĩa mọi Activity đã chuyển sang MVVM.
- Session bị loại khỏi backup/cloud/device transfer. Debug cho HTTP LAN; release chặn HTTP và cần cấu hình URL HTTPS.
- Quy tắc nút, ô nhập liệu và font chung ở `res/values/design_system.xml`; giữ nâu/vàng.

## Partner mobile

Backend dùng role 2 và trả `accountType` từ `api/partner-workflow/me`. Mobile phân biệt Partner/Manager sau đăng nhập; dữ liệu nhận diện thiếu hoặc không xác định không tự mặc định vào khu vực quản lý.

Đã thêm API/repository và màn native cho danh sách cửa hàng sở hữu có phân trang, đăng ký cửa hàng bằng địa chỉ thật, yêu cầu xác minh, thay đổi hoạt động, yêu cầu chuyển nhượng/đóng cửa hàng và xem danh sách yêu cầu. Các thao tác sở hữu vẫn do backend xác thực; không thêm role hay sửa DB/backend.

Chưa đạt đầy đủ chức năng tương đương web Partner: chưa có tải tài liệu xác minh, xử lý người nhận chuyển nhượng, quản lý mời/kích hoạt quản lý và màn chi tiết/chỉnh sửa từng hồ sơ. Danh sách yêu cầu hiện hiển thị trang đầu. Cần bổ sung và test bằng tài khoản Partner thực trước khi coi đây là khu vực đã hoàn tất.

## Kiểm chứng và công việc còn lại

Kết quả kiểm tra ngày 13/12/2026: 45 unit test đạt; đã build APK debug. Android lint hoàn tất với 0 lỗi và 1.734 cảnh báo. Các cảnh báo chưa được coi là đã xử lý chỉ vì lint không còn lỗi. Kiểm tra tĩnh xác nhận 51 Activity đều có đăng ký manifest và code chính không còn tham chiếu các package cũ `ui`, `domain`, `data.model`, `data.remote`.

Chạy `gradlew.bat :app:testDebugUnitTest :app:assembleDebug :app:lintDebug`. Lint lần đầu phát hiện 39 lỗi về API cũ/tint; đã sửa hỗ trợ java.time bằng core library desugaring và tint tương thích AppCompat. Xem report cuối trong `app/build/reports`.

Chưa thực hiện thiết kế lại và duyệt trực quan toàn bộ màn hình của bốn actor. Theme chung chỉ là nền tảng, không thay thế kiểm tra từng màn: thứ bậc nội dung, vùng chạm, chữ lớn, loading/empty/error, bàn phím và điều hướng. Các màn P1 trong kế hoạch vẫn cần tách repository/ViewModel theo từng nghiệp vụ; tránh tách máy móc mỗi hàm thành một lớp.

Không chạy các mutation Partner trên dữ liệu người dùng để giả lập kiểm thử, vì tạo/chuyển nhượng/đóng cửa hàng cần fixture và tài khoản phù hợp. Các test cũ đã được cập nhật import; bổ sung test phân loại tài khoản Partner/Manager và từ chối dữ liệu nhận diện không hợp lệ.
