# Quick Start

## Import

Thêm package qua Unity Package Manager hoặc `Packages/manifest.json`:

```json
"com.dann.gamefoundation": "https://github.com/PocketPlay-Interactive/_GameFoundation.git"
```

## Scene tối thiểu

`ManagerCoordinator` phát `OnFoundationReady` sau `Completion Delay Seconds` (mặc định và tối thiểu `15` giây; giá trị nhỏ hơn bị nâng lên 15, chỉ tăng được qua Inspector hoặc `Manager.Get().SetBootstrapCompletionDelay(20f)`). `LoadingCanvas` hiện ngay lúc khởi động và **không tự ẩn** sau `OnFoundationReady`. Khi màn hình đầu tiên đã mở, project gọi:

```csharp
Manager.Get().NotifyFirstScreenReady();
```

Gọi trước hay sau `OnFoundationReady` đều được: loading ẩn khi cả hai điều kiện đã đủ. SDK (ad, Firebase) chạy song song, không chặn Foundation ready. Để chờ flow bên ngoài, bật `Wait For External Completion`, override `IsCompletionReady()` và gọi `CompleteLoading()`; `Auto Complete On Timeout` vẫn cứu flow nếu quá thời gian.

1. Menu `GameFoundation/Scene/Create Minimal Setup` (hoặc `Create Full Setup`) dựng hierarchy bootstrap vào scene đang mở. Không có prefab đi kèm.
2. Gán `LoadingCanvas` nếu cần loading UI mặc định.
3. Thêm các extension module cần dùng vào `Manager`.
4. Chạy scene, kiểm tra Console.

## API thường dùng

```csharp
RuntimeStorageData.SaveAllData();
SoundService.Get().PlayOnShot("button");
MusicService.Get().PlayMusic("menu");
```

## Cấu trúc package

- `Runtime`: runtime code, services, features và integrations.
- `Editor`: Unity Editor tools.
- `Libraries`: thư viện bundled.
- `Samples`: scene và code mẫu.
- `Tests`: runtime và editor tests.
