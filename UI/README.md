# RiseOn.Utils.UI

Tiện ích cho UGUI: container safe area, giữ tỉ lệ khung trong layout group, ép layout
lồng nhau dựng lại cho đúng, vùng chặn raycast và extension cho `Image`.

Package `com.riseon.utils.ui`, namespace `RiseOn.Utils.UI`. Xây trên
[RiseOn.Utils](https://github.com/riseongamestudio/Utils/blob/main/Core/README.md).

## Mục lục

- [Yêu cầu](#yêu-cầu)
- [Cài đặt](#cài-đặt)
- [Tổng quan](#tổng-quan)
- [Hướng dẫn nhanh](#hướng-dẫn-nhanh)
- [Thành phần](#thành-phần)
- [Lịch sử thay đổi](#lịch-sử-thay-đổi)
- [Giấy phép](#giấy-phép)

## Yêu cầu

| Phụ thuộc | Cách có | Dùng cho |
|---|---|---|
| Unity 6000.3 | | Bản đang dùng để phát triển |
| [Odin Inspector](https://odininspector.com) | Cài tay từ Asset Store | Attribute Inspector của các component |
| [`com.riseon.utils`](https://github.com/riseongamestudio/Utils/blob/main/Core/README.md) 4.0.2 | Tự cài theo `package.json`, từ registry RiseOn | Undo, extension và công cụ Inspector |
| `com.unity.ugui` 2.0.0 | Tự cài theo `package.json` | UGUI |
| [`com.cysharp.unitask`](https://github.com/Cysharp/UniTask) 2.5.11 | Tự cài theo `package.json`, từ OpenUPM | Chờ frame trong `AspectRatioFitterElement` |

"Tự cài" là Package Manager tự lấy theo version từ Unity Registry và các registry khai
trong manifest, cả khi cài pack bằng git URL. Project đã cài UniTask bằng git URL thì
bản đó được dùng luôn, không cần scope `com.cysharp`. Odin không có trên UPM nên phải
cài vào project trước. Thiếu Odin thì project báo một lỗi từ
`RiseOn.Utils.UI.Requirements`.

## Cài đặt

**Registry RiseOn** (khuyên dùng): thêm registry RiseOn với scope `com.riseon`, và
registry OpenUPM với scope `com.cysharp` vào `Packages/manifest.json`, rồi thêm package.
`com.riseon.utils` và UniTask được kéo về tự động:

<!-- riseon:self-install -->
```json
{
  "scopedRegistries": [
    {
      "name": "RiseOn",
      "url": "https://upm.riseongamestudio.com",
      "scopes": ["com.riseon"]
    },
    {
      "name": "OpenUPM",
      "url": "https://package.openupm.com",
      "scopes": ["com.cysharp"]
    }
  ],
  "dependencies": {
    "com.riseon.utils.ui": "2.0.0"
  }
}
```
<!-- /riseon:self-install -->

**Git URL**: phụ thuộc vẫn lấy theo version từ registry, nên manifest cần OpenUPM như ví
dụ trên; `com.riseon.utils` lấy từ registry RiseOn, hoặc cài bằng git URL trước. Rồi
*Package Manager → + → Add package from git URL*:

```
https://github.com/riseongamestudio/Utils.git?path=/UI
```

**Thư mục local**: `"com.riseon.utils.ui": "file:D:/path/to/Utils/UI"`.

## Tổng quan

Dev dùng các component UI cho layout lồng nhau, vùng chặn raycast không cần hình và tiện ích RectTransform.
`SafeArea` là component **tạm cho Unity 6000.3**. Khi project lên Unity 6.7,
dev chuyển sang `UnityEngine.UI.SafeArea` của uGUI 2.6 theo
[hướng dẫn migration](Runtime/SafeArea/README.md#chuyển-sang-unity-67--ugui-26).

## Hướng dẫn nhanh

**Nội dung tránh tai thỏ**: gắn `RiseOn.Utils.UI.SafeArea` lên container con kéo
giãn kín cha, chọn Reference Orientation và bật các cạnh trong Edges. Giữ nền và
lớp tối ở sibling tràn màn hình. Ví dụ thanh Widget chỉ bật Top cho nội dung;
nền vẫn phủ vùng notch. SafeArea cha tiêu thụ từng cạnh để con không áp hai lần;
CanvasScaler dùng được cả ba chế độ. [Cấu hình và giới hạn](Runtime/SafeArea/README.md).

**Giữ tỉ lệ khung trong layout group**: thêm `AspectRatioFitterElement` vào
phần tử con, đặt *Aspect Ratio*, bật *Control Child Size* cho trục bị điều khiển
ở layout group cha. Khác `AspectRatioFitter` có sẵn, nó không giằng co với
layout group.

**Layout lồng nhau sai kích thước khi vừa bật**: thêm `RebuildLayoutFixer` vào
RectTransform gốc của cụm layout; nó dựng lại layout một lần ở frame đầu rồi tự
tắt.

**Chặn cú bấm xuống phần tử phía sau**: thêm `RaycastBlocker` vào một RectTransform
phủ vùng cần chặn. Nó nhận raycast nhưng không vẽ gì.

**Đổi alpha của Image**:

```csharp
using RiseOn.Utils.UI;

icon.SetColorA(0.5f);
```

## Icon vector

Dev viết uGUI gắn `RiseOn.Utils.UI.IconGraphic` vào RectTransform, chọn `Shape`
và đặt `color` cho nét. Dev đặt `DiskColor` để thêm nền đĩa tròn; màu trong suốt
chỉ vẽ nét. Icon giữ hình tròn khi RectTransform rộng/cao khác nhau.

```csharp
var icon = gameObject.AddComponent<IconGraphic>();
icon.Shape = IconShape.Close;
icon.color = Color.white;
icon.DiskColor = Color.red;
icon.raycastTarget = false;
```

Dev dùng `using RiseOn.Utils; using RiseOn.Utils.UI;` cho ví dụ trên. Dev đặt icon
trong Button khi cần tương tác; pack không tạo EventSystem. Dev có sẵn Mask hoặc
RectMask2D tiếp tục dùng chúng. Icon tự cấp material/shader; mỗi component có
material riêng để đổi hình/màu nền độc lập, nên dev cân nhắc số lượng icon khi
tối ưu batching Canvas. Shader được đóng gói trong Resources để có trong build.

Dev viết UI Toolkit dùng `IconElement` từ Core
([hướng dẫn Core](https://github.com/riseongamestudio/Utils/blob/main/Core/README.md#icon-vector));
dev viết IMGUI dùng Section.Icon/IconButton có sẵn. Người bảo trì giữ định nghĩa
path ở Core, để hai renderer có cùng hình học. Dev local dùng dependency Core
`file:` trong checkout này; người phát hành đổi sang version Core chứa API icon.

## Thành phần

| Thành phần | Việc | Chi tiết |
|---|---|---|
| `IconGraphic` | Icon vector chung với Core, màu nét và đĩa tròn tùy chọn | [Icon vector](#icon-vector) |
| `SafeArea` (tạm) | Container theo safe area, từng cạnh, xoay hướng, căn giữa và tiêu thụ inset cha | [Runtime/SafeArea](Runtime/SafeArea/README.md) |
| `AspectRatioFitterElement` | Layout element giữ tỉ lệ khung | [Runtime/AspectRatioFitterElement](Runtime/AspectRatioFitterElement/README.md) |
| `RebuildLayoutFixer` | Ép layout dựng lại khi bật | [Runtime/RebuildLayoutFixer](Runtime/RebuildLayoutFixer/README.md) |
| `RaycastBlocker` | Vùng trong suốt chặn raycast | [Runtime/RaycastBlocker](Runtime/RaycastBlocker/README.md) |
| `ImageUtils` | Đổi một kênh màu của `Image` | [Runtime/Utils](Runtime/Utils/README.md) |

## Lịch sử thay đổi

Xem [CHANGELOG.md](CHANGELOG.md).

## Giấy phép

MIT, xem [LICENSE.md](LICENSE.md).
