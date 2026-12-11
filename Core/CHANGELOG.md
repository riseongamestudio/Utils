# Lịch sử thay đổi

Mọi thay đổi đáng kể của `com.riseon.utils` được ghi ở đây. Định dạng theo
[Keep a Changelog](https://keepachangelog.com/vi/1.1.0/), đánh số theo
[Semantic Versioning](https://semver.org/lang/vi/).

## [Unreleased]

## [6.1.3] - 2026-12-11

### Sửa

- Singleton consumers no longer receive a linker assembly attribute from the source generator; Unity retains the registration at Minimal and Low stripping, so multiple generators can coexist in one assembly.
- Consumers do not need to declare `AlwaysLinkAssembly`; remove any temporary consumer declaration after upgrading to this version.
- The shared generator regression now exercises all RiseOn generators in one aliased consumer assembly and checks the package metadata and C# byte contracts together.
## [6.1.2] - 2026-12-11

### Sửa

- Dev chọn trong popup ngay khi hiệu ứng mở kết thúc nhận đúng một lựa chọn
  và popup đóng hết. Callback đã bị thay thế không dừng hay hoàn tất hiệu ứng mới.
  Hàng đợi hủy giữ yêu cầu mới phát sinh từ callback hủy trước.
- Dev làm mới danh sách trong lúc hoàn tất layout vẫn nhận lần cập nhật kế tiếp.
- Dev duyệt thư mục, đổi tab hoặc gọi `Present` nhiều lần trong cùng picker
  được thu hồi callback và nội dung của trang đã bỏ, kể cả khi fade bị thay giữa chừng.
- Dev đóng popup trong lúc chờ layout, mở danh sách hoặc tải section không bị
  công việc trì hoãn mở lại popup, đổi kích thước hay giành focus.
- Dev đổi yêu cầu focus hoặc công việc Package Manager không bị callback cũ
  hoàn tất yêu cầu mới; lưu asset trì hoãn giữ các yêu cầu phát sinh trong lúc lưu.

## [6.1.1] - 2026-12-10

### Sửa

- Dev dùng `Section` trong Inspector và Project Settings giữ đúng cột giá trị
  giữa các hàng. `Section` và `SettingsPage` khôi phục chế độ bề rộng nhãn của
  caller, kể cả khi context đổi độ rộng trong cùng lượt vẽ.
- Dev dùng danh sách section, inspector lồng và `DirectionExt` nhận lại bố cục
  của vùng vẽ bao ngoài khi drawer con thoát GUI sớm. Các trường chọn enum,
  dropdown và trường vẽ qua `RectFieldUtils` giữ trạng thái hiển thị giá trị
  hỗn hợp của vùng vẽ bao ngoài.

- Dev dùng inspector lồng ẩn tiêu đề giữ trạng thái gập ban đầu của
  đối tượng khi object picker kết thúc sớm lượt vẽ.

## [6.1.0] - 2026-12-09

- Dev mở DropdownField nhận đúng palette light/dark trên overlay của Unity, kể cả panel dùng chung; đổi theme khi menu mở cũng cập nhật menu và bỏ scope khi đóng.
- Dev dùng UIToolkitTheme cho toàn bộ control con của view runtime, bao gồm thanh cuộn và checkbox khi đổi light/dark. View giả lập không còn phụ thuộc màu mặc định sáng của theme Unity.

## [6.0.0] - 2026-12-08

### Sửa

- Dev Preview/Refactor nhận tiến trình compiler và scanner được theo dõi bằng CPU time cùng output tiến triển; công việc còn tiến triển được chạy quá 60 giây. Editor có thanh tiến trình với nút Cancel; hủy dừng tiến trình, chờ thu hồi rồi báo `OperationCanceledException`, không ghi script dự án.
- Dev chạy batchmode nhận lỗi treo rõ khi không có CPU hoặc stdout/stderr tiến triển suốt 300 giây, kèm PID, thời gian và output cuối. Đây là khoảng im lặng được làm mới theo hoạt động, không phải giới hạn tổng thời gian. Scanner phát mốc assembly, context và script theo công việc thực.
- Người bảo trì dùng chung supervisor cho compiler/scanner/generator Python; supervisor quan sát cả CPU cây tiến trình và file log được khai báo, hỗ trợ Ctrl+C và thu hồi tiến trình con. Các script kiểm không còn deadline cố định 60/90 giây.

- Dev refactor dùng metadata tham chiếu dựa trên file; scanner không sao chép toàn bộ PE của mọi DLL vào heap, giảm I/O và bộ nhớ không cần cho semantic binding.

- Dev dùng Preview/Refactor với key trùng tên nhóm overload hợp lệ trong `nameof` nhận đúng references của kiểu đích; nhóm không liên quan giữ nguyên. Preview vẫn từ chối binding mơ hồ, chưa resolve hoặc khác nhau giữa các nhánh conditional.

### Thay đổi

- Người viết tool chuyển sang Utils 6: `CodeRename.Plan` kiểm toàn bộ tập script trước Apply; Preview hợp nhất Editor, Player, script bị loại và mọi nhánh điều kiện (tối đa 10 symbol mỗi file). Dev lấy preview mới khi bất kỳ script nào đổi. Các pack dùng chung process supervision, workstation GC và rollback.
- Người viết test tham chiếu `RiseOn.Utils.TestSupport` để dùng `FileGuard`; không cần bật testables của Utils. Helper khôi phục bytes/meta và chỉ xóa folder do scope tạo.


## [5.1.3] - 2026-12-07

### Sửa

- Dev dùng `CodeRename` (đổi tên key, ID trong settings) nhận tiến trình phân tích
  chạy GC workstation: bộ nhớ đỉnh trên máy 32 nhân giảm từ khoảng 4,5 GiB còn
  0,65 GiB, lần chạy đầu khi cache đĩa nguội không còn vượt giới hạn 60 giây.

## [5.1.2] - 2026-12-07

Dev nâng bản patch 5.1.2 giữ nguyên API công khai.

### Sửa

- Dev chọn phiên bản package nhận caret SDF cân giữa cùng vùng bấm và tooltip;
  dev mở submenu của `SearchWindow` nhận tam giác vector khử răng cưa, đổi màu
  theo theme Editor. Dev đọc đường dẫn trong kết quả tìm kiếm bằng dấu `/`.
- Dev dùng `SettingsTree.Draw`, `SettingsTree.Begin`/`End` hoặc bọc cây Odin
  trong `SettingsPage.Begin` nhận nhãn dài rút gọn bằng ellipsis và tooltip
  chứa tên đầy đủ cùng mô tả gốc. Dev dùng `Section` nhận cùng xử lý cho thanh
  thường, foldout và thanh có checkbox; vùng giá trị và thao tác giữ nguyên.
- Dev dùng `[ValueDropdown]` cùng `[LabelText]`/`[Tooltip]` trong settings nhận
  nhãn rút gọn và tooltip đầy đủ; Inspector thông thường giữ nguyên nhãn.
- Người bảo trì chạy test singleton qua hai phiên Play không reload domain nhận
  kiểm tra chờ hủy bản trùng có deadline theo frame, giữ kiểm instance đầu,
  interface keys, số lần Awake và reset/đăng ký ở phiên thứ hai.
- Người bảo trì import metadata Core nhận file có newline cuối, giữ nguyên GUID.
- Người bảo trì chạy test EditMode để kiểm chuỗi drawer Odin thật và chạy test
  PlayMode có graphics để kiểm tam giác vector ở hai theme có pixel khử răng cưa.

## [5.1.1] - 2026-12-05

### Sửa

- Dropdown `SearchWindow` chỉ nới tối đa gấp đôi bề rộng nút mở, giới hạn trong
  vùng làm việc của màn hình chứa host. Tên quá dài hiện dấu ba chấm khi duyệt
  và tìm kiếm; cột kiểu và chip nhãn vẫn hiển thị, trang tên ngắn giữ nguyên
  bề rộng.

## [5.1.0] - 2026-12-05

### Thêm

- `SearchNode` và `SearchChoice<T>` có property tùy chọn `SecondaryLabel` và
  `BadgeLabel`. `SearchWindow` căn cột phụ thuần văn bản và chip nhãn theo từng
  trang, giữ metadata cạnh tên rút gọn, tìm theo metadata sau tên và thêm nội
  dung này vào tooltip của dòng.
- Bản xem trước của `CodeRename` cung cấp `ReferenceCounts` theo từng file và
  `TotalReferences` bất biến. Số đếm lấy từ các vị trí ghi lại đã gắn với symbol
  trong công cụ chạy ngoài tiến trình, kể cả XML cref, để kiểm tra và xác nhận
  đúng phạm vi trước khi ghi script.

### Sửa

- `SearchWindow` rút gọn tên dài bằng dấu ba chấm khi cửa sổ chạm giới hạn màn
  hình; màu hover theo chuẩn và khác màu chọn bằng bàn phím. Chữ metadata rõ
  hơn trong cả hai theme, kể cả khi hover hoặc chọn, nhưng vẫn phụ so với tên.
- Đổi metadata sau lần tìm đầu sẽ cập nhật khóa và lọc lại kết quả khi giữ nguyên
  truy vấn. Bật hoặc tắt mục cuối có thể kéo trong `OpenOrder` sẽ hiện hoặc ẩn
  cột tay cầm ngay.
- Phép đo cột không hữu hạn dùng bề rộng dự phòng và chỉ thử lại tối đa ba lần;
  chờ khi font chưa sẵn sàng, thay đổi kích thước danh sách hoặc font cho phép đo lại.

## [5.0.0] - 2026-12-05

### Thay đổi

- Dev dùng Singleton nhận đăng ký `ISingleton<T>` có kiểu từ source generator,
  bao gồm nhiều key và key kế thừa. Runtime không dò interface bằng reflection.
- Dev nâng cấp đặt key singleton và lớp chứa key ở mức `internal` hoặc `public`,
  dùng key đóng; base generic trừu tượng vẫn dùng được qua component con đóng kiểu.
  Generator báo `RISEONUTILS004` nếu component không gán được cho key và
  `RISEONUTILS005` nếu key không thể được lớp đăng ký sinh ra truy cập.
- Người phát hành chọn **major 5.0.0** cho ràng buộc compile của key singleton;
  các lời gọi `Ins`, `HasIns`, `ExistIns` và lifecycle giữ nguyên.

### Sửa

- Dev dùng `CodeRename.Preview` nhận kết quả thật khi tiến trình con tự thoát
  đúng lúc hết hạn chờ. Tiến trình treo được kết thúc và thu hồi trước khi báo
  `TimeoutException`; lỗi kết thúc tiến trình được giữ trong `InnerException`.
- Người phát hành phân loại riêng sửa lỗi quản lý tiến trình là **patch**;
  API công khai của `CodeRename` giữ nguyên.

## [4.2.0] - 2026-12-05

### Thêm

- Dev viết UI runtime, mô phỏng hoặc Settings bằng UI Toolkit dùng `IconElement`
  với `IconShape`, `style.color` và `DiskColor` để vẽ icon có đầu nét tròn, scale
  theo vùng nội dung và đĩa tròn tùy chọn, không phụ thuộc glyph của font.
- Người bảo trì dùng định nghĩa path internal chung cho UI Toolkit và uGUI qua
  friend assembly Utils.UI; test EditMode kiểm tâm, bounds và bề rộng nét.
- Người phát hành chọn minor **4.2.0** cho API icon bổ sung; call site cũ giữ nguyên.

### Sửa

- Dev đặt tint bán trong suốt cho `IconElement` nhận alpha đều tại giao điểm
  các nét; đầu nét và góc nối vẫn tròn.

## [4.1.0] - 2026-12-04

### Thêm

- Người viết picker truyền `tooltip` riêng cho từng `SearchChoice<T>`; dòng cây và
  kết quả tìm kiếm dùng cùng tooltip thuần văn bản. Bỏ qua tham số này thì tooltip
  dùng label đã loại thẻ định dạng. API gọi hiện có giữ nguyên.
- Người phát hành dùng minor **4.1.0** cho tham số tùy chọn mới.

## [4.0.2] - 2026-12-04

### Sửa

- Dev đọc XML summary của ObjectSearchWindow dùng chính tả Anh Mỹ `labeled`.

## [4.0.1] - 2026-12-03

### Sửa

- Dev kéo object lên header SectionList khi multi-edit sẽ thêm cuối từng danh sách, giữ thứ tự object và một thao tác Undo/Redo cho mọi target; thả giữa hàng dùng vị trí hợp lệ của từng danh sách.
- Người bảo trì dùng local const PascalCase trong Section; giá trị, API và dữ liệu serialize giữ nguyên.

## [4.0.0] - 2026-12-03

### Thêm

- Dev tạo hướng Custom bằng `new DirectionExt(customAngle)` với góc tính bằng độ, ngược chiều kim đồng hồ từ phía phải; constructor public này được đưa vào cùng bản Core major tiếp theo.

### Sửa

- Dev thêm enum bằng SectionList khi multi-edit sẽ thêm vào từng target còn thiếu, giữ thứ tự enum và không tạo giá trị trùng; menu chọn các giá trị còn thiếu ở ít nhất một target, gộp alias cùng giá trị.
- Dev dùng SectionList.New nhận factory theo từng owner khi bấm + hoặc chọn None; mỗi target nhận instance riêng và cùng một thao tác Undo/Redo.
- Người cài Utils dùng hướng dẫn registry, Git hoặc local hiện hành; README bỏ trạng thái chờ phát hành 2.2.0 đã cũ.

### Thay đổi API và nâng cấp

- Dev nâng lên Core major tiếp theo không tham chiếu các implementation Editor đã chuyển thành internal: AllowGenericsAttributeDrawer/Processor, ChoiceEnumDrawer/PropertyDrawer, ValueDropdownChoiceDrawer, DirectionExtDrawer, EnumLabelAttributeDrawer, RecursiveFoldoutDrawer, ScriptFieldAttributeDrawer, ReplaceTypeMenuDrawer, SectionGroupAttributeDrawer, SectionListAttributeDrawer và SectionReferenceAttributeDrawer.
- Dev tiếp tục dùng attribute trên dữ liệu để Odin/Unity chọn drawer; dùng menu Find References In Scene BETTER và Replace Component thay cho gọi FindReferencesTool/ReplaceComponentTool trực tiếp. Các base, hook và utility công khai khác giữ hợp đồng hiện tại.

## [3.0.0] - 2026-12-02

### Đồng bộ chung

- Người bảo trì dùng launcher, checklist và workflow lint/release cùng revision UPM có kiểm SHA/digest. Dev chạy `python tools/riseon.py check` theo CONTRIBUTING; repo nguồn giữ tooling ngoài archive package.

- Người dùng tra repository nguồn từ metadata package và cài đúng version của manifest trong ví dụ README. Người bảo trì kiểm bytes C# trong worktree, Git blob và archive trước khi phát hành; version giữ nguyên tới bước phát hành.

### Bảo trì

- Người bảo trì xuất tarball từ thư mục con vẫn giữ định dạng source nhờ attributes của từng package; link tài liệu giữa các package dùng URL độc lập.

- Người bảo trì nhận metadata repository đúng thư mục và source C# có BOM, CRLF, không newline cuối; tài liệu cài đặt dùng phiên bản trong manifest.

### Thêm

- `[SectionGroup(ToggleShuts = true)]` (và tham số `toggleShuts` của `Section.Foldout`): ô
  `Toggle` không tick thì mục đóng hẳn, gập lại và không mở ra được; tick vào thì mục mở ra và
  gập mở như thường. Cho tính năng mà thiết lập vô nghĩa khi tắt.

### Sửa

- Dev dùng CodeRename nhận tham chiếu bằng identity của symbol Roslyn, gồm `using static`, alias, generic/nested, `nameof`, argument của attribute và XML `cref`; chọn enum trong generic type đã đóng sẽ đổi member trên mọi construction của cùng định nghĩa.
- Người bảo trì tìm helper chỉ phục vụ một hàm ngay cuối hàm đó dưới dạng static local nhận context/dữ liệu tường minh, gồm các helper Editor, runtime và source generator; callback giữ đúng delegate khi đăng ký và gỡ event.

- Dev đặt tên pause handler hoặc namespace bằng keyword C# vẫn nhận mã đăng ký hợp lệ; generator dùng tên metadata mã hóa ổn định cho hint và class đăng ký.
- Dev dùng CodeRename với enum hoặc kiểu bao/namespace có tên keyword nhận đủ preview và chỉ đổi member của đúng type trong đúng assembly.
- Dev đọc IntelliSense nhận các ý XML trọn vẹn; HelpBox mô tả nút tự xuống hàng và độ rộng dùng để tính bố cục, không cam kết độ rộng tối thiểu.

- Dev khóa danh sách bằng DisabledScope sẽ chặn drop và hủy lựa chọn enum/object đang chờ; bật lại không chèn lựa chọn cũ. Gap/highlight được dọn khi disable giữa lượt kéo.
- Dev kéo object vào danh sách nhận gap và độ dịch dòng theo point nguyên trong từng frame animation; trạng thái easing vẫn liên tục.
- Dev đọc tài liệu chỉ nhận hướng dẫn API công khai; README con giữ hướng dẫn tích hợp thay cho bảng tham số và mặc định.

- Dev dùng Undo có thể tách parent về root; Replace Component kiểm field đích và thu hồi object tạm cả khi lỗi.
- Dev dùng settings được báo đúng key Resources lồng/Editor và có thể di chuyển asset khi thư mục đích chưa có.
- Inspector multi-edit cập nhật toàn bộ target; picker giữ cả main/subasset và đóng popup ordered sẽ gỡ event Undo.
- Drawer flags xử lý ulong bit 63 và kiểu signed; DirectionExt lấy góc preset khi chuyển Custom và không sửa khi disabled.
- Settings hẹp xếp nút HelpBox thành hàng; tab/nhãn dùng ellipsis, layout animation nhận point nguyên.
- Generator từ chối constructor protected/private protected; đăng ký pause handler trùng báo lỗi thay vì ghi đè.
- Capture Game View dùng menu RiseOn/Utils và được compile cho mọi Editor.

### Thay đổi API và nâng cấp

- Dev thay `CodeRename.Find/Members(string, renames)` bằng `Preview(typeof(T), renames)` trước khi sinh lại T,
  hiển thị `plan.Paths`, rồi gọi `Apply(plan)` từ nút Refactor riêng. Import/Apply dữ liệu không tự sửa script.
- Dev dùng `AdditionalAttributes` trên wrapper thay cho sửa `ForwardAttributeProcessor.ValueAttributes/CollectionAttributes`.
  Processor, HoverUtils và CaptureGameViewTool là chi tiết Editor nội bộ.
- Dev dùng callback `onFold(open, alt)` của foldout SessionState để truyền Alt+click xuống mọi con.
  Consumer phải compile lại vì overload SessionState nhận thêm tham số callback thứ tám.
  Delegate giữ chữ ký bảy tham số phải bọc lời gọi bằng lambda hoặc đổi sang chữ ký tám tham số có callback.
- Dev kế thừa SearchWindow và override OnDestroy phải gọi base; không cần đổi dữ liệu serialize.

## [2.1.0] - 2026-11-27

### Thêm

- `PlatformMarks`: icon Android và Apple của Unity (như Build Profiles), thay cho chữ
  Android, iOS ở chỗ giá trị hai nền tảng đứng cạnh nhau; `Width` là bề rộng phần hình
  thật của icon.
- `ChoiceSearchWindow.OpenOrder`: drop-down chọn nhiều có thứ tự, kéo dòng để đổi thứ tự.
- `SearchWindow.AllowReorder`, `SearchWindow.MoveRows`: cho cửa sổ riêng kéo đổi thứ tự dòng,
  các dòng trượt tới chỗ mới.
- `RepaintUtils.Request()`: vẽ lại cửa sổ đang vẽ GUI ở tick kế tiếp, kể cả Project Settings.

### Sửa

- Hiệu ứng trên trang Project Settings (gập mở, trượt tab, cặp ô Android/iOS chuyển giữa một
  và hai dòng, vòng quay) đứng giữa chừng tới khi chuột di; giờ chạy hết một mạch.

### Đổi

- `PlatformFieldUtils` đặt icon nền tảng trước mỗi ô thay cho chữ Android, iOS.
- `DeferredSave` chờ cả khi drop-down của `SearchWindow` đang mở, nên một loạt thay đổi trong
  drop-down chỉ ghi file một lần khi nó đóng.

## [2.0.0] - 2026-11-26

Bản lớn vì `PackageJobs` và `PackAdapters` bỏ tham số `owner` (xem Đổi): pack gọi chúng
phải sửa theo.

### Thêm

- `IEditorPauseHandler`: dừng game trong Editor ở chỗ máy thật dừng Unity. Pack gọi
  `IEditorPauseHandler.Pause()` / `Resume()` (lồng nhau được đếm); game không có lớp
  riêng thì `Time.timeScale` về 0 và âm thanh dừng. Game tự định nghĩa cách dừng bằng
  một lớp cài `OnPause` / `OnResume`; source generator của pack tìm và đăng ký lớp đó,
  analyzer báo lỗi `RISEONUTILS001`-`003`. Ngoài Editor hai hàm không làm gì, chỉ in
  một warning mỗi lần chạy.
- `Section.CutLabel`: style nhãn một dòng, cắt bằng "…" khi hẹp, cho chữ trên dòng tự đặt.
  Dòng vòng chờ khi `PackageRow` đang đổi phiên bản dùng nó thay vì xuống dòng tràn khỏi
  dòng.
- `[NoRowShade]` và `SectionRows.Shaded`: danh sách `[SectionList]` (hay `EnumMap` của
  `com.riseon.serializables`) không tô sọc xen kẽ, cho dòng mà mỗi dòng là một mục riêng.
- `SettingsIssue.Info(message, fixLabel, fix)`: hộp thông tin đầu trang settings cho
  một điều về cách thiết lập đang chạy, không phải chỗ thiếu (như pack đang chạy lớp
  mặc định thay cho lớp game chưa có), hộp có icon thông tin, có thể kèm một nút.
  `IsInfo` đúng với nó; nó không dừng build, và build check của pack tạo nó phải bỏ nó
  khỏi các cảnh báo in ra.

### Đổi

- Mục có ô tick trên thanh (`Section.Foldout` với `toggle`, `Toggle` của
  `[SectionGroup]`): khi chưa tick vẫn gập mở và sửa được như mọi mục, để điền thiết
  lập trước khi bật. Trước đó mục chưa tick không mở được.
- Thanh có ô tên (`titleField` của `Section.Foldout`, `TitleField` của `[SectionList]`, như
  plan collapsible): bấm vào phần trống của cột tiêu đề sau ô tên cũng gập mở, như thanh
  thường; trước đó chỉ mũi tên gập mở.
- Nút trong hộp báo (`HelpBoxUtils.Draw`) rộng ít nhất `ButtonWidth`, nút có nhãn dài
  hơn thì rộng theo nhãn, thay vì cắt nhãn.
- Hộp báo có nút (`HelpBoxUtils.Draw`): khi để nút xuống dưới chữ thì hộp thấp hơn, như
  trong cửa sổ hẹp, nút xuống góc phải dưới chữ và chữ chiếm cả bề ngang hộp; đổi theo
  ngay cả khi đang kéo cửa sổ.
- `PackageJobs`: nút đã bấm (Install, Update, Uninstall, Update All, chọn phiên bản) quay
  vòng chờ tại chỗ cho tới khi Package Manager xong, rê chuột hiện việc đang chạy; dòng
  vòng chờ riêng trong mục bỏ. Nút khởi động thay đổi package vẽ bằng
  `PackageJobs.Button(rect, label, key)`; control khác gọi `Press(key)` và hỏi `Spins(key)`.
  `Change(what, add, remove)`, `Begin(what)` và `new PackAdapters(core, all)` không nhận
  `owner` nữa; `DrawRunning(owner)` và `PackAdapters.Owner` bỏ. Pack gọi chúng thì bỏ
  `owner`, bỏ lời gọi `DrawRunning`, và vẽ nút thay đổi package bằng
  `PackageJobs.Button`.

### Sửa

- Mở drop-down chọn giá trị (`ChoiceSearchWindow`, mọi ô enum của trang settings) từ
  trong một danh sách, như ô loại của sản phẩm IAP, không còn làm Console báo
  `EndLayoutGroup: BeginLayoutGroup must be called first`: cửa sổ drop-down đo và mở ra
  sau lượt vẽ của trang, thay vì vẽ chen giữa lượt đó.
- Trang settings vẽ lại ngay khi drawer Odin xin thêm một lượt (`GUIHelper.RequestRepaint`),
  như cửa sổ của Odin vẫn làm. Trước đó trang chờ tới lần rê chuột kế tiếp, nên mở một mục
  có ô trên thanh (như Weight của plan collapsible) có lúc thấy ô đó nằm lệch ở chỗ cũ.
- Ô trên thanh của một dòng `[SectionList]` (như Weight của plan collapsible) đi cùng
  thanh trong lúc một mục phía trên gập mở, thay vì nháy về chỗ của lượt vẽ trước.
- Ô tên trên thanh (`TitleField` của `[SectionList]`, như tên plan collapsible) không còn
  tràn qua cột giá trị khi cửa sổ hẹp tới mức cột nhãn dưới 120 điểm: ô co theo cột.
- Kéo đổi chỗ trong danh sách (`SectionRows`): một mục cao hơn các mục khác, ví dụ mục đang
  mở ra, giờ kéo qua được các mục thấp. Trước đó nó dừng tại chỗ khi chạm đầu hay cuối danh
  sách, vì danh sách so tâm của mục đang kéo; giờ so mép trên khi kéo lên, mép dưới khi kéo
  xuống.

## [1.0.18] - 2026-11-20

### Đổi

- Ô chọn kiểu enum của `[EnumLabel]` mở `ChoiceSearchWindow` như mọi ô chọn khác của các
  pack RiseOn: có ô tìm kiếm, kiểu đang chọn được tô sẵn; trước đó là cửa sổ chọn kiểu
  của Odin.
- Cần Unity 6000.3, bản đang dùng để phát triển: `package.json` ghi `unity`, nên Package
  Manager không cài pack vào project Unity cũ hơn.

## [1.0.17] - 2026-11-20

### Thêm

- `[SectionList]` có `TitleField` (ô nhập tên của đối tượng chứa list ở chỗ tiêu đề) và `BarField`
  (một member của đối tượng chứa list, kèm nhãn, ở cột giá trị trên thanh): một phần tử của list
  ngoài thành một list có tên và giá trị trên thanh, như plan gồm các bước.
- `Section.Foldout(property, ...)` có `titleField`: ô nhập ở chỗ tiêu đề, chỉ mũi tên gập mở.
- `SettingsIssue`: lỗi cấu hình của trang settings, vẽ thành hộp báo có nút sửa và nút **Edit**.
- `SettingsFocus`: đưa trang tới một ô (mở mục đang gập, cuộn tới, click vào ô hay nhãn của nó);
  `PlatformFieldUtils.Draw` nhận `asset`, `androidPath`, `iosPath` để báo hai ô của nó.
- `PackAdapters`, `PackageRow`, `PackageJobs`: phiên bản và nút Install, Update, Uninstall, Update All
  của các adapter của một pack, như cửa sổ Package Manager, để trang settings của pack vẽ thành dòng
  hay lên thanh; `PackageJobs` chạy từng thay đổi package một.
- `CodeRename`: đổi tên thành viên của một kiểu sinh ra ở các script dưới `Assets` và package
  embedded gọi `Type.ten`; `SettingsFocus.Asset` cho trang biết yêu cầu nào đang chờ để mở phần
  nó tự gập.

### Sửa

- List nằm trong một mục, mà mục đó nằm trong dòng của một list khác (như list sự kiện trong dòng của
  một dịch vụ), giữ lề trái của mình; trước đó nó coi mình là list lồng thẳng trong dòng nên bỏ lề, và
  chữ None của list rỗng dính mép khung.
- Mục có ô tick trên thanh (`Toggle` của `[SectionGroup]`, `toggle` của `Section.Foldout`): bấm
  tiêu đề chỉ gập mở, ô vuông mới bật tắt; trước đó tiêu đề là nhãn của ô tick nên bấm vào thì
  vừa bật tắt vừa gập mở.
- Mũi tên gập của field bên trong `Section` (như một class Odin gập mở) nằm trong khung cả trong
  Inspector của component; trước đó `hierarchyMode` của Inspector đẩy nó ra ngoài bên trái.
- `[SectionReference]` của giá trị không có field nào để hiện chỉ còn thanh, bỏ mũi tên gập mở
  vốn không mở ra gì.

## [1.0.16] - 2026-11-20

### Sửa

- Mũi tên gập của `Section` (và `[SectionGroup]` gập được hay có toggle) nằm trong thanh cả trong
  Inspector của component; trước đó Inspector bật `hierarchyMode` nên mũi tên lòi ra ngoài bên trái.

## [1.0.15] - 2026-11-19

### Thêm

- Bộ giao diện chung cho trang settings và inspector của các pack RiseOn (Editor): `SettingsPage`
  (lề và cột nhãn như trang Player), `SettingsTree` (cây Odin của asset settings, có Undo và lưu),
  `SettingsAssetUtils` (tìm, tạo, chuyển asset settings vào Resources), `SettingsAssetInspector`
  (inspector của asset chỉ có nút mở trang), `Section` (mục có thanh, viền bo, gập mở với fade của
  Odin, nút và giá trị trên thanh), `SectionRows` (dòng của danh sách: sọc như list Odin, dòng được
  chọn và cú nhấn để chọn, tay nắm kéo đổi chỗ và nút × trong hai ô vuông đối xứng), `SectionTabs` (tab nền tảng,
  trượt khi đổi), `PlatformFieldUtils` (cặp ô Android, iOS, tùy chọn một nút bật/tắt riêng liền
  sau mỗi ô), `HelpBoxUtils` (hộp báo có một hay
  nhiều nút sửa), `ScriptUtils`, `SpinnerUtils` (vòng quay chờ), `PixelUtils`, `HoverUtils`. Xem
  [Trang settings](Editor/Utils/README.md#trang-settings).
- Attribute cho lớp dữ liệu: `[SectionGroup]` gom member thành một mục, thay `[FoldoutGroup]`, có
  `Toggle` cho mục bật tắt bằng ô tick trên thanh; `[SectionList]` vẽ list thành mục có +, × và kéo
  đổi chỗ, list enum là tập hợp, `New` cho phần tử mới có giá trị riêng; list object nhận object
  kéo từ Project hay Hierarchy vào đúng chỗ thả (thả lên thanh thì vào cuối) và mở cửa sổ chọn
  object khi bấm + (chọn None thì thêm một dòng trống, hay phần tử `New` cho), `Drop` và `Pick`
  cho list của kiểu bọc object; `[SectionReference]` vẽ một `[SerializeReference]` mà Editor tự
  chọn lớp thành mục có script trên thanh; `[ScriptField]` hiện một `Type` như ô Script của
  component.
- `ChoiceFieldUtils` và drawer cho mọi enum, của Odin lẫn Unity, và cho `[ValueDropdown]` của
  Odin trên một giá trị: ô mở drop-down `ChoiceSearchWindow` thay menu hệ thống và ô chọn của
  Odin; có ô tìm từ 11 lựa chọn, `[Flags]` bật tắt từng cờ. `ChoiceFieldUtils.Value` cho danh
  sách giá trị có tên.
- `DeferredSave`: lưu asset của trang settings khi không còn ô chữ nào đang gõ, để gõ không khựng.
  `AssetFindUtils`: giữ kết quả `FindAssets` tới khi project đổi.
- `ChoiceSearchWindow.Open`, `OpenToggles` nhận `search`: `false` bỏ ô tìm cho danh sách ngắn,
  phím mũi tên và Enter vẫn chọn.
- `SearchChoice` nhận `actionLabel` và `action`: một nút cuối dòng, kể cả dòng bị khóa, như
  **Install** cho lựa chọn cần cài trước; bấm thì chạy `action` và đóng cửa sổ, không chọn gì.

### Đổi

- Drop-down của cửa sổ tìm kiếm: cách field một khoảng bằng khoảng giữa hai field; mở thì phóng
  ra ngay, đóng thì thu về cả khi bấm lại field hay bấm sang cửa sổ khác. Trên Editor Windows: góc
  bo bằng góc của field, lúc thu về vẫn nằm trên mọi cửa sổ như một menu nên không chớp, không có
  tiêu đề, ô tìm hay tab thì chỉ còn danh sách.
- Alt+click foldout: mục `Section.Foldout(property, ...)` cũng gập mở theo.
- `Singleton`: hai field là mục *Singleton* gập sẵn. Cảnh báo của `[EnumLabel]` vẽ bằng
  `HelpBoxUtils`.
- `RectFieldUtils`: enum vẽ bằng `ChoiceFieldUtils`.
- `ForwardAttributesTo`: bộ mặc định chuyển thêm các attribute về object, tham chiếu, số, chuỗi,
  enum, màu, `SuffixLabel`; `ListDrawerSettings`/`TableList`/`TableMatrix` chỉ chuyển khi chính
  wrapper bọc danh sách. Project thêm kiểu cho mọi wrapper qua
  `ForwardAttributeProcessor.ValueAttributes`/`CollectionAttributes`.

## [1.0.14] - 2026-11-06

### Thêm

- `SearchChoice.HasNextStep`, `SearchNode.HasNextStep`: dòng dẫn tới một danh sách tiếp theo
  (`Present`, `ShowNext`) hiện mũi tên như thư mục, phím mũi tên phải chọn nó.

## [1.0.13] - 2026-10-30

### Sửa

- Drop-down chọn nhiều bước: bấm chuột vào một mục mở bước sau (`Present`, `ShowNext`) không còn
  đóng cửa sổ. Cửa sổ trả focus về ô tìm khi sang bước sau, và danh sách mất focus lúc đó không
  còn bị hiểu là bấm ra ngoài.
- Drop-down đang mở ra hay thu lại: vẽ lại cả hai cửa sổ ở mọi bước, thêm một lần sau bước cuối,
  nên lúc dừng không còn khe hở giữa hai cửa sổ hay ô tìm bị cắt. Cửa sổ chỉ hiện đúng cỡ mới từ
  lần vẽ sau khi đổi cỡ.
- Drop-down mở lên trên: bỏ đường kẻ thừa dưới dòng tiêu đề.

## [1.0.12] - 2026-10-29

### Thêm

- `RectFieldUtils` (Editor): vẽ giá trị một `InspectorProperty` trong rect cho sẵn, có dấu
  override của prefab và Undo; enum mở drop-down tìm kiếm, `[Flags]` bật tắt từng cờ; `Split`
  chia cột giá trị làm hai nửa thẳng hàng.
- `DirectionExt`: một hướng (`Left`, `Right`, `Up`, `Down`) hoặc `Custom` với một góc tính
  bằng độ; `ToVector2()` trả về vector độ dài 1. Inspector của Odin vẽ trên một dòng, góc
  `Custom` xoay bằng cách kéo một mũi tên, cạnh ô nhập số độ.
- `[AllowGenerics]`: cho ô chọn kiểu của field `[SerializeReference]` có cả lớp generic
  mà Odin không suy ra được tham số, và dựng kiểu bằng cách chọn từng tham số, lồng sâu
  bao nhiêu cũng được. Gắn ở field, hoặc ở class/interface để áp cho mọi field kiểu đó.
  Kế thừa và viết `Accepts` để lọc tham số, `GetDisabledReason` để làm xám kiểu không
  dùng được kèm lý do. Tham số mà kiểu của field quyết định được suy sẵn, theo đúng vị trí
  trong khai báo và qua variance (`in`, `out`), nên chỉ hỏi phần còn thiếu.
  Mọi bước chọn nằm trong một `ChoiceSearchWindow` dạng drop-down, chuyển bước không đóng
  cửa sổ; kiểu xếp thư mục theo `[TypeRegistryItem]` như Odin, còn lại theo namespace.
- Cửa sổ tìm kiếm: `ChoiceSearchWindow` chọn một trong các `SearchChoice<T>` dựng bằng code,
  thư mục theo dấu `/` trong đường dẫn; `SearchNode.AddInFolder` và `SortFoldersFirst` dựng và
  xếp cây theo đường dẫn; mọi cửa sổ cụ thể nhận `mode`; `SearchWindowMode.DropDown` mở cửa sổ dạng drop-down gắn dưới
  nút, rộng bằng nút, cao vừa số dòng, có dòng tiêu đề; `SearchNode.DisabledReason` làm mờ một
  dòng kèm lý do và chặn chọn nó; lớp con gọi `ShowNext` để sang bước sau trong cùng cửa sổ.
  Tìm kiếm khớp cả tên thư mục bên trên, hiện đường dẫn và tô đậm chữ khớp trong kết quả, có cả
  thư mục để trượt vào; drop-down đổi chiều cao mượt và hiện danh sách mờ dần; đổi tab có hiệu ứng
  trượt; màn chờ chỉ hiện khi dựng danh sách quá 250 ms; `onCanceled` khi đóng mà chưa chọn.
  Drop-down cuộn xuống từ dưới nút khi mở và cuộn lên khi đóng; `SearchChoice.FolderIcon` cho thư
  mục chứa choice một icon riêng (như icon GameObject), `AddInFolder` trả về thư mục đã thêm vào.
  Bấm lại đúng nút đã mở drop-down thì chỉ đóng nó, không mở lại và không tính là hủy.
  `GenericTypePicker.Pick` nhận tiêu đề cửa sổ, như tên field; `ChoiceSearchWindow.Open` nhận giá trị
  đang chọn để làm nổi và cuộn tới khi mở; `ChoiceSearchWindow.OpenToggles` chọn nhiều, mỗi lần chọn bật
  tắt một lựa chọn có dấu tích, cửa sổ vẫn mở.
  Drop-down là hai cửa sổ ghép liền: dòng điều khiển (tiêu đề, ô tìm, tab) và danh sách. Cạnh
  dòng điều khiển bám vào lúc mở đứng yên suốt chuỗi bước, chỉ cạnh đối diện co giãn, hết chỗ
  mới dời; không đủ chỗ dưới nút thì mở lên trên và đảo cả khối (ô tìm ở dưới, danh sách xếp
  ngược), không bên nào đủ thì đè lên field. Cao vừa số dòng tới hết màn hình, gõ tìm thì co
  giãn theo số kết quả; thanh cuộn chỉ hiện khi danh sách đã dừng mà vẫn còn dòng. Mở thì dòng
  điều khiển rồi danh sách phóng ra, đóng thì ngược lại; nhấn chuột ra ngoài hay editor mất focus
  thì đóng ngay lúc nhấn. `title` rỗng thì không có dòng tiêu đề; cột icon chỉ có khi có dòng
  mang icon (`SearchNode.HasIcon`). `SearchChoice<T>.None()` thêm dòng chọn giá trị trống, tên
  "Null" khi kiểu nhận null, "Default" khi không.
- Alt+click foldout bất kỳ trong Inspector của Odin mở hay gập cả nhánh bên dưới
  (`RecursiveFoldoutDrawer`); `InspectorPropertyUtils.SetExpandedRecursively` cho drawer tự làm.
- *Replace Type* (chuột phải field `[SerializeReference]`, giá trị `SerRef` hay phần tử
  `ListSerRef`): đổi giá trị sang kiểu khác, giữ field cùng tên và giá trị con
  `[SerializeReference]`, trỏ các field dùng chung sang giá trị mới. Danh sách kiểu như ô chọn
  của Odin, có thêm lớp generic khi field có `AllowGenerics`. `[HideReplaceType]` bỏ mục này ở
  field hay kiểu không đổi được bằng cách chép field.

## [1.0.11] - 2026-10-23

### Thêm

- `CollectionUtils.TryIndexOf`: `IndexOf` theo dạng `Try`, không tìm thấy thì trả `false`
  thay vì `-1`: `if (list.TryIndexOf(item, out var index))`.

## [1.0.10] - 2026-10-21

### Đổi

- Các hàm của `LogUtils` thêm tiền tố `With`: `WithLog`, `WithLogWarning`, `WithLogError`,
  `WithLogAssertion`, `WithLogException` và các bản `With…Format`, đọc thành câu:
  `return false.WithLogError("...")`.
- `Singleton` chỉ ném exception khi kiểu đăng ký không khớp, không log thêm lỗi trùng.

## [1.0.9] - 2026-10-20

### Đổi

- `ValueUtils.Exchange` và `StructUtils.Exchange` trả giá trị cũ thay vì đưa ra qua `out`, như
  `std::exchange` của C++, nên dùng được trong biểu thức: `current.Exchange(next).Dispose()`.

## [1.0.8] - 2026-10-20

### Thêm

- `LogUtils`: bộ hàm `Debug.Log` (`Log`, `LogWarning`, `LogError`, `LogAssertion`, `LogException`
  và các bản `Format`) viết thành extension trên giá trị cần trả về. Mỗi hàm log như hàm cùng tên
  của `Debug` rồi trả lại chính giá trị đó, để câu thoát sớm gọn trong một dòng:
  `return false.LogError("Config is not loaded.");`.
- `ValueUtils.Exchange(ref target, value, out previous)`: gán giá trị mới và trả giá trị cũ qua
  `out`, dùng cho mọi kiểu.
- `StructUtils`: extension sửa thẳng biến struct, có `Exchange` gọi trên biến
  (`state.Exchange(next, out var previous)`).

### Đổi

- `RaiseTo` / `LowerTo` chuyển từ `ValueUtils` sang `StructUtils`. Lời gọi dạng extension
  (`score.RaiseTo(next)`) không phải sửa; lời gọi dạng tĩnh `ValueUtils.RaiseTo(ref x, y)` đổi thành
  `StructUtils.RaiseTo(ref x, y)`.

## [1.0.7] - 2026-10-14

### Đổi

- Tên hiển thị trong Package Manager thành `RiseOn Utils`, để khỏi lẫn với package khác cũng tên `Utils`.

## [1.0.6] - 2026-09-28

### Đổi

- `HandleUtils.GetMatrix` / `SetMatrix` gộp thành property `HandleUtils.matrix`, như `Handles.matrix`.
- `HandleUtils.DrawRect` đưa hai màu ra sau bốn góc: `DrawRect(c0, c1, c2, c3, faceColor, outlineColor)`.
- Độ dày mặc định của các đường `HandleUtils` (`width`, `outlineWidth`) từ `1` lên `3`.
- Đường `HandleUtils` bù lại phần alpha mà `Handles.DrawAAPolyLine` tự giảm (còn 75%), nên màu ra
  đúng màu truyền vào.
- `GizmoUtils`: khớp gắt hơn 120° thì viền mặt ngoài vát thay vì kéo mũi nhọn ra xa nét.

### Thêm

- `HandleUtils.DrawLine`, `DrawPath`, `DrawWireCircle`, `DrawWireCapsule`: đường khử răng cưa không
  viền, dày theo pixel màn hình; hình tròn và capsule có tùy chọn `cross` vẽ thêm đường chữ thập.
- `HandleUtils.DrawRect` nhận `Vector3[]` bốn góc hoặc `Rect`.

## [1.0.5] - 2026-09-28

### Đổi

- `HandlesUtils` đổi tên thành `HandleUtils` (GUID file giữ nguyên); code gọi tên cũ phải đổi theo.

### Thêm

- `HandleUtils.DrawOutlinedLine`, `DrawOutlinedPath`, `DrawOutlinedWireCircle`: đường vẽ đè lên một
  đường rộng hơn màu viền, độ dày và viền tính bằng pixel màn hình, không cấp phát.
- `GizmoUtils` với cùng ba hàm, vẽ bằng `Gizmos` nên theo `Gizmos.matrix` và nút bật/tắt Gizmos;
  viền 1 pixel mỗi bên, gấp theo góc ở mỗi khớp.

## [1.0.4] - 2026-09-26

### Đổi

- `ToUpperFirst` đổi tên thành `UpcaseFirst`; code gọi tên cũ phải đổi theo.

### Thêm

- `DowncaseFirst`, `UpcaseLast`, `DowncaseLast`: cùng họ với `UpcaseFirst`, đổi hoa / thường ở ký
  tự đầu hoặc cuối theo văn hóa bất biến.

## [1.0.3] - 2026-09-26

### Đổi

- `Singleton.duplicateAction` bỏ `FormerlySerializedAs`: scene và prefab còn lưu tên cũ `onDuplicate`
  hoặc `destroyDuplicateTarget` phải đổi key thành `duplicateAction`, không thì giá trị về mặc định
  (*Destroy Game Object*).

## [1.0.2] - 2026-09-26

### Đổi

- Field `onDuplicate` của `Singleton` đổi tên thành `duplicateAction` (Inspector: *Duplicate Action*).
  Dữ liệu cũ vẫn đọc được nhờ `FormerlySerializedAs`.

## [1.0.1] - 2026-09-25

### Sửa

- Thiếu Odin Inspector, hoặc thiếu define `ODIN_INSPECTOR` ở nền tảng đang chọn, thì project
  chỉ báo một lỗi rõ ràng từ assembly `RiseOn.Utils.Requirements` thay vì hàng loạt lỗi biên dịch.
  Các assembly dùng Odin có thêm `defineConstraints: ODIN_INSPECTOR`.

## [1.0.0] - 2026-09-23

### Thêm

- `Singleton<T>` / `ISingleton<T>`, truy cập được qua lớp hoặc qua interface.
- `Bounds2D`.
- Lớp tiện ích đuôi `Utils`, phần lớn là extension: Vector, Transform, Color,
  Collection (có push / pop / peek hai đầu cho `IList<T>`), Random, Object, String
  (có các hàm `TagXX()` bọc thẻ rich text), Undo, UnityEvent, Handles, Math, Polygon,
  Value (`Swap`, `RaiseTo`, `LowerTo`).
- Attribute `EnumLabel` và `ForwardAttributesTo` (cần Odin Inspector).
- Tool Editor: Capture Game View, Find References In Scene BETTER, Replace
  Component, cửa sổ tìm kiếm component / object, `InlineEditorImitator`,
  `PrefabUtils`.
- Cửa sổ tìm kiếm viết bằng UI Toolkit: danh sách chỉ dựng các dòng đang hiện,
  icon chỉ nạp khi dòng hiện ra (`SearchNode.IconLoader`), cây component dựng một
  lần mỗi lần domain reload, kết quả tab Assets giữ lại tới khi có asset thay đổi.
  Tìm kiếm không còn khớp nhầm vào thẻ rich text như `color`. Mở dạng aux window
  như cửa sổ Select Object của Unity: dời bằng thanh tiêu đề, đổi cỡ bằng mép, nhớ
  cỡ theo từng loại cửa sổ. Style nằm trong `SearchWindow.uss`, màu theo theme Unity.
- Tìm kiếm mờ bằng `FuzzySearch` của Unity Search và xếp hạng kết quả: khớp ở tên
  (`SearchNode.SearchName`) trước khớp ở đường dẫn, từ trùng hẳn trước tiền tố.
- `ObjectSearchWindow` tô sẵn giá trị đang gán (`current`), nhớ tab theo kiểu lọc,
  ghi kiểu trên dòng asset, hiện sub-asset bằng tên của nó, quét cả component con
  trong prefab, và liệt kê GameObject khi lọc `GameObject` hay `Object`.
- `ComponentSearchWindow` chỉ liệt kê thứ Add Component của Unity cho gắn, xếp theo thư mục của
  menu Component.
