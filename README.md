# VTC Extensions

Hàm mở rộng cho Transform, Vector, String, List/Array, Dictionary, Color, Camera, DateTime, Audio,
RectTransform, Bool, Float (namespace `Vtcong.Extensions`) và các tiện ích trong namespace `Vtcong.Utils`:
mã hoá (EncryptionUtils), NumberConverter, TimeUtils, VibrationUtils, DeviceUtils, EmailValidator,
IPValidator, ReflectionUtils, AutoReferencer, MathUtils, WaitUtils, Pair...

## Cài đặt

Unity > **Window > Package Manager > + > Add package from git URL**:

```
https://github.com/vtcong2299/VTC_Extensions.git
```

Không phụ thuộc package nào khác. Assembly: `vtcong.extensions.runtime`, `vtcong.extensions.editor` (chỉ Editor).

## Cập nhật

Mỗi lần mở Unity Editor, package kiểm tra tất cả các package `com.vtcong.*` đang cài qua git URL.
Có bản mới hơn trên GitHub thì hiện hộp thoại: **Cập nhật**, **Để sau** hoặc **Bỏ qua bản này**.
Cài bằng git URL **không gắn tag** để nút Update của Package Manager lấy được bản mới.

## Dùng

```csharp
using Vtcong.Extensions;
using Vtcong.Utils;

var darker = Color.red.Darker();
var seconds = TimeUtils.ConvertToTimeInSecond(System.DateTime.Now);
```

Lưu ý:
- `TimeUtils` đếm số giây từ 01/01/2015 trên UTC, không lệch khi chuyển giờ mùa hè. Người chơi đổi
  giờ máy vẫn làm thay đổi kết quả; timer cần chống gian lận thì gọi `TimeUtils.Setup(giờ server)`.
- Chuỗi số, ngày, vector dùng `InvariantCulture`: luôn là "1,234.5", không đổi theo ngôn ngữ máy.
- `Shuffle`, `ShuffleArray`, `ShuffleList`, `GameHelper.MixElementList` xáo ngay trên list truyền vào.

## Công cụ Editor

**Apply Prefabs** (`GameObject > Apply Prefabs` hoặc `MyTool > Apply Prefabs`, phím tắt Ctrl+Shift+Z):
apply tất cả prefab instance đang chọn về prefab gốc. Object không phải prefab instance được bỏ qua.
