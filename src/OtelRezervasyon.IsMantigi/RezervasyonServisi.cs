using OtelRezervasyon.Varliklar;
using OtelRezervasyon.VeriErisim.Arayuzler;

namespace OtelRezervasyon.IsMantigi;

/// <summary>
/// Rezervasyon oluşturma, çakışma denetimi, çok biçimli ücret hesabı ve
/// onay / giriş (Check-In) / çıkış (Check-Out) / iptal iş akışlarını yönetir.
/// </summary>
public class RezervasyonServisi
{
    private readonly IRezervasyonDeposu _rezervasyonDeposu;
    private readonly IOdaDeposu _odaDeposu;
    private readonly IMisafirDeposu _misafirDeposu;

    public RezervasyonServisi(
        IRezervasyonDeposu rezervasyonDeposu,
        IOdaDeposu odaDeposu,
        IMisafirDeposu misafirDeposu)
    {
        _rezervasyonDeposu = rezervasyonDeposu;
        _odaDeposu = odaDeposu;
        _misafirDeposu = misafirDeposu;
    }

    public List<Rezervasyon> TumRezervasyonlariGetir() =>
        _rezervasyonDeposu.TumunuGetir();

    public List<Rezervasyon> RezervasyonFiltrele(
        string? aramaMetni,
        RezervasyonDurumu? durum,
        DateTime? baslangicTarihi = null,
        DateTime? bitisTarihi = null) =>
        _rezervasyonDeposu.Filtrele(aramaMetni, durum, baslangicTarihi, bitisTarihi);

    public Rezervasyon? RezervasyonGetir(int rezervasyonNo) =>
        _rezervasyonDeposu.NoIleGetir(rezervasyonNo);

    /// <summary>
    /// Verilen tarih aralığında aktif rezervasyon çakışması olmayan müsait odaları getirir.
    /// </summary>
    public IslemSonucu<List<Oda>> MusaitOdalariGetir(
        DateTime girisTarihi,
        DateTime cikisTarihi,
        int? enAzKapasite = null,
        OdaTuru? odaTuru = null)
    {
        if (cikisTarihi.Date <= girisTarihi.Date)
            return IslemSonucu<List<Oda>>.Basarisiz("Çıkış tarihi giriş tarihinden sonra olmalıdır.");

        var aktifOdalar = _odaDeposu.Ara(null, odaTuru, sadeceAktifler: true);
        var musaitOdalar = new List<Oda>();

        foreach (var oda in aktifOdalar)
        {
            if (enAzKapasite.HasValue && oda.Kapasite < enAzKapasite.Value)
                continue;

            bool cakismaVar = _rezervasyonDeposu.CakisanAktifRezervasyonVarMi(
                oda.OdaNo,
                girisTarihi.Date,
                cikisTarihi.Date);

            if (!cakismaVar)
                musaitOdalar.Add(oda);
        }

        return IslemSonucu<List<Oda>>.Basarili(
            musaitOdalar,
            $"{musaitOdalar.Count} müsait oda bulundu.");
    }

    /// <summary>
    /// Kayıt öncesinde oda türüne göre (çok biçimlilik ile) tahmini toplam ücreti hesaplar.
    /// </summary>
    public IslemSonucu<decimal> TahminiUcretHesapla(
        int odaNo,
        DateTime girisTarihi,
        DateTime cikisTarihi,
        int kisiSayisi)
    {
        try
        {
            var oda = _odaDeposu.NoIleGetir(odaNo);
            if (oda is null)
                return IslemSonucu<decimal>.Basarisiz("Seçilen oda bulunamadı.");

            int geceSayisi = (cikisTarihi.Date - girisTarihi.Date).Days;
            if (geceSayisi <= 0)
                return IslemSonucu<decimal>.Basarisiz("Çıkış tarihi giriş tarihinden en az 1 gün sonra olmalıdır.");

            decimal tutar = oda.KonaklamaUcretiHesapla(geceSayisi, kisiSayisi);
            return IslemSonucu<decimal>.Basarili(
                tutar,
                $"{geceSayisi} gece, {kisiSayisi} kişi ({oda.OdaTuruAdi}) için hesaplanan tutar: {tutar:N2} TL");
        }
        catch (Exception hata) when (hata is ArgumentException or InvalidOperationException)
        {
            return IslemSonucu<decimal>.Basarisiz(hata.Message);
        }
    }

    /// <summary>
    /// Tüm iş kurallarını (tarih, kapasite, aktiflik, çakışma, ücret) denetleyerek yeni rezervasyon açar.
    /// </summary>
    public IslemSonucu<Rezervasyon> RezervasyonOlustur(
        int odaNo,
        int misafirNo,
        DateTime girisTarihi,
        DateTime cikisTarihi,
        int kisiSayisi,
        string notlar = "")
    {
        try
        {
            var oda = _odaDeposu.NoIleGetir(odaNo);
            if (oda is null)
                return IslemSonucu<Rezervasyon>.Basarisiz("Seçilen oda bulunamadı.");

            var misafir = _misafirDeposu.NoIleGetir(misafirNo);
            if (misafir is null)
                return IslemSonucu<Rezervasyon>.Basarisiz("Seçilen misafir bulunamadı.");

            if (cikisTarihi.Date <= girisTarihi.Date)
                return IslemSonucu<Rezervasyon>.Basarisiz("Çıkış tarihi giriş tarihinden sonra olmalıdır.");

            bool cakismaVar = _rezervasyonDeposu.CakisanAktifRezervasyonVarMi(
                oda.OdaNo,
                girisTarihi.Date,
                cikisTarihi.Date);

            if (cakismaVar)
                return IslemSonucu<Rezervasyon>.Basarisiz(
                    $"{oda.OdaNumarasi} numaralı oda {girisTarihi:dd.MM.yyyy} - {cikisTarihi:dd.MM.yyyy} tarihleri arasında başka bir aktif rezervasyonla çakışıyor.");

            var rezervasyon = Rezervasyon.Olustur(
                oda,
                misafir,
                girisTarihi.Date,
                cikisTarihi.Date,
                kisiSayisi,
                notlar);

            _rezervasyonDeposu.Ekle(rezervasyon);

            return IslemSonucu<Rezervasyon>.Basarili(
                rezervasyon,
                $"#{rezervasyon.RezervasyonNo} numaralı rezervasyon oluşturuldu. Toplam tutar: {rezervasyon.HesaplananTutar:N2} TL");
        }
        catch (Exception hata) when (hata is ArgumentException or InvalidOperationException)
        {
            return IslemSonucu<Rezervasyon>.Basarisiz(hata.Message);
        }
    }

    public IslemSonucu RezervasyonOnayla(int rezervasyonNo)
    {
        try
        {
            var rezervasyon = _rezervasyonDeposu.NoIleGetir(rezervasyonNo);
            if (rezervasyon is null)
                return IslemSonucu.Basarisiz("Rezervasyon bulunamadı.");

            // Onay öncesi tekrar çakışma kontrolü (veri tutarlılığı için)
            bool cakismaVar = _rezervasyonDeposu.CakisanAktifRezervasyonVarMi(
                rezervasyon.OdaNo,
                rezervasyon.GirisTarihi,
                rezervasyon.CikisTarihi,
                haricRezervasyonNo: rezervasyon.RezervasyonNo);

            if (cakismaVar)
                return IslemSonucu.Basarisiz("Aynı oda ve tarihlerde çakışan başka bir rezervasyon bulunduğu için onaylanamadı.");

            rezervasyon.Onayla();
            _rezervasyonDeposu.Guncelle(rezervasyon);
            return IslemSonucu.Basarili($"#{rezervasyon.RezervasyonNo} numaralı rezervasyon onaylandı.");
        }
        catch (Exception hata) when (hata is ArgumentException or InvalidOperationException)
        {
            return IslemSonucu.Basarisiz(hata.Message);
        }
    }

    public IslemSonucu GirisYap(int rezervasyonNo, DateTime? islemZamani = null)
    {
        try
        {
            var rezervasyon = _rezervasyonDeposu.NoIleGetir(rezervasyonNo);
            if (rezervasyon is null)
                return IslemSonucu.Basarisiz("Rezervasyon bulunamadı.");

            rezervasyon.GirisYap(islemZamani);
            _rezervasyonDeposu.Guncelle(rezervasyon);
            return IslemSonucu.Basarili(
                $"#{rezervasyon.RezervasyonNo} numaralı rezervasyon için giriş (Check-In) tamamlandı.");
        }
        catch (Exception hata) when (hata is ArgumentException or InvalidOperationException)
        {
            return IslemSonucu.Basarisiz(hata.Message);
        }
    }

    public IslemSonucu CikisYap(int rezervasyonNo, DateTime? islemZamani = null)
    {
        try
        {
            var rezervasyon = _rezervasyonDeposu.NoIleGetir(rezervasyonNo);
            if (rezervasyon is null)
                return IslemSonucu.Basarisiz("Rezervasyon bulunamadı.");

            rezervasyon.CikisYap(islemZamani);
            _rezervasyonDeposu.Guncelle(rezervasyon);
            return IslemSonucu.Basarili(
                $"#{rezervasyon.RezervasyonNo} numaralı rezervasyon için çıkış (Check-Out) tamamlandı.");
        }
        catch (Exception hata) when (hata is ArgumentException or InvalidOperationException)
        {
            return IslemSonucu.Basarisiz(hata.Message);
        }
    }

    public IslemSonucu RezervasyonIptalEt(int rezervasyonNo, string iptalNedeni)
    {
        try
        {
            var rezervasyon = _rezervasyonDeposu.NoIleGetir(rezervasyonNo);
            if (rezervasyon is null)
                return IslemSonucu.Basarisiz("Rezervasyon bulunamadı.");

            rezervasyon.IptalEt(iptalNedeni);
            _rezervasyonDeposu.Guncelle(rezervasyon);
            return IslemSonucu.Basarili(
                $"#{rezervasyon.RezervasyonNo} numaralı rezervasyon iptal edildi.");
        }
        catch (Exception hata) when (hata is ArgumentException or InvalidOperationException)
        {
            return IslemSonucu.Basarisiz(hata.Message);
        }
    }

    public OtelOzetBilgisi OzetIstatistikGetir()
    {
        var aktifOdalar = _odaDeposu.TumunuGetir(sadeceAktifler: true);
        var aktifMisafirler = _misafirDeposu.TumunuGetir(sadeceAktifler: true);
        var tumRezervasyonlar = _rezervasyonDeposu.TumunuGetir();

        return new OtelOzetBilgisi
        {
            ToplamAktifOdaSayisi = aktifOdalar.Count,
            ToplamAktifMisafirSayisi = aktifMisafirler.Count,
            BekleyenRezervasyonSayisi = tumRezervasyonlar.Count(r => r.Durum == RezervasyonDurumu.Beklemede),
            OnayliRezervasyonSayisi = tumRezervasyonlar.Count(r => r.Durum == RezervasyonDurumu.Onaylandi),
            KonaklayanRezervasyonSayisi = tumRezervasyonlar.Count(r => r.Durum == RezervasyonDurumu.GirisYapildi),
            AktifVeTamamlananToplamGelir = tumRezervasyonlar
                .Where(r => r.Durum != RezervasyonDurumu.IptalEdildi)
                .Sum(r => r.HesaplananTutar)
        };
    }
}
