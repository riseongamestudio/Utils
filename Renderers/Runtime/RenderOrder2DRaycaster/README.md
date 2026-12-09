# RenderOrder2DRaycaster

[← RiseOn.Utils.Renderers](../../README.md)

Raycaster cho EventSystem, dùng thay `Physics2DRaycaster`. Khi nhiều Collider2D
chồng lên nhau dưới con trỏ, object được **vẽ trên cùng** nhận sự kiện trước,
thay vì thứ tự mà `Physics2DRaycaster` trả về.

## Cách dùng

1. Scene có `EventSystem`; object cần nhận click có `Collider2D` và script cài
   `IPointerClickHandler`, `IPointerDownHandler`...
2. Thêm `RenderOrder2DRaycaster` vào Camera.
3. Gỡ `Physics2DRaycaster` trên Camera đó nếu có, không thì mỗi hit bị trả hai
   lần.

Trigger có được tính hay không theo `Physics2D.queriesHitTriggers`, theo truy vấn ray của Physics2D. Dev dùng Camera perspective hoặc orthographic đều được;
chỉ layer thuộc cả Event Mask và Camera Culling Mask mới nhận hit.

## Thứ tự so sánh

Hai object được so theo đúng cách Unity quyết định cái nào vẽ sau:

1. Chuỗi `SortingGroup` từ gốc xuống (tôn trọng *Sort At Root*), so ở cấp đầu
   tiên khác nhau.
2. Sorting layer, rồi *Order in Layer*, rồi vị trí z.
3. Hòa hết: object con nhận trước object chứa nó; object có
   `SpriteRenderer` nhận trước object không có.
4. Vẫn hòa: Unity không định nghĩa thứ tự vẽ cho trường hợp này, nên hàm trả 0.
   Đặt *Order in Layer* khác nhau để phân định.

Hàm so sánh dùng lại được cho việc khác:

```csharp
// âm nếu a vẽ sau b (a nằm trên)
int order = RenderOrder2DRaycaster.Compare(a.transform, b.transform);
```

## Dùng cùng UI hoặc raycaster khác

Dev dùng UI Screen Space Camera hoặc World Space đặt Canvas có `GraphicRaycaster`
ở hierarchy riêng với Camera chứa `RenderOrder2DRaycaster`, rồi gán Camera đó vào
`Canvas.worldCamera`. Các raycaster vẫn dùng chung camera. Với camera priority và
sorting layer/order bằng nhau, hit UI gần hơn được xét trước collider phía sau;
thứ tự các collider vẫn theo renderer và SortingGroup.

Dev nhận lỗi `require separate hierarchy roots` khi một raycaster đang hoạt động
chia sẻ root với `RenderOrder2DRaycaster`. Đưa Canvas ra ngoài hierarchy Camera
(ví dụ đặt cả hai làm object gốc của scene) và giữ camera đã gán. Nếu một object
cha chung có raycaster, đưa Canvas ra ngoài cả nhánh cha đó. Với raycaster khác,
tách hierarchy tương tự; gỡ raycaster nếu nó trùng nhiệm vụ với raycaster này.
Dev cần sửa cấu hình trước khi nhận sự kiện: truy vấn gặp xung đột sẽ báo lỗi
trước khi thêm hit collider. Kiểm tra cũng áp dụng khi bật hoặc đổi cha raycaster
trong lúc chạy.

## Subclass sắp lại hit

Dev override `Raycast` và sắp lại các hit sau `base.Raycast` phải cập nhật
`RaycastResult.depth` (giảm dần theo thứ tự ưu tiên mới) và `index` cho đoạn hit
của raycaster này. Chỉ đổi vị trí trong `resultAppendList` hoặc chỉ ghi lại
`index` chưa đủ: EventSystem so sorting layer, sorting order, `depth` khi cùng
root raycaster, rồi `distance` và cuối cùng mới tới `index`.

Khi chuyển một hit sang vị trí khác để thay thứ tự ưu tiên, dev mang theo bộ
`sortingLayer`, `sortingOrder`, `distance` của **vị trí đích** cùng `depth` và
`index` mới; giữ thông tin object, điểm/normal va chạm của hit được chuyển.
Nếu giữ sorting layer/order của object cũ, các khóa đó vẫn có thể thắng `depth`
và đảo lại thứ tự vừa sắp. Base ghi `depth = hitCount - i`, `distance` là
khoảng cách va chạm thật; subclass chỉ thay các khóa ưu tiên khi chủ đích
ghi đè thứ tự tương tác, không diễn giải lại chúng thành khoảng cách vật lý.
