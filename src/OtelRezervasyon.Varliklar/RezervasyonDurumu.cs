namespace OtelRezervasyon.Varliklar;

/// <summary>
/// Bir rezervasyonun yaşam döngüsündeki durumlarını belirtir.
/// </summary>
public enum RezervasyonDurumu
{
    Beklemede = 1,
    Onaylandi = 2,
    GirisYapildi = 3,
    CikisYapildi = 4,
    IptalEdildi = 5
}

public static class RezervasyonDurumuYardimcisi
{
    public static string TurkceAd(this RezervasyonDurumu durum) => durum switch
    {
        RezervasyonDurumu.Beklemede => "Beklemede",
        RezervasyonDurumu.Onaylandi => "Onaylandı",
        RezervasyonDurumu.GirisYapildi => "Giriş Yapıldı",
        RezervasyonDurumu.CikisYapildi => "Çıkış Yapıldı",
        RezervasyonDurumu.IptalEdildi => "İptal Edildi",
        _ => durum.ToString()
    };

    public static bool AktifMi(this RezervasyonDurumu durum) =>
        durum is RezervasyonDurumu.Beklemede
            or RezervasyonDurumu.Onaylandi
            or RezervasyonDurumu.GirisYapildi;
}
