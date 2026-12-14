# Bật thông báo nền Firebase cho FixNear

Phần tích hợp Android/backend đã được viết. Hiện chưa có Firebase project, `google-services.json` hay service account thực tế của chủ dự án, nên chưa thể xác nhận gửi/nhận thông báo qua cloud. Không có khóa giả được đưa vào app.

## Những gì code đã có

- Firebase Messaging qua BoM 35.3.0; không dùng module KTX đã ngừng hỗ trợ. Cấu hình theo [hướng dẫn SDK Android](https://firebase.google.com/docs/android/setup).
- Khởi tạo chỉ khi có cấu hình Android thật. Google Services plugin chỉ áp dụng nếu `app/google-services.json` tồn tại; build không có cấu hình vẫn chạy các nghiệp vụ còn lại.
- Người dùng bật nhận thông báo tại **Tài khoản → Cài đặt thông báo nền**; Android 13+ yêu cầu quyền thông báo. Không tự tạo token khi chưa đồng ý.
- Android SDK 26 dùng `register` / `onRegistered` và Firebase Installation ID (FID) theo [API hiện tại](https://firebase.google.com/docs/reference/android/com/google/firebase/messaging/FirebaseMessaging). JobScheduler đăng ký mã thiết bị gắn với phiên hiện tại qua `api/push/devices`, có điều kiện mạng và backoff; đồng bộ lại sau đăng nhập/đổi đăng ký.
- Không đổi schema DB: Android mới lưu mã có tiền tố `fid:` trong trường token hiện có. Worker gửi trường `fid` tới HTTP v1; các thiết bị cũ không có tiền tố vẫn gửi trường `token`, theo [hợp đồng REST FCM](https://firebase.google.com/docs/reference/fcm/rest/v1/projects.messages).
- Đăng xuất hủy job, ngừng đăng ký thiết bị theo quyền hiện tại và yêu cầu xóa token Firebase. Mất mạng không cản xóa phiên cục bộ.
- Channel `fixnear_updates`; Android mới nhận data message ở foreground/background rồi tự hiển thị sau khi kiểm tra opt-in/tài khoản. Thiết bị web/Android cũ vẫn nhận payload tương thích trước đây. Xử lý theo [hướng dẫn nhận tin Android](https://firebase.google.com/docs/cloud-messaging/android/receive-messages).
- Payload chỉ chứa thông báo chung và `userId`/`notificationId`. Khi chạm, app kiểm tra tài khoản rồi tải chi tiết qua API có JWT. Không đưa nội dung sửa chữa, số tiền hoặc thông tin cá nhân lên màn hình khóa.
- API đọc chi tiết chỉ trả thông báo thuộc tài khoản đang hoạt động. Các API hồ sơ đích tiếp tục kiểm tra quyền hiện tại; ID từ push không trao thêm quyền.
- Màn thông báo dùng chung bốn actor, phân trang, lọc đã/chưa đọc, đọc tất cả và mở hồ sơ liên quan.

## Cấu hình cần chủ dự án cung cấp

### Nếu bạn chưa từng tạo Firebase

1. Đăng nhập tài khoản Google của bạn tại [Firebase Console](https://console.firebase.google.com/), chọn **Create a project / Tạo dự án**, đặt tên FixNear. Có thể bỏ qua Google Analytics cho bước tích hợp thông báo này.
2. Vào **Project overview → Add app → Android**. Điền Android package name chính xác **`com.example.fixnear`**; nickname tùy chọn. Bước thông báo FCM này không cần SHA-1.
3. Tải tệp **google-services.json**, sao chép vào **`mobile/FixNear/app/google-services.json`**. Gradle và các khai báo SDK đã có trong dự án, không cần chép lại code mẫu từ Console.
4. Vào **Project settings → Cloud Messaging**, kiểm tra **Firebase Cloud Messaging API (V1)** đã bật; nếu Console yêu cầu, mở trang Google Cloud tương ứng và bật API.
5. Vào **Project settings → Service accounts → Firebase Admin SDK → Generate new private key**. Lưu tệp JSON tại thư mục riêng trên máy chạy backend, ví dụ **`C:\secure\fixnear-firebase-adminsdk.json`**. Tệp này khác tệp Android ở bước 3 và không được chép vào mobile.
6. Chạy hai lệnh User Secrets bên dưới với đường dẫn thực tế. Sau đó build/cài lại APK và khởi động lại backend.
7. Trong app: đăng nhập → **Tài khoản → Cài đặt thông báo nền → Bật thông báo nền**, cấp quyền Android. Kiểm tra thiết bị xuất hiện trong danh sách nhận thông báo rồi mới thử một hoạt động của tài khoản thử.

Sau khi làm xong bước 3 và 5, bạn chỉ cần cho biết đường dẫn hai tệp để tiếp tục tích hợp/kiểm thử; không dán nội dung private key vào chat. Tham khảo [hướng dẫn FCM Android của Firebase](https://firebase.google.com/docs/cloud-messaging/android/get-started).

### Cấu hình của dự án

1. Mở [Firebase Console](https://console.firebase.google.com/), tạo/chọn project của FixNear.
2. Thêm ứng dụng Android có package **`com.example.fixnear`**. Tải `google-services.json` và đặt tại **`mobile/FixNear/app/google-services.json`**.
3. Tạo service account có quyền gửi FCM HTTP v1. Lưu JSON ở thư mục bảo mật trên máy chạy backend, ngoài source/APK. Đây là tệp khác với `google-services.json` của Android.
4. Cấu hình backend bằng User Secrets. Ví dụ từ thư mục repository:

```powershell
dotnet user-secrets set "Push:ServiceAccountPath" "C:\secure\fixnear-firebase-adminsdk.json" --project backend/FixNear/FixNear/FixNear.csproj
dotnet user-secrets set "Push:Enabled" "true" --project backend/FixNear/FixNear/FixNear.csproj
```

`FcmCredentials` đọc project/client email/private key từ tệp service account. Cấu hình cũ `Push:ProjectId`, `Push:ClientEmail`, `Push:PrivateKey` vẫn dùng được nếu lưu trong nguồn cấu hình bảo mật. Không dán private key vào chat hoặc commit lên Git.

5. Build lại mobile và chạy lại backend từ source mới. Chỉ bật worker gửi thật khi đã cấu hình đúng project và chuẩn bị tài khoản/thiết bị thử; worker có thể xử lý các thông báo đang chờ của thiết bị đã đăng ký.

## Nghiệm thu sau khi có project thật

1. Đăng nhập tài khoản thử, bật nhận push và cấp quyền Android.
2. Xác nhận thiết bị xuất hiện ở danh sách thiết bị nhận thông báo của tài khoản đó.
3. Gửi thông báo thử khi app foreground và khi đã về màn hình chính. Dùng thông báo thử của tài khoản thử, không xác nhận tiền/gửi OTP cho người dùng thật để tạo dữ liệu.
4. Chạm thông báo: kiểm tra hồ sơ đúng quyền, trường hợp cần đăng nhập, và trường hợp đã đổi tài khoản.
5. Đăng xuất/tắt nhận push rồi kiểm tra thiết bị không tiếp tục nhận thông báo cho phiên cũ. Kiểm tra lại token sau khi cài lại app.

Đưa app về background để thử nhận tin; thao tác **Buộc dừng** trong cài đặt Android là trạng thái khác. Bài kiểm tra local notification/channel/PendingIntent không thay thế việc gửi FCM thật.
