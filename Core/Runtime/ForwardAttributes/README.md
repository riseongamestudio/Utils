# ForwardAttributesTo

[← RiseOn.Utils](../../README.md)

Cho attribute của Odin đặt trên field kiểu wrapper có tác dụng lên field bên
trong wrapper. Hữu ích với các kiểu bọc một giá trị để serialize, như `Ref<T>`
dưới đây.

```csharp
[Serializable, ForwardAttributesTo(nameof(value))]
public struct Ref<T> where T : Object {
    public T value;
}

public class Enemy : MonoBehaviour {
    // [InlineEditor] và [Required] được chuyển xuống field `value`
    [InlineEditor, Required] public Ref<EnemyConfig> config;
    [InlineEditor] public List<Ref<EnemyConfig>> variants;   // áp cho từng phần tử của mảng / list wrapper
}
```

## Bộ mặc định

Chỉ gồm attribute nói về chính giá trị và không gọi tên member nào. Label, group,
thứ tự ở lại trên field wrapper; attribute có biểu thức gọi member của class chứa
(`ValidateInput`, `ValueDropdown`, `OnValueChanged`, `ShowIf`...) cũng ở lại, vì
xuống field bên trong thì không còn thấy class đó.

Attribute được chuyển bị gỡ khỏi field wrapper, nên không vẽ hai lần. Với danh
sách các wrapper, attribute trên field danh sách chuyển xuống từng phần tử.

Dev cần chuyển thêm attribute thì khai `AdditionalAttributes` trên
`ForwardAttributesTo` của chính wrapper. Bộ mặc định của processor là chi tiết
nội bộ; project không sửa một tập attribute dùng chung cho mọi wrapper.

Dev có drawer riêng cho attribute `AssetHintAttribute` trên giá trị object có thể
cho wrapper chuyển attribute đó bằng cấu hình sau. Attribute tùy biến chỉ nên
đọc giá trị được bọc, không tra member của đối tượng chứa wrapper.

```csharp
[Serializable, ForwardAttributesTo(nameof(value), AdditionalAttributes = new[] { typeof(AssetHintAttribute) })]
public struct AssetRef<T> where T : Object {
    public T value;
}

[AttributeUsage(AttributeTargets.Field)]
public sealed class AssetHintAttribute : Attribute { }
```

Cần Odin Inspector; processor nằm ở `Editor/ForwardAttributes`.