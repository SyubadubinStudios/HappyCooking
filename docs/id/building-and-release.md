# Build & rilis

## Prasyarat

- .NET 10 SDK
- Untuk Android: `dotnet workload install android`
- Untuk iOS: `dotnet workload install ios`, plus macOS dengan Xcode (atau Mac yang dipasangkan) untuk build dan signing
- Untuk installer Windows: [Inno Setup 6](https://jrsoftware.org/isinfo.php) (`ISCC.exe`)
- GPU dengan DirectX 12, Metal, atau Vulkan

## Build, jalankan, test

```bash
dotnet build src/HappyCooking.Desktop                       # aplikasi desktop (+ Core, Data, App)
dotnet run --project src/HappyCooking.Desktop                # main normal
dotnet run --project src/HappyCooking.Desktop -- --demo      # profil demo, tidak disimpan
dotnet test tests/HappyCooking.Core.Tests                    # semua unit test
dotnet test tests/HappyCooking.Core.Tests --filter "FullyQualifiedName~CookingSessionTests"
dotnet build HappyCooking.slnx                               # semua proyek (butuh workload android + ios)
```

Versi paket diatur terpusat di `Directory.Packages.props`. Pengaturan build bersama ada di `Directory.Build.props`.

## Lokasi simpanan

`%LOCALAPPDATA%\HappyCooking\happycooking.db` di Windows, dan folder `LocalApplicationData` yang sama di platform lain. Pakai `--db <path>` untuk memakai lokasi lain.

## Publish desktop

```bash
dotnet publish src/HappyCooking.Desktop -c Release -r win-x64 --self-contained -o artifacts/publish/win-x64
dotnet publish src/HappyCooking.Desktop -c Release -r linux-x64 --self-contained -o artifacts/publish/linux-x64
dotnet publish src/HappyCooking.Desktop -c Release -r osx-arm64 --self-contained -o artifacts/publish/osx-arm64
```

ThreeNet menyertakan inti native untuk `win-x64`, `linux-x64`, `osx-arm64`, `osx-x64`, Android, dan iOS.

## Installer Windows

```powershell
powershell -ExecutionPolicy Bypass -File installer/build-installer.ps1
```

Skrip ini menjalankan tes, mem-publish build `win-x64` self-contained, lalu menjalankan Inno Setup (`ISCC.exe installer/HappyCooking.iss`). Hasilnya:

```
artifacts/installer/HappyCooking-Setup-<versi>-win-x64.exe
artifacts/installer/HappyCooking-<versi>-win-x64-portable.zip
```

Lampirkan kedua file itu ke rilis GitHub.

## Penomoran versi

`Directory.Build.props` adalah satu-satunya sumber versi: `<Version>` (misalnya `1.0.1`) dan `<AndroidVersionCode>` (bilangan bulat yang wajib naik satu setiap kali mengunggah ke Google Play). Kedua skrip build membaca nilai ini; pakai `-Version` / `-VersionCode` hanya untuk menimpanya.

## Android

```bash
dotnet publish src/HappyCooking.Android -c Release
```

Perintah ini menghasilkan APK untuk `android-arm64` dan `android-x64` (minimal API 24, mode landscape).

Untuk rilis yang ditandatangani, gunakan skripnya. Skrip ini membuat **AAB** (Android App Bundle, format wajib Google Play) sekaligus **APK** (untuk instal langsung dan rilis GitHub). Keystore tidak pernah disimpan di repo; simpan cadangannya (beserta file kata sandinya), karena setiap pembaruan berikutnya wajib ditandatangani dengan kunci yang sama:

```powershell
# sekali saja: buat keystore (keytool ada di JDK)
keytool -genkeypair -keystore happycooking.keystore -alias happycooking -keyalg RSA -keysize 2048 -validity 10000

# file kunci berisi tiga baris: HC_KEYSTORE=<lokasi>, HC_KEY_ALIAS=happycooking, HC_KEY_PASS=<kata sandi>
powershell -ExecutionPolicy Bypass -File installer/build-android.ps1 -KeyFile C:\path\happycooking.keystore.txt

# build, pasang ke perangkat yang terhubung, lalu jalankan game
powershell -ExecutionPolicy Bypass -File installer/build-android.ps1 -KeyFile C:\path\happycooking.keystore.txt -Install
```

Hasil:

```
artifacts/android/HappyCooking-<versi>-android.aab   unggah ke Google Play
artifacts/android/HappyCooking-<versi>-android.apk   instal langsung / rilis GitHub
```

Pasang APK dengan mengaktifkan "Instal aplikasi tidak dikenal" di perangkat, atau lewat `adb install`. Dengan `-Install`, skrip memanggil `installer/android-autoapprove.py` yang menjalankan `adb install -r` lalu mengetuk dialog konfirmasi vendor (misalnya layar keamanan "Lanjutkan" dan "Pasang" milik Huawei) lewat `uiautomator`. Skrip hanya mengetuk tombol persetujuan di dalam paket installer dan keamanan, dan tidak pernah mengetuk promosi toko aplikasi yang muncul di layar tersebut.

### Catatan Android

- **Audio**: audio native ThreeNet membuat proses berhenti paksa di Android (backend audio Rust-nya butuh konteks Android yang tidak pernah didaftarkan), jadi `Sfx` mengambil backend dari `Sfx.CreateBackend`. Android mengisinya dengan `AndroidAudioBackend`, yaitu `SoftwareMixer` yang mengalirkan suara ke `AudioTrack`. Desktop tetap memakai audio ThreeNet.
- **Sentuhan**: `MainActivity.DispatchTouchEvent` menandai ulang sentuhan bertipe alat *unknown* (adb `input`, sebagian panel murah dan emulator) menjadi *finger*, karena kalau tidak Avalonia mengabaikannya.
- **Uji dengan profil demo**: `adb shell touch /data/local/tmp/happycooking-demo` membuat peluncuran berikutnya memakai profil demo (tidak pernah disimpan). Hapus file itu setelah selesai.
- Aplikasi tidak meminta izin apa pun (tanpa INTERNET), menargetkan API 36, dan berjalan layar penuh dalam posisi mendatar.

## Google Play

Listing toko, grafis, screenshot, dan jawaban untuk setiap formulir Play Console (rating konten, keamanan data, target audiens, kebijakan keluarga) ada di [`store/play/README.md`](../../store/play/README.md). Kebijakan privasi ada di [`PRIVACY.md`](../../PRIVACY.md) (juga [`docs/privacy-policy.html`](../privacy-policy.html) untuk hosting web). Buat ulang ikon launcher, ikon Play, dan grafis fitur dengan `python tools/art/make_store_assets.py`.

## iOS

Di macOS: `dotnet build src/HappyCooking.iOS -c Release`, lalu lakukan signing dan deploy dengan perangkat Xcode.

---

*Dibuat oleh Ariana Mischa Fadhila dari Syubadubin Studios*
