# Proje Kapsamı — Otel Rezervasyon Sistemi

## 1. Problem ve Hedef Kullanıcı
Küçük ve orta ölçekli otellerde resepsiyon görevlilerinin oda bilgilerini, misafir kayıtlarını ve rezervasyon tarihlerini düzenli biçimde takip etmesi gerekir. Manuel takip yöntemlerinde aynı odaya çakışan tarihlerde rezervasyon açılması, kapasite aşımı, farklı oda türlerine göre hatalı fiyat hesabı ve giriş/çıkış durumlarının karışması sık karşılaşılan sorunlardır.

Bu uygulama, **resepsiyon görevlilerinin** tek masaüstü arayüzü üzerinden oda, misafir ve rezervasyon süreçlerini iş kurallarıyla denetleyerek yönetmesini sağlar.

## 2. Temel İşlevler ve Ekranlar
- **Ana Pencere ve Özet Kartları (`AnaForm`):** Aktif oda sayısı, aktif misafir sayısı, bekleyen/onaylı/konaklayan rezervasyon sayıları ve toplam gelir özeti.
- **Oda Yönetimi (`OdalarKontrol`):** Standart, Suit ve Aile odası ekleme, güncelleme, pasife/aktife alma, oda numarası/açıklama arama ve oda türüne göre filtreleme.
- **Misafir Yönetimi (`MisafirlerKontrol`):** Misafir ekleme, güncelleme, pasife/aktife alma, ad/soyad/kimlik no/telefon ile arama.
- **Rezervasyon Yönetimi (`RezervasyonlarKontrol`):**
  - Tarih aralığı ve kişi sayısına göre müsait odaları sorgulama,
  - Seçilen oda türüne göre canlı ve çok biçimli (polimorfik) ücret hesaplama,
  - Yeni rezervasyon oluşturma,
  - Ana iş akışı: **Beklemede → Onaylandı → Giriş Yapıldı (Check-In) → Çıkış Yapıldı (Check-Out)** ve gerekçeli **İptal Etme**,
  - Misafir/oda adına ve duruma göre filtreleme.

## 3. Başlıca Sınıflar ve Veri Tabloları
- **Sınıflar:** `Oda` (soyut), `StandartOda`, `SuitOda`, `AileOdasi`, `Misafir`, `Rezervasyon`, `OdaServisi`, `MisafirServisi`, `RezervasyonServisi`, `IOdaDeposu`, `IMisafirDeposu`, `IRezervasyonDeposu`.
- **Tablolar:** `odalar`, `misafirler`, `rezervasyonlar`.

## 4. Temel İş Kuralları
1. **Tarih Geçerliliği ve Çakışma Kuralı:** Çıkış tarihi giriş tarihinden sonra olmalıdır. Aynı oda için aktif (`Beklemede`, `Onaylandı`, `GirisYapildi`) rezervasyonlarla tarih aralığı kesişiyorsa (`yeniGiris < eskiCikis && yeniCikis > eskiGiris`) yeni kayıt reddedilir. Bitişik tarihler (ör. 10–12 ve 12–14) kabul edilir.
2. **Kapasite ve Aktiflik Kuralı:** Kişi sayısı odanın kapasitesini aşamaz. Pasif oda veya pasif misafir için rezervasyon açılamaz; aktif rezervasyonu bulunan oda veya misafir pasife alınamaz.
3. **Oda Türüne Göre Çok Biçimli Ücret Hesabı:**
   - `StandartOda`: 5 gece ve üzeri konaklamalarda %10 uzun konaklama indirimi uygulanır.
   - `SuitOda`: Temel tutara %15 özel hizmet/kahvaltı bedeli eklenir.
   - `AileOdasi`: İlk 2 kişi taban ücrete dâhildir; 2 kişiden sonraki her ek kişi için gecelik ek kişi ücreti eklenir.
4. **Durum Geçiş Kuralları (Kapsülleme):** `Rezervasyon.Durum` dışarıdan doğrudan değiştirilemez (`private set`). Yalnızca `Beklemede` rezervasyon onaylanabilir; yalnızca `Onaylandı` rezervasyona giriş (Check-In) yapılabilir; yalnızca `Giriş Yapıldı` durumundaki rezervasyona çıkış (Check-Out) yapılabilir; giriş veya çıkış yapılmış rezervasyon iptal edilemez ve iptal nedeni zorunludur.

## 5. Kapsam Dışında Bırakılan Özellikler
- Online kredi kartı / sanal POS ödeme entegrasyonu
- Harici otel acente (Booking vb.) API senkronizasyonu
- Çoklu şube ve rol bazlı kullanıcı yetkilendirme
