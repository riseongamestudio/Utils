# Cửa sổ tìm kiếm

[← RiseOn.Utils](../../README.md)

Ba cửa sổ tìm kiếm dạng cây, gọi được từ drawer hay editor window tự viết. Viết
bằng UI Toolkit: danh sách chỉ dựng những dòng đang hiện, nên vài nghìn mục vẫn
cuộn mượt. Namespace `RiseOn.Utils.Editor.SearchWindow`.

Người viết picker có thể truyền `tooltip:` vào `SearchChoice<T>` để giải thích
từng dòng bằng văn bản thuần. Tooltip dùng chung khi duyệt cây và tìm kiếm; bỏ
qua tham số thì dùng label đã loại thẻ định dạng. Tooltip riêng không diễn giải
rich text.

Gán metadata tùy chọn bằng object initializer; các constructor hiện có giữ nguyên:

```csharp
var choice = new SearchChoice<int>("Position", 1, tooltip: "Actor.Position") {
    SecondaryLabel = "Vector3",
    BadgeLabel = "private"
};
var node = new SearchNode {
    Label = "Position", SecondaryLabel = "Vector3", BadgeLabel = "private"
};
```

Hai property chứa văn bản thuần. Utils hiển thị cột phụ với chữ nhỏ, mờ hơn tên
và chip nhãn chung cao 16 pt (góc bo 3 pt, đệm ngang 6 pt mỗi bên). Mỗi trang
đo giá trị rộng nhất; cột phụ chiếm tối đa 35% vùng danh sách. Tên rút gọn bằng
dấu ba chấm trước, sau đó mới co cột phụ; chip giữ nguyên bề rộng. Trang không
có metadata không chừa chỗ cho hai cột này. Khi đổi metadata của `SearchNode`,
gọi `RefreshRows()` để cập nhật dòng, bề rộng cột và lọc lại kết quả theo truy vấn
đang giữ. Chữ phụ dùng độ rõ đầy đủ khi hover và màu chữ của dòng chọn khi chọn
bằng bàn phím; cỡ chữ vẫn là 10 pt, không in đậm.
Tìm kiếm giữ cách xếp hạng theo tên, nhận thêm metadata và chỉ tô đậm tên.
Tooltip thêm kiểu và nhãn vào tên đầy đủ hoặc tooltip riêng. Di chuột dùng màu
hover của Unity; phím mũi tên dùng màu chọn riêng.

```csharp
using RiseOn.Utils.Editor.SearchWindow;

// Chọn một kiểu component, cùng danh sách và thư mục với Add Component của Unity.
if (GUI.Button(buttonRect, "Add")) {
    ComponentSearchWindow.Open(buttonRect, type => Debug.Log(type), searchText: "Collider");
}

// Chọn một object: tab Scene và tab Assets, lọc theo kiểu.
if (GUI.Button(buttonRect, "Pick")) {
    ObjectSearchWindow.Open(buttonRect, "Material",
        node => Debug.Log(node.Data as Material),
        filterType: typeof(Material),
        allowSceneObjects: false);
}
```

`rect` là vùng của nút bấm, tính trong `OnGUI` như `GUILayoutUtility.GetLastRect()`.
Cửa sổ mở ngay dưới nút, hoặc phía trên khi bên dưới không đủ chỗ, theo một trong hai
kiểu (`SearchWindowMode`):

| Kiểu | Trông thế nào | Dùng bởi |
|---|---|---|
| `Window` | Aux window như cửa sổ Select Object của Unity: có thanh tiêu đề, dời và đổi cỡ được, nhớ cỡ theo từng loại cửa sổ | Mặc định của `ComponentSearchWindow`, `ObjectSearchWindow` |
| `DropDown` | Chỉ có nội dung, viền 1px, góc bo bằng góc của field (`Section.Radius`; editor ngoài Windows thì góc vuông), viền vẽ đè lên cả dòng đang chọn sát góc nên góc vẫn liền nét, cách nút một khoảng bằng khoảng giữa hai field: dòng tiêu đề ở trên, bỏ khi `title` rỗng (mở dưới một field đã có tên thì không cần); đổi chiều cao thì chạy dần tới cỡ mới, danh sách dựng xong thì hiện mờ dần; rộng bằng nút; dòng dài nhất của trang đang hiện cần thêm chỗ để hiện đủ chữ thì rộng ra, tối đa bằng hai lần bề rộng nút mở và không vượt vùng làm việc của màn hình chứa nút (kể cả host nổi trên màn hình phụ); quá giới hạn thì tên hiện dấu ba chấm, cột phụ và chip vẫn nằm trong dòng, và giữ bề rộng đó tới khi đóng; trang dựng xong ngay lúc mở thì rộng sẵn từ trước khi phóng ra; cao vừa đủ số dòng đang hiện, không giới hạn chiều cao ngoài màn hình; thanh cuộn chỉ hiện khi danh sách đã dừng phóng mà vẫn còn dòng chưa thấy. Vào thư mục khác thì cao theo thư mục đó; lúc gõ tìm thì cao theo số kết quả, chỉ cạnh xa thanh tìm kiếm co giãn, hết chỗ thì cuộn chứ không đẩy thanh tìm kiếm. Dòng điều khiển (tiêu đề, ô tìm, tab) và danh sách là hai cửa sổ ghép liền, bo chung như một; không có tiêu đề, ô tìm hay tab thì chỉ còn danh sách, phím mũi tên và Enter vẫn chọn. Mở thì phóng ra ngay tới chiều cao dự tính, đóng thì thu về, kể cả khi đóng vì bấm lại field hay bấm sang cửa sổ khác. Cạnh dòng điều khiển bám vào lúc mở là cạnh neo, đứng yên suốt chuỗi bước, chỉ cạnh đối diện co giãn; không đủ chỗ thì cạnh neo mới dời, và không dời về khi cửa sổ ngắn lại. Bên dưới nút không chứa hết danh sách thì mở lên trên, đảo cả khối: ô tìm ở dưới, danh sách xếp ngược; không bên nào chứa hết thì đè lên field, mở từ giữa field, cao tới hết màn hình, thứ tự như bên dưới. Bấm lại field đang mở thì chỉ đóng; bấm ra ngoài thì đóng ngay lúc nhấn chuột | Mặc định của `ChoiceSearchWindow` |

Cả ba cửa sổ nhận `mode` để mở theo kiểu kia.

## Viết cửa sổ riêng

Kế thừa `SearchWindow`, viết `RegisterSections` gọi `AddSection(label, builder)` cho mỗi tab,
và mở bằng `Show(rect, title, onSelected, defaultSize, searchText, mode, onCanceled, search)`. `builder` dựng cây
`SearchNode` rồi gọi `ctx.Complete(root)`, có thể báo tiến độ bằng `ctx.ReportProgress`.
Dựng cây theo đường dẫn bằng `node.AddInFolder("Physics/2D", item)`: thư mục thiếu được tạo,
thứ tự giữ như lúc thêm; `root.SortFoldersFirst()` xếp thư mục lên trước rồi theo tên, như
Add Component. `ShowNext(title, onSelected)` thay nội dung trong cùng cửa sổ cho lần chọn
nhiều bước.

## Dòng bị khóa

Gán `SearchNode.DisabledReason` thì dòng hiện mờ, lý do nằm cạnh tên, bấm hay Enter
đều không chọn, và không tính vào số mục của tab. Dùng cho thứ hợp lệ về kiểu nhưng
không dùng được lúc này, ví dụ một property đã có, hay một khối thiếu phép toán.

Lựa chọn nào cần làm gì trước mới dùng được (ví dụ một package chưa cài) thì đặt thêm
`actionLabel` và `action` cho `SearchChoice<T>`: cuối dòng có nút mang chữ `actionLabel`, kể
cả trên dòng bị khóa. Bấm nút thì chạy `action` rồi đóng cửa sổ như khi bấm Esc: không chọn
gì, `onSelected` không chạy, `onCanceled` chạy.

## Dùng cửa sổ

- Đổi tab thì danh sách trượt sang, cùng hiệu ứng như khi vào hay ra một thư mục.
- Gõ để tìm trên cả cây, mọi cấp. Các từ cách nhau bằng dấu cách, mục phải khớp đủ
  mọi từ, không phân biệt hoa thường. Một từ khớp được ở tên mục hay ở tên các thư mục bên
  trên nó, nên "counter canvas" ra CanvasGroup trong thư mục Counter; khớp ở tên xếp trên.
- Kết quả ghi mờ đường dẫn thư mục phía trước tên (trừ khi `SearchNode.LabelSearch` ghi khác),
  và tô đậm các chữ của tên đã khớp.
- Thư mục khớp theo tên cũng nằm trong kết quả, có mũi tên; bấm hay Enter thì trượt thẳng vào
  thư mục đó.
- Tìm theo kiểu mờ của Unity Search (`FuzzySearch`): chữ của từ gõ chỉ cần xuất hiện
  đúng thứ tự, không cần liền nhau, nên `pb` ra `PickableBehaviour`. Kết quả xếp theo
  điểm: khớp ở tên xếp trên khớp ở đường dẫn; trong số đó, tên có một từ trùng hẳn
  từ gõ xếp trước, điểm bằng nhau thì tên ngắn hơn trước. Dòng đầu được tô sẵn.
- `ObjectSearchWindow` mở ra là tô sẵn giá trị field đang giữ: mở đúng tab, mở các
  thư mục bên trên và cuộn tới nó. Field trống thì tô dòng None. Tab lần trước được
  nhớ theo từng kiểu lọc.
- Di chuột để chọn dòng, bấm để lấy. Bấm vào thư mục để mở nó.
- ↑ ↓ chọn dòng, Enter lấy mục hoặc mở thư mục, → mở thư mục, ← hoặc Backspace
  (khi ô tìm đang trống) quay ra, Esc đóng.
- Kéo thanh tiêu đề để dời, kéo mép để đổi cỡ. Cỡ được nhớ theo từng loại cửa sổ,
  lần mở sau giữ nguyên. Bấm ra ngoài thì cửa sổ đóng.

## Tốc độ

- Danh sách dựng ngay khi mở. Dựng xong trong vòng 250 ms thì cửa sổ hiện thẳng danh sách, không
  qua màn chờ, mở đúng cỡ. Lâu hơn thì màn chờ mới hiện, và giữ ít nhất 400 ms cho khỏi chớp; xong
  thì danh sách hiện mờ dần và cửa sổ chạy dần tới cỡ thật.
- Danh sách kiểu cho bộ chọn generic được dựng ở luồng nền sau mỗi lần biên dịch lại.
- Tab Assets của `ObjectSearchWindow` nạp mọi prefab để xem component trên gốc lẫn
  object con (kể cả đang tắt). Lần đầu, khi prefab chưa nạp, mất chừng nửa mili giây
  mỗi prefab. Kết quả được giữ
  theo kiểu lọc tới khi có asset được import, xóa hay đổi chỗ, nên mở lại gần như
  tức thì.
- Cây của `ComponentSearchWindow` chỉ dựng một lần sau mỗi lần domain reload.
- Icon chỉ nạp khi dòng hiện ra trên màn hình.

## Tự làm cửa sổ khác

Kế thừa `SearchWindow`, khai các tab trong `RegisterSections` bằng
`AddSection(tên, builder)`. `builder` nhận `SectionBuildContext`, dựng cây
`SearchNode`, báo tiến độ bằng `ctx.ReportProgress` rồi gọi `ctx.Complete(root)`.
Mở cửa sổ bằng `Show(rect, title, onSelected, defaultSize, searchText, mode, onCanceled, search)` từ một hàm
`Open` tĩnh như hai lớp có sẵn; `defaultSize` là cỡ của lần mở đầu tiên. Cho kéo đổi thứ tự thì gọi
`AllowReorder(movable, reordered)` trước `Show`, cho danh sách hiện trọn, không ô tìm (lúc đang tìm thì không kéo được):
dòng mà `movable` cho phép thì có tay cầm và kéo được giữa các dòng như nó;
thả ra thì `reordered` nhận các node đó theo thứ tự mới, việc của nó là xếp lại con của thư mục theo đó, rồi các dòng trượt
vào chỗ. Bấm mà không kéo thì vẫn là chọn, chỉ là chọn khi nhả chuột thay vì khi nhấn. Sửa thứ tự con của thư mục theo
cách khác (như một lần chọn đưa dòng xuống cuối) thì gọi `MoveRows()` để các dòng trượt từ chỗ cũ tới chỗ mới. Gọi
`PreselectOnOpen(data)` trước `Show` để tô sẵn mục có `Data` bằng `data`; ghi đè
`StateKey` để nhớ tab riêng theo từng trường hợp. Giao diện nằm trong
`SearchWindow.uss` cạnh script.

Tên lấy từ object có thể chứa dấu `<` bị hiểu nhầm là thẻ rich text. Bọc đoạn đó
trong `<noparse>...</noparse>` để hiện đúng như gốc.