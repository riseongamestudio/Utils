# RiseOn Utils

Dev chọn và cài các package tiện ích dùng chung của RiseOn cho Unity. Mỗi thư mục là một package
UPM riêng, cài và đánh version độc lập.

| Thư mục | Package | Nội dung |
|---|---|---|
| [Core](Core/README.md) | `com.riseon.utils` | Singleton, Bounds2D, extension, theme control UI Toolkit, attribute cho Odin, tool Editor |
| [UI](UI/README.md) | `com.riseon.utils.ui` | Tiện ích UGUI |
| [Renderers](Renderers/README.md) | `com.riseon.utils.renderers` | Tiện ích SpriteRenderer, SpriteMask, thứ tự vẽ 2D |
| [Network](Network/README.md) | `com.riseon.utils.network` | Giờ từ mạng, kiểm tra có internet thật không |
| [Pause](Pause/README.md) | `com.riseon.utils.pause` | Handle pause gameplay và âm thanh độc lập |
| [LitMotion](LitMotion/README.md) | `com.riseon.utils.litmotion` | Tiện ích LitMotion: `EaseExt` |

## Phụ thuộc

| Package | Tự cài theo `package.json` | Phải cài tay (không có trên UPM) |
|---|---|---|
| `com.riseon.utils` | `com.unity.modules.uielements`, `com.unity.modules.physics2d`, `com.unity.modules.audio` | [Odin Inspector](https://odininspector.com) |
| `com.riseon.utils.ui` | `com.riseon.utils`, `com.unity.ugui`, `com.cysharp.unitask` | Odin Inspector |
| `com.riseon.utils.renderers` | `com.riseon.utils`, `com.unity.ugui`, `com.unity.modules.physics2d` | Odin Inspector |
| `com.riseon.utils.network` | `com.unity.modules.unitywebrequest` | Odin Inspector |
| `com.riseon.utils.pause` | `com.riseon.utils`, `com.unity.modules.audio` | Odin Inspector |
| `com.riseon.utils.litmotion` | `com.riseon.utils`, `com.annulusgames.lit-motion` | Odin Inspector |

Odin là gói Asset Store nên không khai được trong `package.json`; cài nó vào project
trước khi cài mọi package trong repo. UniTask (`com.cysharp.unitask`) và LitMotion
(`com.annulusgames.lit-motion`) có trên OpenUPM: thêm registry OpenUPM với scope `com.cysharp`,
`com.annulusgames` thì chúng được kéo về cùng `com.riseon.utils.ui` và `com.riseon.utils.litmotion`.

## Cài đặt

Qua registry RiseOn (scope `com.riseon`) hoặc git URL có `?path=/<Thư mục>`. Cách cài
chi tiết nằm trong README của từng package.

## Phát hành

Mỗi package có version riêng trong `package.json`. Tag có tiền tố tên package để
phân biệt trong cùng repo: `com.riseon.utils/1.0.0`, `com.riseon.utils.ui/1.0.0`,
`com.riseon.utils.renderers/1.0.0`, `com.riseon.utils.network/1.0.0`,
`com.riseon.utils.litmotion/1.0.0`, `com.riseon.utils.pause/1.0.0`.

## Giấy phép

MIT, xem [LICENSE.md](LICENSE.md).

Người bảo trì chạy `python -I tools/test_process.py` để kiểm supervisor tiến trình
bằng child thật: heartbeat trên 60 giây, treo im lặng, CPU của tiến trình cháu,
output lớn, file tiến độ và Ctrl+C. Các script kiểm rename/generator dùng chung
`tools/process_progress.py`; Windows theo dõi CPU cả cây bằng private Job Object,
thu hồi cả cây khi hủy hoặc treo. File log chỉ được tính tiến triển khi bytes hoặc
mtime thay đổi. Khoảng im lặng 300 giây cùng căn cứ cold-read 72,15 giây được mô
tả trong [CodeRename](Core/Editor/Utils/README.md#coderename).
