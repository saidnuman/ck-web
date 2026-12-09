<div align="center">
  <img src="images/LOGO.png" alt="Çılgın Kırkyamacı Logo" width="220" />
  <h1>Çılgın Kırkyamacı (<code>ck-web</code>)</h1>
  <p>Saf HTML/CSS/JS ön yüz ve .NET 10 Web API + MySQL arka yüz ile geliştirilmiş dinamik ürün vitrini ve yönetim paneli.</p>

  <p>
    <a href="https://saidnuman.github.io/ck-web/"><strong>Canlı Önizleme</strong></a>
  </p>

  <p>
    <img src="https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt=".NET 10" />
    <img src="https://img.shields.io/badge/MySQL-4479A1?style=flat-square&logo=mysql&logoColor=white" alt="MySQL" />
    <img src="https://img.shields.io/badge/JavaScript-ES6+-F7DF1E?style=flat-square&logo=javascript&logoColor=black" alt="JavaScript" />
    <img src="https://img.shields.io/badge/Docker-2496ED?style=flat-square&logo=docker&logoColor=white" alt="Docker" />
  </p>
</div>

## Özellikler

- **Vitrin & Kullanıcı Deneyimi:** Ana vitrin (`index.html`), favori listesi (`favori.html`) ve kullanıcı girişi (`giris_yap.html`).
- **Yönetim Paneli (CK Studio):** `admin.html` üzerinden ürün, kategori, sayfa bölümleri, sayfa anlık görüntüleri ve site ayarlarının yönetimi.
- **REST API (`.NET 10`):** `Backend/ProductShowcase.Api` altında Entity Framework Core ve MySQL ile geliştirilmiş katmanlı API mimarisi.
- **Kimlik Doğrulama & Entegrasyonlar:** JWT ve Google OAuth oturum yönetimi, Cloudinary bulut medya depolama ve SMTP e-posta desteği.
- **Dağıtım:** Backend için `Dockerfile` desteği ve frontend için GitHub Pages entegrasyonu.

## Teknoloji Yığını

| Katman | Teknolojiler |
| :--- | :--- |
| **Ön Yüz (Frontend)** | HTML5, CSS3, Vanilla JavaScript |
| **Arka Yüz (Backend)** | .NET 10 Web API, Entity Framework Core |
| **Veritabanı** | MySQL (`MySql.EntityFrameworkCore`) |
| **Kimlik & Servisler** | JWT Bearer, Google OAuth, Cloudinary, SMTP |
| **Altyapı** | Docker, GitHub Actions, GitHub Pages |

## Proje Yapısı

```text
ck-web/
├── index.html                  # Ana ürün vitrini
├── favori.html                 # Favori ürünler sayfası
├── giris_yap.html              # Kullanıcı giriş ekranı
├── admin.html                  # CK Studio yönetim paneli
├── Css/                        # Stil dosyaları
├── Js/                         # İstemci tarafı scriptler
├── images/                     # Marka logosu ve statik görseller
└── Backend/
    └── ProductShowcase.Api/    # .NET 10 Web API (Controllers, Entities, Services, Migrations)
```

## Kurulum ve Çalıştırma

### Gereksinimler
- [.NET 10 SDK](https://dotnet.microsoft.com/)
- MySQL 8+
- *(İsteğe bağlı)* Docker

### 1. Yapılandırma
`Backend/ProductShowcase.Api/appsettings.example.json` dosyasını `appsettings.json` olarak kopyalayıp kendi MySQL bağlantı dizenizi, JWT anahtarınızı, Google OAuth, SMTP ve Cloudinary bilgilerinizi girin.

### 2. Arka Yüzü (API) Başlatma
```bash
cd Backend/ProductShowcase.Api
dotnet ef database update
dotnet run
```

### 3. Ön Yüzü Açma
Kök dizindeki `index.html` dosyasını doğrudan tarayıcıda veya bir yerel sunucu (ör. VS Code Live Server) ile açabilirsiniz.

## Credits

- Bu projedeki `.gitignore` dosyası, [@hyuce](https://github.com/hyuce) tarafından oluşturulan [marmara-mekatronik/MRM3049](https://github.com/marmara-mekatronik/MRM3049) deposundaki `.gitignore` dosyası temel alınarak `ck-web` projesi için uyarlanmıştır.
