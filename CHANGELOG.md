# Changelog

Tất cả thay đổi đáng chú ý của VTC Extensions được ghi ở đây.
Định dạng theo [Keep a Changelog](https://keepachangelog.com/vi/1.1.0/),
đánh số theo [Semantic Versioning](https://semver.org/lang/vi/).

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
