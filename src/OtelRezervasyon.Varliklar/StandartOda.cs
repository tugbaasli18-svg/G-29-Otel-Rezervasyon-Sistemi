namespace OtelRezervasyon.Varliklar;

/// <summary>
/// Standart oda türü.
/// İş kuralı: 5 gece ve üzeri konaklamalarda %10 uzun konaklama indirimi uygulanır.
/// </summary>
public class StandartOda : Oda
{
    public const int IndirimEsikGeceSayisi = 5;
    public const decimal UzunKonaklamaIndirimOrani = 0.10m;

    public override OdaTuru OdaTuru => OdaTuru.Standart;
    public override string OdaTuruAdi => "Standart Oda";

    public StandartOda(
        int odaNo,
        string odaNumarasi,
        int kat,
        int kapasite,
        decimal temelGecelikUcret,
        bool aktifMi = true,
        string aciklama = "")
        : base(odaNo, odaNumarasi, kat, kapasite, temelGecelikUcret, aktifMi, aciklama)
    {
    }

    public override decimal KonaklamaUcretiHesapla(int geceSayisi, int kisiSayisi)
    {
        HesaplamaGirdileriniDogrula(geceSayisi, kisiSayisi);

        decimal hamTutar = TemelGecelikUcret * geceSayisi;
        if (geceSayisi >= IndirimEsikGeceSayisi)
        {
            decimal indirimTutari = hamTutar * UzunKonaklamaIndirimOrani;
            return Math.Round(hamTutar - indirimTutari, 2, MidpointRounding.AwayFromZero);
        }

        return Math.Round(hamTutar, 2, MidpointRounding.AwayFromZero);
    }

    public override string OzellikOzeti() =>
        "5+ gece konaklamada %10 indirim";
}
