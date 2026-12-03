# Lịch sử thay đổi

Mọi thay đổi đáng kể của `com.riseon.utils.network` được ghi ở đây. Định dạng
theo [Keep a Changelog](https://keepachangelog.com/vi/1.1.0/), đánh số theo
[Semantic Versioning](https://semver.org/lang/vi/).

## [Unreleased]

## [2.0.3] - 2026-12-03

### Bảo trì

- Người bảo trì dùng local const `TransmitTimestampOffset` theo PascalCase; giá trị, giao thức NTP và API giữ nguyên.

## [2.0.2] - 2026-12-03

### Đồng bộ chung

- Người bảo trì dùng launcher, checklist và workflow lint/release cùng revision UPM có kiểm SHA/digest. Dev chạy `python tools/riseon.py check` theo CONTRIBUTING; repo nguồn giữ tooling ngoài archive package.

- Người dùng tra repository nguồn từ metadata package và cài đúng version của manifest trong ví dụ README. Người bảo trì kiểm bytes C# trong worktree, Git blob và archive trước khi phát hành; version giữ nguyên tới bước phát hành.

### Bảo trì

- Người bảo trì xuất tarball từ thư mục con vẫn giữ định dạng source nhờ attributes của từng package; link tài liệu giữa các package dùng URL độc lập.

- Người bảo trì nhận metadata repository đúng thư mục và source C# có BOM, CRLF, không newline cuối; tài liệu cài đặt dùng phiên bản trong manifest.

### Sửa

- Caller hủy NetworkTime trong DNS/socket sẽ nhận OperationCanceledException; socket đang chờ được đóng.
- Caller chỉ nhận giờ NTP từ stratum 1–15; lỗi attempt giữ nguyên stratum bị từ chối.
- Caller được hướng dẫn đúng exception khi timeout Connectivity không hợp lệ.

## [2.0.1] - 2026-11-20

### Đổi

- Cần Unity 6000.3, bản đang dùng để phát triển: `package.json` ghi `unity`, nên Package
  Manager không cài pack vào project Unity cũ hơn.

## [2.0.0] - 2026-11-20

### Đổi

- Cần Odin Inspector như mọi pack RiseOn: mọi assembly chỉ compile khi có
  `ODIN_INSPECTOR`, thiếu Odin thì project báo một lỗi từ
  `RiseOn.Utils.Network.Requirements`. Pack không dùng Odin; luật chung để mọi
  pack cài đặt như nhau.

## [1.0.2] - 2026-10-14

### Đổi

- Tên hiển thị trong Package Manager thành `RiseOn Utils Network`, để khỏi lẫn với package khác cũng tên `Utils`.

## [1.0.1] - 2026-09-23

### Thêm

- Hỗ trợ WebGL cho `NetworkTime.NowAsync` và `Connectivity.HasNetworkAsync`: đi qua
  `UnityWebRequest` tới các endpoint cho phép trình duyệt đọc (`cdn-cgi/trace` của
  Cloudflare, `timeapi.io`). Phụ thuộc thêm module `com.unity.modules.unitywebrequest`.

### Đổi

- Đổi tên `Connectivity.HasNetwork` thành `IsNetworkReachable`, `HasInternetAsync`
  thành `HasNetworkAsync`.
- Kiểm nền tảng lúc chạy thay cho `#if UNITY_WEBGL`, để Editor biên dịch mọi nhánh.

## [1.0.0] - 2026-09-23

### Thêm

- `NetworkTime.NowAsync`: giờ UTC từ NTP, dự phòng bằng header `Date` của HTTPS.
  Thay cho `SerMoment.NowNetwork` của `com.riseon.serializables`, thêm phần mili
  giây, qua được mốc tràn năm 2036 của NTP, hủy được bằng `CancellationToken`, và
  request HTTP quá hạn bị hủy luôn thay vì chạy ngầm tiếp.
- `Connectivity.HasNetwork`: máy có kết nối mạng nào không, không gửi request.
- `Connectivity.HasInternetAsync`: có vào được internet thật không, nhận ra cả
  wifi bắt đăng nhập.