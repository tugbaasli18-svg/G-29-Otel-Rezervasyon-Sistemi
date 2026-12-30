using OtelRezervasyon.IsMantigi;
using OtelRezervasyon.Varliklar;
using OtelRezervasyon.VeriErisim.Bellek;

namespace OtelRezervasyon.Testler;

/// <summary>
/// Dönem projesi yönergesinde istenen başarılı ve başarısız kullanım senaryolarını
/// uçtan uca doğrulayan otomatik testler.
/// </summary>
public class SenaryoTestleri
{
    private static (OdaServisi odaServisi, MisafirServisi misafirServisi, RezervasyonServisi rezervasyonServisi, BellekVeriKaynagi kaynak)
        TemizOrtamKur()
    {
        var kaynak = new BellekVeriKaynagi();
        var odaDeposu = new BellekOdaDeposu(kaynak);
        var misafirDeposu = new BellekMisafirDeposu(kaynak);
        var rezervasyonDeposu = new BellekRezervasyonDeposu(kaynak);

        var odaServisi = new OdaServisi(odaDeposu, rezervasyonDeposu);
        var misafirServisi = new MisafirServisi(misafirDeposu, rezervasyonDeposu);
        var rezervasyonServisi = new RezervasyonServisi(rezervasyonDeposu, odaDeposu, misafirDeposu);

        // Başlangıç verileri
        odaServisi.OdaEkle("101", OdaTuru.Standart, 1, 2, 1500m, aciklama: "Standart oda");
        odaServisi.OdaEkle("201", OdaTuru.Suit, 2, 3, 3000m, jakuziVarMi: true, aciklama: "Jakuzili suit");
        odaServisi.OdaEkle("301", OdaTuru.Aile, 3, 5, 2200m, ekYatakSayisi: 2, ekKisiUcreti: 400m, aciklama: "Aile odası");
        var pasifOdaSonucu = odaServisi.OdaEkle("302", OdaTuru.Aile, 3, 4, 2000m, ekYatakSayisi: 1, ekKisiUcreti: 350m);
        odaServisi.OdaPasifeAl(pasifOdaSonucu.Veri!.OdaNo);

        misafirServisi.MisafirEkle("Ahmet", "Yılmaz", "KRG100001", "0500 000 01 01", "ahmet@test.local");
        misafirServisi.MisafirEkle("Zeynep", "Kaya", "KRG100002", "0500 000 02 02", "zeynep@test.local");

        return (odaServisi, misafirServisi, rezervasyonServisi, kaynak);
    }

    [Fact]
    public void Senaryo01_CokBicimliUcretHesabi_HerOdaTuruKendiKuraliniUygular()
    {
        var (_, _, rezervasyonServisi, kaynak) = TemizOrtamKur();
        int misafirNo = kaynak.Misafirler[0].MisafirNo;

        int standartOdaNo = kaynak.Odalar.First(o => o.OdaNumarasi == "101").OdaNo;
        int suitOdaNo = kaynak.Odalar.First(o => o.OdaNumarasi == "201").OdaNo;
        int aileOdaNo = kaynak.Odalar.First(o => o.OdaNumarasi == "301").OdaNo;

        DateTime bazTarih = new(2026, 11, 1);

        // Standart oda: 5 gece x 1500 = 7500 -> %10 uzun konaklama indirimi = 6750 TL
        var standartSonuc = rezervasyonServisi.RezervasyonOlustur(
            standartOdaNo, misafirNo, bazTarih, bazTarih.AddDays(5), kisiSayisi: 2);

        // Suit oda: 2 gece x 3000 = 6000 -> +%15 özel hizmet bedeli = 6900 TL
        var suitSonuc = rezervasyonServisi.RezervasyonOlustur(
            suitOdaNo, misafirNo, bazTarih, bazTarih.AddDays(2), kisiSayisi: 2);

        // Aile odası: 3 gece x (2200 + 2 ek kişi x 400) = 3 x 3000 = 9000 TL
        var aileSonuc = rezervasyonServisi.RezervasyonOlustur(
            aileOdaNo, misafirNo, bazTarih, bazTarih.AddDays(3), kisiSayisi: 4);

        Assert.True(standartSonuc.BasariliMi);
        Assert.Equal(6750m, standartSonuc.Veri!.HesaplananTutar);

        Assert.True(suitSonuc.BasariliMi);
        Assert.Equal(6900m, suitSonuc.Veri!.HesaplananTutar);

        Assert.True(aileSonuc.BasariliMi);
        Assert.Equal(9000m, aileSonuc.Veri!.HesaplananTutar);
    }

    [Fact]
    public void Senaryo02_TarihCakismasi_ReddedilirVeVeriTabaniDegismez()
    {
        var (_, _, rezervasyonServisi, kaynak) = TemizOrtamKur();
        int odaNo = kaynak.Odalar[0].OdaNo;
        int misafir1 = kaynak.Misafirler[0].MisafirNo;
        int misafir2 = kaynak.Misafirler[1].MisafirNo;

        var ilkRez = rezervasyonServisi.RezervasyonOlustur(
            odaNo, misafir1, new DateTime(2026, 11, 10), new DateTime(2026, 11, 13), 2);
        Assert.True(ilkRez.BasariliMi);

        // 12-15 aralığı 10-13 ile kesişir -> reddedilmelidir
        var cakisanRez = rezervasyonServisi.RezervasyonOlustur(
            odaNo, misafir2, new DateTime(2026, 11, 12), new DateTime(2026, 11, 15), 1);

        Assert.False(cakisanRez.BasariliMi);
        Assert.Single(kaynak.Rezervasyonlar);
    }

    [Fact]
    public void Senaryo03_BitisikTarihliRezervasyon_KabulEdilir()
    {
        var (_, _, rezervasyonServisi, kaynak) = TemizOrtamKur();
        int odaNo = kaynak.Odalar[0].OdaNo;
        int misafir1 = kaynak.Misafirler[0].MisafirNo;
        int misafir2 = kaynak.Misafirler[1].MisafirNo;

        var ilkRez = rezervasyonServisi.RezervasyonOlustur(
            odaNo, misafir1, new DateTime(2026, 11, 10), new DateTime(2026, 11, 12), 2);
        var bitisikRez = rezervasyonServisi.RezervasyonOlustur(
            odaNo, misafir2, new DateTime(2026, 11, 12), new DateTime(2026, 11, 14), 2);

        Assert.True(ilkRez.BasariliMi);
        Assert.True(bitisikRez.BasariliMi);
        Assert.Equal(2, kaynak.Rezervasyonlar.Count);
    }

    [Fact]
    public void Senaryo04_KapasiteAsimiVeGecersizTarih_Reddedilir()
    {
        var (_, _, rezervasyonServisi, kaynak) = TemizOrtamKur();
        int odaNo = kaynak.Odalar[0].OdaNo; // Kapasite = 2
        int misafirNo = kaynak.Misafirler[0].MisafirNo;

        var kapasiteAsimi = rezervasyonServisi.RezervasyonOlustur(
            odaNo, misafirNo, new DateTime(2026, 11, 10), new DateTime(2026, 11, 12), kisiSayisi: 3);

        var gecersizTarih = rezervasyonServisi.RezervasyonOlustur(
            odaNo, misafirNo, new DateTime(2026, 11, 12), new DateTime(2026, 11, 12), kisiSayisi: 2);

        Assert.False(kapasiteAsimi.BasariliMi);
        Assert.False(gecersizTarih.BasariliMi);
        Assert.Empty(kaynak.Rezervasyonlar);
    }

    [Fact]
    public void Senaryo05_AnaIsAkisi_OnayGirisVeCikisBasariylaTamamlanir()
    {
        var (_, _, rezervasyonServisi, kaynak) = TemizOrtamKur();
        int odaNo = kaynak.Odalar[0].OdaNo;
        int misafirNo = kaynak.Misafirler[0].MisafirNo;

        var olusturma = rezervasyonServisi.RezervasyonOlustur(
            odaNo, misafirNo, new DateTime(2026, 11, 10), new DateTime(2026, 11, 12), 2);
        int rezNo = olusturma.Veri!.RezervasyonNo;

        Assert.Equal(RezervasyonDurumu.Beklemede, olusturma.Veri.Durum);

        var onaySonucu = rezervasyonServisi.RezervasyonOnayla(rezNo);
        Assert.True(onaySonucu.BasariliMi);
        Assert.Equal(RezervasyonDurumu.Onaylandi, rezervasyonServisi.RezervasyonGetir(rezNo)!.Durum);

        var girisSonucu = rezervasyonServisi.GirisYap(rezNo, new DateTime(2026, 11, 10, 14, 0, 0));
        Assert.True(girisSonucu.BasariliMi);
        Assert.Equal(RezervasyonDurumu.GirisYapildi, rezervasyonServisi.RezervasyonGetir(rezNo)!.Durum);
        Assert.NotNull(rezervasyonServisi.RezervasyonGetir(rezNo)!.GercekGirisTarihi);

        var cikisSonucu = rezervasyonServisi.CikisYap(rezNo, new DateTime(2026, 11, 12, 11, 0, 0));
        Assert.True(cikisSonucu.BasariliMi);
        Assert.Equal(RezervasyonDurumu.CikisYapildi, rezervasyonServisi.RezervasyonGetir(rezNo)!.Durum);
        Assert.NotNull(rezervasyonServisi.RezervasyonGetir(rezNo)!.GercekCikisTarihi);
    }

    [Fact]
    public void Senaryo06_KuralDisiDurumGecisleri_Engellenir()
    {
        var (_, _, rezervasyonServisi, kaynak) = TemizOrtamKur();
        int odaNo = kaynak.Odalar[0].OdaNo;
        int misafirNo = kaynak.Misafirler[0].MisafirNo;

        var rez = rezervasyonServisi.RezervasyonOlustur(
            odaNo, misafirNo, new DateTime(2026, 11, 10), new DateTime(2026, 11, 12), 2).Veri!;

        // 1) Onaylanmadan doğrudan giriş yapılamaz
        var erkenGiris = rezervasyonServisi.GirisYap(rez.RezervasyonNo);
        Assert.False(erkenGiris.BasariliMi);
        Assert.Equal(RezervasyonDurumu.Beklemede, rez.Durum);

        // 2) Onayla ve giriş yap; ardından ikinci kez giriş denenirse reddedilmeli
        Assert.True(rezervasyonServisi.RezervasyonOnayla(rez.RezervasyonNo).BasariliMi);
        Assert.True(rezervasyonServisi.GirisYap(rez.RezervasyonNo).BasariliMi);
        var ikinciGiris = rezervasyonServisi.GirisYap(rez.RezervasyonNo);
        Assert.False(ikinciGiris.BasariliMi);

        // 3) Giriş yapılmış rezervasyon iptal edilemez
        var girisSonrasiIptal = rezervasyonServisi.RezervasyonIptalEt(rez.RezervasyonNo, "Plan değişikliği");
        Assert.False(girisSonrasiIptal.BasariliMi);
        Assert.Equal(RezervasyonDurumu.GirisYapildi, rez.Durum);
    }

    [Fact]
    public void Senaryo07_GerekceliIptal_OdayiTekrarMusaitHaleGetirir()
    {
        var (_, _, rezervasyonServisi, kaynak) = TemizOrtamKur();
        int odaNo = kaynak.Odalar[0].OdaNo;
        int misafir1 = kaynak.Misafirler[0].MisafirNo;
        int misafir2 = kaynak.Misafirler[1].MisafirNo;

        var giris = new DateTime(2026, 11, 15);
        var cikis = new DateTime(2026, 11, 18);

        var rez1 = rezervasyonServisi.RezervasyonOlustur(odaNo, misafir1, giris, cikis, 2).Veri!;
        rezervasyonServisi.RezervasyonOnayla(rez1.RezervasyonNo);

        // Boş iptal nedeni reddedilir
        var bosNedenIptal = rezervasyonServisi.RezervasyonIptalEt(rez1.RezervasyonNo, "   ");
        Assert.False(bosNedenIptal.BasariliMi);
        Assert.Equal(RezervasyonDurumu.Onaylandi, rez1.Durum);

        // Geçerli nedenle iptal edilir
        var gecerliIptal = rezervasyonServisi.RezervasyonIptalEt(rez1.RezervasyonNo, "Misafir seyahatini erteledi");
        Assert.True(gecerliIptal.BasariliMi);
        Assert.Equal(RezervasyonDurumu.IptalEdildi, rez1.Durum);

        // İptal sonrası aynı tarihlerde yeni rezervasyon kabul edilir
        var rez2 = rezervasyonServisi.RezervasyonOlustur(odaNo, misafir2, giris, cikis, 2);
        Assert.True(rez2.BasariliMi);
    }

    [Fact]
    public void Senaryo08_AktifRezervasyonluOdaVeMisafirPasifeAlinamaz_PasifOdayaRezervasyonAcilamaz()
    {
        var (odaServisi, misafirServisi, rezervasyonServisi, kaynak) = TemizOrtamKur();
        int aktifOdaNo = kaynak.Odalar.First(o => o.OdaNumarasi == "101").OdaNo;
        int pasifOdaNo = kaynak.Odalar.First(o => o.OdaNumarasi == "302").OdaNo;
        int misafirNo = kaynak.Misafirler[0].MisafirNo;

        rezervasyonServisi.RezervasyonOlustur(
            aktifOdaNo, misafirNo, new DateTime(2026, 11, 20), new DateTime(2026, 11, 22), 2);

        // Aktif rezervasyon varken oda ve misafir pasife alınamaz
        Assert.False(odaServisi.OdaPasifeAl(aktifOdaNo).BasariliMi);
        Assert.False(misafirServisi.MisafirPasifeAl(misafirNo).BasariliMi);

        // Pasif odaya rezervasyon açılamaz
        var pasifOdaRez = rezervasyonServisi.RezervasyonOlustur(
            pasifOdaNo, misafirNo, new DateTime(2026, 11, 20), new DateTime(2026, 11, 22), 2);
        Assert.False(pasifOdaRez.BasariliMi);
    }
}
