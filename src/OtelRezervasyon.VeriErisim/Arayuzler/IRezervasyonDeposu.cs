using OtelRezervasyon.Varliklar;

namespace OtelRezervasyon.VeriErisim.Arayuzler;

/// <summary>
/// Rezervasyon verileri için soyut veri erişim sözleşmesi.
/// </summary>
public interface IRezervasyonDeposu
{
    List<Rezervasyon> TumunuGetir();
    Rezervasyon? NoIleGetir(int rezervasyonNo);
    List<Rezervasyon> Filtrele(
        string? aramaMetni,
        RezervasyonDurumu? durum,
        DateTime? baslangicTarihi,
        DateTime? bitisTarihi);
    bool CakisanAktifRezervasyonVarMi(int odaNo, DateTime girisTarihi, DateTime cikisTarihi, int? haricRezervasyonNo = null);
    bool OdaninAktifRezervasyonuVarMi(int odaNo);
    bool MisafirinAktifRezervasyonuVarMi(int misafirNo);
    int Ekle(Rezervasyon rezervasyon);
    void Guncelle(Rezervasyon rezervasyon);
}
