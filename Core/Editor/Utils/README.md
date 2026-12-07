# Utils trong Editor

[← RiseOn.Utils](../../README.md)

Namespace `RiseOn.Utils.Editor`.

- [PrefabUtils](#prefabutils)
- [InspectorPropertyUtils](#inspectorpropertyutils)
- [RectFieldUtils](#rectfieldutils)
- [Foldout đệ quy](#foldout-đệ-quy)
- [InlineEditorImitator](#inlineeditorimitator)
- [Chọn giá trị: ChoiceFieldUtils](#chọn-giá-trị-choicefieldutils)
- [Trang settings](#trang-settings)
  - [Khung một trang](#khung-một-trang)
  - [Attribute trong lớp dữ liệu](#attribute-trong-lớp-dữ-liệu)
  - [Section](#section)
  - [SectionRows](#sectionrows)
  - [SectionTabs](#sectiontabs)
- [Vẽ theo pixel: PixelUtils](#vẽ-theo-pixel-pixelutils)

## PrefabUtils

```csharp
var root = component.GetRootPrefab();             // null nếu không thuộc prefab
if (component.TryGetRootPrefab(out var prefabRoot)) { /* ... */ }
```

Trả GameObject gốc của prefab chứa object: prefab đang mở trong prefab stage,
hoặc prefab asset. Object nằm trong scene thì trả `null`.

## InspectorPropertyUtils

```csharp
property.SetExpandedRecursively(true);   // mở property và mọi property bên dưới
```

Chỉ đổi trạng thái của các property. Trên trang settings thì dùng
`Section.SetExpandedRecursively(property, true)`: bản này ghi luôn trạng thái gập mở
mà mục `Section.Foldout(property, ...)` giữ trong phiên, nên mục chưa vẽ lần nào cũng
mở đúng.

## RectFieldUtils

Vẽ giá trị của một `InspectorProperty` trên một dòng, trong rect cho sẵn chứ không theo
layout, cho drawer tự chia dòng mà các phần phải thẳng hàng tới từng pixel.

```csharp
RectFieldUtils.Split(valueRect, out var left, out var right);   // chia cột giá trị làm hai nửa
RectFieldUtils.Draw(easeProperty, left);
RectFieldUtils.Draw(curveProperty, right);
```

- `Draw` vẽ trong scope property của Unity, nên có dấu override của prefab; giá trị sửa xong
  ghi qua Odin, có Undo.
- Enum vẽ bằng [`ChoiceFieldUtils`](#chọn-giá-trị-choicefieldutils).
- `CanDraw(type)` cho biết kiểu có vẽ được không: số, `bool`, `string`, enum, vector, `Color`,
  `AnimationCurve`, `Gradient`, `UnityEngine.Object`.
- `Split` để một khe giữa hai nửa vừa dấu override của prefab, nên các dòng chia đôi thẳng
  cột với nhau.

## Foldout đệ quy

Alt+click một foldout bất kỳ trong Inspector của Odin thì mở hay gập cả nhánh bên dưới, như
Inspector và Hierarchy của Unity. `RecursiveFoldoutDrawer` bọc ngoài mọi property: thấy trạng
thái mở/gập của property vừa đổi trong lúc giữ Alt thì đặt cùng trạng thái cho mọi property
con, qua `Section.SetExpandedRecursively`. Foldout của Odin, của list và mục
`Section.Foldout(property, ...)` đều được mà drawer không phải làm gì.

Drawer tự vẽ foldout cho một property con, không phải property của chính nó (như dòng provider
trên trang Ads), thì tự chuyển Alt+click xuống:

```csharp
var expanded = EditorGUI.Foldout(rect, child.State.Expanded, title, true);
if (expanded != child.State.Expanded && Event.current.alt) Section.SetExpandedRecursively(child, expanded);
child.State.Expanded = expanded;
```

## InlineEditorImitator

Dành cho người viết drawer Odin: vẽ editor lồng giống `[InlineEditor]` cho một
`UnityEngine.Object` nằm bên trong kiểu wrapper, nơi Odin không tự vẽ được.

```csharp
private InlineEditorImitator inline;

protected override void Initialize() {
    inline = new InlineEditorImitator(
        isGameObjectType: typeof(TValue) == typeof(GameObject),
        extractUnderlyingObject: wrapper => ((Ref<TValue>)wrapper).value);
}

protected override void DrawPropertyLayout(GUIContent label) {
    var attr = Property.GetAttribute<InlineEditorAttribute>();
    inline.DrawLayout(Property, ValueEntry, attr, label, (rect, lbl) => DrawObjectField(rect, lbl));
}

public void Dispose() => inline.Dispose();   // hủy các editor đã tạo
```

Tôn trọng các tùy chọn của `InlineEditorAttribute` (`ObjectFieldMode`, preview,
...). `drawBaseFieldAction` vẽ ô chọn object ở vùng `rect` được đưa vào.

## Chọn giá trị: ChoiceFieldUtils

Mọi ô enum, và mọi ô `[ValueDropdown]` của một giá trị, trong Editor mở cùng một cửa sổ chọn,
drop-down `ChoiceSearchWindow`, thay cho menu hệ thống của Unity và ô chọn của Odin:

- `ChoiceEnumDrawer` cho mọi enum Odin vẽ, `[DrawerPriority(0, 0, 0.9995)]`: ngay trên drawer enum
  của Odin (0.999), dưới mọi drawer khác. Attribute tự vẽ enum theo cách riêng (`[EnumToggleButtons]`,
  `[EnumPaging]`) và drawer viết cho một enum cụ thể (priority mặc định 1) vẫn vẽ theo cách của chúng.
- `ValueDropdownChoiceDrawer` cho `[ValueDropdown]` của Odin trên một giá trị, mọi kiểu,
  `[DrawerPriority(0, 0, 2003)]`, ngay trên drawer của Odin: danh sách của attribute (giá trị
  thường hay `ValueDropdownItem` có tên) mở trong cửa sổ chọn. `[ValueDropdown]` trên list vẫn
  là của Odin, vì ở đó nó chọn nhiều phần tử thêm vào list.
- `ChoiceEnumPropertyDrawer` cho mọi enum Unity vẽ: Inspector không có Odin,
  `EditorGUILayout.PropertyField`, phần tử của mảng và `List`.

Từ `SearchFrom` (11) lựa chọn trở lên thì cửa sổ có ô tìm. Enum `[Flags]` mở danh sách bật tắt
từng cờ, cửa sổ vẫn mở. Nhiều object chọn cùng lúc mà giá trị khác nhau thì ô hiện `—`. Tên
hiện là `[InspectorName]` nếu có, không thì tên enum tách chữ.

Người viết drawer hay trang settings vẽ tay một ô enum thì gọi nó:

```csharp
ChoiceFieldUtils.Enum(new GUIContent("Region"), serialized.FindProperty("region"));    // SerializedProperty, theo layout
ChoiceFieldUtils.Enum(rect, property);                                                // InspectorProperty của Odin, trong rect
ChoiceFieldUtils.Enum(new GUIContent("Access"), FirebaseAccess.Mode, mode => FirebaseAccess.Mode = mode);
```

Danh sách giá trị có tên không phải enum (như sorting layer theo id) thì gọi
`ChoiceFieldUtils.Value(label, choices, current, onPicked)`, hay bản nhận `rect`; `choices` là
các cặp `(tên, giá trị)`, giá trị không có trong danh sách thì ô hiện chính nó.

Bản `SerializedProperty` vẽ qua `ChoiceEnumPropertyDrawer`, nên có đủ `[Flags]`, `—` và dấu
override của prefab. Giá trị chọn đến sau khi trang đã vẽ xong, nên bản nhận callback
(`Enum<T>`, `Enum(Rect, Enum, Action<Enum>)`) ghi giá trị trong callback: đọc lại
`SerializedObject` rồi ghi, như ô kiểu của tham số ở trang Remote Config. Bản nhận giá trị và
bản `InspectorProperty` có `search: true/false` để bắt có hoặc bỏ ô tìm.

## Trang settings

Dành cho người viết trang Project Settings hay inspector của một pack. Mọi trang của các pack
RiseOn (Ads, Analytics, Consent, Firebase, Remote Config, IAP) và inspector của Outline2D,
Wipe2D, Transitions vẽ bằng các phần dưới đây, nên chúng thẳng hàng và giống nhau tới từng
pixel. Viết trang mới thì làm theo khung ở [Khung một trang](#khung-một-trang).

### Khung một trang

Asset settings nằm trong Resources, trang vẽ asset qua cây Odin: các field mang attribute
(`[SectionGroup]`, `[SectionList]`, `[LabelText]`, `[Tooltip]`), trang chỉ vẽ hộp báo ở đầu
và phần không phải field.

```csharp
internal static class MySettingsProvider {
    internal const string PagePath = "Project/RiseOn/MyPack";

    private static readonly SettingsTree tree = new();

    [SettingsProvider]
    private static SettingsProvider Create() =>
        new(PagePath, SettingsScope.Project) {
            guiHandler = _ => {
                using var page = SettingsPage.Begin();
                var settings = SettingsAssetUtils.Find<MySettings>(MySettings.ResourceName);
                if (settings == null) {
                    if (GUILayout.Button("Create MyPack settings")) {
                        const string folder = "Assets/RiseOn/MyPack/Resources";
                        System.IO.Directory.CreateDirectory(folder);
                        AssetDatabase.Refresh();
                        settings = ScriptableObject.CreateInstance<MySettings>();
                        AssetDatabase.CreateAsset(settings, folder + "/" + MySettings.ResourceName + ".asset");
                    }
                    return;
                }

                tree.Draw(settings);
            }
          , deactivateHandler = tree.Dispose
        };
}

[CustomEditor(typeof(MySettings))]
internal sealed class MySettingsInspector : SettingsAssetInspector {
    protected override string PagePath => MySettingsProvider.PagePath;
}
```

Dev tạo settings tại `Assets/RiseOn/<Pack>/Resources/<tên>.asset` bằng thao tác
Create tường minh của pack như ví dụ. Dev dùng `SettingsAssetUtils.Find` và
`OutsideResources` để tìm/kiểm asset đã có; dev lưu ý `DefaultPath`, `LoadOrCreate`
và `MoveToResources` dùng thư mục chung `Assets/RiseOn/Resources`, không suy ra
tên pack và không tự chuyển asset cũ sang cấu trúc theo pack.

Dev dùng `SettingsTree.Draw(asset)` hoặc cặp `Begin(asset)`/`End()` nhận nhãn
Odin dài có ellipsis theo bề rộng cột và mức thụt lề. Dev giữ `[LabelText]`
động và `[Tooltip]`: tooltip nhận tên đầy đủ trên dòng đầu, mô tả gốc ở dưới.
Dev dùng `[ValueDropdown]` nhận cùng xử lý nhãn; Inspector thông thường giữ
nguyên nhãn và tooltip của field.
Dev bọc cây Odin riêng trong `SettingsPage.Begin()` để nhận cùng xử lý; style
Unity dùng chung không bị đổi. Dev dùng `Section` nhận cùng cách rút gọn trên
thanh thường, thanh foldout và thanh checkbox. Dev vẽ nhãn riêng dùng
`GUI.Label(rect, new GUIContent(fullName, fullName + "\n" + explanation), Section.CutLabel)`;
dev đo bề rộng chữ bằng `EditorStyles.label`, vì `CutLabel.CalcSize` chỉ trả padding.

Dev giữ một `SettingsTree` cho mỗi trang và gắn `Dispose` vào `deactivateHandler`,
như ví dụ trên. Trang chen control riêng giữa các field dùng cặp `Begin(asset)` /
`End()`; đọc member của chính pack bằng `nameof`.

Dev tự sửa asset ngoài cây gọi `DeferredSave.Request(asset)` để việc ghi đĩa chờ
khi người dùng ngừng gõ và đóng drop-down. Trang tìm asset thường xuyên dùng
`AssetFindUtils.Paths(filter)` để tránh quét lại AssetDatabase mỗi lần vẽ.

Field trên trang lấy nhãn ngắn bằng `[LabelText]` khi tên field bị cột nhãn cắt, giữ
`[Tooltip]` làm lời giải thích. Giới hạn số dùng `[MinValue]` của Odin: `[Min]` của Unity
khiến Odin nhường field cho drawer của Unity, field đó mất nhãn ngắn và lệch cột.

### Attribute trong lớp dữ liệu

Các attribute ở `RiseOn.Utils` (runtime, chỉ có trong Editor) đặt mục của trang ngay trên field:

Dev dùng `Toggle` khi cần điền thiết lập trước khi bật tính năng; mục vẫn mở và
sửa được khi ô tắt. Dev chỉ thêm `ToggleShuts` nếu thiết lập vô nghĩa khi tắt:
ô tắt đóng cả mục. Tên member trong attribute dùng `nameof`.

```csharp
[SectionGroup("Shadow", Toggle = nameof(shadowEnabled))]
[SerializeField] private bool shadowEnabled;
[SectionGroup("Shadow")]
[SerializeField] private Vector2 shadowOffset;

// Mục đóng hẳn khi ô không tick.
[SectionGroup("Glow", Toggle = nameof(glowEnabled), ToggleShuts = true)]
[SerializeField] private bool glowEnabled;
[SectionGroup("Glow")]
[SerializeField] private float glowSize;
```

Dev vẽ list của một wrapper dùng `Drop` để chuyển object thành wrapper và `Pick`
để chọn theo kiểu object được bọc. Biểu thức Odin chạy trên đối tượng chứa list;
method nhận object kéo vào qua tham số `obj`.

Dev vẽ list thay cho cả đối tượng chứa nó có thể đưa tên và một giá trị lên thanh
bằng `TitleField` / `BarField`. Drawer lúc đó chỉ vẽ property list, để các member
đã nằm trên thanh không xuất hiện thêm thành dòng riêng. Dùng `New` khi phần tử
cần giá trị riêng lúc thêm, ví dụ mã sản phẩm duy nhất.

List của một enum là một tập hợp: + chỉ đưa các giá trị list chưa có, dòng giữ giá trị của nó và
hiện tên, các giá trị theo thứ tự của enum, không kéo đổi chỗ.

List của một kiểu `UnityEngine.Object`, hay list có `Drop`, nhận object kéo từ Project hay
Hierarchy:

- Thả ở tay nắm, ở ×, ở khe giữa hai dòng hay dưới dòng cuối thì object chèn vào đúng chỗ đó.
  Khi đang kéo, các dòng dạt ra mở một ô ghi tên object, kéo nhiều object cũng chỉ một ô.
- Thả lên thanh tiêu đề thì object thêm vào cuối list; khi đang kéo, cả mục sáng lên.
- Thả lên phần nội dung của một dòng thì chỗ đó là của field trong dòng: ô object dưới con trỏ
  nhận, như ô object thay giá trị của nó; không có ô nào nhận thì thả không làm gì.
- List của một kiểu component nhận cả game object: list lấy component đầu tiên đúng kiểu của nó.
- Asset chỉ nhận asset; object trong scene nhận cả object trong scene.

List của một kiểu `UnityEngine.Object`, hay list có `Pick` và `Drop`, mở cửa sổ chọn object (cửa sổ của ô
`SerObject`) khi bấm +, như list object của Odin; object được chọn thêm vào cuối, chọn None thì
thêm một dòng trống (list có `New` thì thêm phần tử `New` cho).

```csharp
[SerializeField, SectionList(Item = "product", Foldable = true, New = "NewEntry")]
[Tooltip("Ids as in the Play Console.")]
private List<Entry> products = new();
```

### Section

Một mục vẽ bằng code, cho phần trang không phải field (file config, tài khoản trên máy) hay
mục có nút riêng trên thanh: thanh tiêu đề, viền bo `Radius` (3, bằng góc field của Unity)
quanh thanh và nội dung, màu theo nhóm của Odin. Các mục cách nhau bằng khoảng giữa hai field.

```csharp
// Mục luôn mở, một nút ở đầu phải thanh.
using (var section = new Section("Items", "What the game sells.", buttons: 1, padded: false)) {
    if (section.Button(0, SdfIconType.Plus, "Add an item")) Add();
    rows.Draw(items.Count, DrawItem, remove: Remove);
}

// Mục gập mở, gập sẵn lần đầu trong phiên.
using (var section = Section.Foldout("MyPack.Testing", "Testing", open: false)) {
    if (section.Open) DrawTesting();
}

// Một giá trị nằm ngay trên thanh, ở cột giá trị của trang.
using (var section = Section.Foldout("MyPack.Prompt", "Prompt", barValue: true)) {
    prompt = EditorGUI.TextField(section.BarValue, prompt);
    if (section.Open) DrawTranslations();
}
```

Vẽ mọi thứ trên thanh (nút, `BarValue`) trước, rồi mới đọc `section.Open`: lần đọc đầu bắt đầu
phần nội dung, phần này mờ dần và cắt theo khi gập mở. Vẽ thanh sau đó thì giá trị trên thanh
biến mất trong lúc gập mở.

Mục vẽ cho một property của Odin thì dùng `Section.Foldout(property, ...)`: trạng thái gập mở
là của chính property, nên Alt+click ở mục ngoài gập mở luôn mục này. Gọi
`Section.Restore(property)` trong `Initialize` của drawer để mục mở như lúc rời trang. Tham số
`toggle` vẽ một `bool` thành ô tick trên thanh, như tùy chọn `Toggle` của `[SectionGroup]`;
`toggleShuts` đóng hẳn mục khi ô tắt, như `ToggleShuts`.

Phần tử dùng chung của mục:

- `Section.IconButton(rect, icon, tooltip)` là nút một icon cỡ `IconSize` (12), màu của nhãn,
  sáng lên dưới chuột, icon nằm giữa `rect` tới từng pixel ở mọi tỉ lệ màn hình. Mọi nút icon của
  trang vẽ bằng nó; nút có chữ (như nút sửa trong hộp báo) là nút thường của Unity.
- `Section.Icon(rect, icon, lit)` vẽ icon như `IconButton` mà không có nút, cho icon chỉ để
  nhìn hay kéo, như tay nắm của dòng.
- `Section.CutLabel` là style nhãn một dòng, hẹp hơn chữ thì cắt bằng "…" như nhãn của
  Unity: cho chữ trên dòng tự đặt, vì `GUI.Label` không kèm style thì xuống dòng, tràn khỏi
  dòng. `CalcSize` của nó chỉ ra phần padding; đo chữ bằng `EditorStyles.label`.
- `Section.TextField(rect, text, icon, tooltip, shown, out clicked)` là ô chữ có một nút icon
  nằm trong đầu phải ô, như nút xóa của ô tìm: cho việc làm trên chữ của ô, như trả về chữ mặc
  định (câu hỏi tracking của trang Consent). Nút hiện khi `shown`, chữ chừa chỗ cho nó; chuột trên
  nút là mũi tên; bấm nút thì ô thôi gõ và `clicked` là `true`.

Dev đặt control riêng trên dòng dùng `RowContent`, `RowButton` và `RowHandle`
để cùng lưới với control của mục; tránh chép các kích thước của `Section` vào drawer.
Dev tự vẽ phần gập dưới dòng luôn ghép `BeginFade` với `EndFade`, kể cả khi body
không được vẽ trong frame đó.

Chiều cao xin từ layout luôn là số point nguyên, như control của Unity: layout của Unity đặt mỗi
phần tử ở point nguyên, nên chiều cao lẻ làm khoảng cách giữa các mục lúc 1, lúc 2, lúc 3 point.
Căn theo pixel chỉ làm lúc vẽ (`PixelUtils`).

### SectionRows

Các dòng của một danh sách trong mục `padded: false`, cho danh sách vẽ bằng code (danh sách
field thì dùng `[SectionList]`, nó vẽ bằng chính `SectionRows`). Dòng sọc xen kẽ như list của
Odin, không sáng lên dưới chuột; mục nằm trong một dòng giữ nền riêng, sọc của dòng chừa nó ra.
`Shaded = false` bỏ sọc, cho dòng mà mỗi dòng là một mục riêng.
`isSelected` tô dòng được chọn bằng màu dòng được chọn của Unity; `select` nhận cú nhấn mà control
trong dòng không nhận, kèm phím bổ trợ (Ctrl, Cmd, Shift), để người gọi tự giữ lựa chọn nhiều dòng.
Danh sách rỗng hiện một câu gợi ý. Dòng đổi chỗ được có tay nắm ở đầu trái, dòng xóa được có × ở đầu phải; hai ô vuông
bằng nhau, đối xứng qua giữa thanh, ngang dòng đầu của phần tử. Kéo tay nắm thì phần tử theo
chuột, các phần tử khác trượt sang để mở chỗ nó sẽ rơi vào. Danh sách có `takes` và `drop` mở
chỗ như vậy cho object kéo từ ngoài vào, trừ khi con trỏ nằm trên phần nội dung của một phần tử:
chỗ đó là của field trong phần tử.

```csharp
private readonly SectionRows rows = new();

using (var section = new Section("Parameters", buttons: 1, padded: false)) {
    SectionRows.AddButton(section, 0, "language", choices, Add);
    rows.Draw(items.Count, i => DrawItem(i), "None", move: Move, remove: Remove, removeTooltip: "Remove the language");
}
```

Lượt kéo kết thúc ở view khác thì view này không nhận thêm sự kiện kéo nào.
`SectionRows.HasDragEnded(type)` cho biết sự kiện đang xử lý báo lượt kéo đã xong (chuột di chuyển,
bấm, nhả, rời cửa sổ, hay một lần vẽ khi không còn kéo object nào): chỗ nào tự sáng lên cho object
kéo vào thì dùng nó để tắt.

Đổi chỗ và xóa chạy sau khi danh sách vẽ xong, nên phần tử không đổi giữa chừng. Mỗi danh sách
vẽ cần một `SectionRows` riêng, vì nó giữ thao tác kéo qua các event.

`SectionRows.AddButton(section, slot, what, choices, add)` là nút + trên thanh: `choices` là
`null` thì bấm là thêm; có `choices` thì mở cửa sổ chọn (có ô tìm khi hơn 12 lựa chọn); hết lựa
chọn thì nút mờ, tooltip nói mọi `what` đã có trong danh sách.

### SectionTabs

Tab ngang trong một mục `padded: false`, như tab nền tảng ở trang Player: tab đang chọn cùng
màu nền với mục, tab khác tối hơn. Đổi tab thì trang trượt ngang, chiều cao chuyển dần.

```csharp
tabs ??= new SectionTabs(new[] { "Editor", "Android", "iOS" }, 0);
tabs.Draw(page => DrawPlatform(page));
```

## Vẽ theo pixel: PixelUtils

- `PixelUtils.Snap(rect)` đặt cạnh của rect lên lưới pixel của màn hình, nên hai rect kề nhau
  không hở cũng không đè một pixel ở 125%, 150%; `PixelUtils.Pixel` là một pixel tính bằng point,
  bề dày của nét mảnh.

## Alt+click cho mục dùng SessionState

Dev vẽ foldout tự quản lý dùng `Section.Foldout(..., onFold: (open, alt) => { ... })`.
Callback chạy khi thanh đổi trạng thái; `alt` yêu cầu dev truyền `open` tới mọi con,
kể cả PropertyTree riêng. Mục không có con không cần callback. Foldout nhận
`InspectorProperty` tiếp tục dùng trạng thái và global drawer của Odin.

## Refactor enum được sinh

Dev gọi `CodeRename.Preview(typeof(T), renames)` trước khi sinh lại T, hiển thị
`plan.Paths`, rồi cung cấp nút Refactor riêng gọi `CodeRename.Apply(plan)`. Helper
chỉ ghi script trong Assets và package embedded; string, comment thông thường và
kiểu khác cùng tên không đổi. Preview so identity của symbol Roslyn trên mọi tên,
kể cả `using static`, alias, generic/nested, `nameof`, argument của attribute và
XML `cref`. Alias giữ tên riêng; tham chiếu tới member đích của alias vẫn được đổi.
Dev chọn enum lồng trong generic type đã đóng sẽ đổi member trên mọi construction
của cùng định nghĩa enum. Dev đổi source sau preview phải lấy preview mới. Helper hợp nhất ngữ
cảnh Editor, Player và script bị loại khỏi assembly hiện tại; mọi tổ hợp điều kiện
trong file có tối đa 10 symbol đều được kiểm. Preview từ chối binding không resolve. Lỗi compiler/tool được báo lên caller, không thay bằng regex.

Dev gọi Preview thấy thanh tiến trình có nút Cancel trong Editor. Hủy kết thúc và
thu hồi tiến trình trước khi báo `OperationCanceledException`; Preview không ghi
script dự án. Batchmode không mở thanh tiến trình. Compiler và scanner tiếp tục
chạy không giới hạn tổng thời gian khi CPU time hoặc stdout/stderr còn tăng;
scanner phát output tại mốc assembly, context và script thực sự được xử lý.

Dev gọi Preview xử lý `TimeoutException` khi tiến trình không có cả CPU lẫn output
tiến triển suốt 300 giây. Thông báo nêu PID, thời gian và output cuối. Nếu không
thể kết thúc tiến trình, `InvalidOperationException.InnerException` chứa lỗi gốc.
Tiến trình tự thoát ở biên kiểm tra trả exit code và output thật.

Người bảo trì coi 300 giây là chính sách phát hiện không hoạt động, không phải
khẳng định mọi deadlock đều được nhận ra: tiến trình quay CPU vô hạn cần người
dùng Cancel. Số này lấy bốn lần mẫu cold-read 72,15 giây đã đo ngày 07/12/2026
(288,6 giây, làm tròn lên 300), để một lần paging/I/O chậm không bị coi ngay là
treo. Mỗi tín hiệu CPU hoặc output làm mới toàn bộ khoảng im lặng. Đây là lựa
chọn kỹ thuật dựa trên mẫu đo của dự án, không phải timeout do Unity quy định.
API [CPU time](https://learn.microsoft.com/dotnet/api/system.diagnostics.process.totalprocessortime),
[Refresh](https://learn.microsoft.com/dotnet/api/system.diagnostics.process.refresh),
[drain output sau exit](https://learn.microsoft.com/dotnet/api/system.diagnostics.process.waitforexit)
và [Cancel của Editor](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/EditorUtility.DisplayCancelableProgressBar.html)
được dùng trực tiếp.


Dev dùng `plan.Renames` để đối chiếu catalog trước Refactor. `Apply(plan)` kiểm bytes và tập script Assets/embedded đầy đủ, khôi phục các file đã ghi nếu lỗi. Dev cần đảo pending refactor qua reload gọi `Apply(plan, inversePath)`, rồi `Revert(inversePath, reverseRenames)` hoặc `Accept(inversePath)` sau khi Apply catalog thành công. Inverse từ chối bất kỳ script nào đổi sau refactor.


| Lỗi khi người viết tool refactor | Hành vi của CodeRename |
|---|---|
| Binding không resolve, xung đột identity giữa nhánh hoặc hơn 10 symbol điều kiện trong file | Preview báo lỗi, không ghi source |
| Tập script hoặc bất kỳ bytes nào đổi sau Preview | Apply báo preview stale trước khi ghi |
| Target read-only | Apply báo IOException trước khi ghi |
| Ghi source hoặc lưu inverse thất bại | Apply khôi phục bytes và báo AggregateException; lỗi khôi phục kèm đường dẫn |
| Inverse sai rename pairs hoặc script đã đổi | Revert từ chối trước khi ghi; inverse còn để người viết tool xử lý |

Người bảo trì dùng một compiler runner tại `CodeRename~/Rename.cs` cho mọi pack. Runner chỉ dựng semantic compilation nếu metadata cho biết input chứa hoặc tham chiếu đúng assembly đích (không đoán theo tên file DLL). Các file cùng define set dùng chung compilation; metadata và nội dung source được đọc chung trong một lần Preview. Các tối ưu này giữ kiểm symbol/alias/generic/cref và union nhánh điều kiện; chúng không thay semantic bằng phép thay chuỗi.


Dev refactor key trùng tên nhóm overload trong `nameof` nhận phân tích toàn bộ candidate: chỉ sửa khi mọi candidate cùng là member đích, giữ nguyên khi mọi candidate không liên quan, và từ chối nhóm trộn lẫn hoặc binding khác nhau giữa các nhánh conditional. Binding chưa resolve hoặc mơ hồ vẫn chặn Preview.


Người bảo trì scanner dùng `AssemblyMetadata.CreateFromFile(...).GetReference(...)`
để chia sẻ metadata theo file trong mỗi lần chạy. Roslyn giữ metadata dựa trên file
thay vì sao chép toàn bộ PE (IL/resources) của từng DLL; tiến trình kết thúc trước
khi Preview trả về nên khóa file được giải phóng trước khi dev áp dụng refactor.
Xem [mã nguồn Roslyn](https://github.com/dotnet/roslyn/blob/main/src/Compilers/Core/Portable/MetadataReference/MetadataReference.cs).

Người bảo trì chạy test trên project mới theo hai bước batchmode có timeout riêng:
import/compile bằng `-batchmode -nographics -quit`, lưu log và exit code; sau khi
bước chuẩn bị thành công mới chạy suite EditMode hoặc PlayMode với đầy đủ thời hạn
của suite. Test cần graphics chạy qua HiddenDesk với `-force-d3d11`. Mỗi lượt giữ
receipt riêng; lượt bị ngắt hoặc không có XML hoàn tất cần được điều tra trước khi
nghiệm thu.
