# Changelog

All notable changes to this package are documented in this file.

## [1.1.2] - 2026-12-22

### Fixed

- iOS Torch: added missing native plugin `Torch/Plugins/iOS/TorchFlash.mm` (`_TurnOnFlash` / `_TurnOffFlash`), fixing `Undefined symbol` at Xcode link.

## [1.1.1] - 2026-12-21

### Fixed

- NiceVibrations iOS post-process: no more `String cannot be of zero length` on Unity 6000.3 (broken `MMNVPathDefinition` header fileID); header/modulemap now fall back to GUID then name search and throw a clear error if missing. Paths map `Assets/` and `Packages/` to Xcode `Libraries/`, verified against the Xcode export, so `SWIFT_INCLUDE_PATHS` is correct when installed via UPM. `module.modulemap` is copied via `Path.GetFullPath`, which works from `Library/PackageCache`.

## [1.1.0] - 2026-11-24

### Fixed

- `CanvasManager` hides registered screens and popups on startup; switching screens hides existing UI, and opening a popup hides other popups while keeping the current screen visible.
- IAP: the startup module waits up to 10 seconds for initialization, and products are granted when the store reports the order confirmed (`OnPurchaseConfirmed`). On startup the store is re-checked for owned non-consumables; when offline, locally saved purchases are used and the store connection is retried on the next purchase attempt. Subscription/battle-pass products are not granted by this integration; games selling them must handle entitlement themselves. The IAP assembly is excluded when `IAPPURCHASE_ENABLE` is absent, including in the Editor.
- `RuntimeStorageData.DeleteAllData()` only deletes this package's save files and their recovery backups. An unreadable save is copied to a unique `.corrupt` backup before defaults replace it; if backup fails, writes to that path are blocked until backup or an explicit reset succeeds.
- `Concurrency`: no queue lock held while running actions, duplicate dispatchers are destroyed without clearing the original instance.
- `ObjectPool` prewarms inactive objects; `Pooling.PushToPool(obj, time)` no longer deactivates an object that was reused meanwhile.
- `TouchSystem` publishes `TouchEndedEvent` when a touch moves onto UI; `FloatingDamageInstance` critical index guard; `OptimizeComponent` is thread-safe; `InputManager.IsDebugInput` defaults to off.
- Removed unused `UniTask` reference from `Dann.GameFoundation.asmdef`; package compiles without UniTask.
- Added `GameObject.FindChildRecursive`.

### Added

- Added `GameFoundation/Scene/Create Minimal Setup` and `Create Full Setup` menus that build the README bootstrap hierarchies by code in the open scene.
- Added a menu item to install Unity IAP from `GameFoundation/Packages/Install InappPurchase`.
- Added generic `ManagerCoordinator` completion hooks with a 15-second minimum loading duration and fallback for external startup flows.

### Changed

- Split `StaticVariable` into focused static classes: `InvokeExtensions`, `NumberExtensions`, `GeometryExtensions`, `ActiveStateExtensions`, `PlatformUtils`, `CollectionExtensions`, `HierarchyExtensions`, `LogExtensions`, `StringExtensions`, `DateUtils`, `UIExtensions`. Extension-method call sites are unaffected; direct `StaticVariable.X(...)` calls must change to the new class.
- Moved save keys `DATA_PLAYER`/`DATA_SETTING` to `RuntimeStorageData` (values unchanged, existing saves keep working).
- `Concurrency.Instance()` error now points to the `Create Minimal Setup` menu.
- Added tests for extensions, `HashLib`, `Concurrency` and `RuntimeStorageData`.

### Removed

- Removed stored `Manager`, `SoundService`, `MusicService` prefabs and the `Runtime/Bootstrap/Material` sprites; the scene installer builds objects by code instead.
- Removed `AdvertisingService` (AdMob), `AnalyticsService` (Firebase, AppsFlyer) and the UMP consent helper from the package; they are no longer shipped under `Runtime`. Projects that need them must provide their own integration under `Assets/_Project`.
- Removed obsolete SDK define toggles for Firebase, AdMob, advertising test IDs, AdMob UMP, and AppsFlyer.

## [1.0.24] - 2026-09-05

### Added

- Added a scene installer menu that adds `Manager`, `SoundService`, and `MusicService` prefabs and wires the audio services into `Manager`.

### Fixed

- Removed the invalid Git URL from `package.json` dependency metadata. Unity UPM accepts semantic versions there; UniTask must be installed as a direct project Git dependency.

## [1.0.23] - 2026-08-24

### Fixed

- Hardened advertising lifecycle synchronization for Unity main-thread execution, fullscreen ad serialization, delayed UI/game restoration, and stale AdMob callbacks.

## [1.0.18] - 2026-07-18

### Added

- Added `AnalyticsBinder` support for `paid_ad_impression_value` events with game-provided level and placement context.
- Added AdMob paid impression tracking from official `OnAdPaid` callbacks across banner, MREC, native, interstitial, rewarded, rewarded interstitial, and app open providers.
- Added paid ad impression integration notes under `Documentation/paid-ad-impression-value.md`.
- Added string-key playback support for `SoundService` and `MusicService`, plus a `ButtonSound` sound-key dropdown inspector.

### Changed

- Changed `AnalyticsService` provider setup from prefab instantiation to directly referenced provider objects.

## [1.0.17] - 2026-07-16

### Added

- Added detailed extension module sample documentation with MonoBehaviour and runtime-registered module examples.
- Added `RuntimeStorageExtension` convenience APIs: `Set`, `Get`, `String`, `Int`, `Float`, `Bool`, and `Object`.
- Added `RuntimeStorageExtention` legacy alias forwarding to `RuntimeStorageExtension` to preserve existing project code.
- Added `RuntimeStorageExtension` sample README under `Samples/ExtensionData`.
- Added `ExtensionDataClass.Remove` and wired `RuntimeStorageExtension.Delete` to remove keys and save immediately.

### Changed

- Expanded the README architecture diagram and restored the visual package header.
- Updated README and documentation references from legacy `AdManager`, `FirebaseManager`, `SoundManager`, and `MusicManager` APIs to current provider-based `AdvertisingService`, `AnalyticsService`, `SoundService`, and `MusicService` APIs.
- Updated sample documentation to use `RuntimeStorageExtension` instead of the removed temporary `GameSave` wrapper.
- Updated `SoundService` initialization log label.

### Fixed

- Removed stale `AdManager` resume comment from `ManagerCoordinator`.
- Corrected quick-start EventBus sample to use `GameMessageEvent.Key` and `Value`.

## [1.0.16] - 2026-07-13

### Added

- Added prefab-backed `AdvertisingService` with per-ad controllers for banner, interstitial, rewarded, rewarded interstitial, app open, native, MREC, and startup promise ads.
- Added generic advertising provider/controller APIs with waterfall and parallel mediation modes.
- Added AdMob banner and interstitial providers under `Advertising/Admob`.
- Added UMP consent helper behind `ADMOB_UMP`.
- Added prefab-backed `AnalyticsService` with provider fan-out, revenue tracking, user identity, user properties, and flush support.
- Added Firebase and AppsFlyer analytics providers, plus a separate AppsFlyer assembly definition.
- Added `ManagerCoordinator` to initialize analytics, UMP, and advertising through SDK startup events.
- Added extension module notice attributes and editor support.
- Added compact duration formatting and weekday-end countdown helpers to `UtilsTimerHelper`.

### Changed

- Reworked advertising from the legacy `GoogleMobileAds`/`JKit` managers into provider-based `Advertising`, `Admob`, and `Module` folders.
- Moved built-in service prefabs under `Runtime/Bootstrap/Prefabs`, including advertising and analytics prefabs.
- Renamed audio services from `MusicManager` and `SoundManager` to `MusicService` and `SoundService`.
- Moved `SoundButton` to `Runtime/Services/Audio/Extensions/ButtonSound`.
- Updated `Manager` startup flow to delegate SDK initialization through `ManagerCoordinator`.
- Updated SDK define documentation and editor define labels for AdMob, UMP, Firebase, AppsFlyer, and Unity IAP.
- Updated extension data sample and runtime storage editor behavior for current APIs.

### Fixed

- Fixed interstitial completion flow for AdMob interstitial ads.
- Fixed AdMob banner and interstitial provider initialization/load handling.
- Fixed startup promise ad timeout handling.
- Fixed analytics provider initialization errors so editor logging is optional.
- Fixed Unity IAP integration calls against current runtime storage APIs.

### Changed

- Split `StaticVariable` into focused static classes: `InvokeExtensions`, `NumberExtensions`, `GeometryExtensions`, `ActiveStateExtensions`, `PlatformUtils`, `CollectionExtensions`, `HierarchyExtensions`, `LogExtensions`, `StringExtensions`, `DateUtils`, `UIExtensions`. Extension-method call sites are unaffected; direct `StaticVariable.X(...)` calls must change to the new class.
- Moved save keys `DATA_PLAYER`/`DATA_SETTING` to `RuntimeStorageData` (values unchanged, existing saves keep working).
- `Concurrency.Instance()` error now points to the `Create Minimal Setup` menu.
- Added tests for extensions, `HashLib`, `Concurrency` and `RuntimeStorageData`.

### Removed

- Removed stored `Manager`, `SoundService`, `MusicService` prefabs and the `Runtime/Bootstrap/Material` sprites; the scene installer builds objects by code instead.
- Removed legacy `Advertising/GoogleMobileAds` and `Advertising/JKit` ad manager implementations.
- Removed legacy `FirebaseManager` and `AppflyerEventTracking` in favor of provider-based analytics.

## [1.0.15] - 2026-07-13

### Changed

- Moved Unity IAP integration into a separate optional assembly gated by `IAPPURCHASE_ENABLE`.
- Registered Unity IAP initialization through `GameFoundationModuleRegistry` instead of a direct `Manager` reference.
- Required `com.unity.purchasing` to exist before compiling the optional Unity IAP assembly.
- Updated the Unity IAP assembly reference to `Unity.Purchasing` for Unity IAP 5.x.

### Fixed

- Prevented projects without Unity IAP from compiling `UnityEngine.Purchasing` references when IAP is disabled.
- Updated Unity IAP integration calls to current singleton and runtime storage APIs.

## [1.0.14] - 2026-07-10

### Changed

- Added generic `Set<T>` and `Get<T>` persistence APIs for player extension data.
- Added generic setting value support while preserving bool settings.
- Added shared `DeviceMotionEvent` for shake, tilt, and inertia-style device motion.
- Refactored player persistence obfuscation/checksum helpers to reduce duplicate code.

### Fixed

- Fixed setting defaults being overwritten by implicit `false` values during reads.
- Ensured rating state writes are persisted immediately.

## [1.0.12] - 2026-07-10

### Changed

- Moved EditorCools runtime attributes and editor drawers under `Libraries/EditorCools`.
- Updated GameFoundation editor menu paths and removed custom Git URL configuration.
- Refreshed the SDK Defines editor window UI.

## [1.0.10] - 2026-07-10

### Changed

- Renamed `ThirdParty` to `Libraries` and `Third Party Notices.md` to `Library Notices.md`.
- Moved analytics integrations to root `Analytics/Firebases` and `Analytics/AppsFlyer`.
- Renamed Bacon UMP integration symbols/API references to UMP with `ADMOB_UMP`.
- Renamed haptics facade from `Vibrate` to `HapticFeedback`.
- Renamed visible package folders from `Documentation~` and `Samples~` to `Documentation` and `Samples`.

### Added

- Added package upgrade menu at `GameFoundation/Packages/Upgrade GameFoundation`.
- Added documentation pages for quick start, SDK defines, and samples.
- Added README files for package samples.

### Changed

- Split `StaticVariable` into focused static classes: `InvokeExtensions`, `NumberExtensions`, `GeometryExtensions`, `ActiveStateExtensions`, `PlatformUtils`, `CollectionExtensions`, `HierarchyExtensions`, `LogExtensions`, `StringExtensions`, `DateUtils`, `UIExtensions`. Extension-method call sites are unaffected; direct `StaticVariable.X(...)` calls must change to the new class.
- Moved save keys `DATA_PLAYER`/`DATA_SETTING` to `RuntimeStorageData` (values unchanged, existing saves keep working).
- `Concurrency.Instance()` error now points to the `Create Minimal Setup` menu.
- Added tests for extensions, `HashLib`, `Concurrency` and `RuntimeStorageData`.

### Removed

- Removed stored `Manager`, `SoundService`, `MusicService` prefabs and the `Runtime/Bootstrap/Material` sprites; the scene installer builds objects by code instead.
- Removed `Runtime/Configuration`.
- Removed legacy `GameEvent` in favor of `EventBus` events.
- Removed unused `SystemControlEvent` and `SystemType`.

## [1.0.0] - 2026-07-06

### Added

- Initial Unity Package Manager release.
- Runtime foundation utilities, services, features, integrations, and security helpers.
- Editor tooling and importable samples.
- Runtime, editor, and test assembly definitions.
