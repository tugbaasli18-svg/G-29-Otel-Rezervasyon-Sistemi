using OtelRezervasyon.Varliklar;
using OtelRezervasyon.VeriErisim.Arayuzler;

namespace OtelRezervasyon.IsMantigi;

/// <summary>
/// Oda ekleme, güncelleme, pasife alma ve sorgulama iş kurallarını yönetir.
/// </summary>
public class OdaServisi
{
    private readonly IOdaDeposu _odaDeposu;
    private readonly IRezervasyonDeposu _rezervasyonDeposu;

    public OdaServisi(IOdaDeposu odaDeposu, IRezervasyonDeposu rezervasyonDeposu)
    {
        _odaDeposu = odaDeposu;
        _rezervasyonDeposu = rezervasyonDeposu;
    }

    public List<Oda> TumOdalariGetir(bool sadeceAktifler = false) =>
        _odaDeposu.TumunuGetir(sadeceAktifler);

    public List<Oda> OdaAra(string? aramaMetni, OdaTuru? odaTuru, bool sadeceAktifler) =>
        _odaDeposu.Ara(aramaMetni, odaTuru, sadeceAktifler);

    public Oda? OdaGetir(int odaNo) =>
        _odaDeposu.NoIleGetir(odaNo);

    public IslemSonucu<Oda> OdaEkle(
        string odaNumarasi,
        OdaTuru odaTuru,
        int kat,
        int kapasite,
        decimal temelGecelikUcret,
        bool jakuziVarMi = false,
        int ekYatakSayisi = 1,
        decimal ekKisiUcreti = 400m,
        string aciklama = "")
    {
        try
        {
            if (string.IsNullOrWhiteSpace(odaNumarasi))
                return IslemSonucu<Oda>.Basarisiz("Oda numarası boş bırakılamaz.");

            if (_odaDeposu.OdaNumarasiIleGetir(odaNumarasi) is not null)
                return IslemSonucu<Oda>.Basarisiz($"'{odaNumarasi.Trim().ToUpperInvariant()}' numaralı oda zaten kayıtlı.");

            Oda yeniOda = odaTuru switch
            {
                OdaTuru.Suit => new SuitOda(0, odaNumarasi, kat, kapasite, temelGecelikUcret, jakuziVarMi, true, aciklama),
                OdaTuru.Aile => new AileOdasi(0, odaNumarasi, kat, kapasite, temelGecelikUcret, ekYatakSayisi, ekKisiUcreti, true, aciklama),
                _ => new StandartOda(0, odaNumarasi, kat, kapasite, temelGecelikUcret, true, aciklama)
            };

            _odaDeposu.Ekle(yeniOda);
            return IslemSonucu<Oda>.Basarili(yeniOda, $"{yeniOda.OdaNumarasi} numaralı {yeniOda.OdaTuruAdi} eklendi.");
        }
        catch (Exception hata) when (hata is ArgumentException or InvalidOperationException)
        {
            return IslemSonucu<Oda>.Basarisiz(hata.Message);
        }
    }

    public IslemSonucu<Oda> OdaGuncelle(
        int odaNo,
        string odaNumarasi,
        OdaTuru odaTuru,
        int kat,
        int kapasite,
        decimal temelGecelikUcret,
        bool jakuziVarMi = false,
        int ekYatakSayisi = 1,
        decimal ekKisiUcreti = 400m,
        string aciklama = "")
    {
        try
        {
            var mevcutOda = _odaDeposu.NoIleGetir(odaNo);
            if (mevcutOda is null)
                return IslemSonucu<Oda>.Basarisiz("Güncellenecek oda bulunamadı.");

            var ayniNumaraliOda = _odaDeposu.OdaNumarasiIleGetir(odaNumarasi);
            if (ayniNumaraliOda is not null && ayniNumaraliOda.OdaNo != odaNo)
                return IslemSonucu<Oda>.Basarisiz($"'{odaNumarasi.Trim().ToUpperInvariant()}' numarası başka bir odada kullanılıyor.");

            Oda guncelOda = odaTuru switch
            {
                OdaTuru.Suit => new SuitOda(odaNo, odaNumarasi, kat, kapasite, temelGecelikUcret, jakuziVarMi, mevcutOda.AktifMi, aciklama),
                OdaTuru.Aile => new AileOdasi(odaNo, odaNumarasi, kat, kapasite, temelGecelikUcret, ekYatakSayisi, ekKisiUcreti, mevcutOda.AktifMi, aciklama),
                _ => new StandartOda(odaNo, odaNumarasi, kat, kapasite, temelGecelikUcret, mevcutOda.AktifMi, aciklama)
            };

            _odaDeposu.Guncelle(guncelOda);
            return IslemSonucu<Oda>.Basarili(guncelOda, $"{guncelOda.OdaNumarasi} numaralı oda güncellendi.");
        }
        catch (Exception hata) when (hata is ArgumentException or InvalidOperationException)
        {
            return IslemSonucu<Oda>.Basarisiz(hata.Message);
        }
    }

    public IslemSonucu OdaPasifeAl(int odaNo)
    {
        var oda = _odaDeposu.NoIleGetir(odaNo);
        if (oda is null)
            return IslemSonucu.Basarisiz("Oda bulunamadı.");

        if (!oda.AktifMi)
            return IslemSonucu.Basarisiz($"{oda.OdaNumarasi} numaralı oda zaten pasif durumda.");

        if (_rezervasyonDeposu.OdaninAktifRezervasyonuVarMi(odaNo))
            return IslemSonucu.Basarisiz(
                $"{oda.OdaNumarasi} numaralı odanın aktif rezervasyonu bulunduğu için pasife alınamaz.");

        _odaDeposu.DurumGuncelle(odaNo, false);
        return IslemSonucu.Basarili($"{oda.OdaNumarasi} numaralı oda pasife alındı.");
    }

    public IslemSonucu OdaAktifeAl(int odaNo)
    {
        var oda = _odaDeposu.NoIleGetir(odaNo);
        if (oda is null)
            return IslemSonucu.Basarisiz("Oda bulunamadı.");

        if (oda.AktifMi)
            return IslemSonucu.Basarisiz($"{oda.OdaNumarasi} numaralı oda zaten aktif durumda.");

        _odaDeposu.DurumGuncelle(odaNo, true);
        return IslemSonucu.Basarili($"{oda.OdaNumarasi} numaralı oda tekrar aktife alındı.");
    }
}
