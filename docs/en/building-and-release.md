# Building & release

## Prerequisites

- .NET 10 SDK
- For Android: `dotnet workload install android`
- For iOS: `dotnet workload install ios`, plus macOS with Xcode (or a paired Mac) to build and sign
- For the Windows installer: [Inno Setup 6](https://jrsoftware.org/isinfo.php) (`ISCC.exe`)
- A GPU with DirectX 12, Metal or Vulkan

## Build, run, test

```bash
dotnet build src/HappyCooking.Desktop                       # desktop app (+ Core, Data, App)
dotnet run --project src/HappyCooking.Desktop                # normal play
dotnet run --project src/HappyCooking.Desktop -- --demo      # demo profile, not saved
dotnet test tests/HappyCooking.Core.Tests                    # all unit tests
dotnet test tests/HappyCooking.Core.Tests --filter "FullyQualifiedName~CookingSessionTests"
dotnet build HappyCooking.slnx                               # everything (needs the android + ios workloads)
```

Package versions are managed centrally in `Directory.Packages.props`. Shared build settings are in `Directory.Build.props`.

## Save location

`%LOCALAPPDATA%\HappyCooking\happycooking.db` on Windows, the same `LocalApplicationData` folder on other platforms. Use `--db <path>` to point elsewhere.

## Desktop publish

```bash
dotnet publish src/HappyCooking.Desktop -c Release -r win-x64 --self-contained -o artifacts/publish/win-x64
dotnet publish src/HappyCooking.Desktop -c Release -r linux-x64 --self-contained -o artifacts/publish/linux-x64
dotnet publish src/HappyCooking.Desktop -c Release -r osx-arm64 --self-contained -o artifacts/publish/osx-arm64
```

ThreeNet ships its native core for `win-x64`, `linux-x64`, `osx-arm64`, `osx-x64`, Android and iOS.

## Windows installer

```powershell
powershell -ExecutionPolicy Bypass -File installer/build-installer.ps1
```

The script runs the tests, publishes a self-contained `win-x64` build and runs Inno Setup (`ISCC.exe installer/HappyCooking.iss`). The output is:

```
artifacts/installer/HappyCooking-Setup-<version>-win-x64.exe
artifacts/installer/HappyCooking-<version>-win-x64-portable.zip
```

Attach both files to a GitHub release.

## Versioning

`Directory.Build.props` is the single source of the version: `<Version>` (for example `1.0.1`) and `<AndroidVersionCode>` (a whole number that must go up by one for every Google Play upload). Both build scripts read these values; pass `-Version` / `-VersionCode` only to override them.

## Android

```bash
dotnet publish src/HappyCooking.Android -c Release
```

This produces an APK for `android-arm64` and `android-x64` (min API 24, landscape).

For a signed release use the script. It builds both an **AAB** (Android App Bundle, the format Google Play requires) and an **APK** (for direct install and GitHub releases). The keystore never goes in the repo; keep it (and its password file) backed up, because every future update must be signed with the same key:

```powershell
# one time: create a keystore (keytool ships with the JDK)
keytool -genkeypair -keystore happycooking.keystore -alias happycooking -keyalg RSA -keysize 2048 -validity 10000

# key file with three lines: HC_KEYSTORE=<path>, HC_KEY_ALIAS=happycooking, HC_KEY_PASS=<password>
powershell -ExecutionPolicy Bypass -File installer/build-android.ps1 -KeyFile C:\path\happycooking.keystore.txt

# build, install on the connected device and start the game
powershell -ExecutionPolicy Bypass -File installer/build-android.ps1 -KeyFile C:\path\happycooking.keystore.txt -Install
```

Output:

```
artifacts/android/HappyCooking-<version>-android.aab   upload to Google Play
artifacts/android/HappyCooking-<version>-android.apk   sideload / GitHub release
```

Install the APK by enabling "Install unknown apps" on the device, or with `adb install`. With `-Install` the script calls `installer/android-autoapprove.py`, which runs `adb install -r` and taps the vendor confirmation dialogs (for example Huawei's "Continue" and "Install" security screens) through `uiautomator`. It only taps approve buttons inside installer and security packages and never the app-store promotions shown on those screens.

### Android notes

- **Audio**: ThreeNet's native audio aborts the process on Android (its Rust audio backend needs an Android context that is never registered), so `Sfx` takes its backend from `Sfx.CreateBackend`. Android sets it to `AndroidAudioBackend`, a `SoftwareMixer` that streams to an `AudioTrack`. Desktop keeps ThreeNet audio.
- **Touch**: `MainActivity.DispatchTouchEvent` re-tags touches with tool type *unknown* (adb `input`, some budget panels and emulators) as *finger*, because Avalonia ignores them otherwise.
- **Testing with the demo profile**: `adb shell touch /data/local/tmp/happycooking-demo` makes the next launch use the demo profile (never saved). Remove the file afterwards.
- The app requests no permissions (no INTERNET), targets API 36 and runs full screen in landscape.

## Google Play

The store listing, graphics, screenshots and the answers for every Play Console form (content rating, data safety, target audience, families policy) are in [`store/play/README.md`](../../store/play/README.md). The privacy policy is [`PRIVACY.md`](../../PRIVACY.md) (also [`docs/privacy-policy.html`](../privacy-policy.html) for web hosting). Regenerate the launcher icons, Play icon and feature graphic with `python tools/art/make_store_assets.py`.

## iOS

On macOS: `dotnet build src/HappyCooking.iOS -c Release`, then sign and deploy with Xcode tooling.

---

*Dibuat oleh Ariana Mischa Fadhila dari Syubadubin Studios*
