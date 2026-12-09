# Lịch sử thay đổi

Mọi thay đổi đáng kể của `com.riseon.utils.renderers` được ghi ở đây. Định dạng
theo [Keep a Changelog](https://keepachangelog.com/vi/1.1.0/), đánh số theo
[Semantic Versioning](https://semver.org/lang/vi/).

## [Unreleased]

## [1.1.3] - 2026-12-09

- Dev cài Utils tối thiểu 5.1.3 cho các extension dùng trong module. Dev kế thừa RenderOrder2DRaycaster đọc quy tắc cập nhật depth/index và bộ khóa ưu tiên khi sắp lại hit.

## [1.1.2] - 2026-12-07

### Phụ thuộc

- Dev cài Utils 5.1.1 từ registry để dùng cùng bản tích hợp đã được compile và kiểm trong đợt này.

## [1.1.1] - 2026-12-03

### Sửa

- Dev dùng RenderOrder2DRaycaster cùng UI Screen Space Camera hoặc World Space nhận khoảng cách hit thật và sorting layer/order của SortingGroup gốc đang có hiệu lực; Với các raycaster có root hierarchy riêng, UI gần hơn thắng collider phía sau khi camera priority và sorting metadata bằng nhau; depth giữ thứ tự collider/SortingGroup. Dev có Canvas hoặc raycaster khác chung root hierarchy sẽ nhận lỗi trước khi thêm hit collider: chuyển Canvas/raycaster đó ra ngoài hierarchy chung và giữ nguyên camera được gán.

## [1.1.0] - 2026-12-03

### Đồng bộ chung

- Người bảo trì dùng launcher, checklist và workflow lint/release cùng revision UPM có kiểm SHA/digest. Dev chạy `python tools/riseon.py check` theo CONTRIBUTING; repo nguồn giữ tooling ngoài archive package.

- Người dùng tra repository nguồn từ metadata package và cài đúng version của manifest trong ví dụ README. Người bảo trì kiểm bytes C# trong worktree, Git blob và archive trước khi phát hành; version giữ nguyên tới bước phát hành.

### Bảo trì

- Người bảo trì đọc helper chỉ có một owner ngay cuối hàm đó trong raycaster, RendererExt, RendererAnchorer và SpriteRendererExt; static local nhận context/dữ liệu qua tham số và giữ guard Editor khi compile Player.

- Người bảo trì xuất tarball từ thư mục con vẫn giữ định dạng source nhờ attributes của từng package; link tài liệu giữa các package dùng URL độc lập.

- Người bảo trì nhận metadata repository đúng thư mục và source C# có BOM, CRLF, không newline cuối; tài liệu cài đặt dùng phiên bản trong manifest.

### Thêm

- Dev kế thừa RendererExt/RendererAnchorer có hook protected virtual cho lifecycle; override phải gọi base.

### Sửa

- Dev override LateUpdate/OnDisable của RendererExt có cùng hook trong Editor và Player; phần xử lý Editor chỉ chạy trong Editor.

- SpriteMaskExt lật renderer con và chỉ chuyển scale người dùng lên cha một lần.
- SpriteRendererAnchorer dùng bounds đã phản ánh flip, giữ neo đúng với pivot lệch tâm.
- RendererExt trả các bit hideFlags do nó thêm khi đổi renderer, disable hoặc bị gỡ.
- Raycaster dùng ray cho Camera perspective/orthographic và giao Event Mask với Camera Culling Mask.
- Package khai dependency trực tiếp uGUI và physics2d; project cài riêng nhận đủ assembly.

## [1.0.5] - 2026-11-20

### Đổi

- Cần Unity 6000.3, bản đang dùng để phát triển: `package.json` ghi `unity`, nên Package
  Manager không cài pack vào project Unity cũ hơn.
- Phụ thuộc RiseOn lên bản phát hành cùng đợt: `com.riseon.utils` 1.0.18.

## [1.0.4] - 2026-11-20

### Đổi

- Inspector của `RendererExt`: field của nó là mục *Renderer* như trang settings RiseOn; báo thiếu
  renderer con và renderer không phải con trực tiếp bằng `HelpBoxUtils`, nút sửa nằm trong hộp.
  Cần `com.riseon.utils` 1.0.15.

## [1.0.3] - 2026-10-14

### Đổi

- Tên hiển thị trong Package Manager thành `RiseOn Utils Renderers`, để khỏi lẫn với package khác cũng tên `Utils`.

## [1.0.2] - 2026-09-25

### Sửa

- Pack tự dùng Odin nên có assembly `RiseOn.Utils.Renderers.Requirements` của riêng nó: thiếu Odin Inspector,
  hoặc thiếu define `ODIN_INSPECTOR` ở nền tảng đang chọn, thì báo một lỗi nói rõ pack này cần Odin.

## [1.0.1] - 2026-09-25

### Sửa

- Các assembly dùng Odin có thêm `defineConstraints: ODIN_INSPECTOR`: thiếu Odin thì chúng
  được bỏ qua, và lỗi giải thích nằm ở `RiseOn.Utils.Requirements`.
- Phụ thuộc tối thiểu `com.riseon.utils` 1.0.1.

## [1.0.0] - 2026-09-23

### Thêm

- `SpriteRendererAnchorer`, `SpriteMaskAnchorer`: bám điểm neo trên khung renderer khác.
- `SpriteRendererExt`, `SpriteMaskExt`: pivot ghi đè, chỉnh renderer con từ object cha.
- `RenderOrder2DRaycaster`: raycaster 2D cho EventSystem theo thứ tự vẽ.
- `SpriteRendererUtils` (`SetColorR/G/B/A`, `SetColor(index, value)`).