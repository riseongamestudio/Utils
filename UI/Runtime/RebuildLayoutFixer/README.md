# RebuildLayoutFixer

[← RiseOn.Utils.UI](../../README.md)

Dev đặt component ở RectTransform gốc của cụm layout lồng nhau khi kích thước frame
đầu chưa ổn định. Với layout đổi nhiều frame, dev nên sửa thứ tự cập nhật hoặc gọi
rebuild ở thời điểm dữ liệu đã sẵn sàng, thay vì bật component liên tục.

Dev kế thừa component và ghi đè `Update` phải gọi `base.Update()` để giữ thao tác sửa layout.