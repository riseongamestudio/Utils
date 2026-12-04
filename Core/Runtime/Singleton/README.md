# Singleton

[← RiseOn.Utils](../../README.md)

MonoBehaviour chỉ có một bản trong game, truy cập qua lớp hoặc qua interface.

## Dùng qua lớp

Kế thừa `Singleton<T>` với `T` là chính lớp đó:

```csharp
public class GameManager : Singleton<GameManager> {
    protected override void OnAwake() { /* khởi tạo, thay cho Awake */ }

    protected override void OnDestroy() {
        base.OnDestroy();   // bắt buộc: hủy đăng ký
    }
}

// nơi khác
GameManager.Ins.StartLevel();
```

## Dùng qua interface

Cho interface kế thừa `ISingleton<I>`, rồi lấy chính interface làm `T`. Nơi dùng
chỉ cần biết interface:

```csharp
public interface IAudio : ISingleton<IAudio> {
    void Play(string id);
}

public class AudioManager : Singleton<IAudio>, IAudio {
    public void Play(string id) { /* ... */ }
}

IAudio.Ins.Play("click");
```

## Lưu ý

- `Awake` dùng nội bộ để đăng ký và không virtual; code khởi tạo đặt trong
  `OnAwake`.
- `T.Ins` tìm cả object đang tắt. Tìm thấy thì phần đăng ký và `OnAwake` của
  object đó chạy ngay, trước cả khi nó được bật.
- Một lớp có thể đăng ký dưới nhiều kiểu cùng lúc (lớp và các interface
  `ISingleton<>` nó cài). Kiểu đăng ký phải gán được từ lớp đó, sai thì báo lỗi.

## Đăng ký có kiểu

Dev dùng DLL source generator đi kèm package. Khi compile mỗi assembly, generator
tìm các key `ISingleton<T>` qua cả lớp cha và interface cha, rồi sinh lời gọi
`ISingleton<T>.RegisterGenerated()`. Method này dành cho code được sinh; dev dùng
`Ins`, `HasIns`, `ExistIns` và các lifecycle ở trên.

Dev đặt key `T` và các lớp chứa key ở mức `internal` hoặc `public`, để lớp đăng ký
top-level trong cùng assembly truy cập được. Component private vẫn dùng được nếu
key của nó truy cập được. Key phải là kiểu đóng; base generic trừu tượng dùng được
khi component con đóng các tham số kiểu. Dev không cần khai `partial`.

Dev sửa lỗi `RISEONUTILS004` bằng cách cho component thực sự cài hoặc kế thừa key
đã chọn. Với `RISEONUTILS005`, dev mở accessibility của key/lớp chứa hoặc dùng key
đóng. Các lỗi này chặn compile, có vị trí tại khai báo component hoặc base.

Trong Editor, đăng ký chạy khi load assembly. Khi vào Play Mode hoặc chạy Player,
đăng ký chạy ở `SubsystemRegistration`, trước `Awake`. Runtime kiểm bằng `is T`
và `is ISingleton<T>`, không dò interface hay generic argument bằng reflection.
Đăng ký key lặp lại là idempotent; reset phiên chơi chỉ xóa instance, giữ danh sách
key có kiểu để không phụ thuộc thứ tự callback khi tắt domain reload.

Dev có nhiều key nhận một lần đăng ký nguyên tử: một key đang có instance sống
thì cả instance mới bị coi là trùng, không chiếm các key còn lại. `OnDestroy`
hủy mọi key của đúng instance đó. Lookup và đăng ký xử lý cả cache của Unity object
đã bị hủy.