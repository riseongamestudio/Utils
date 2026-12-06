# RiseOn Utils Pause

Dev tích hợp pause gameplay và âm thanh đọc trang này. Hai seam `IGameplayPauseHandler` và `IAudioPauseHandler` giữ yêu cầu độc lập bằng `IDisposable`; generator đăng ký một hiện thực cho mỗi seam trước khi nạp scene.

## Mục lục

- [Yêu cầu](#yêu-cầu)
- [Cài đặt](#cài-đặt)
- [Tổng quan](#tổng-quan)
- [Hướng dẫn nhanh](#hướng-dẫn-nhanh)
- [Thành phần](#thành-phần)
- [Lịch sử thay đổi](#lịch-sử-thay-đổi)
- [Giấy phép](#giấy-phép)

## Yêu cầu

| Phụ thuộc | Phiên bản | Cách có | Dùng cho |
|---|---|---|---|
| Unity | 6000.3+ | Unity Hub | API tĩnh của interface và vòng đời player |
| Odin Inspector | Theo license dự án | Asset Store, cài tay | Gate assembly RiseOn và controls Editor |
| com.riseon.utils | 5.1.1 | Registry RiseOn, package.json | Controls Editor dùng chung |
| com.unity.modules.audio | 1.0.0 | Unity, package.json | Mặc định AudioListener.pause |

## Cài đặt

Dev dùng registry RiseOn thêm scope rộng vào `Packages/manifest.json`:

```json
{
  "scopedRegistries": [
    {
      "name": "RiseOn",
      "url": "https://upm.riseongamestudio.com",
      "scopes": ["com.riseon", "com.google.firebase", "appsflyer-unity-plugin"]
    }
  ]
}
```

Dev thêm dependency vào object `dependencies`:

<!-- riseon:self-install -->
```json
"com.riseon.utils.pause": "1.0.2"
```
<!-- /riseon:self-install -->

Dev cài từ Git dùng URL `https://github.com/riseongamestudio/Utils.git?path=/Pause`; dependency Utils vẫn cần registry trên. Dev làm local dùng `"com.riseon.utils.pause": "file:D:/Unity/Projects/Utils/Pause"` và `"com.riseon.utils": "file:D:/Unity/Projects/Utils/Core"`.

## Tổng quan

Dev dùng `Pause()` trên mọi nền tảng. `EditorPause()` dùng cùng lifetime trong Editor, trả handle rỗng ngoài Editor; caller gọi trực tiếp mà không cần kiểm nền tảng. Handle đầu pause, handle cuối resume; Dispose lặp hoặc thuộc phiên Play cũ không tác động phiên hiện tại. Chỉ gọi API và Dispose trên main thread của Unity.

Dev chưa cung cấp hiện thực nhận mặc định: gameplay lưu `Time.timeScale`, đặt `0`, rồi khôi phục; audio lưu `AudioListener.pause`, đặt `true`, rồi khôi phục. Hai seam không tự pause lẫn nhau. Việc ghi trực tiếp làm sai trạng thái mặc định được báo lỗi khi lấy/thả handle; `PAUSE004` cảnh báo chỗ ghi trong code caller. Dev có slow motion chủ động có thể dùng `#pragma warning disable PAUSE004` cục bộ kèm lý do.

## Hướng dẫn nhanh

Dev giữ handle theo lifetime của owner:

```csharp
using RiseOn.Utils.Pause;

using (IGameplayPauseHandler.Pause())
using (IAudioPauseHandler.Pause()) {
    // Keep this scope alive while its owner needs both seams paused.
}
```

Dev mô phỏng gián đoạn chỉ trong Editor dùng `EditorPause()` của cả hai seam và giữ hai handle cho tới khi gián đoạn kết thúc. Dev cần dừng gameplay theo cách riêng cung cấp một lớp top-level, không generic, không abstract và có constructor không tham số public/internal:

```csharp
using RiseOn.Utils.Pause;

internal sealed class GameplayPauseManager : IGameplayPauseHandler {
    void IGameplayPauseHandler.OnPause() {
        // Freeze gameplay systems owned by this implementation.
    }

    void IGameplayPauseHandler.OnResume() {
        // Resume those systems after the last request.
    }
}
```

Dev cài `com.riseon.audio` dùng handler `RiseOn.Audio.AudioPauseHandler` đã có trong Audio, không viết thêm `IAudioPauseHandler` và không gọi RegisterGenerated. Dev dùng mẫu `IAudioPauseHandler.Pause()` ở trên cho cả Audio; generator đăng ký handler duy nhất nên mẫu không phát PAUSE002. Dev chỉ dùng Utils.Pause, không cài Audio, mới viết adapter audio dùng cùng mẫu với `IAudioPauseHandler`. Instance được tạo khi có yêu cầu đầu tiên, dùng lại trong phiên; constructor và callbacks không được gọi Pause/Dispose lồng vào chính seam đang chuyển trạng thái. Callback lỗi được truyền ra caller; handle đã thả vẫn được tiêu thụ nếu OnResume ném lỗi, còn lỗi kiểm trạng thái trước khi thả cho phép caller sửa trạng thái rồi Dispose lại. Owner khởi động muộn đọc `IsPaused` trước khi bắt đầu playback/gameplay; adapter tự giữ và khôi phục trạng thái hệ thống của mình.

Dev không gọi `RegisterGenerated`; generator sinh registration tại `AfterAssembliesLoaded`, trước caller nạp scene. Generator chặn dạng lớp không hỗ trợ và nhiều hiện thực trong compilation; Editor kiểm toàn project trước Play/build, kể cả các assembly không tham chiếu lẫn nhau. Mỗi hiện thực phải thuộc assembly runtime tham chiếu `RiseOn.Utils.Pause`. Không đặt hiện thực chỉ trong assembly Editor/test. Registration cố định trước caller đầu hoặc `BeforeSceneLoad`; hệ thống reset ở mỗi phiên, kể cả khi tắt domain reload. Khi Unity reload script giữa Play, pack resume các yêu cầu đang giữ trước reload, vô hiệu hóa handle cũ và đăng ký lại các factory sinh sẵn. Owner còn cần pause phải lấy handle mới sau reload; callback sau reload dùng đúng adapter của project.

Dev xem hiện thực đang được chọn tại **Project Settings > RiseOn > Pause** và thử từng seam trong Play. Đóng trang hoặc thoát Play sẽ thả các handle preview do trang giữ; trang không cần tạo asset cấu hình.

## Thành phần

| Thành phần | Người đọc và nội dung |
|---|---|
| [Gameplay](Runtime/IGameplayPauseHandler/README.md) | Dev tích hợp gameplay: mặc định, handle và adapter |
| [Audio](Runtime/IAudioPauseHandler/README.md) | Dev tích hợp audio: mặc định và quyền sở hữu playback |
| [Generator](Generator~/README.md) | Người bảo trì: build DLL, parity và diagnostic |
| [Tests](Tests/README.md) | Reviewer: kiểm lifetime EditMode/PlayMode |

## Lịch sử thay đổi

Người nâng cấp đọc [CHANGELOG](CHANGELOG.md).

## Giấy phép

Người phân phối đọc [MIT](LICENSE.md).