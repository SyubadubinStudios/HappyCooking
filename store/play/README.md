# Google Play publishing kit · Paket publikasi Google Play

[English](#english) · [Bahasa Indonesia](#bahasa-indonesia)

Everything needed to put Happy Cooking on Google Play: the store listing text and graphics (in the [fastlane supply](https://docs.fastlane.tools/actions/supply/) layout), and the answers for every Play Console form.

```
store/play/
├── README.md                       this guide
└── metadata/android/
    ├── en-US/                      English (United States), the default language
    │   ├── title.txt               app name, max 30 chars
    │   ├── short_description.txt   max 80 chars
    │   ├── full_description.txt    max 4000 chars
    │   ├── changelogs/2.txt        "What's new" for versionCode 2 (1.0.1), max 500 chars
    │   └── images/
    │       ├── icon.png            512 x 512, 32-bit PNG
    │       ├── featureGraphic.png  1024 x 500, 24-bit PNG
    │       ├── phoneScreenshots/   8 x 1920 x 1080 (16:9)
    │       └── tenInchScreenshots/ 8 x 1920 x 1200 (16:10), captured on a real tablet
    └── id/                         Indonesian, same files
```

The release bundle is built by `installer/build-android.ps1` (see `docs/en/building-and-release.md`):
`artifacts/android/HappyCooking-<version>-android.aab` goes to Play, and the `.apk` is for sideloading and testing.

| Source | Regenerate with |
|---|---|
| `icon.png`, `featureGraphic.png`, launcher icons | `python tools/art/make_store_assets.py` |
| `phoneScreenshots/` | `dotnet run --project src/HappyCooking.Desktop -- --screenshots <dir>`, then upscale 1280x720 to 1920x1080 |
| `tenInchScreenshots/` | Demo profile on a tablet: `adb shell touch /data/local/tmp/happycooking-demo`, restart the app, `adb exec-out screencap -p > shot.png`. Remove the flag file afterwards. |

---

## English

### 1. Create the app

| Field | Value |
|---|---|
| App name | Happy Cooking: Kids Kitchen |
| Default language | English (United States) – en-US. Then add the **Indonesian – id** translation. |
| App or game | Game |
| Free or paid | Free |
| Package name | `com.syubadubin.happycooking` (fixed in the first upload, it can never change) |

### 2. Store settings

| Field | Value |
|---|---|
| Category | Game → **Educational** (alternatives: Casual, Simulation) |
| Tags | Cooking, Kids, Educational, Simulation, Casual, Offline, Pets |
| Email | the studio's support address (Play shows it publicly; required) |
| Website | https://github.com/SyubadubinStudios/HappyCooking |
| Privacy policy URL | https://github.com/SyubadubinStudios/HappyCooking/blob/main/PRIVACY.md (or `docs/privacy-policy.html` if GitHub Pages is enabled for `/docs`) |

### 3. App content (Policy → App content)

**Privacy policy**: the URL above.

**Ads**: No, the app does not contain ads.

**App access**: All functionality is available without special access (no login).

**Content rating (IARC questionnaire)**: Category *Game*. Answer **No** to everything: violence, blood, fear, sexuality, nudity, language, controlled substances (alcohol/tobacco/drugs), gambling or simulated gambling, crude humour, user interaction or chat, sharing location, sharing personal info, digital purchases, unrestricted internet. Expected result: **ESRB Everyone, PEGI 3, IARC 3+**.
*Note:* "Mr. Burnt Onion" is a comic grumpy character, not violence. Gifts are codes typed by hand and never reach a server, so they are not user-to-user communication.

**Target audience and content**:
- Target age groups: **5 and under, 6–8, 9–12**. Because children are included, the app must follow the **Families Policy**.
- Appeal to children: yes, the app is designed for children.
- The app has no ads, no SDKs, no data collection and no external links meant for children, so it already meets the Families requirements. Optionally apply for **Teacher Approved**.

**Data safety**:
- Does your app collect or share any of the required user data types? **No.**
  (Name and progress are stored only on the device. Data processed only on the device does not count as "collected".)
- Is all data encrypted in transit? Not applicable, nothing is transmitted.
- Can users request deletion? Nothing is stored by the developer. Uninstalling or clearing storage removes everything.
- Result in the store: *No data collected · No data shared with third parties*.

**Other declarations**: Government app: No. Financial features: None. Health: No. News app: No. COVID-19 app: No. Advertising ID: No (the app does not use it). Actor/sensitive permissions: none requested (the manifest has no INTERNET, storage, camera, location or account permissions).

### 4. Store listing (Grow → Store presence → Main store listing)

Copy each text file into the matching field for **en-US** and **id**, then upload:
app icon `icon.png`, feature graphic `featureGraphic.png`, phone screenshots (2–8), 10-inch tablet screenshots (up to 8). The same 10-inch set can be used for 7-inch tablets. A promo video is optional.

### 5. Release

1. Build: `powershell -ExecutionPolicy Bypass -File installer/build-android.ps1 -KeyFile <keyfile>`.
2. **Play App Signing**: on the first upload, let Google manage the app signing key. The keystore used by the script becomes the **upload key**. Keep the keystore file and its password safe and outside the repository. Without it you cannot publish updates (Google can reset an upload key, but only after a support request).
3. **New personal developer accounts** must first run a **closed test with at least 12 testers for 14 days** before they can apply for production. Organisation accounts can go straight to production.
4. Upload `HappyCooking-<version>-android.aab` to a track (internal → closed → production) and paste `changelogs/<versionCode>.txt` as the release notes.
5. Each new upload needs a higher `versionCode` (`-VersionCode` on the script).

Optional automation: `fastlane supply --aab artifacts/android/HappyCooking-1.0.1-android.aab --metadata_path store/play/metadata/android --track internal --json_key <service-account.json>`.

### Checklist

- [ ] Developer account verified, support email set
- [ ] Privacy policy URL reachable (push `PRIVACY.md` first)
- [ ] App content forms: ads, app access, content rating, target audience, data safety, declarations
- [ ] Listing EN + ID: text, icon, feature graphic, phone and tablet screenshots
- [ ] Countries/regions selected (for example Indonesia + worldwide)
- [ ] AAB uploaded with Play App Signing, release notes added
- [ ] Closed test 12 testers / 14 days (personal accounts only), then production

---

## Bahasa Indonesia

### 1. Membuat aplikasi

| Kolom | Isi |
|---|---|
| Nama aplikasi | Happy Cooking: Kids Kitchen (listing Indonesia: Happy Cooking: Dapur Anak) |
| Bahasa default | English (United States) – en-US. Lalu tambahkan terjemahan **Indonesian – id**. |
| Aplikasi atau game | Game |
| Gratis atau berbayar | Gratis |
| Nama paket | `com.syubadubin.happycooking` (terkunci sejak unggahan pertama, tidak bisa diganti) |

### 2. Setelan toko

| Kolom | Isi |
|---|---|
| Kategori | Game → **Edukasi** (alternatif: Kasual, Simulasi) |
| Tag | Memasak, Anak, Edukasi, Simulasi, Kasual, Offline, Hewan peliharaan |
| Email | alamat dukungan studio (ditampilkan publik oleh Play; wajib) |
| Situs web | https://github.com/SyubadubinStudios/HappyCooking |
| URL kebijakan privasi | https://github.com/SyubadubinStudios/HappyCooking/blob/main/PRIVACY.md (atau `docs/privacy-policy.html` jika GitHub Pages diaktifkan untuk `/docs`) |

### 3. Konten aplikasi (Kebijakan → Konten aplikasi)

**Kebijakan privasi**: URL di atas.

**Iklan**: Tidak, aplikasi tidak berisi iklan.

**Akses aplikasi**: Semua fitur tersedia tanpa akses khusus (tanpa login).

**Rating konten (kuesioner IARC)**: Kategori *Game*. Jawab **Tidak** untuk semua pertanyaan: kekerasan, darah, rasa takut, seksualitas, ketelanjangan, bahasa kasar, zat terlarang (alkohol/rokok/narkoba), judi atau simulasi judi, humor kasar, interaksi pengguna atau obrolan, berbagi lokasi, berbagi info pribadi, pembelian digital, internet tanpa batas. Hasil yang diharapkan: **ESRB Everyone, PEGI 3, IARC 3+**.
*Catatan:* "Pak Bawang Gosong" adalah tokoh lucu yang cemberut, bukan kekerasan. Hadiah berupa kode yang diketik manual dan tidak pernah dikirim ke server, jadi bukan komunikasi antarpengguna.

**Target audiens dan konten**:
- Kelompok usia: **5 tahun ke bawah, 6–8, 9–12**. Karena menyasar anak, aplikasi wajib mengikuti **Kebijakan Keluarga (Families Policy)**.
- Menarik bagi anak: ya, aplikasi memang dibuat untuk anak.
- Tidak ada iklan, SDK, pengumpulan data, maupun tautan keluar untuk anak, jadi syarat Families sudah terpenuhi. Opsional: daftar program **Teacher Approved (Disetujui Guru)**.

**Keamanan data (Data safety)**:
- Apakah aplikasi mengumpulkan atau membagikan jenis data pengguna yang diwajibkan? **Tidak.**
  (Nama dan progres hanya disimpan di perangkat. Data yang hanya diproses di perangkat tidak terhitung "dikumpulkan".)
- Apakah data dienkripsi saat transit? Tidak berlaku, tidak ada yang dikirim.
- Bisakah pengguna meminta penghapusan? Developer tidak menyimpan apa pun. Mencopot aplikasi atau menghapus penyimpanan akan menghapus semuanya.
- Hasil di toko: *Tidak ada data yang dikumpulkan · Tidak ada data yang dibagikan ke pihak ketiga*.

**Deklarasi lain**: Aplikasi pemerintah: Tidak. Fitur keuangan: Tidak ada. Kesehatan: Tidak. Aplikasi berita: Tidak. Aplikasi COVID-19: Tidak. ID Iklan: Tidak (aplikasi tidak memakainya). Izin sensitif: tidak ada (manifest tidak meminta INTERNET, penyimpanan, kamera, lokasi, atau akun).

### 4. Listing toko (Kembangkan → Kehadiran di toko → Listing toko utama)

Salin setiap berkas teks ke kolom yang sesuai untuk **en-US** dan **id**, lalu unggah:
ikon `icon.png`, grafis fitur `featureGraphic.png`, screenshot ponsel (2–8), dan screenshot tablet 10 inci (maksimal 8). Set 10 inci yang sama boleh dipakai untuk tablet 7 inci. Video promo bersifat opsional.

### 5. Rilis

1. Build: `powershell -ExecutionPolicy Bypass -File installer/build-android.ps1 -KeyFile <keyfile>`.
2. **Play App Signing**: pada unggahan pertama, biarkan Google mengelola kunci penandatanganan aplikasi. Keystore yang dipakai skrip menjadi **kunci unggah (upload key)**. Simpan berkas keystore dan kata sandinya dengan aman di luar repositori. Tanpa keystore itu, pembaruan tidak bisa diterbitkan (Google bisa me-reset kunci unggah, tetapi harus lewat permintaan dukungan).
3. **Akun developer pribadi yang baru** wajib menjalankan **uji tertutup dengan minimal 12 penguji selama 14 hari** sebelum bisa mengajukan rilis produksi. Akun organisasi bisa langsung ke produksi.
4. Unggah `HappyCooking-<versi>-android.aab` ke sebuah jalur rilis (internal → tertutup → produksi), lalu tempel `changelogs/<versionCode>.txt` sebagai catatan rilis.
5. Setiap unggahan baru harus memakai `versionCode` yang lebih tinggi (parameter `-VersionCode` pada skrip).

Otomasi opsional: `fastlane supply --aab artifacts/android/HappyCooking-1.0.1-android.aab --metadata_path store/play/metadata/android --track internal --json_key <service-account.json>`.

### Daftar periksa

- [ ] Akun developer terverifikasi, email dukungan diisi
- [ ] URL kebijakan privasi bisa diakses (push `PRIVACY.md` dulu)
- [ ] Formulir konten aplikasi: iklan, akses aplikasi, rating konten, target audiens, keamanan data, deklarasi
- [ ] Listing EN + ID: teks, ikon, grafis fitur, screenshot ponsel dan tablet
- [ ] Negara/wilayah dipilih (misalnya Indonesia + seluruh dunia)
- [ ] AAB diunggah dengan Play App Signing, catatan rilis diisi
- [ ] Uji tertutup 12 penguji / 14 hari (khusus akun pribadi), lalu produksi
