# Changelog

Nhật ký dành cho người cài và nâng cấp, theo Keep a Changelog.

## [Unreleased]

## [1.0.5] - 2026-12-11

- The pause-handler generator no longer inserts a linker assembly attribute, so multiple RiseOn generators can run in one assembly without duplicates.
- Consumers do not need to declare `AlwaysLinkAssembly`; remove any temporary consumer declaration after upgrading to this version.
- Pause generator and analyzer contracts now use Roslyn symbol identity for seams, framework types, and required members instead of rendered type names.

## [1.0.3] - 2026-12-09

- Dev cài Utils tối thiểu 5.1.3 cho các extension dùng trong module.

## [1.0.2] - 2026-12-06

### Sửa

- Dev cài cùng Audio dùng AudioPauseHandler có sẵn và mẫu handle, không thêm handler thứ hai gây PAUSE002; dev chỉ dùng Utils.Pause mới viết adapter audio riêng.
- Reviewer chạy test PlayMode mặc định với state cô lập, kể cả khi project cài Audio và đã đăng ký adapter audio.
- Người cài dùng Utils 5.1.1 đã được kiểm cùng package; API pause và PAUSE004 giữ nguyên.

## [1.0.1] - 2026-12-05

### Sửa

- Người bảo trì chạy fixture ScriptReload kiểm cả đường output tùy biến và mặc định bằng getter không dùng `#else`; tên file và các kiểm tra khôi phục gameplay/audio giữ nguyên.

## [1.0.0] - 2026-12-04

### Thêm

- Cung cấp hai seam pause độc lập cho gameplay và âm thanh; Pause hoạt động mọi nền tảng, EditorPause chỉ có hiệu lực trong Editor.
- Giữ yêu cầu bằng IDisposable, khôi phục sau handle cuối và vô hiệu hóa handle của phiên Play cũ, kể cả khi tắt domain reload.
- Đăng ký một hiện thực mỗi seam bằng source generator; chặn hiện thực không hợp lệ hoặc trùng trước Play/build, cảnh báo ghi trực tiếp timeScale/listener.
- Cung cấp trang Project Settings > RiseOn > Pause để xem hiện thực và thử pause trong Play.


### Sửa

- Dev sửa script trong Play được khôi phục trạng thái gameplay/audio trước assembly reload và dùng lại đăng ký handler sinh sẵn sau reload; owner cần pause tiếp lấy handle mới.
- Dev bắt lỗi OnResume có thể lấy yêu cầu mới an toàn: Dispose lại handle đã tiêu thụ không thả yêu cầu mới. Lỗi kiểm trạng thái trước release vẫn cho phép sửa rồi thử Dispose lại.
- Dev duyệt repo tìm thấy Pause cùng dependency và tag riêng trong README gốc.
