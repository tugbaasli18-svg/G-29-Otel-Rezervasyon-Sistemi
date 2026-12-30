-- Otel Rezervasyon Sistemi - Veri Tabanı Kurulum Betiği (MySQL 8.0+)
-- Boş bir veri tabanında doğrudan çalıştırılabilir.

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

DROP TABLE IF EXISTS rezervasyonlar;
DROP TABLE IF EXISTS misafirler;
DROP TABLE IF EXISTS odalar;

SET FOREIGN_KEY_CHECKS = 1;

-- 1. Odalar Tablosu (Standart, Suit ve Aile odalarını tek tabloda tutar)
CREATE TABLE odalar (
    oda_no INT NOT NULL AUTO_INCREMENT,
    oda_numarasi VARCHAR(20) NOT NULL,
    oda_turu ENUM('Standart', 'Suit', 'Aile') NOT NULL,
    kat INT NOT NULL,
    kapasite INT NOT NULL,
    temel_gecelik_ucret DECIMAL(10, 2) NOT NULL,
    jakuzi_var_mi TINYINT(1) NULL,
    ek_yatak_sayisi INT NULL,
    ek_kisi_ucreti DECIMAL(10, 2) NULL,
    aktif_mi TINYINT(1) NOT NULL DEFAULT 1,
    aciklama VARCHAR(255) NOT NULL DEFAULT '',
    PRIMARY KEY (oda_no),
    UNIQUE KEY uk_odalar_oda_numarasi (oda_numarasi),
    CONSTRAINT chk_odalar_kapasite CHECK (kapasite BETWEEN 1 AND 10),
    CONSTRAINT chk_odalar_ucret CHECK (temel_gecelik_ucret > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- 2. Misafirler Tablosu
CREATE TABLE misafirler (
    misafir_no INT NOT NULL AUTO_INCREMENT,
    ad VARCHAR(60) NOT NULL,
    soyad VARCHAR(60) NOT NULL,
    kimlik_no VARCHAR(30) NOT NULL,
    telefon VARCHAR(30) NOT NULL,
    eposta VARCHAR(120) NOT NULL DEFAULT '',
    aktif_mi TINYINT(1) NOT NULL DEFAULT 1,
    kayit_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (misafir_no),
    UNIQUE KEY uk_misafirler_kimlik_no (kimlik_no)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- 3. Rezervasyonlar Tablosu (odalar ve misafirler ile bire-çok ilişki)
CREATE TABLE rezervasyonlar (
    rezervasyon_no INT NOT NULL AUTO_INCREMENT,
    oda_no INT NOT NULL,
    misafir_no INT NOT NULL,
    giris_tarihi DATE NOT NULL,
    cikis_tarihi DATE NOT NULL,
    kisi_sayisi INT NOT NULL,
    hesaplanan_tutar DECIMAL(12, 2) NOT NULL,
    durum ENUM('Beklemede', 'Onaylandi', 'GirisYapildi', 'CikisYapildi', 'IptalEdildi') NOT NULL DEFAULT 'Beklemede',
    notlar VARCHAR(300) NOT NULL DEFAULT '',
    olusturma_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    gercek_giris_tarihi DATETIME NULL,
    gercek_cikis_tarihi DATETIME NULL,
    iptal_nedeni VARCHAR(255) NULL,
    PRIMARY KEY (rezervasyon_no),
    KEY idx_rezervasyonlar_oda_tarih (oda_no, durum, giris_tarihi, cikis_tarihi),
    KEY idx_rezervasyonlar_misafir (misafir_no),
    CONSTRAINT fk_rezervasyonlar_oda FOREIGN KEY (oda_no) REFERENCES odalar (oda_no) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_rezervasyonlar_misafir FOREIGN KEY (misafir_no) REFERENCES misafirler (misafir_no) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT chk_rezervasyonlar_tarih CHECK (cikis_tarihi > giris_tarihi),
    CONSTRAINT chk_rezervasyonlar_kisi CHECK (kisi_sayisi > 0),
    CONSTRAINT chk_rezervasyonlar_tutar CHECK (hesaplanan_tutar > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;
