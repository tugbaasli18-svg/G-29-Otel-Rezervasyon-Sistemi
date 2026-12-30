using OtelRezervasyon.Varliklar;
using OtelRezervasyon.VeriErisim.Arayuzler;

namespace OtelRezervasyon.IsMantigi;

/// <summary>
/// Misafir ekleme, güncelleme, pasife alma ve arama iş kurallarını yönetir.
/// </summary>
public class MisafirServisi
{
    private readonly IMisafirDeposu _misafirDeposu;
    private readonly IRezervasyonDeposu _rezervasyonDeposu;

    public MisafirServisi(IMisafirDeposu misafirDeposu, IRezervasyonDeposu rezervasyonDeposu)
    {
        _misafirDeposu = misafirDeposu;
        _rezervasyonDeposu = rezervasyonDeposu;
    }

    public List<Misafir> TumMisafirleriGetir(bool sadeceAktifler = false) =>
        _misafirDeposu.TumunuGetir(sadeceAktifler);

    public List<Misafir> MisafirAra(string? aramaMetni, bool sadeceAktifler) =>
        _misafirDeposu.Ara(aramaMetni, sadeceAktifler);

    public Misafir? MisafirGetir(int misafirNo) =>
        _misafirDeposu.NoIleGetir(misafirNo);

    public IslemSonucu<Misafir> MisafirEkle(
        string ad,
        string soyad,
        string kimlikNo,
        string telefon,
        string eposta = "")
    {
        try
        {
            if (string.IsNullOrWhiteSpace(kimlikNo))
                return IslemSonucu<Misafir>.Basarisiz("Kimlik/Pasaport numarası zorunludur.");

            if (_misafirDeposu.KimlikNoIleGetir(kimlikNo) is not null)
                return IslemSonucu<Misafir>.Basarisiz(
                    $"'{kimlikNo.Trim().ToUpperInvariant()}' kimlik numarasına sahip bir misafir zaten kayıtlı.");

            var yeniMisafir = new Misafir(0, ad, soyad, kimlikNo, telefon, eposta);
            _misafirDeposu.Ekle(yeniMisafir);

            return IslemSonucu<Misafir>.Basarili(yeniMisafir, $"{yeniMisafir.AdSoyad} misafir kaydı oluşturuldu.");
        }
        catch (Exception hata) when (hata is ArgumentException or InvalidOperationException)
        {
            return IslemSonucu<Misafir>.Basarisiz(hata.Message);
        }
    }

    public IslemSonucu<Misafir> MisafirGuncelle(
        int misafirNo,
        string ad,
        string soyad,
        string kimlikNo,
        string telefon,
        string eposta = "")
    {
        try
        {
            var mevcutMisafir = _misafirDeposu.NoIleGetir(misafirNo);
            if (mevcutMisafir is null)
                return IslemSonucu<Misafir>.Basarisiz("Güncellenecek misafir bulunamadı.");

            var ayniKimlikli = _misafirDeposu.KimlikNoIleGetir(kimlikNo);
            if (ayniKimlikli is not null && ayniKimlikli.MisafirNo != misafirNo)
                return IslemSonucu<Misafir>.Basarisiz(
                    $"'{kimlikNo.Trim().ToUpperInvariant()}' kimlik numarası başka bir misafire ait.");

            mevcutMisafir.BilgileriGuncelle(ad, soyad, kimlikNo, telefon, eposta);
            _misafirDeposu.Guncelle(mevcutMisafir);

            return IslemSonucu<Misafir>.Basarili(mevcutMisafir, $"{mevcutMisafir.AdSoyad} bilgileri güncellendi.");
        }
        catch (Exception hata) when (hata is ArgumentException or InvalidOperationException)
        {
            return IslemSonucu<Misafir>.Basarisiz(hata.Message);
        }
    }

    public IslemSonucu MisafirPasifeAl(int misafirNo)
    {
        var misafir = _misafirDeposu.NoIleGetir(misafirNo);
        if (misafir is null)
            return IslemSonucu.Basarisiz("Misafir bulunamadı.");

        if (!misafir.AktifMi)
            return IslemSonucu.Basarisiz($"{misafir.AdSoyad} zaten pasif durumda.");

        if (_rezervasyonDeposu.MisafirinAktifRezervasyonuVarMi(misafirNo))
            return IslemSonucu.Basarisiz(
                $"{misafir.AdSoyad} adına aktif rezervasyon bulunduğu için pasife alınamaz.");

        _misafirDeposu.DurumGuncelle(misafirNo, false);
        return IslemSonucu.Basarili($"{misafir.AdSoyad} pasife alındı.");
    }

    public IslemSonucu MisafirAktifeAl(int misafirNo)
    {
        var misafir = _misafirDeposu.NoIleGetir(misafirNo);
        if (misafir is null)
            return IslemSonucu.Basarisiz("Misafir bulunamadı.");

        if (misafir.AktifMi)
            return IslemSonucu.Basarisiz($"{misafir.AdSoyad} zaten aktif durumda.");

        _misafirDeposu.DurumGuncelle(misafirNo, true);
        return IslemSonucu.Basarili($"{misafir.AdSoyad} tekrar aktife alındı.");
    }
}
