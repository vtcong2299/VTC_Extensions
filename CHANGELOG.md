# Changelog

Tất cả thay đổi đáng chú ý của VTC Extensions được ghi ở đây.
Định dạng theo [Keep a Changelog](https://keepachangelog.com/vi/1.1.0/),
đánh số theo [Semantic Versioning](https://semver.org/lang/vi/).

## [4.0.0] - 2026-12-02

### Removed
- `ColorUtils` và `WaitUtils`: chứa bảng màu và thời gian chờ riêng của một game, không dùng chung được.
  Project cần thì tự khai báo hằng số của mình.
- Các hằng số trong `Vector3Utils` (`One1`, `OneP5`, `ZeroP30`...) và class `Vector2Utils`. `Vector3Utils`
  giữ lại `FastDistance` và `FastLerp`.

## [3.0.1] - 2026-12-02

### Fixed
- `Vector2Utils.Zero` là field `static` sửa được từ bên ngoài, giờ là `readonly`.

## [3.0.0] - 2026-12-02

### Removed
- `IListExtensions`: trùng chữ ký với `ArrayAndListExtensions`, làm `list.Shuffle()` lỗi biên dịch
  (gọi mơ hồ). Các hàm vẫn có trong `ArrayAndListExtensions`.

### Changed
- Các field `static` trong `Vector3Utils`, `ColorUtils`, `WaitUtils` thành `readonly`, để không thể vô
  tình sửa giá trị dùng chung.
- `AddRangeNoDuplicate` lọc trùng đúng như tên. `AddValueToList` với list null ném
  `ArgumentNullException` thay vì âm thầm bỏ mất giá trị.
- `TimeUtils` tính trên UTC: không lệch khi chuyển giờ mùa hè. Với múi giờ không có giờ mùa hè (như
  Việt Nam) giá trị trùng bản cũ nên dữ liệu đã lưu vẫn dùng được. Thời điểm trước 2015 trả về 0.
- Chuỗi số, ngày, vector (`NumberConverter`, `DateTimeExtensions`, `VectorExtensions.ToString`) và
  `ToTitleCase` dùng `InvariantCulture`, không đổi theo ngôn ngữ máy.
- `VibrationUtils` dùng `VibrationEffect` trên Android 8 trở lên. `Vibrate()` gọi `Handheld.Vibrate`,
  nên Unity tự thêm quyền `VIBRATE`.

### Fixed
- `ShuffleArray`, `ShuffleList`, `GameHelper.MixElementList`/`MixStringList` xáo lệch (phần tử không bao
  giờ giữ nguyên chỗ).
- `SetRotationX/Y/Z`, `SetLocalRotationX/Y/Z` xoá hai trục còn lại. `ScaleByXYZ(x, y, z)` gán thay vì
  nhân. `FlipXYZ` lấy trục z cho x.
- `ColorFrom256` alpha mặc định 256 (lớn hơn 1). `IsApproximatelyWhite` coi màu đỏ thuần là trắng.
- `TimeUtils.FormatTime` thừa dấu phân cách ("1d:", "5m ").
- `NumberConverter.ToStringN0` với số âm ra "-,123".
- `VibrationUtils.Vibrate()` gọi hàm Android không tồn tại.
- `DisplayMetricsAndroid.IsTablet` sai công thức đường chéo và chia cho 0 ngoài Android;
  `DeviceUtils` chia cho 0 khi `Screen.dpi` = 0.
- `IPValidator` chấp nhận chuỗi chỉ chứa một IP ở giữa ("abc 1.2.3.4.5").
- `EncryptionUtils`, `EmailValidator` dùng biến static chung, gọi từ nhiều thread ghi đè lẫn nhau.
- `ReflectionUtils` quét lại toàn bộ assembly mỗi lần; message lỗi có `{` gây `FormatException`.
- `RuntimeAssetUtils.GetScriptableObjectArray` ném `InvalidCastException` khi thư mục có asset khác kiểu.
- `GameHelper.MixTwoListString` vượt chỉ số khi hai list khác độ dài; `TrimEnd` so sánh theo culture.
- `DictionaryExtensions.AddOrUpdate`/`AddIfKeyNotPresent` dùng exception để điều khiển luồng.
- `StringExtension`: `OccurenceCount` với chuỗi rỗng ném lỗi; Regex được tạo mới mỗi lần gọi;
  `StringExtension.EndsWith`/`StartsWith` trả sai kết quả.

## [2.1.0] - 2026-12-02

### Added
- Assembly Editor `vtcong.extensions.editor` với menu **Apply Prefabs** (`GameObject > Apply Prefabs`,
  `MyTool > Apply Prefabs`, Ctrl+Shift+Z): apply các prefab instance đang chọn về prefab gốc. Object
  không phải prefab instance được bỏ qua kèm cảnh báo. Chuyển từ VTC Core.

## [2.0.0] - 2026-12-02

### Removed
- Thư mục `Runtime/Others` (CameraForward, QuickOutline, Scroll_Texture, mũi tên tutorial,
  BigNumberExtension, BotPoint, SC_FPSCounter). Các component này không còn nằm trong package.
- Phụ thuộc VTC Custom Behaviour và `com.unity.ugui`. Package trở lại không phụ thuộc gì.

## [1.1.0] - 2026-12-02

### Added
- Thư mục `Runtime/Others` với các component dùng chung:
  - `CameraForward` (namespace `Vtcong.Extensions`): xoay object luôn hướng về camera đang hiển thị,
    tuỳ chọn khoá trục Y và lật 180 độ. Bỏ qua camera Overlay khi project dùng URP.
  - `QuickOutline` kèm shader và material trong `Resources/Materials`.
  - `Scroll_Texture`: cuộn texture tại chỗ cho RawImage, Image, Renderer và TMP.
  - `ArrowToTarget`, `ScrollingArrow` kèm prefab, material, shader: mũi tên chỉ đường cho tutorial.
  - `BigNumberExtension`, `BotPoint`, `SC_FPSCounter`, chuyển từ VTC Core.
- Phụ thuộc VTC Custom Behaviour (tự cài) và `com.unity.ugui`.

## [1.0.1] - 2026-12-02

### Fixed
- Bộ tự cập nhật lấy git URL từ chính package đã cài thay cho danh sách ghi cứng, nên nhận ra mọi
  package `com.vtcong.*` cài qua GitHub, kể cả package mới như VTC UI.

## [1.0.0] - 2026-12-02

### Added
- Tách từ VTC Core 1.1.1 thành package riêng. Namespace, tên class và GUID của script giữ nguyên.
