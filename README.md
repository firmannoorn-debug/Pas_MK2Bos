# ❄️ MK2 Game Project
### *Platformer Adventure — SMK Telkom Purwokerto*

[![Unity](https://img.shields.io/badge/Unity-2022.3_LTS-black.svg?style=for-the-badge&logo=unity)](https://unity.com/)
[![Language](https://img.shields.io/badge/C%23-Script-239120.svg?style=for-the-badge&logo=csharp)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![License](https://img.shields.io/badge/License-MIT-brightgreen.svg?style=for-the-badge)](LICENSE)
[![School](https://img.shields.io/badge/SMK_Telkom-Purwokerto-red.svg?style=for-the-badge)](https://smktelkom-pwt.sch.id/)
[![Status](https://img.shields.io/badge/Status-In_Development-yellow.svg?style=for-the-badge)]()

> Sebuah game platformer 2D yang dikembangkan sebagai proyek pembelajaran di jurusan **Software and Game Development (PPLG)**. Jelajahi level yang menantang, kumpulkan koin, dan selamatkan diri dari berbagai rintangan mematikan!

---

## 🎮 Gameplay Preview

```
  ┌─────────────────────────────────────────┐
  │  Koin: 5          ♥ ♥ ♥                │
  │                                         │
  │        🧑                   🏆          │
  │   ████████      ██████████████          │
  │              🔥        🔥               │
  └─────────────────────────────────────────┘
```

---

## ✨ Fitur Utama

| Fitur | Deskripsi |
|-------|-----------|
| 🏃 **Smooth Platforming** | Mekanik pergerakan karakter yang responsif dan nyaman |
| 🪙 **Sistem Koin** | Kumpulkan koin di setiap level, skor tersimpan antar level |
| ☠️ **Obstacle Mematikan** | DeathBox, api, dan duri yang menantang skill pemain |
| 🎵 **Sound System** | Musik berbeda di setiap level + tombol on/off suara |
| 🏆 **Level Progression** | 3 level dengan tingkat kesulitan yang meningkat |
| 🖥️ **UI Lengkap** | Menu utama, menu menang (Finish), dan menu gagal (Failed) |
| ⚙️ **Settings** | Pengaturan suara yang tersimpan antar sesi |

---

## 🕹️ Cara Bermain

### Kontrol
| Tombol | Aksi |
|--------|------|
| `←` `→` atau `A` `D` | Gerak kiri / kanan |
| `↑` atau `W` atau `Space` | Lompat |

### Tujuan
1. Kumpulkan **koin** sebanyak mungkin di setiap level
2. Hindari **api**, **duri**, dan **DeathBox**
3. Capai **piala 🏆** di ujung level untuk lanjut ke level berikutnya
4. Selesaikan semua **3 level** untuk menang!

---

## 🚀 Cara Menjalankan Game

### Download & Play
1. Unduh build terbaru di bagian [**Releases**](https://github.com/Ice-Nao-Eevee/MK2_game_project/releases)
2. Ekstrak file `output.zip`
3. Jalankan `Home Screen.exe`
4. Selamat bermain! 🎉

### Buka di Unity (untuk Developer)
```bash
# Clone repository
git clone https://github.com/Ice-Nao-Eevee/MK2_game_project.git

# Buka Unity Hub
# Klik "Add project from disk"
# Pilih folder hasil clone
# Gunakan Unity versi 2022.3 LTS
```

---

## 📁 Struktur Project

```
MK2_game_project/
├── Assets/
│   ├── Scripts/
│   │   ├── PlayerMovement.cs      # Kontrol pergerakan pemain
│   │   ├── ScoreManager.cs        # Sistem koin & skor
│   │   ├── SoundManager.cs        # Sistem suara
│   │   ├── Coin.cs                # Logika pengambilan koin
│   │   ├── FinishManager.cs       # Logika selesai level
│   │   └── DeathManager.cs        # Logika kematian pemain
│   ├── Scenes/
│   │   ├── Menu.unity             # Layar utama
│   │   ├── Level1.unity           # Level 1
│   │   ├── Level2.unity           # Level 2
│   │   └── Level3.unity           # Level 3
│   ├── Sprites/                   # Asset gambar & karakter
│   ├── Audio/                     # File musik & sound effect
│   └── Prefabs/                   # Objek yang dapat digunakan ulang
├── ProjectSettings/               # Konfigurasi Unity Engine
└── README.md
```

---

## 🛠️ Teknologi

- **Engine:** Unity 2022.3 LTS
- **Bahasa:** C# (C-Sharp)
- **UI Design:** Unity UI System + TextMeshPro
- **Version Control:** Git & GitHub
- **Asset Design:** Figma

---

## 👥 Tim Pengembang

Dikembangkan oleh siswa jurusan Firman Noor Adi Nugroho PPLG (Pengembangan Perangkat Lunak dan Gim)**
**SMK Telkom Purwokerto** — 2026

---

## 📄 Lisensi

Proyek ini menggunakan lisensi [MIT](LICENSE) — bebas digunakan untuk keperluan pembelajaran.

---

<div align="center">
  <sub>Made with ❤️ by Ice-Nao-Eevee • SMK Telkom Purwokerto 2026</sub>
</div>
