namespace OtelRezervasyon.Varliklar;

/// <summary>
/// Aile odası türü.
/// İş kuralı: 2 kişiye kadar temel gecelik ücret uygulanır; 2 kişiyi aşan her misafir
/// için gecelik ek kişi ücreti toplam tutara eklenir.
/// </summary>
public class AileOdasi : Oda
{
    public const int TabanKisiSayisi = 2;

    public int EkYatakSayisi { get; private set; }
    public decimal EkKisiUcreti { get; private set; }

    public override OdaTuru OdaTuru => OdaTuru.Aile;
    public override string OdaTuruAdi => "Aile Odası";

    public AileOdasi(
        int odaNo,
        string odaNumarasi,
        int kat,
        int kapasite,
        decimal temelGecelikUcret,
        int ekYatakSayisi = 1,
        decimal ekKisiUcreti = 400m,
        bool aktifMi = true,
        string aciklama = "")
        : base(odaNo, odaNumarasi, kat, kapasite, temelGecelikUcret, aktifMi, aciklama)
    {
        AileOzellikleriniGuncelle(ekYatakSayisi, ekKisiUcreti);
    }

    public void AileOzellikleriniGuncelle(int ekYatakSayisi, decimal ekKisiUcreti)
    {
        if (ekYatakSayisi < 0 || ekYatakSayisi > 4)
            throw new ArgumentException("Ek yatak sayısı 0 ile 4 arasında olmalıdır.", nameof(ekYatakSayisi));

        if (ekKisiUcreti < 0)
            throw new ArgumentException("Ek kişi ücreti negatif olamaz.", nameof(ekKisiUcreti));

        EkYatakSayisi = ekYatakSayisi;
        EkKisiUcreti = ekKisiUcreti;
    }

    public override decimal KonaklamaUcretiHesapla(int geceSayisi, int kisiSayisi)
    {
        HesaplamaGirdileriniDogrula(geceSayisi, kisiSayisi);

        int ekKisiSayisi = Math.Max(0, kisiSayisi - TabanKisiSayisi);
        decimal gunlukToplam = TemelGecelikUcret + (ekKisiSayisi * EkKisiUcreti);
        return Math.Round(gunlukToplam * geceSayisi, 2, MidpointRounding.AwayFromZero);
    }

    public override string OzellikOzeti() =>
        $"{EkYatakSayisi} ek yatak, 2+ kişi için +{EkKisiUcreti:N2} TL/kişi-gece";
}
