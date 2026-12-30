using OtelRezervasyon.Varliklar;

namespace OtelRezervasyon.VeriErisim.Bellek;

/// <summary>
/// MySQL bağlantısı kurulmadan önce örnek kayıtlarla geliştirme ve test yapılmasını
/// sağlayan bellek içi veri deposu.
/// </summary>
public class BellekVeriKaynagi
{
    public List<Oda> Odalar { get; } = new();
    public List<Misafir> Misafirler { get; } = new();
    public List<Rezervasyon> Rezervasyonlar { get; } = new();

    private int _sonOdaNo;
    private int _sonMisafirNo;
    private int _sonRezervasyonNo;

    public int SonrakiOdaNo() => ++_sonOdaNo;
    public int SonrakiMisafirNo() => ++_sonMisafirNo;
    public int SonrakiRezervasyonNo() => ++_sonRezervasyonNo;

    public static BellekVeriKaynagi OrnekVerilerleOlustur()
    {
        var kaynak = new BellekVeriKaynagi();

        // Kurgusal örnek odalar (3 farklı oda türü: Standart, Suit, Aile)
        var oda101 = new StandartOda(kaynak.SonrakiOdaNo(), "101", 1, 2, 1500m, true, "Bahçe manzaralı çift kişilik standart oda");
        var oda102 = new StandartOda(kaynak.SonrakiOdaNo(), "102", 1, 2, 1600m, true, "Balkonlu standart oda");
        var oda201 = new SuitOda(kaynak.SonrakiOdaNo(), "201", 2, 3, 3000m, jakuziVarMi: true, true, "Deniz manzaralı jakuzili suit");
        var oda202 = new SuitOda(kaynak.SonrakiOdaNo(), "202", 2, 2, 2700m, jakuziVarMi: false, true, "Teraslı köşe suit");
        var oda301 = new AileOdasi(kaynak.SonrakiOdaNo(), "301", 3, 5, 2200m, ekYatakSayisi: 2, ekKisiUcreti: 400m, true, "Geniş aile odası");
        var oda302 = new AileOdasi(kaynak.SonrakiOdaNo(), "302", 3, 4, 2000m, ekYatakSayisi: 1, ekKisiUcreti: 350m, false, "Bakımda olan aile odası");

        kaynak.Odalar.AddRange([oda101, oda102, oda201, oda202, oda301, oda302]);

        // Kurgusal örnek misafirler (gerçek kişisel veri içermez)
        var misafir1 = new Misafir(kaynak.SonrakiMisafirNo(), "Ahmet", "Yılmaz", "KRG100001", "0500 000 01 01", "ahmet.ornek@test.local");
        var misafir2 = new Misafir(kaynak.SonrakiMisafirNo(), "Zeynep", "Kaya", "KRG100002", "0500 000 02 02", "zeynep.ornek@test.local");
        var misafir3 = new Misafir(kaynak.SonrakiMisafirNo(), "Mehmet", "Demir", "KRG100003", "0500 000 03 03", "mehmet.ornek@test.local");
        var misafir4 = new Misafir(kaynak.SonrakiMisafirNo(), "Elif", "Çelik", "KRG100004", "0500 000 04 04", "elif.ornek@test.local");

        kaynak.Misafirler.AddRange([misafir1, misafir2, misafir3, misafir4]);

        DateTime bugun = DateTime.Today;

        // 1) Onaylanmış rezervasyon (Standart oda - 2 gece)
        var rez1 = Rezervasyon.Olustur(oda101, misafir1, bugun.AddDays(2), bugun.AddDays(4), 2, "Geç giriş talep edildi.");
        rez1.KimlikAta(kaynak.SonrakiRezervasyonNo());
        rez1.Onayla();

        // 2) Giriş yapılmış rezervasyon (Suit oda - 3 gece)
        var rez2 = Rezervasyon.Olustur(oda201, misafir2, bugun.AddDays(-1), bugun.AddDays(2), 2, "Kahvaltı odaya istendi.");
        rez2.KimlikAta(kaynak.SonrakiRezervasyonNo());
        rez2.Onayla();
        rez2.GirisYap(bugun.AddDays(-1).AddHours(14));

        // 3) Beklemede rezervasyon (Aile odası - 4 gece, 4 kişi)
        var rez3 = Rezervasyon.Olustur(oda301, misafir3, bugun.AddDays(5), bugun.AddDays(9), 4, "Bebek yatağı notu.");
        rez3.KimlikAta(kaynak.SonrakiRezervasyonNo());

        // 4) Tamamlanmış (Çıkış yapılmış) rezervasyon (Standart oda - 5 gece %10 indirimli)
        var rez4 = Rezervasyon.Olustur(oda102, misafir4, bugun.AddDays(-7), bugun.AddDays(-2), 1, "Uzun konaklama.");
        rez4.KimlikAta(kaynak.SonrakiRezervasyonNo());
        rez4.Onayla();
        rez4.GirisYap(bugun.AddDays(-7).AddHours(13));
        rez4.CikisYap(bugun.AddDays(-2).AddHours(11));

        kaynak.Rezervasyonlar.AddRange([rez1, rez2, rez3, rez4]);

        return kaynak;
    }
}
