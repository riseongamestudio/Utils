# Utils

[← RiseOn.Utils](../../README.md)

Lớp tĩnh đuôi `Utils`, tất cả trong namespace `RiseOn.Utils`. Phần lớn là
extension method, gọi thẳng trên đối tượng; phần còn lại gọi theo tên lớp.

- [Vector và Transform](#vector-và-transform)
- [Đa giác](#đa-giác)
- [Collection và Random](#collection-và-random)
- [Undo](#undo)
- [UnityEvent](#unityevent)
- [HandleUtils](#handleutils)
- [GizmoUtils](#gizmoutils)
- [MathUtils, ValueUtils và StructUtils](#mathutils-valueutils-và-structutils)
- [Rich text](#rich-text)
- [Log](#log)

## Vector và Transform

`VectorUtils`, `TransformUtils`. Các hàm theo trục nhận chỉ số như indexer của
vector: `0` là x, `1` là y, `2` là z, `3` là w. Đọc hay ghi một trục của biến thì dùng
thẳng `v[i]`.

`With`, `Mul`, `Div` có cho cả `Vector2`, `Vector3`, `Vector4`, `Vector2Int`,
`Vector3Int`, kể cả kiểu mà Unity đã có toán tử, để cách gọi giống nhau ở mọi kiểu.
`Div` của kiểu `Int` chia nguyên, làm tròn về 0; muốn giữ phần lẻ thì truyền vector
thực (`cell.Div(new Vector2(2, 2))` trả `Vector2`). `SwapXY` có cho `Vector2` và `Vector2Int`.

Swizzle: mọi thứ tự của các thành phần khác nhau, trả về vector mới. Hai thành phần ra
`Vector2`, ba ra `Vector3`, bốn ra `Vector4` (kiểu `Int` ra kiểu `Int`). Không có bộ lặp
như `XX`:

```csharp
Vector2 ground = position.XZ();      // bỏ y
Vector3 flipped = position.ZYX();
Vector4 reversed = tangent.WZYX();  // tangent là Vector4
```

`TransformUtils` sửa một hay hai thành phần của `position`, `localPosition`,
`localScale`, `eulerAngles`, `localEulerAngles`, giữ nguyên phần còn lại:

Đủ ba trục thì dùng thẳng thuộc tính: `transform.position = v`, `transform.position += v`.

```csharp
transform.SetPositionXY(target);            // đặt x, y, giữ nguyên z
transform.SetLocalPositionXY(Vector2.zero);
transform.AddPosition(1, 0.5f);             // dời theo y
transform.SetLocalEulerAnglesZ(90);         // xoay 2D
transform.AddLocalScaleX(-0.1f);
child.ResetLocalValues();                   // localPosition 0, localRotation identity, localScale 1

var flat   = transform.position.With(2, 0);    // bản sao đổi z, dùng được trong biểu thức
var ratio  = size.Div(baseSize);               // chia từng thành phần
var area   = cell.Mul(gridSize);               // nhân từng thành phần
var turned = gridSize.YX();                    // Vector2 / Vector2Int đảo x và y
```

`SwapXY()` sửa thẳng biến (extension `ref`), nên chỉ gọi được trên biến, không gọi
trên property.

## Đa giác

`PolygonUtils`. Nới đa giác đóng, vd. cho `PolygonCollider2D`:

```csharp
var path = new List<Vector2> { a, b, c, d };   // đỉnh theo chiều kim đồng hồ
path.Inflate(0.1f);                            // mỗi cạnh dời ra 0.1, song song cạnh cũ; số âm thì thu vào
polygon.SetPath(0, path);
```

Đỉnh xếp ngược chiều kim đồng hồ thì đa giác bị thu vào.

## Collection và Random

`CollectionUtils`, `RandomUtils`.

```csharp
var clip  = clips.RandomInside();                     // phần tử ngẫu nhiên của mảng / list
var delay = new Vector2(0.5f, 1.5f).RandomInside();   // số ngẫu nhiên trong khoảng
var spawn = spawnArea.RandomInside();                 // điểm ngẫu nhiên trong BoxCollider2D (tọa độ world)
var point = center.RandomInCircle(2f);                // điểm ngẫu nhiên trong hình tròn
var speed = 3f.RandomSign();                          // 3 hoặc -3

if (items.IsEmpty()) { /* ... */ }                    // mọi tập hợp, kể cả biến kiểu IList / ICollection
if (items.TryIndexOf(item, out var index)) { /* ... */ } // IndexOf dạng Try: không thấy thì false thay vì -1

foreach (var cell in grid.IEIndex2D())                // duyệt mọi ô của mảng 2 chiều, không cấp phát
    grid.ElementAt(cell) = null;                      // ElementAt trả ref, gán thẳng được

foreach (var cell in CollectionUtils.IEIndex2D(0, width, 0, height)) { /* ... */ }
```

Dùng `IList<T>` như hàng đợi hai đầu:

Với `List<T>`, các hàm ở đầu (`PushFront`, `PopFront`) phải dời mọi phần tử còn
lại nên tốn O(n); các hàm ở cuối là O(1).

## Undo

`UndoUtils`. Dùng khi code (nút Odin, `OnValidate`, tool Editor) sửa object trong
Edit mode:

```csharp
target.RecordForUndo();              // trước khi sửa
target.name = "Renamed";
target.MarkDirty();                  // sau khi sửa

transform.EditUndo(t => t.SetPositionX(1));   // ghi Undo, sửa, đánh dấu dirty trong một lời gọi
var go = UndoUtils.CreateGameObjectUndo("Anchor");
go.transform.SetParentUndo(transform);          // như SetParent
var col = go.AddComponentUndo<BoxCollider2D>();
```

- `RecordForUndo` / `MarkDirty` bỏ qua khi đang Play và bị xóa khỏi bản build
  cùng các tham số.
- uGUI có sẵn extension public `MarkDirty(this Object)` trong namespace `TMPro`, nên
  file nào có `using TMPro;` gọi `obj.MarkDirty()` sẽ lỗi gọi mơ hồ. Ở file đó viết
  `UndoUtils.MarkDirty(obj)`.

## UnityEvent

`UnityEventUtils`. Thêm persistent listener (được lưu vào asset và hiện trong
Inspector như khi kéo thả tay), có Undo. Tham số đầu là object sở hữu event:

```csharp
[SerializeField] private UnityEvent<bool> onToggle;
[SerializeField] private UnityEvent onOpened, onClosed;

[Sirenix.OdinInspector.Button]
private void Wire() {
    onToggle.AddEvent(this, panel.SetActive);            // nhận tham số của event
    onOpened.AddBoolEvent(this, panel.SetActive, true);  // tham số cố định
    onClosed.AddVoidEvent(this, Close);                  // hàm không tham số
}
```

- `unique` (mặc định `true`) gỡ listener cùng hàm trước khi thêm, tránh trùng.
- Hàm đích phải thuộc một `UnityEngine.Object`, như mọi persistent listener.
- Chỉ chạy trong Editor; bản build bỏ qua lời gọi.

## HandleUtils

Vẽ gizmo bằng `Handles` ngay trong code runtime, không cần `#if UNITY_EDITOR`:

```csharp
private void OnDrawGizmos() {
    var size = HandleUtils.GetSize(transform.position); // kích thước handle theo mức zoom
    HandleUtils.Label(transform.position + Vector3.up * size, name, Color.yellow); // chữ canh giữa điểm

    var old = HandleUtils.matrix;
    HandleUtils.matrix = transform.localToWorldMatrix;
    HandleUtils.DrawRect(new(0, 0), new(1, 0), new(1, 1), new(0, 1),
        new Color(1, 0, 0, .25f), Color.red);
    HandleUtils.matrix = old;
}
```

Ngoài Editor, `GetSize` trả `1`, `matrix` trả `identity`, các hàm vẽ không
làm gì.

`DrawRect` còn nhận `Vector3[]` bốn góc hoặc một `Rect` trong mặt phẳng XY.

### Đường

Đường khử răng cưa, dày theo pixel màn hình:

```csharp
HandleUtils.DrawLine(a, b, Color.white);                           // dày 3
HandleUtils.DrawPath(points, Color.cyan, 2, closed: true);         // khép về điểm đầu
HandleUtils.DrawWireCircle(center, radius, Color.yellow, cross: true); // kèm hai đường kính ngang, dọc
HandleUtils.DrawWireCapsule(from, to, radius, Color.green);        // hai nửa tròn nối hai cạnh thẳng
```

- `width` mặc định `3`, tính bằng pixel màn hình.
- Hình tròn và capsule nằm trong mặt phẳng XY; capsule có đoạn dài 0 thì vẽ thành hình tròn.
- `cross` của capsule vẽ một đường dọc từ đầu này tới đầu kia và một đường ngang ở mỗi đầu đoạn.
- `DrawAAPolyLine` của Unity tự giảm alpha còn 75%; các hàm ở đây đã bù lại nên màu ra đúng
  màu truyền vào.

### Đường có viền

Đường vẽ đè lên một đường rộng hơn màu viền, nhìn rõ trên mọi nền:

```csharp
HandleUtils.DrawOutlinedLine(a, b, Color.white, Color.black);                    // dày 3, viền 3 mỗi bên
HandleUtils.DrawOutlinedPath(points, Color.cyan, Color.black, 2, 1, closed: true); // khép về điểm đầu
HandleUtils.DrawOutlinedWireCircle(center, radius, Color.yellow, Color.black);   // trong mặt phẳng XY
```

- `width` và `outlineWidth` mặc định `3`, tính bằng pixel màn hình; viền cộng thêm ở mỗi bên.
- Đường hở có viền bọc qua cả hai đầu.

Mọi hàm vẽ đường:

- Đi theo `HandleUtils.matrix`, không theo `Gizmos.matrix`.
- `points` nhận mọi `IReadOnlyList<Vector3>`, dưới hai điểm thì không vẽ.
- Không cấp phát: bộ đệm mượn từ `ArrayPool`.

## GizmoUtils

Cùng bộ hàm đường có viền nhưng vẽ bằng `Gizmos`, nên theo `Gizmos.matrix` và nút
bật/tắt Gizmos của Scene view:

```csharp
private void OnDrawGizmos() {
    Gizmos.matrix = transform.localToWorldMatrix;
    GizmoUtils.DrawOutlinedPath(localPoints, Color.green, Color.black, closed: true);
    GizmoUtils.DrawOutlinedWireCircle(Vector3.zero, 0.5f, Color.yellow, Color.black);
}
```

- Đường gizmo luôn dày 1 pixel, nên không có tham số độ dày: viền là hai đường 1 pixel
  hai bên, gấp theo góc ở mỗi khớp.
- Khớp gắt hơn 120° thì mặt ngoài vát (quay đầu thì thành nắp), mặt trong giữ góc, không
  đâm nhọn ra xa nét.
- Cần đường dày hơn thì dùng `HandleUtils`.
- Bản build bỏ qua lời gọi.

## MathUtils, ValueUtils và StructUtils

```csharp
float a = MathUtils.EaseInPower(t, 3);    // t^3: chậm rồi nhanh dần (InCubic), t từ 0 tới 1
float b = MathUtils.EaseOutPower(t, 3);   // 1 - (1 - t)^3: nhanh rồi chậm dần (OutCubic)
float c = MathUtils.EaseInOutPower(t, 3); // chậm hai đầu, nhanh ở giữa (InOutCubic)
```

`ValueUtils` gồm hàm tĩnh nhận biến qua `ref`, dùng cho mọi kiểu. `StructUtils` gồm
extension gọi thẳng trên biến struct; chỉ struct mới làm được, vì C# không cho extension
nhận `ref` trên kiểu tham chiếu.

```csharp
ValueUtils.Swap(ref a, ref b);
var previous = ValueUtils.Exchange(ref currentPanel, next);   // mọi kiểu: currentPanel = next, trả giá trị cũ
var oldState = state.Exchange(State.Hidden);                  // struct, enum: như trên, gọi trên biến

if (bestScore.RaiseTo(score)) SaveRecord();   // bestScore = max(bestScore, score), true nếu có đổi
cooldown.LowerTo(0.5f);                        // cooldown = min(cooldown, 0.5f)
unlocked.RaiseTo(Stage.Forest);               // enum cũng được
```

Các hàm trên sửa thẳng biến, nên chỉ truyền được biến (field, biến cục bộ), không truyền
được property. `RaiseTo` / `LowerTo` dùng được với số, enum và struct cài `IComparable`.

## Rich text

`StringUtils`: các hàm `TagXX()` bọc chữ trong thẻ rich text.

```csharp
Debug.Log($"Mất kết nối: {error}".TagColor(Color.red).TagBold());
label.text = $"Điểm {score.ToString().TagSize(48).TagColor("#FFD700")}";
title.text = name.TagNoParse();              // tên người chơi có dấu < cũng hiện nguyên
```

Console và uGUI Text in các thẻ của riêng TextMeshPro ra như chữ thường. Số được ghi
theo văn hóa bất biến, nên `1.5em` không thành `1,5em` trên máy đặt locale tiếng Việt.

## Log

`LogUtils`. Bộ hàm `Debug.Log` viết thành extension trên giá trị cần trả về: log rồi trả
lại chính giá trị đó, để câu thoát sớm của hàm có giá trị trả về gọn trong một dòng:

```csharp
if (panel.IsOpen) return UniTask.CompletedTask.WithLogWarning($"{name} is already open.", this);
if (!loaded) return false.WithLogError("Config is not loaded.");
if (count < 0) return 0.WithLogAssertionFormat(this, "Count is {0}.", count);
catch (Exception e) { return default(Reward).WithLogException(e, this); }
```

Tên là tên hàm của `Debug` thêm tiền tố `With`, tham số giống hệt, và giá trị trả về đứng trước
dấu chấm. Đọc thành câu: trả `false` kèm một log lỗi.

- `context` không bắt buộc. Viết `this.WithLog("...")` trong một `MonoBehaviour` thì giá trị
  trả về là `this`, **không** phải context: muốn bấm log nhảy tới object thì truyền `this`
  làm `context`.
- `result` là `null` thì phải ghi kiểu: `((GameObject)null).WithLogWarning(...)`.
- `WithLogAssertion` và `WithLogAssertionFormat` gọi thẳng hàm của `Debug`, nên cũng bị bỏ khỏi bản
  build không có `UNITY_ASSERTIONS`. Giá trị vẫn được trả về.
- Extension trên mọi kiểu, nên mọi biến đều thấy các hàm này trong gợi ý code khi có
  `using RiseOn.Utils`.
- Hàm `void` không dùng được: C# không cho `return` kèm biểu thức trong hàm `void`.
  Viết `if (cond) { Debug.LogWarning(...); return; }`.
- Các hàm được đánh dấu `[HideInCallstack]`: bật **Strip logging callstack** trong menu
  của Console thì call stack không hiện `LogUtils` nữa.