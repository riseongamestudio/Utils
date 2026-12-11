# RiseOn.Utils

Bộ tiện ích nền cho game Unity: `Singleton`, `Bounds2D`, extension và lớp utils cho
những việc lặp đi lặp lại (vector, transform, collection, Undo, UnityEvent), các
attribute cho Odin và vài tool Editor.

Package `com.riseon.utils`, namespace `RiseOn.Utils`.

## Mục lục

- [Yêu cầu](#yêu-cầu)
- [Cài đặt](#cài-đặt)
- [Tổng quan](#tổng-quan)
- [Hướng dẫn nhanh](#hướng-dẫn-nhanh)
  - [Singleton](#singleton)
  - [Icon vector](#icon-vector)
  - [Utils](#utils)
  - [Sửa dữ liệu trong Editor](#sửa-dữ-liệu-trong-editor)
  - [Tool Editor](#tool-editor)
- [Thành phần](#thành-phần)
- [Theme control UI Toolkit](#theme-control-ui-toolkit)
- [Lịch sử thay đổi](#lịch-sử-thay-đổi)
- [Giấy phép](#giấy-phép)

## Yêu cầu

| Phụ thuộc | Cách có | Dùng cho |
|---|---|---|
| Unity 6000.3 | | Bản đang dùng để phát triển |
| [Odin Inspector](https://odininspector.com) | Cài tay từ Asset Store | Attribute Inspector ở nhiều lớp, `EnumLabel`, `ForwardAttributesTo`, drawer và tool Editor |
| `com.unity.modules.uielements` 1.0.0 (UI Toolkit) | Tự cài theo `package.json`, có sẵn trong Unity | Cửa sổ tìm kiếm |
| `com.unity.modules.physics2d` 1.0.0 | Tự cài theo `package.json` | Tiện ích collider 2D |
| `com.unity.modules.audio` 1.0.0 | Tự cài theo `package.json` | Dừng âm thanh khi pause trong Editor |

Odin không có trên UPM nên phải cài vào project trước. Thiếu Odin thì project báo một
lỗi từ `RiseOn.Utils.Requirements`.

## Cài đặt

**Registry RiseOn**: thêm registry RiseOn với scope `com.riseon` vào
`Packages/manifest.json`, rồi thêm package:

<!-- riseon:self-install -->
```json
{
  "scopedRegistries": [
    {
      "name": "RiseOn",
      "url": "https://upm.riseongamestudio.com",
      "scopes": ["com.riseon"]
    }
  ],
  "dependencies": {
    "com.riseon.utils": "6.1.2"
  }
}
```
<!-- /riseon:self-install -->

**Git URL**: *Package Manager → + → Add package from git URL*:

```
https://github.com/riseongamestudio/Utils.git?path=/Core
```

**Thư mục local**: `"com.riseon.utils": "file:D:/path/to/Utils/Core"`.

## Tổng quan

Package gồm hai assembly:

| Assembly | Nội dung |
|---|---|
| `RiseOn.Utils` | `Singleton`, `Bounds2D`, attribute, extension, utils. Chạy cả trong game lẫn Editor |
| `RiseOn.Utils.Editor` | Drawer cho attribute, tool Editor, cửa sổ tìm kiếm. Chỉ có trong Editor |

Nhiều hàm phục vụ việc sửa dữ liệu trong Editor (Undo, dirty, persistent
listener, vẽ gizmo) được đặt ở assembly runtime để gọi thẳng được từ component,
nút Odin hay `OnDrawGizmos` mà không cần `#if UNITY_EDITOR`. Trong bản build,
chúng hoặc bị xóa khỏi lời gọi, hoặc không làm gì.

Hai package cùng repo xây trên nền này:
[Utils UI](https://github.com/riseongamestudio/Utils/blob/main/UI/README.md) (UGUI) và
[Utils Renderers](https://github.com/riseongamestudio/Utils/blob/main/Renderers/README.md) (SpriteRenderer, thứ tự vẽ 2D).

## Hướng dẫn nhanh

### Singleton

Lớp chỉ có một bản trong game thì kế thừa `Singleton<T>`:

```csharp
using RiseOn.Utils;
using UnityEngine;

public class GameManager : Singleton<GameManager> {
    protected override void OnAwake() {
        // thay cho Awake
    }
}

public class Spawner : MonoBehaviour {
    private void Start() {
        transform.SetPositionXY(Vector2.zero);
        Debug.Log(GameManager.Ins.name);
    }
}
```

Singleton còn truy cập được qua interface (`IAudio.Ins`), có tùy chọn
`DontDestroyOnLoad` và cách xử lý bản trùng. Chi tiết:
[Singleton](Runtime/Singleton/README.md). Dev dùng key singleton đóng, có thể truy cập
từ lớp top-level trong cùng assembly (key và lớp chứa nó là `internal` hoặc `public`).
Generator sinh đăng ký có kiểu khi compile; Player không dò interface bằng reflection.

### Icon vector

Dev viết UI Toolkit trong runtime, giả lập Editor hoặc Settings dùng
`IconElement` từ `RiseOn.Utils`. Dev đặt `style.width`/`style.height` theo layout;
icon nằm giữa hình vuông lớn nhất trong content rect và nhận màu từ `style.color`
(kể cả màu kế thừa từ cha và alpha bán trong suốt tại giao điểm nét). Dev đặt `DiskColor` khi cần nền đĩa tròn.

```csharp
var done = new IconElement(IconShape.Check) { DiskColor = new Color(0.13f, 0.63f, 0.32f) };
done.style.width = 48;
done.style.height = 48;
done.style.color = Color.white;
root.Add(done);
```

Dev dùng UXML tạo `RiseOn.Utils.IconElement` và đặt `shape`, `disk-color`;
dev dùng USS đặt `color`, `width`, `height`. Icon chỉ vẽ, mặc định bỏ qua pointer;
dev đặt nó trong Button có tooltip/tên phù hợp cho thao tác.

Dev chọn `Check`, `Close`, `Clock`, `ChevronRight`, `ChevronLeft`, `ArrowUp`,
`ArrowDown`, `ArrowRight`, `MoveVertical`, `TriangleRight` hoặc `TriangleDown`.
Dev đặt `DiskColor = Color.clear` để chỉ vẽ nét. Các icon dùng path chuẩn hóa,
nét tròn và khử răng cưa của
[Painter2D](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/UIElements.Painter2D.html).

Dev viết IMGUI dùng `Section.Icon`/`Section.IconButton` với Odin `SdfIconType`
([hướng dẫn](Editor/Utils/README.md)).
Dev viết uGUI dùng `IconGraphic` trong
[Utils.UI](https://github.com/riseongamestudio/Utils/blob/main/UI/README.md#icon-vector).
Người viết nội dung giữ rating, dấu rút gọn và các ký tự có nghĩa trong câu chữ.

### Utils

Lớp tĩnh đuôi `Utils`. Phần lớn là extension, gọi thẳng trên đối tượng; phần còn lại
gọi theo tên lớp:

```csharp
var clip  = clips.RandomInside();                   // phần tử ngẫu nhiên
var flat  = transform.position.With(2, 0);          // bản sao đổi z
var last  = queue.PopBack();                        // bỏ và trả phần tử cuối
transform.SetPositionXY(target);                    // đặt x, y, giữ nguyên z
float k = MathUtils.EaseOutPower(t, 3);             // ease-out lũy thừa bậc 3 (OutCubic)
```

Danh sách đầy đủ: [Utils](Runtime/Utils/README.md).

### Sửa dữ liệu trong Editor

Code sửa object trong Edit mode (nút Odin, `OnValidate`, tool) nên ghi Undo trước
và đánh dấu dirty sau, để `Ctrl+Z` hoạt động và scene / prefab được lưu:

```csharp
target.RecordForUndo();
target.name = "Renamed";
target.MarkDirty();
```

Tạo object, đổi cha, thêm component, gắn persistent listener cho UnityEvent cũng
có bản kèm Undo: xem [Utils](Runtime/Utils/README.md#undo) và
[UnityEvent](Runtime/Utils/README.md#unityevent).

Dev viết trang settings dùng `SettingsTree.Draw(asset)` hoặc cặp
`SettingsTree.Begin(asset)`/`End()` để nhãn Odin dài hiện ellipsis và tooltip
tên đầy đủ, giữ mô tả `[Tooltip]`/`[LabelText]`. Dev bọc cây Odin riêng trong
`using var page = SettingsPage.Begin()` để nhận cùng xử lý. Dev dùng `Section`
cho nhãn thanh; dev vẽ `GUI.Label` riêng dùng `Section.CutLabel` và truyền
`GUIContent` có tooltip tên đầy đủ ([hướng dẫn](Editor/Utils/README.md)).

Người bảo trì chạy `RiseOn.Utils.Tests` trong EditMode và
`RiseOn.Utils.PlayMode.Tests` trong PlayMode có graphics. Người bảo trì dùng
desktop ẩn khi chạy test cửa sổ; test PlayMode đọc pixel từ RenderTexture và
kiểm tint light/dark, căn giữa và khử răng cưa.

### Tool Editor

| Menu | Việc |
|---|---|
| *RiseOn → Utils → Capture Game View* (`Alt+Shift+C`) | Chụp Game view ra PNG trong Editor |
| *Find References In Scene BETTER* (chuột phải component hoặc GameObject) | Tìm mọi component đang tham chiếu tới đối tượng |
| *Replace Component* (chuột phải component) | Đổi component sang kiểu khác, giữ dữ liệu và tham chiếu |
| *Replace Type* (chuột phải field `[SerializeReference]`) | Đổi giá trị sang kiểu khác, kể cả lớp generic, giữ phần dữ liệu chung |

Cách dùng từng tool: [Tool trong Editor](Editor/Tools/README.md).

## Thành phần

| Thành phần | Việc | Chi tiết |
|---|---|---|
| Singleton | `Singleton<T>`, `ISingleton<T>` | [Runtime/Singleton](Runtime/Singleton/README.md) |
| Bounds2D | `Bounds` bản 2D, serialize được | [Runtime/Bounds2D](Runtime/Bounds2D/README.md) |
| EditorPauseHandler | `IEditorPauseHandler`: dừng game trong Editor khi máy thật dừng Unity (quảng cáo toàn màn hình, popup ATT); game tự định nghĩa cách dừng bằng một lớp cài nó | [Runtime/EditorPauseHandler](Runtime/EditorPauseHandler/README.md) |
| DirectionExt | Một hướng có sẵn hoặc một góc tự chọn, xoay bằng mũi tên trong Inspector (Odin) | [Runtime/DirectionExt](Runtime/DirectionExt/README.md) |
| Utils | Vector, Transform, Collection, Random, Undo, UnityEvent, Handles, Gizmos, Math, Rich text... | [Runtime/Utils](Runtime/Utils/README.md) |
| EnumLabel | Đặt nhãn phần tử mảng theo enum (Odin) | [Runtime/EnumLabel](Runtime/EnumLabel/README.md) |
| ForwardAttributesTo | Chuyển attribute Odin từ field wrapper xuống field bên trong | [Runtime/ForwardAttributes](Runtime/ForwardAttributes/README.md) |
| AllowGenerics | Cho field `[SerializeReference]` chọn được lớp generic, hỏi từng tham số | [Runtime/AllowGenerics](Runtime/AllowGenerics/README.md) |
| SectionGroup, SectionList, SectionReference, ScriptField | `[SectionGroup]` gom member thành một mục của trang settings, `[SectionList]` vẽ một list thành mục có +, × và kéo đổi chỗ, `[NoRowShade]` bỏ sọc xen kẽ của các dòng, `[SectionReference]` vẽ một `[SerializeReference]` Editor tự chọn lớp thành mục có script trên thanh; `[ScriptField]` hiện một `Type` như ô Script của component | [Editor/Utils](Editor/Utils/README.md#attribute-trong-lớp-dữ-liệu) |
| Tool Editor | Capture Game View, Find References, Replace Component, Replace Type | [Editor/Tools](Editor/Tools/README.md) |
| Foldout đệ quy | Alt+click foldout bất kỳ trong Inspector của Odin mở hay gập cả nhánh bên dưới | [Editor/Utils](Editor/Utils/README.md#foldout-đệ-quy) |
| Cửa sổ tìm kiếm | `ComponentSearchWindow`, `ObjectSearchWindow`, `ChoiceSearchWindow` cho drawer riêng, dạng cửa sổ hoặc drop-down | [Editor/SearchWindow](Editor/SearchWindow/README.md) |
| Chọn giá trị | Mọi ô enum, của Odin lẫn Unity, và mọi ô `[ValueDropdown]` của một giá trị mở drop-down `ChoiceSearchWindow`; `ChoiceFieldUtils` cho ô vẽ tay | [Editor/Utils](Editor/Utils/README.md#chọn-giá-trị-choicefieldutils) |
| Utils Editor | `PrefabUtils`, `InspectorPropertyUtils`, `RectFieldUtils`, `InlineEditorImitator` cho người viết drawer; `SettingsPage`, `SettingsTree`, `SettingsAssetUtils`, `SettingsAssetInspector`, `Section`, `SectionRows`, `SectionTabs`, các ô dùng chung (`PlatformFieldUtils`, `PlatformMarks`, `HelpBoxUtils`, `ScriptUtils`, `SpinnerUtils`), `RepaintUtils`, `SettingsIssue`, `SettingsFocus`, `PackAdapters`, `PackageRow`, `PackageJobs`, `DeferredSave`, `AssetFindUtils` cho trang settings và inspector; `PixelUtils` cho control vẽ tay | [Editor/Utils](Editor/Utils/README.md) |

Người viết test tham chiếu assembly Editor `RiseOn.Utils.TestSupport`, rồi dùng `using var guard = new RiseOn.Utils.TestSupport.FileGuard(paths);` cho các file dưới Assets. Assembly hỗ trợ nằm ngoài Tests; consumer không cần thêm Utils vào manifest.testables. Người bảo trì chạy `tools/test_code_rename.py` và `tools/test_code_rename_conditions.py` với `--unity-data <Editor/Data> --workdir <thư mục thử ngoài repo>`, sau đó chạy EditMode `RiseOn.Utils.Tests` và PlayMode theo quy trình pack.

## Theme control UI Toolkit

Dev viết view runtime của pack gọi `UIToolkitTheme.Apply(root, dark)` khi dựng
view và khi theme đổi. Stylesheet dùng chung phủ text, button, input, popup,
toggle/foldout, scroller/track/thumb/mũi tên và các trạng thái tương tác;
control con tạo thêm sau đó cũng nhận theme. Menu dropdown mở ra dưới panel root
nhận palette của view khi focus chuyển vào menu, kể cả khi nhiều view dùng chung
panel. Dev gọi Apply lại để đổi màu menu đang mở; helper bỏ scope popup khi menu
hoặc view rời panel. View vẫn sở hữu màu card và layout.
Helper không chọn theme hệ thống, không tạo EventSystem và báo lỗi rõ nếu thiếu
stylesheet. Người bảo trì các view giả lập dùng cùng helper thay vì tô từng nút.

## Lịch sử thay đổi

Xem [CHANGELOG.md](CHANGELOG.md).

## Giấy phép

MIT, xem [LICENSE.md](LICENSE.md).
