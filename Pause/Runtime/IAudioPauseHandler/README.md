# IAudioPauseHandler

Dev viết adapter đọc contract này cùng [README chính](../../README.md).

`Pause()` và `EditorPause()` dùng chung lifetime của seam trong Editor; ngoài Editor chỉ `Pause()` tác động trạng thái. Mỗi caller giữ và Dispose handle của chính mình. Giá trị `AudioListener.pause` được lưu ở yêu cầu đầu và khôi phục ở yêu cầu cuối khi dùng mặc định, kể cả khi giá trị ban đầu đã là paused.

Dev cài RiseOn Audio dùng handler do Audio cung cấp, không thêm hiện thực thứ hai; caller giữ `IAudioPauseHandler.Pause()` và Dispose khi kết thúc. Dev chỉ viết adapter khi không cài Audio.

Adapter thay hoàn toàn hành vi mặc định của seam; adapter tự giữ trạng thái hệ thống, không tự tạo thêm bộ đếm pause. `IsPaused` cho biết có yêu cầu sống, kể cả bên khởi động muộn. Adapter audio chịu trách nhiệm đóng băng playback/fade/delay; pack này chỉ quản lý lifetime và mặc định listener.

Dev triển khai tường minh `OnPause`/`OnResume`, giữ callback đồng bộ trên main thread, không lấy/thả handle trong transition. Reset phiên resume trạng thái còn giữ trước khi bỏ instance và vô hiệu hóa handle cũ. Ngoại lệ của constructor/callback được truyền ra; không chuyển sang mặc định để che lỗi.