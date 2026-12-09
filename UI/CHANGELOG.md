# Lịch sử thay đổi

Mọi thay đổi đáng kể của `com.riseon.utils.ui` được ghi ở đây. Định dạng theo
[Keep a Changelog](https://keepachangelog.com/vi/1.1.0/), đánh số theo
[Semantic Versioning](https://semver.org/lang/vi/).

## [Unreleased]

## [2.1.2] - 2026-12-09

- Dev cài Utils tối thiểu 5.1.3 cho các extension dùng trong module.

## [2.1.1] - 2026-12-07

### Phụ thuộc

- Dev cài Utils 5.1.1 từ registry để dùng cùng bản tích hợp đã được compile và kiểm trong đợt này.

## [2.1.0] - 2026-12-05

### Thêm

- Dev cần icon uGUI dùng `IconGraphic` với `IconShape`, `color` và `DiskColor`;
  shader đọc path của Core, khử răng cưa theo pixel và hỗ trợ Mask/RectMask2D.
- Dev cài Core **4.2.0** từ registry để dùng bộ icon chung; UI thêm API tương thích
  nên dùng minor **2.1.0**.

### Kiểm

- Người bảo trì chạy test PlayMode có graphics để đối chiếu alpha tại giao điểm
  và giữa nhánh icon UI Toolkit/uGUI trên nền sáng/tối.

## [2.0.0] - 2026-12-04

### Thêm

- Dev đặt `SafeArea` trên container nội dung kéo giãn để tránh safe area theo từng
  cạnh, Reference Orientation và Alignment tương ứng component uGUI 2.6. Poll
  `UnityEngine.Device.Screen` mỗi frame nhận cả xoay 180° và đổi kích thước;
  anchors theo tỉ lệ dùng được với các chế độ CanvasScaler.
- SafeArea con tiêu thụ inset đã được cha áp, kể cả Alignment; các cạnh còn lại
  tính theo phần màn hình của cha. Có test EditMode/PlayMode giả lập thiết bị,
  lifecycle, nesting, driver, serialization và CanvasScaler.
- README ghi rõ component tạm cho Unity 6000.3 và cách thay bằng
  `UnityEngine.UI.SafeArea` khi lên Unity 6.7, gồm lưu ý prefab override và nesting.

### Sửa

- SafeArea giữ cạnh đã tắt theo biên panel cha khi panel trượt, kể cả khi Edges và
  Alignment đều bằng 0. Chỉ các cạnh hiệu dụng chưa được cha tiêu thụ mới quy đổi
  từ màn hình sang rect cha; cạnh do Alignment phản chiếu vẫn được áp dụng.
- Test EditMode/PlayMode kiểm panel trượt hai chiều ngang/dọc, Top và không chọn
  cạnh, Alignment, bridge chuyển động và Unity tìm custom editor của RaycastBlocker.

### Đổi

- `RaycastBlockerEditor` là chi tiết nội bộ (`internal`). Đây là thay đổi API nên
  version nâng major; Unity vẫn tự chọn Inspector cho `RaycastBlocker`. Dev có
  editor riêng cần kế thừa `UnityEditor.UI.GraphicEditor` và đăng ký CustomEditor
  cho component của mình, thay vì tham chiếu hoặc kế thừa editor nội bộ của pack.

- Phụ thuộc `com.riseon.utils` lên 4.0.2, bản Utils 4 mới nhất trên registry RiseOn
  tại ngày 2026-12-04. Dev dùng project cài local/git cần cho phép resolve Utils 4;
  các pack khác đang dùng Utils cũng cần tương thích API Utils 4.

## [1.1.0] - 2026-12-03

### Đồng bộ chung

- Người bảo trì dùng launcher, checklist và workflow lint/release cùng revision UPM có kiểm SHA/digest. Dev chạy `python tools/riseon.py check` theo CONTRIBUTING; repo nguồn giữ tooling ngoài archive package.

- Người dùng tra repository nguồn từ metadata package và cài đúng version của manifest trong ví dụ README. Người bảo trì kiểm bytes C# trong worktree, Git blob và archive trước khi phát hành; version giữ nguyên tới bước phát hành.

### Bảo trì

- Người bảo trì xuất tarball từ thư mục con vẫn giữ định dạng source nhờ attributes của từng package; link tài liệu giữa các package dùng URL độc lập.

- Người bảo trì nhận metadata repository đúng thư mục và source C# có BOM, CRLF, không newline cuối; tài liệu cài đặt dùng phiên bản trong manifest.

### Thêm

- Dev kế thừa RebuildLayoutFixer có thể override Update; gọi base.Update để giữ thao tác sửa layout.

### Đổi

- Helper chờ layout ở frame sau nằm trong Start; tài liệu con giữ hướng dẫn chọn thời điểm rebuild.

## [1.0.6] - 2026-11-20

### Đổi

- Cần Unity 6000.3, bản đang dùng để phát triển: `package.json` ghi `unity`, nên Package
  Manager không cài pack vào project Unity cũ hơn.
- Phụ thuộc RiseOn lên bản phát hành cùng đợt: `com.riseon.utils` 1.0.18.

## [1.0.5] - 2026-10-21

### Đổi

- Inspector của `RaycastBlocker` bỏ luôn ô Script, chỉ còn *Raycast Target* và *Raycast Padding*.

## [1.0.4] - 2026-10-21

### Sửa

- `RaycastBlocker` bắt buộc có `CanvasRenderer`. UGUI 2.0 chỉ thêm component này lúc Graphic cần tới,
  nên blocker đang tắt nằm trong prefab không có nó, và Prefab Mode không coi prefab đó là UI.

### Thêm

- Inspector của `RaycastBlocker` chỉ hiện *Raycast Target* và *Raycast Padding*, bỏ Color và Material
  vì blocker không vẽ gì. Nằm trong assembly mới `RiseOn.Utils.UI.Editor`.

## [1.0.3] - 2026-10-14

### Thêm

- `RaycastBlocker`: vùng trong suốt nhận raycast nhưng không vẽ gì, để chặn cú bấm xuống các phần tử phía sau.

### Đổi

- Tên hiển thị trong Package Manager thành `RiseOn Utils UI`.

## [1.0.2] - 2026-09-25

### Sửa

- Pack tự dùng Odin nên có assembly `RiseOn.Utils.UI.Requirements` của riêng nó: thiếu Odin Inspector,
  hoặc thiếu define `ODIN_INSPECTOR` ở nền tảng đang chọn, thì báo một lỗi nói rõ pack này cần Odin.

## [1.0.1] - 2026-09-25

### Sửa

- Các assembly dùng Odin có thêm `defineConstraints: ODIN_INSPECTOR`: thiếu Odin thì chúng
  được bỏ qua, và lỗi giải thích nằm ở `RiseOn.Utils.Requirements`.
- Phụ thuộc tối thiểu `com.riseon.utils` 1.0.1.

## [1.0.0] - 2026-09-23

### Thêm

- `AspectRatioFitterElement`: layout element giữ tỉ lệ khung trong layout group.
- `RebuildLayoutFixer`: ép layout dựng lại khi được bật.
- `ImageUtils` (`SetColorR/G/B/A`, `SetColor(index, value)`).
- Phụ thuộc UniTask (`com.cysharp.unitask` 2.5.11), dùng để chờ frame trong
  `AspectRatioFitterElement`.
