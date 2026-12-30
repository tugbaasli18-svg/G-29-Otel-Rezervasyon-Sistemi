-- Otel Rezervasyon Sistemi - Kurgusal Örnek Veri Betiği
-- Gerçek kişisel veri içermez; test ve sunum amaçlıdır.

SET NAMES utf8mb4;

INSERT INTO odalar
    (oda_numarasi, oda_turu, kat, kapasite, temel_gecelik_ucret, jakuzi_var_mi, ek_yatak_sayisi, ek_kisi_ucreti, aktif_mi, aciklama)
VALUES
    ('101', 'Standart', 1, 2, 1500.00, NULL, NULL, NULL, 1, 'Bahçe manzaralı çift kişilik standart oda'),
    ('102', 'Standart', 1, 2, 1600.00, NULL, NULL, NULL, 1, 'Balkonlu standart oda'),
    ('201', 'Suit',     2, 3, 3000.00, 1,    NULL, NULL, 1, 'Deniz manzaralı jakuzili suit'),
    ('202', 'Suit',     2, 2, 2700.00, 0,    NULL, NULL, 1, 'Teraslı köşe suit'),
    ('301', 'Aile',     3, 5, 2200.00, NULL, 2,  400.00, 1, 'Geniş aile odası'),
    ('302', 'Aile',     3, 4, 2000.00, NULL, 1,  350.00, 0, 'Bakımda olan aile odası');

INSERT INTO misafirler
    (ad, soyad, kimlik_no, telefon, eposta, aktif_mi)
VALUES
    ('Ahmet',  'Yılmaz', 'KRG100001', '0500 000 01 01', 'ahmet.ornek@test.local',  1),
    ('Zeynep', 'Kaya',   'KRG100002', '0500 000 02 02', 'zeynep.ornek@test.local', 1),
    ('Mehmet', 'Demir',  'KRG100003', '0500 000 03 03', 'mehmet.ornek@test.local', 1),
    ('Elif',   'Çelik',  'KRG100004', '0500 000 04 04', 'elif.ornek@test.local',   1);

INSERT INTO rezervasyonlar
    (oda_no, misafir_no, giris_tarihi, cikis_tarihi, kisi_sayisi, hesaplanan_tutar, durum, notlar, gercek_giris_tarihi, gercek_cikis_tarihi)
VALUES
    -- Standart Oda 101: 2 gece x 1500 = 3000 TL (Onaylandı)
    (1, 1, DATE_ADD(CURDATE(), INTERVAL 2 DAY), DATE_ADD(CURDATE(), INTERVAL 4 DAY), 2, 3000.00, 'Onaylandi', 'Geç giriş talep edildi.', NULL, NULL),
    -- Suit Oda 201: 3 gece x 3000 x 1.15 = 10350 TL (Giriş Yapıldı)
    (3, 2, DATE_SUB(CURDATE(), INTERVAL 1 DAY), DATE_ADD(CURDATE(), INTERVAL 2 DAY), 2, 10350.00, 'GirisYapildi', 'Kahvaltı odaya istendi.', NOW(), NULL),
    -- Aile Odası 301: 4 gece x (2200 + 2*400) = 12000 TL (Beklemede)
    (5, 3, DATE_ADD(CURDATE(), INTERVAL 5 DAY), DATE_ADD(CURDATE(), INTERVAL 9 DAY), 4, 12000.00, 'Beklemede', 'Bebek yatağı notu.', NULL, NULL),
    -- Standart Oda 102: 5 gece x 1600 x 0.90 = 7200 TL (Çıkış Yapıldı - %10 uzun konaklama indirimi)
    (2, 4, DATE_SUB(CURDATE(), INTERVAL 7 DAY), DATE_SUB(CURDATE(), INTERVAL 2 DAY), 1, 7200.00, 'CikisYapildi', 'Uzun konaklama.', DATE_SUB(NOW(), INTERVAL 7 DAY), DATE_SUB(NOW(), INTERVAL 2 DAY));
