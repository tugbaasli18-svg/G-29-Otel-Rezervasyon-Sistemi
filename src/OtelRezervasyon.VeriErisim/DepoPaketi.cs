using OtelRezervasyon.VeriErisim.Arayuzler;
using OtelRezervasyon.VeriErisim.Bellek;
using OtelRezervasyon.VeriErisim.MySql;
using OtelRezervasyon.VeriErisim.Yapilandirma;

namespace OtelRezervasyon.VeriErisim;

/// <summary>
/// Yapılandırmaya göre MySQL veya Bellek içi depo uygulamalarını üreten fabrika sınıfı.
/// </summary>
public class DepoPaketi
{
    public IOdaDeposu OdaDeposu { get; }
    public IMisafirDeposu MisafirDeposu { get; }
    public IRezervasyonDeposu RezervasyonDeposu { get; }
    public string VeriKaynagiAciklamasi { get; }

    public DepoPaketi(
        IOdaDeposu odaDeposu,
        IMisafirDeposu misafirDeposu,
        IRezervasyonDeposu rezervasyonDeposu,
        string veriKaynagiAciklamasi)
    {
        OdaDeposu = odaDeposu;
        MisafirDeposu = misafirDeposu;
        RezervasyonDeposu = rezervasyonDeposu;
        VeriKaynagiAciklamasi = veriKaynagiAciklamasi;
    }

    public static DepoPaketi Olustur(VeriTabaniAyarlari ayarlar)
    {
        if (ayarlar.MySqlKullaniliyorMu)
        {
            var baglantiFabrikasi = new MySqlBaglantiFabrikasi(ayarlar.BaglantiCumlesi);
            return new DepoPaketi(
                new MySqlOdaDeposu(baglantiFabrikasi),
                new MySqlMisafirDeposu(baglantiFabrikasi),
                new MySqlRezervasyonDeposu(baglantiFabrikasi),
                "MySQL Veri Tabanı");
        }

        var bellekKaynagi = BellekVeriKaynagi.OrnekVerilerleOlustur();
        return new DepoPaketi(
            new BellekOdaDeposu(bellekKaynagi),
            new BellekMisafirDeposu(bellekKaynagi),
            new BellekRezervasyonDeposu(bellekKaynagi),
            "Örnek Bellek Veri Deposu (Yerel Mod)");
    }
}
