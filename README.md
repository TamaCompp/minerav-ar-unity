# MINERAV AR (Unity)

Aplikasi Augmented Reality Android untuk koleksi **Museum Geoteknologi Mineral UPN "Veteran" Yogyakarta**.
Arahkan kamera HP ke kartu marker koleksi, model 3D koleksi akan muncul di atas kartu. Ketuk model untuk membelahnya dan melihat penampang bagian dalam.

## Koleksi

| Kartu | Koleksi |
|---|---|
| 1/5 | Kristal Kuarsa |
| 2/5 | Zamrud |
| 3/5 | Batu dari Antartika (biotit) |
| 4/5 | Tengkorak Manusia Purba (Homo erectus) |
| 5/5 | Kepala Gajah Purba |

## Teknologi

- Unity 6.6 (6000.6.12f1), template AR Mobile
- AR Foundation + Google ARCore (Image Tracking)
- Unity glTFast untuk mengimpor model .glb
- C# (`Assets/Scripts/KoleksiMarker.cs`, `Assets/Scripts/KoleksiBelah.cs`)

## Asal model 3D

Model 3D dibuat secara prosedural dengan JavaScript (three.js) pada versi web MINERAV,
lalu diekspor ke format glTF (.glb) dan diimpor ke Unity (`Assets/Koleksi`).
Setiap model terbagi menjadi dua belahan (`Belahan_Kanan`, `Belahan_Kiri`) untuk fitur belah.

## Struktur penting

```
Assets/
├── Koleksi/   model .glb kelima koleksi
├── Marker/    gambar kartu marker + DaftarKartu (Reference Image Library)
└── Scripts/   KoleksiMarker.cs (deteksi kartu), KoleksiBelah.cs (ketuk untuk membelah)
```

## Menjalankan

1. Buka folder project ini dengan Unity Hub (Unity 6.6 + Android Build Support).
2. File → Build Profiles → Android → Build And Run (HP Android yang mendukung ARCore).
3. Cetak kartu marker (`Assets/Marker`), lebar kartu ±9 cm, lalu arahkan kamera ke kartu.

## Tim

Projek mata kuliah Komputer dan Masyarakat, Informatika UPN "Veteran" Yogyakarta.
