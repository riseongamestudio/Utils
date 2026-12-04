# Kiểm SafeArea

Người bảo trì cài Odin, Unity Test Framework 1.6 và thêm
`"testables": ["com.riseon.utils.ui"]` vào manifest project thử. Bật
`ODIN_INSPECTOR` cho nền tảng đang kiểm. Chạy Test Runner ở EditMode và PlayMode,
lọc `RiseOn.Utils.UI.Tests`, hoặc dùng Unity batchmode:

```text
Unity.exe -batchmode -nographics -projectPath <project-copy> -runTests -testPlatform EditMode -testFilter RiseOn.Utils.UI.Tests -testResults <edit.xml> -logFile <edit.log>
Unity.exe -batchmode -nographics -projectPath <project-copy> -runTests -testPlatform PlayMode -testFilter RiseOn.Utils.UI.Tests -testResults <play.xml> -logFile <play.log>
```

Test mô phỏng notch, Dynamic Island và punch-hole bằng rect tổng hợp, cả dọc/ngang,
mọi tổ hợp cạnh, remap hướng, xoay 180° cùng kích thước, đổi kích thước và safe rect,
Alignment, Undo/serialize, nhường driver, bật/tắt, đổi cha và chuỗi cha-con.
Test kiểm cả cạnh đã tắt khi panel cha trượt ngang/dọc, Alignment phản chiếu,
inset đã được cha tiêu thụ qua bridge chuyển động và Unity tìm custom editor nội bộ.
PlayMode kiểm polling qua frame, bounds Canvas Camera và các chế độ CanvasScaler
(cả Match Width Or Height, Expand, Shrink). Không dùng reflection để giả lập Screen.

Thiết bị thật, Device Simulator UI và camera viewport một phần không được chứng
nhận bởi các test này. Khi nâng uGUI, xem hướng dẫn migration trong README SafeArea.
