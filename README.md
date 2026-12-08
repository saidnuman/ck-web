# ck-web

Ön yüzü saf HTML, CSS ve JavaScript; arka yüzü ise **.NET 10 Web API** ve **MySQL** ile geliştirilmiş dinamik ürün vitrini ve yönetim paneli uygulamasıdır.

## Özellikler

- **Ön Yüz (Frontend):** Vitrin (`index.html`), favoriler (`favori.html`), giriş (`giris_yap.html`) ve yönetim paneli (`admin.html`) sayfaları.
- **Arka Yüz (Backend):** `Backend/ProductShowcase.Api` altında ürün, kategori, favori, sayfa bölümleri, sayfa anlık görüntüleri, site ayarları ve yönetici yönetimi için REST API endpoint'leri.
- **Kimlik Doğrulama ve Medya:** JWT ve Google OAuth kimlik doğrulama, Cloudinary ile bulut medya depolama ve Docker desteği.

## Credits

- Bu projedeki `.gitignore` dosyası, [@hyuce](https://github.com/hyuce) tarafından oluşturulan [marmara-mekatronik/MRM3049](https://github.com/marmara-mekatronik/MRM3049/blob/main/.gitignore) deposundaki `.gitignore` dosyası temel alınarak `ck-web` projesi için uyarlanmıştır.
