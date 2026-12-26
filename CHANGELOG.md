# Changelog

All notable changes to **Installation Status Updater Reforged** are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- **Reforged Edition (`v2.55.0`)**: Extracted into a standalone NiteForge repository with modern SDK-style `net462` build, `build.ps1` local sync & `.pext` packager, GitHub Actions CI, and NiteForge Reforged branding.
### Fixed
- **Cross-Thread `DispatcherTimer` Crash**: Dispatched `RestartTimer()` onto the WPF UI thread when triggered from background `FileSystemWatcher` events.
- **Resource & Handle Leaks**: Added `Dispose()` override on `InstallationStatusUpdater` to stop the timer, dispose all `FileSystemWatcher` instances, and unhook `HwndSource` on shutdown.
- **Empty Leftover Folder False Positives (#474 / #522)**: Library plugin games now check the expanded install path AND verify the directory is non-empty before marking a game as Installed.
- **`WM_DEVICECHANGE` Hijacking & 64-Bit Overflow**: Stopped swallowing `WM_DEVICECHANGE` (`handled = true`) so Playnite and other plugins still receive USB/gamepad events, and masked `wParam` safely with `ToInt64() & 0xFFFF`.
- **Watcher Resilience & Log Noise**: Wrapped `FileSystemWatcher` creation in `try/catch` so an unavailable drive doesn't abort watching other folders, and lowered per-file-change logging from `Info` to `Debug`.
- **Null-Safe Results & Determinate Progress**: Guarded against null results on cancellation and switched the scan dialog from indeterminate to exact game-count progress.

### Removed
- Removed 12 unused/dead files (`InstallationStatusUpdater.sln`, `app.xaml`, and unused `Shared/PluginsCommon` utilities & native P/Invokes) and updated settings help link to `NiteForge/InstallationStatusUpdater`.