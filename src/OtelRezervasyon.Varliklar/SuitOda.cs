namespace OtelRezervasyon.Varliklar;

/// <summary>
/// Suit oda türü.
/// İş kuralı: Temel konaklama ücretine %15 özel hizmet ve kahvaltı bedeli eklenir.
/// </summary>
public class SuitOda : Oda
{
    public const decimal OzelHizmetOrani = 0.15m;

    public bool JakuziVarMi { get; private set; }

    public override OdaTuru OdaTuru => OdaTuru.Suit;
    public override string OdaTuruAdi => "Suit Oda";

    public SuitOda(
        int odaNo,
        string odaNumarasi,
        int kat,
        int kapasite,
        decimal temelGecelikUcret,
        bool jakuziVarMi = true,
        bool aktifMi = true,
        string aciklama = "")
        : base(odaNo, odaNumarasi, kat, kapasite, temelGecelikUcret, aktifMi, aciklama)
    {
        JakuziVarMi = jakuziVarMi;
    }

    public void SuitOzellikleriniGuncelle(bool jakuziVarMi)
    {
        JakuziVarMi = jakuziVarMi;
    }

    public override decimal KonaklamaUcretiHesapla(int geceSayisi, int kisiSayisi)
    {
        HesaplamaGirdileriniDogrula(geceSayisi, kisiSayisi);

        decimal hamTutar = TemelGecelikUcret * geceSayisi;
        decimal hizmetBedeli = hamTutar * OzelHizmetOrani;
        return Math.Round(hamTutar + hizmetBedeli, 2, MidpointRounding.AwayFromZero);
    }

    public override string OzellikOzeti() =>
        JakuziVarMi
            ? "Jakuzili, +%15 özel hizmet/kahvaltı bedeli"
            : "Jakuzisiz, +%15 özel hizmet/kahvaltı bedeli";
}
