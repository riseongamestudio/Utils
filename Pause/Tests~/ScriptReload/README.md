# Kiểm script reload trong Play

Dev bảo trì lifecycle chạy fixture này trong project thử riêng bằng Unity batchmode có timeout. Thư mục `Tests~` không được Unity tự import vào project dùng pack.

1. Cài Pause local, Utils và Odin vào project thử. Chép `PauseReloadChecks.cs` vào `Assets/Editor`.
2. Chạy `-batchmode -nographics -projectPath <project thử> -executeMethod PauseReloadChecks.Run -logFile <log mặc định>`. Không truyền `-quit`: probe thoát bằng exit code 0 khi mọi assertion đạt, 1 khi lỗi.
3. Tạo assembly runtime `PauseReloadFixture` tham chiếu `RiseOn.Utils.Pause`, bật autoReferenced, gate `ODIN_INSPECTOR` và `PAUSE_RELOAD_FIXTURE`; chép `ReloadManagers.cs` vào assembly đó. Thêm define `PAUSE_RELOAD_FIXTURE` vào project thử rồi chạy lại cùng entry point với log riêng.
4. Kiểm `r1-reload-default.txt` và `r1-reload-custom.txt` ở thư mục cha project: ba pha đều phải PASS, log Unity không có exception của Pause. Tắt define fixture khi chạy lại suite mặc định.

Fixture giữ handle cả hai seam qua yêu cầu reload thật trong Play. Trước khi domain biến mất, fixture kiểm cleanup khôi phục 0.4/false và Dispose handle cũ không thả request mới. Callback đầu sau reload kiểm factory tùy biến đã đăng ký, vẫn lazy, nhận đúng một cặp pause/resume và khôi phục trạng thái sau acquire/dispose mới. Probe dùng hai phiên riêng cho mặc định và tùy biến, không đăng ký handler bằng reflection.
