# Otel Rezervasyon Sistemi

Bursa Uludağ Üniversitesi Yönetim Bilişim Sistemleri Bölümü **IYZ2209 Nesne Yönelimli Programlama** dersi dönem projesi kapsamında C#, .NET 8, Windows Forms ve MySQL kullanılarak katmanlı mimariyle geliştirilmiş masaüstü otel rezervasyon uygulamasıdır.

## Amaç
Resepsiyon görevlilerinin oda kayıtlarını (Standart, Suit, Aile), misafir bilgilerini ve rezervasyon süreçlerini (müsaitlik sorgulama, tarih çakışma kontrolü, çok biçimli ücret hesaplama, onaylama, giriş/çıkış ve iptal) tek bir masaüstü uygulamasında güvenilir biçimde yönetmesini sağlamak.

## Proje Bilgileri
- **Grup Kodu ve Konu:** G29 — Otel Rezervasyon Sistemi (Bireysel Proje)
- **Geliştirici:** Tuba Reyyan Aslı ([@tugbaasli18-svg](https://github.com/tugbaasli18-svg))
- **GitHub Deposu:** https://github.com/tugbaasli18-svg/G-29-Otel-Rezervasyon-Sistemi
- **GitHub Projects Panosu:** https://github.com/users/tugbaasli18-svg/projects

## Kullanılan Teknolojiler ve Sürümler
- **.NET SDK:** .NET 8.0 (`net8.0` / `net8.0-windows`)
- **Arayüz:** Windows Forms (WinForms)
- **Veri Tabanı:** MySQL 8.0+
- **Bağımlılıklar:** `MySqlConnector` (parametreli SQL veri erişimi için), `xUnit` (senaryo doğrulama testleri için)

## Çözüm Yapısı
- `src/OtelRezervasyon.Varliklar` — Varlık sınıfları (`Oda`, `StandartOda`, `SuitOda`, `AileOdasi`, `Misafir`, `Rezervasyon`), kapsülleme ve çok biçimli fiyat hesaplama.
- `src/OtelRezervasyon.VeriErisim` — Depo arayüzleri (`IOdaDeposu`, `IMisafirDeposu`, `IRezervasyonDeposu`), parametreli MySQL depoları ve yerel geliştirme için bellek içi depolar.
- `src/OtelRezervasyon.IsMantigi` — İş kuralları ve servisler (`OdaServisi`, `MisafirServisi`, `RezervasyonServisi`).
- `src/OtelRezervasyon.Arayuz` — Windows Forms masaüstü arayüzü (`AnaForm`, `RezervasyonlarKontrol`, `OdalarKontrol`, `MisafirlerKontrol`).
- `tests/OtelRezervasyon.Testler` — Başarılı ve başarısız kullanım senaryolarını doğrulayan otomatik testler.
- `database/` — MySQL tablo kurulumu (`01_tablo_kurulum.sql`) ve kurgusal örnek veri (`02_ornek_veriler.sql`) betikleri.
- `docs/` — Proje kapsamı, sınıf ve ER veri modeli şemaları, kullanım senaryosu sonuçları, bilinen eksikler ve kaynaklar.

## Kurulum ve Çalıştırma

### 1. Örnek Veri Modunda Hızlı Çalıştırma (MySQL Kurmadan)
1. Visual Studio 2022 ile `OtelRezervasyonSistemi.sln` çözümünü açın.
2. Başlangıç projesi olarak `OtelRezervasyon.Arayuz` projesini seçin.
3. `src/OtelRezervasyon.Arayuz/appsettings.json` dosyası yoksa uygulama otomatik olarak kurgusal örnek kayıtlarla **Bellek** modunda açılır.

### 2. MySQL Veri Tabanına Bağlanma
1. Boş bir MySQL veri tabanı oluşturun ve sırasıyla şu betikleri çalıştırın:
   - `database/01_tablo_kurulum.sql`
   - `database/02_ornek_veriler.sql`
2. `src/OtelRezervasyon.Arayuz/appsettings.ornek.json` dosyasını aynı klasörde **`appsettings.json`** adıyla kopyalayın (`appsettings.json`, `.gitignore` ile depo dışında tutulur).
3. `appsettings.json` içeriğini kendi MySQL sunucu bilgilerinizle doldurun:
   ```json
   {
     "VeriKaynagi": "MySql",
     "BaglantiCumlesi": "Server=SUNUCU_ADRESI;Port=3306;Database=VERITABANI_ADI;User ID=KULLANICI_ADI;Password=PAROLA;"
   }
   ```
4. Uygulamayı başlatın; üst çubukta `Veri Kaynağı: MySQL Veri Tabanı` bilgisini göreceksiniz.

### 3. Otomatik Senaryo Testlerini Çalıştırma
```bash
dotnet test OtelRezervasyonSistemi.sln
```

## Kısa Kullanım Kılavuzu
1. **Oda Yönetimi** sekmesinden Standart, Suit veya Aile odalarını ekleyip güncelleyebilir, aktif rezervasyonu olmayan odaları pasife alabilirsiniz.
2. **Misafir Yönetimi** sekmesinden yeni misafir kaydı açabilir, kimlik no/ad-soyad ile arama yapabilirsiniz.
3. **Rezervasyon Yönetimi** sekmesinde misafir ve tarih aralığını seçip **Müsait Odaları Getir** ile çakışmayan odaları listeleyebilir, canlı hesaplanan tutarı görerek rezervasyon oluşturabilirsiniz.
4. Oluşturulan rezervasyon üzerinde sırasıyla **Onayla → Giriş Yap (Check-In) → Çıkış Yap (Check-Out)** veya gerekçe girerek **İptal Et** işlemlerini yürütebilirsiniz.
