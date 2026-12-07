# Hỗ trợ test Editor

Người viết test của pack tham chiếu `RiseOn.Utils.TestSupport` trong asmdef Editor có gate `ODIN_INSPECTOR`. Assembly này nằm ngoài `Tests`, không tham chiếu NUnit và không tự được tham chiếu; consumer không cần bật `com.riseon.utils` trong `manifest.testables` để dùng helper.

Người viết test dùng `using var guard = new FileGuard(path1, path2);` trước khi tạo hoặc sửa các file dưới Assets. Helper tạo folder thiếu bằng AssetDatabase; lúc Dispose, helper khôi phục đúng bytes của file và `.meta`, hoặc xóa chúng nếu ban đầu chưa có. Helper xóa folder đã tạo theo thứ tự từ trong ra ngoài; folder đã có và file ngoài scope được giữ nguyên. Scope lồng nhau khôi phục trạng thái ở lúc từng scope bắt đầu. Helper không refresh/compile script; test quyết định lúc refresh sau khi Dispose.

| Tình huống | Kết quả cho người viết test |
|---|---|
| Path ngoài Assets hoặc null | Báo lỗi trước khi tạo folder |
| Folder có trên đĩa nhưng AssetDatabase chưa biết | Báo IOException để người viết test sửa fixture |
| Test body ném lỗi | `using` vẫn khôi phục file/meta |
| Không thể khôi phục bytes hoặc folder còn file ngoài scope | AggregateException ghi rõ lỗi; không xóa nội dung ngoài scope |

Người bảo trì chạy EditMode `RiseOn.Utils.Tests.FileGuardTests` để kiểm cleanup khi body lỗi, nested scope, GUID/meta và path validation. Các test catalog IAP, Analytics, RemoteConfig và rename Data/Achievement kiểm helper từ assembly consumer.
