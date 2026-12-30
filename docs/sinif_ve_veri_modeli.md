# Sınıf Tasarımı, Veri Modeli ve NYP Gerekçeleri

## 1. Katmanlı Mimari Özeti

| Katman | Proje Adı | Sorumluluk |
| --- | --- | --- |
| **UI (Sunum)** | `OtelRezervasyon.Arayuz` | WinForms ekranları, kullanıcı girdisini alır, servisleri çağırır ve sonucu gösterir. SQL veya iş kuralı içermez. |
| **BLL (İş Mantığı)** | `OtelRezervasyon.IsMantigi` | İş kurallarını, çakışma ve aktiflik kontrollerini yürütür; veri erişimini arayüzler üzerinden çağırır. |
| **DAL (Veri Erişimi)** | `OtelRezervasyon.VeriErisim` | Depo arayüzlerini, parametreli MySQL sorgularını ve yerel geliştirme için bellek içi depoları içerir. |
| **Entities (Varlıklar)** | `OtelRezervasyon.Varliklar` | Varlık sınıflarını, kapsüllenmiş durum geçişlerini ve çok biçimli ücret hesabını barındırır. |

## 2. Sınıf Diyagramı

```mermaid
classDiagram
    class Oda {
        <<abstract>>
        +int OdaNo
        +string OdaNumarasi
        +int Kat
        +int Kapasite
        +decimal TemelGecelikUcret
        +bool AktifMi
        +OdaTuru OdaTuru*
        +KonaklamaUcretiHesapla(geceSayisi, kisiSayisi)* decimal
        +OzellikOzeti()* string
        +PasifeAl() void
        +AktifeAl() void
    }

    class StandartOda {
        +KonaklamaUcretiHesapla(geceSayisi, kisiSayisi) decimal
        +OzellikOzeti() string
    }

    class SuitOda {
        +bool JakuziVarMi
        +KonaklamaUcretiHesapla(geceSayisi, kisiSayisi) decimal
        +OzellikOzeti() string
    }

    class AileOdasi {
        +int EkYatakSayisi
        +decimal EkKisiUcreti
        +KonaklamaUcretiHesapla(geceSayisi, kisiSayisi) decimal
        +OzellikOzeti() string
    }

    class Misafir {
        +int MisafirNo
        +string Ad
        +string Soyad
        +string KimlikNo
        +string Telefon
        +string Eposta
        +bool AktifMi
        +BilgileriGuncelle(...) void
        +PasifeAl() void
    }

    class Rezervasyon {
        +int RezervasyonNo
        +int OdaNo
        +int MisafirNo
        +DateTime GirisTarihi
        +DateTime CikisTarihi
        +int KisiSayisi
        +decimal HesaplananTutar
        +RezervasyonDurumu Durum
        +Olustur(oda, misafir, ...) Rezervasyon
        +TarihAraligiCakisiyorMu(giris, cikis) bool
        +Onayla() void
        +GirisYap(zaman) void
        +CikisYap(zaman) void
        +IptalEt(neden) void
    }

    class IOdaDeposu {
        <<interface>>
        +TumunuGetir() List~Oda~
        +Ekle(oda) int
        +Guncelle(oda) void
    }

    class IMisafirDeposu {
        <<interface>>
        +TumunuGetir() List~Misafir~
        +Ekle(misafir) int
        +Guncelle(misafir) void
    }

    class IRezervasyonDeposu {
        <<interface>>
        +TumunuGetir() List~Rezervasyon~
        +CakisanAktifRezervasyonVarMi(...) bool
        +Ekle(rezervasyon) int
        +Guncelle(rezervasyon) void
    }

    Oda <|-- StandartOda
    Oda <|-- SuitOda
    Oda <|-- AileOdasi
    Oda "1" --> "0..*" Rezervasyon : ayrılır
    Misafir "1" --> "0..*" Rezervasyon : oluşturur
```

## 3. Veri Modeli (ER Diyagramı)

```mermaid
erDiagram
    ODALAR ||--o{ REZERVASYONLAR : "oda_no"
    MISAFIRLER ||--o{ REZERVASYONLAR : "misafir_no"

    ODALAR {
        int oda_no PK
        varchar oda_numarasi UK
        enum oda_turu
        int kat
        int kapasite
        decimal temel_gecelik_ucret
        tinyint jakuzi_var_mi
        int ek_yatak_sayisi
        decimal ek_kisi_ucreti
        tinyint aktif_mi
        varchar aciklama
    }

    MISAFIRLER {
        int misafir_no PK
        varchar ad
        varchar soyad
        varchar kimlik_no UK
        varchar telefon
        varchar eposta
        tinyint aktif_mi
        datetime kayit_tarihi
    }

    REZERVASYONLAR {
        int rezervasyon_no PK
        int oda_no FK
        int misafir_no FK
        date giris_tarihi
        date cikis_tarihi
        int kisi_sayisi
        decimal hesaplanan_tutar
        enum durum
        varchar notlar
        datetime olusturma_tarihi
        datetime gercek_giris_tarihi
        datetime gercek_cikis_tarihi
        varchar iptal_nedeni
    }
```

## 4. NYP Tasarım Kararlarının Gerekçeleri

- **Kapsülleme (Encapsulation):** `Rezervasyon.Durum` alanı `private set` ile korunmuştur. Durum yalnızca `Onayla()`, `GirisYap()`, `CikisYap()` ve `IptalEt()` metotları üzerinden değiştirilebilir; bu sayede onaylanmadan giriş yapılması veya çıkış yapılmış kaydın iptali nesne düzeyinde engellenir.
- **Kalıtım (Inheritance):** Oteldeki `StandartOda`, `SuitOda` ve `AileOdasi` türleri ortak alanları (oda numarası, kat, kapasite, temel ücret) paylaşır ancak kendilerine özgü alanlara (`JakuziVarMi`, `EkYatakSayisi`, `EkKisiUcreti`) ve farklı fiyatlandırma kurallarına sahiptir. Bu nedenle soyut `Oda` taban sınıfından türetilmişlerdir.
- **Çok Biçimlilik (Polymorphism):** `Rezervasyon.Olustur(...)` ve `RezervasyonServisi.TahminiUcretHesapla(...)` metotları hangi alt sınıf olduğuna dair `if/switch` yazmadan doğrudan `oda.KonaklamaUcretiHesapla(geceSayisi, kisiSayisi)` çağrısını yapar; çalışma zamanında seçilen oda türüne ait fiyat kuralı çalışır.
- **Soyutlama (Abstraction):** İş mantığı servisleri doğrudan MySQL sınıflarına değil, `IOdaDeposu`, `IMisafirDeposu` ve `IRezervasyonDeposu` arayüzlerine bağımlıdır. Böylece veri tabanı sunucu bilgileri paylaşılana kadar bellek içi depolarla geliştirme/test yapılabilir, ardından tek yapılandırma değişikliğiyle MySQL depolarına geçilebilir.
