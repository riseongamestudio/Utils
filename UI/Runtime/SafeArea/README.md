# SafeArea (tạm)

Dev UI dùng `RiseOn.Utils.UI.SafeArea` để giữ nội dung tránh notch, Dynamic Island,
punch-hole và thanh hệ thống theo hình chữ nhật safe area của Unity. Component này
là giải pháp **tạm cho Unity 6000.3**; khi project lên Unity 6.7, chuyển sang
`UnityEngine.UI.SafeArea` của uGUI 2.6. [README package](../../README.md).

## Đặt container

Đặt component trên RectTransform con của Canvas Screen Space, kéo giãn kín cha.
Giữ nền và lớp tối ở sibling tràn màn hình. Dùng Canvas Overlay hoặc Canvas Camera
phủ toàn bộ cửa sổ. Chuỗi cha không xoay hoặc lật trục; World Space và camera viewport
một phần không thuộc phạm vi hỗ trợ. Đừng đặt component ngay trên Canvas gốc hoặc
trên phần tử mà layout group/ContentSizeFitter khác đang điều khiển RectTransform.
SafeArea nhường quyền cho driver khác; nó lấy lại quyền khi driver đó được gỡ.
Cạnh đã tắt giữ biên cha khi panel trượt; chỉ cạnh đang áp safe area mới bám theo
biên màn hình. Với Widget chỉ chọn Top, nội dung giữ nguyên chiều rộng theo panel
trong transition ngang.

Chọn **Reference Orientation**, rồi bật các cạnh trong **Edges**. Các hướng được tác
giả đặt theo Reference Orientation và tự xoay theo màn hình. Chẳng hạn cạnh Top của
Portrait thành Left ở Landscape Left, Bottom ở Portrait Upside Down và Right ở
Landscape Right. Muốn luôn tránh cả bốn cạnh thì chọn tất cả.

`Edges` mặc định không chọn cạnh nào, `Alignment` không chọn trục nào,
`ReferenceOrientation` là Portrait, tương ứng giá trị khởi tạo trong source Unity.
Với thanh Widget, giữ nền tràn màn hình; gắn SafeArea lên container nội dung và
chỉ chọn Top (theo hướng tham chiếu của thiết kế).

**Alignment** phản chiếu inset lớn hơn sang cạnh đối diện để căn giữa. Trục cũng
xoay theo Reference Orientation. Component ghi anchor theo tỉ lệ và xóa offsets;
CanvasScaler có thể dùng Constant Pixel Size, Scale With Screen Size hoặc Constant
Physical Size. Không dùng offsets của chính container SafeArea để thêm khoảng cách
thiết kế; thêm một con bên trong để giữ padding đó.

## Container lồng nhau

Cạnh đã được SafeArea cha đang hoạt động tiêu thụ sẽ không áp lại ở con, kể cả cạnh
phản chiếu bởi Alignment. Có thể đặt RectTransform kéo giãn trung gian. Khi cha chỉ
chọn Top và con chọn cả bốn cạnh, con giữ Top của cha và áp phần safe area còn lại
cho các cạnh khác theo kích thước cha. Bật/tắt cạnh, component hoặc đổi cha được
cập nhật ở frame tiếp theo. Tắt component giải phóng quyền điều khiển, giữ rect
hiện tại như component Unity; muốn một bố cục không inset thì đặt `Edges = 0` và
`Alignment = 0` khi component còn bật.

Component đọc `UnityEngine.Device.Screen` mỗi frame nên Device Simulator có thể
cung cấp safe area. Nó nhận cả thay đổi safe rectangle, kích thước và hướng, gồm
xoay 180° giữ nguyên kích thước. Với Unknown/AutoRotation (ví dụ desktop), hướng
được xác định bằng tỉ lệ cửa sổ: ngang là Landscape Left, còn lại Portrait. Giá trị
Reference Orientation phải là một trong bốn hướng cố định.

## Chuyển sang Unity 6.7 / uGUI 2.6

Dev nâng Unity kiểm tra project có `UnityEngine.UI.SafeArea`, rồi:

1. Ghi lại Edges, Alignment, Reference Orientation trên prefab/scene và các prefab
   variant có override. Đổi kiểu tham chiếu trong script sang `UnityEngine.UI.SafeArea`
   (hoặc dùng alias khi cả hai namespace cùng được import).
2. Gỡ component RiseOn và thêm component Unity trên cùng container. Gán lại ba giá
   trị trên; các enum giữ cùng tên và giá trị bit. Field serialize của RiseOn dùng
   lowerCamelCase; Unity dùng `m_Edges`, `m_Alignment`, `m_ReferenceOrientation`.
   Không chỉ thay GUID của script trong YAML: không có migration serialize tự động.
3. Rà từng chuỗi SafeArea lồng nhau: Unity **không tiêu thụ inset của cha**. Gộp các
   container dùng cùng policy; nếu cần nhiều component, tắt từng cạnh ở con đã được
   cha áp, bao gồm cạnh do Alignment phản chiếu. Trường hợp chia cạnh giữa nhiều
   tầng cần kiểm lại bounds vì cách tính của Unity coi parent là toàn màn hình.
4. Kiểm lại layout dưới Device Simulator và thiết bị thật, cả hai chiều ngang và
   hai chiều dọc, CanvasScaler và scene/prefab override; xóa tham chiếu kiểu RiseOn
   SafeArea còn lại. Các tiện ích khác của Utils.UI vẫn dùng được.

Tham khảo [component Unity](https://docs.unity3d.com/Packages/com.unity.ugui@2.6/manual/script-SafeArea.html)
và [source Unity](https://github.com/Unity-Technologies/uGUI/blob/main/com.unity.ugui/Runtime/UGUI/UI/Core/SafeArea.cs).
Các test giả lập kiểm hình chữ nhật và lifecycle, không chứng nhận số inset của
từng model điện thoại hoặc thay thế thử trên thiết bị thật.
