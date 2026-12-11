# Happy Cooking: Progress / Catatan Pengembangan

*Dibuat oleh Ariana Mischa Fadhila dari Syubadubin Studios.* Roadmap: [PLAN.md](PLAN.md).

[English](#english) · [Bahasa Indonesia](#bahasa-indonesia)

---

## English

### Log

**2026-12-11: v1.0.1, Android on a real device + Google Play kit**

- **ThreeNet 0.13.1** (from 0.12). Desktop screenshot tour and 176 tests pass.
- **Android tested on a Huawei MatePad (Android 10, arm64)**: full play-through (title, name entry, map, cooking every mini-game, result, restaurant, farm, fishing, pets, recipes, trophies, friends, settings, language switch, pause/resume, update install keeps the save) with zero crashes.
- **Android fixes**: ThreeNet audio aborted the process at start-up, so audio now goes through `IAudioBackend` with an `AudioTrack` mixer on Android. Touch did nothing (`MainViewFactory` for the Avalonia 12 activity lifetime, plus re-tagging UNKNOWN-tool touches). Full-screen immersive mode, keep-screen-on, pause audio and save in `OnPause`. Cloud save is hidden on mobile. 3D views fade in after their first frame.
- **Bugs fixed for every platform**: settings texts did not switch language live (Avalonia 12 indexer bindings need `"Item"`). The title said "Chef Chef" after the default profile was saved during onboarding. Long island names overlapped the weather text. Map recipe tags slid under the buttons. The decorate progress bar hid under the dock on 16:10 screens.
- **Android release**: `build-android.ps1` builds a signed **AAB** (Google Play) and **APK**. `-Install` deploys over adb with `android-autoapprove.py`, which taps the vendor install prompts. Adaptive launcher icons. Version and `AndroidVersionCode` are now set only in `Directory.Build.props`.
- **Google Play kit** in `store/play`: EN + ID listing text (fastlane layout), 512 px icon, 1024×500 feature graphic, 8 phone + 8 real-tablet screenshots per language, and answers for content rating, data safety, target audience and Families policy. Privacy policy: `PRIVACY.md` and `docs/privacy-policy.html`.

**2026-10-20: v1.0 built**

- **Assets (Rodin MCP)**: 6 rigged characters, 7 sculpted dishes and 1 cooking pot (GLB); logo, world map, cast lineup, 13 UI icons and 8 pet portraits.
- **Asset pipeline (Blender)**: `tools/blender/process_assets.py` normalises, decimates, downsizes textures, rigs (Root/Body/Head) and adds Idle/Happy/Talk clips. 131 MB → 6.3 MB. `tools/art/prepare_art.py` keys out backgrounds and crops portraits and region cards.
- **Core**: `GameSession` with 12 systems (Economy, Inventory, Kitchen + CookingSession, Farm, Fishing, Pets, Restaurant, Quests, Achievements, Social, World, Seasonal) and a struct event bus. Bilingual JSON content: 6 regions, 65 ingredients, 33 recipes, 12 crops, 10 fish, 8 pets, 18 quests, 14 achievements, 8 decorations, 5 events.
- **Data**: SQLite save store (WAL, cooking log) and synced-folder cloud save with newest-wins sync.
- **App**: Avalonia 12 + ThreeNet. Title, map, kitchen, restaurant, farm, fishing, pets, recipe book, trophies, friends and settings screens. Five 3D stages plus a turntable preview, synthesised audio, a sticker-style theme with Lilita One and Nunito.
- **Platforms**: Desktop runs; Android and iOS heads compile.
- **Tests**: 176 unit tests passing.
- **Docs**: README, EN/ID docs, screenshots from the automated tour (`--screenshots`).
- **Release**: moved into the `SyubadubinStudios/HappyCooking` repo. Windows installer (Inno Setup, English + Indonesian wizard, per-user install) and portable zip built with `installer/build-installer.ps1`. Smoke-tested: silent install, full screenshot tour from the installed copy, clean uninstall.
- **Android release**: signed APK (arm64 + x64) built with `installer/build-android.ps1` and attached to v1.0.0. Not yet run on a device or emulator (the local emulator needs WHPX).

### Status by SDD module

| Module | Status | Notes |
|---|---|---|
| Recipe System | ✅ | 33 recipes, 6 mini-game kinds, stars, fun facts |
| Customer System | ✅ | Guests, patience, tips, rating |
| Quest System | ✅ | 18 chained quests |
| Pet System | ✅ | 8 pets, hunger, bonuses (2D portraits) |
| Farm System | ✅ | Real-time growth, rain bonus, up to 12 plots |
| Fishing System | ✅ | Rarity, night-only fish, per-island tables |
| Achievement System | ✅ | 14 trophies |
| Multiplayer Social System | 🟡 Partial | Offline friend and gift codes; no online play yet |

### Status by SDD feature

| Feature | Status |
|---|---|
| 3D cooking gameplay | ✅ |
| World exploration (6 regions) | ✅ |
| 300+ recipes | 🟡 33 so far |
| Restaurant building | 🟡 Decorations on fixed spots |
| Pet collection | ✅ |
| Farming / Fishing | ✅ |
| Multiplayer social | 🟡 Offline codes |
| Cultural food education | ✅ Fun facts EN/ID |
| Seasonal events | ✅ 5 events |
| ThreeNet showcase: HDR, PBR, bloom, particles, ocean, day/night, weather | ✅ |
| Toon shading | 🟡 Soft PBR "clay" style used instead |
| Cloud save | 🟡 Synced folder |
| Platforms | ✅ Desktop · ✅ Android (device-tested, Play kit ready) · 🟡 iOS compiles, needs macOS |

### Known limitations

- The iOS build requires macOS for linking and signing.
- After a cloud sync downloads a newer save, the game must be restarted to load it. Saving is locked until then.
- On some GPUs, effects (fire, particles, water) fall back silently if unsupported.
- Graphics quality applies to the next screen opened.

---

## Bahasa Indonesia

### Catatan

**2026-12-11: v1.0.1, Android di perangkat nyata + paket Google Play**

- **ThreeNet 0.13.1** (dari 0.12). Tur screenshot desktop dan 176 tes lulus.
- **Android diuji di Huawei MatePad (Android 10, arm64)**: dimainkan dari awal sampai akhir (judul, isi nama, peta, semua mini-game memasak, hasil, restoran, kebun, memancing, hewan, resep, trofi, teman, pengaturan, ganti bahasa, jeda/lanjut, instal pembaruan tetap menyimpan progres) tanpa crash sama sekali.
- **Perbaikan Android**: audio ThreeNet membuat aplikasi berhenti paksa saat mulai, jadi audio kini lewat `IAudioBackend` dengan mixer `AudioTrack` di Android. Sentuhan tidak berfungsi (`MainViewFactory` untuk lifetime activity Avalonia 12, plus penandaan ulang sentuhan bertipe UNKNOWN). Mode layar penuh imersif, layar tetap menyala, audio dijeda dan progres disimpan di `OnPause`. Simpan cloud disembunyikan di mobile. Tampilan 3D muncul perlahan setelah frame pertama.
- **Bug yang diperbaiki untuk semua platform**: teks pengaturan tidak langsung berganti bahasa (binding indexer Avalonia 12 butuh `"Item"`). Layar judul menampilkan "Chef Chef" karena profil default tersimpan saat onboarding. Nama pulau yang panjang menimpa teks cuaca. Label resep di peta tertutup tombol. Progress bar menghias tersembunyi di bawah dock pada layar 16:10.
- **Rilis Android**: `build-android.ps1` membuat **AAB** (Google Play) dan **APK** bertanda tangan. `-Install` memasang lewat adb dengan `android-autoapprove.py` yang mengetuk dialog instal vendor. Ikon launcher adaptif. Versi dan `AndroidVersionCode` kini hanya diatur di `Directory.Build.props`.
- **Paket Google Play** di `store/play`: teks listing EN + ID (format fastlane), ikon 512 px, grafis fitur 1024×500, 8 screenshot ponsel + 8 screenshot tablet asli per bahasa, serta jawaban untuk rating konten, keamanan data, target audiens, dan kebijakan keluarga. Kebijakan privasi: `PRIVACY.md` dan `docs/privacy-policy.html`.

**2026-10-20: v1.0 selesai dibangun**

- **Aset (Rodin MCP)**: 6 tokoh ber-rig, 7 hidangan yang dipahat, dan 1 panci (GLB); logo, peta dunia, ilustrasi tokoh, 13 ikon UI, dan 8 potret hewan peliharaan.
- **Pipeline aset (Blender)**: `tools/blender/process_assets.py` menormalisasi, men-decimate, mengecilkan tekstur, membuat rig (Root/Body/Head), dan menambah klip Idle/Happy/Talk. 131 MB → 6,3 MB. `tools/art/prepare_art.py` menghapus latar serta memotong potret dan kartu wilayah.
- **Core**: `GameSession` dengan 12 sistem (Economy, Inventory, Kitchen + CookingSession, Farm, Fishing, Pets, Restaurant, Quests, Achievements, Social, World, Seasonal) dan event bus berbasis struct. Konten JSON dua bahasa: 6 wilayah, 65 bahan, 33 resep, 12 tanaman, 10 ikan, 8 hewan, 18 misi, 14 trofi, 8 dekorasi, 5 event.
- **Data**: penyimpanan SQLite (WAL, riwayat memasak) dan simpan cloud via folder tersinkron, dengan aturan salinan terbaru yang menang.
- **Aplikasi**: Avalonia 12 + ThreeNet. Layar judul, peta, dapur, restoran, kebun, memancing, hewan, buku resep, trofi, teman, dan pengaturan. Lima stage 3D plus pratinjau meja putar, audio sintesis, tema gaya stiker dengan Lilita One dan Nunito.
- **Platform**: Desktop berjalan; head Android dan iOS berhasil di-compile.
- **Test**: 176 unit test lulus.
- **Dokumentasi**: README, dokumen EN/ID, screenshot dari tur otomatis (`--screenshots`).
- **Rilis**: dipindahkan ke repo `SyubadubinStudios/HappyCooking`. Installer Windows (Inno Setup, wizard Inggris + Indonesia, pemasangan per pengguna) dan zip portable dibuat dengan `installer/build-installer.ps1`. Diuji: pemasangan senyap, tur screenshot penuh dari hasil instalasi, uninstall bersih.
- **Rilis Android**: APK bertanda tangan (arm64 + x64) dibuat dengan `installer/build-android.ps1` dan dilampirkan di v1.0.0. Belum dijalankan di perangkat atau emulator (emulator lokal butuh WHPX).

### Status per modul SDD

| Modul | Status | Catatan |
|---|---|---|
| Recipe System | ✅ | 33 resep, 6 jenis mini-game, bintang, fakta menarik |
| Customer System | ✅ | Tamu, kesabaran, tip, rating |
| Quest System | ✅ | 18 misi berantai |
| Pet System | ✅ | 8 hewan, rasa lapar, bonus (potret 2D) |
| Farm System | ✅ | Tumbuh real-time, bonus hujan, hingga 12 petak |
| Fishing System | ✅ | Kelangkaan, ikan malam, tabel per pulau |
| Achievement System | ✅ | 14 trofi |
| Multiplayer Social System | 🟡 Sebagian | Kode teman dan hadiah tanpa internet; belum ada main online |

### Status per fitur SDD

| Fitur | Status |
|---|---|
| Gameplay memasak 3D | ✅ |
| Jelajah dunia (6 wilayah) | ✅ |
| 300+ resep | 🟡 Baru 33 |
| Membangun restoran | 🟡 Dekorasi di posisi tetap |
| Koleksi hewan | ✅ |
| Berkebun / memancing | ✅ |
| Sosial multiplayer | 🟡 Kode tanpa internet |
| Edukasi budaya kuliner | ✅ Fakta menarik EN/ID |
| Event musiman | ✅ 5 event |
| Pamer ThreeNet: HDR, PBR, bloom, partikel, laut, siang/malam, cuaca | ✅ |
| Toon shading | 🟡 Memakai gaya PBR lembut "tanah liat" |
| Simpan cloud | 🟡 Folder tersinkron |
| Platform | ✅ Desktop · ✅ Android (diuji di perangkat, paket Play siap) · 🟡 iOS ter-compile, butuh macOS |

### Keterbatasan yang diketahui

- Build iOS membutuhkan macOS untuk linking dan signing.
- Setelah sinkron cloud mengunduh simpanan yang lebih baru, game harus dimulai ulang untuk memuatnya. Sampai saat itu penyimpanan dikunci.
- Di sebagian GPU, efek (api, partikel, air) otomatis dinonaktifkan kalau tidak didukung.
- Kualitas grafis berlaku di layar berikutnya yang dibuka.
