# VTC Extensions

Hàm mở rộng cho Transform, Vector, String, List/Array, Dictionary, Color, Camera, DateTime, Audio,
RectTransform, Bool, Float (namespace `Vtcong.Extensions`) và các tiện ích trong namespace `Vtcong.Utils`:
mã hoá (EncryptionUtils), NumberConverter, TimeUtils, VibrationUtils, DeviceUtils, EmailValidator,
IPValidator, ReflectionUtils, AutoReferencer, MathUtils, WaitUtils, Pair...

Kèm một số component dùng chung trong `Runtime/Others` (xem bảng dưới).

## Cài đặt

Unity > **Window > Package Manager > + > Add package from git URL**:

```
https://github.com/vtcong2299/VTC_Extensions.git
```

> **Phụ thuộc [VTC Custom Behaviour](https://github.com/vtcong2299/VTC_CustomBehavior)** (cho `CameraForward`), **package tự cài giúp bạn**. VTC Custom Behaviour cần VTC Singleton, cũng được tự cài.

Assembly runtime: `vtcong.extensions.runtime`. URP không bắt buộc: có URP thì `CameraForward` bỏ qua camera Overlay.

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

## Component trong Runtime/Others

| Component | Việc |
|---|---|
| `CameraForward` (`Vtcong.Extensions`) | Xoay object luôn hướng về camera đang hiển thị; tuỳ chọn khoá trục Y, lật 180 độ. `CameraForward.SetCamera(cam)` để chỉ định camera |
| `QuickOutline` | Viền quanh mesh; shader và material nằm trong `Resources/Materials` của package |
| `Scroll_Texture` | Cuộn texture tại chỗ cho RawImage, Image, Renderer, TMP: chọn Target Type, kéo Texture, đặt Speed |
| `ArrowToTarget`, `ScrollingArrow` | Mũi tên chỉ đường cho tutorial bằng LineRenderer; prefab `ArrowRenderer` dùng sẵn |
| `BigNumberExtension` | `ToReadableString` (số lớn dạng K, M, B...), `ToShortString` (làm tròn 2 chữ số) |
| `BotPoint` (`Common`) | Vẽ gizmo điểm đặt bot trong Scene view |
| `SC_FPSCounter` | Hiện FPS trên màn hình |
