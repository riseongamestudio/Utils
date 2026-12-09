# Lịch sử thay đổi

Mọi thay đổi đáng kể của `com.riseon.utils.litmotion` được ghi ở đây. Định dạng theo
[Keep a Changelog](https://keepachangelog.com/vi/1.1.0/), đánh số theo
[Semantic Versioning](https://semver.org/lang/vi/).

## [Unreleased]

### Sửa

- Dev chỉnh `EaseExt` trong Inspector thấy các hàng sau giữ đúng thụt lề khi trường Ease hoặc Curve thoát GUI sớm.

### Phụ thuộc

- Dev cài Utils tối thiểu `6.1.0` khi dùng module LitMotion.

## [2.0.2] - 2026-12-09

- Dev cài Utils tối thiểu 5.1.3 cho các extension dùng trong module.

## [2.0.1] - 2026-12-07

### Phụ thuộc

- Dev cài Utils 5.1.1 từ registry để dùng cùng bản tích hợp đã được compile và kiểm trong đợt này.

## [2.0.0] - 2026-12-03

### Thay đổi API và nâng cấp

- Dev nâng lên LitMotion major tiếp theo không tham chiếu EaseExtDrawer đã chuyển thành internal; khai báo field EaseExt để Odin tự chọn drawer. API EaseExt và dữ liệu serialize giữ nguyên.

## [1.1.1] - 2026-12-03

### Đồng bộ chung

- Người bảo trì dùng launcher, checklist và workflow lint/release cùng revision UPM có kiểm SHA/digest. Dev chạy `python tools/riseon.py check` theo CONTRIBUTING; repo nguồn giữ tooling ngoài archive package.

- Người dùng tra repository nguồn từ metadata package và cài đúng version của manifest trong ví dụ README. Người bảo trì kiểm bytes C# trong worktree, Git blob và archive trước khi phát hành; version giữ nguyên tới bước phát hành.

### Bảo trì

- Người bảo trì xuất tarball từ thư mục con vẫn giữ định dạng source nhờ attributes của từng package; link tài liệu giữa các package dùng URL độc lập.

- Người bảo trì nhận metadata repository đúng thư mục và source C# có BOM, CRLF, không newline cuối; tài liệu cài đặt dùng phiên bản trong manifest.

### Sửa

- Dev đọc IntelliSense nhận trọn câu mô tả curve của EaseExt; API và dữ liệu serialize giữ nguyên.

## [1.1.0] - 2026-12-01

### Thêm

- `new EaseExt(ease, curve)`: đặt curve dùng khi ease là `CustomAnimationCurve`, thay
  cho curve `EaseInOut` mà `new EaseExt(ease)` gán sẵn.

## [1.0.2] - 2026-11-26

### Đổi

- Phụ thuộc RiseOn lên bản phát hành cùng đợt: `com.riseon.utils` 2.0.0.

### Sửa

- Nhãn của ô `EaseExt` trong cửa sổ hẹp cắt bằng "…" trên một dòng, thay vì tràn khỏi
  dòng.

## [1.0.1] - 2026-11-20

### Đổi

- Cần Unity 6000.3, bản đang dùng để phát triển: `package.json` ghi `unity`, nên Package
  Manager không cài pack vào project Unity cũ hơn.
- Phụ thuộc RiseOn lên bản phát hành cùng đợt: `com.riseon.utils` 1.0.18.

## [1.0.0] - 2026-10-29

### Thêm

- `EaseExt`: một `Ease` của LitMotion, hoặc một `AnimationCurve` tự vẽ khi chọn
  `CustomAnimationCurve`. Inspector của Odin vẽ trên một dòng; ô curve chỉ hiện cùng hàng,
  chia đôi cột giá trị, khi chọn `CustomAnimationCurve`.