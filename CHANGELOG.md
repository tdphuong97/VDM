# Có gì mới

Mỗi mục `## <phiên bản>` là ghi chú của bản đó: `build.ps1 -Publish` đưa nó lên trang phát hành, và VDM
hiện nó khi báo có bản mới. Mỗi dòng một ý, viết cho người dùng.

## 1.3.3
- Công cụ tải video (yt-dlp) tự cập nhật mỗi lần mở máy, không còn đợi một tuần: YouTube đổi thường xuyên nên bản cũ hay gây lỗi.
- Khi YouTube chặn mạng ("xác nhận không phải robot"), VDM nói đúng nguyên nhân và gợi ý cách gỡ: tắt VPN, đổi mạng, đợi một lúc.
- Khi lấy thông tin video không được, VDM ghi lời báo lỗi gốc vào `logs\probe.log` (trong thư mục dữ liệu của VDM) để dễ tìm nguyên nhân.

## 1.3.2
- Sửa lỗi trang web chậm, giật khi cài extension VDM: nút "Tải video này" lặp vô tận mỗi khi tự ẩn đi.
- Sửa lỗi "Tệp kê khai bị thiếu" khi cài extension: thư mục chromium không còn thư mục con dễ chọn nhầm.

## 1.3.1
- Riêng tư hơn: cookie đăng nhập dùng để tải được xóa khỏi máy ngay khi file tải xong.
- VDM giờ là phần mềm mã nguồn mở (giấy phép MIT): ai cũng xem được VDM làm gì trên máy mình.

## 1.3.0
- Cập nhật bằng một nút: có bản mới thì VDM báo, bấm "Cập nhật ngay" là VDM tự tải, tự cài và mở lại.
- Extension trong trình duyệt tự nạp bản mới sau khi VDM cập nhật, không phải vào trang tiện ích nữa.

## 1.2.5
- Nhớ thư mục đã chọn cho từng loại file: video, nhạc, file nén… lần sau tự lưu vào đó.
- Tải video trong bảng tin Facebook, TikTok, Instagram, X: nút "Tải video này" tìm đúng bài đăng.
