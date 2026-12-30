using OtelRezervasyon.Varliklar;

namespace OtelRezervasyon.VeriErisim.Arayuzler;

/// <summary>
/// Misafir verileri için soyut veri erişim sözleşmesi.
/// </summary>
public interface IMisafirDeposu
{
    List<Misafir> TumunuGetir(bool sadeceAktifler = false);
    Misafir? NoIleGetir(int misafirNo);
    Misafir? KimlikNoIleGetir(string kimlikNo);
    List<Misafir> Ara(string? aramaMetni, bool sadeceAktifler);
    int Ekle(Misafir misafir);
    void Guncelle(Misafir misafir);
    void DurumGuncelle(int misafirNo, bool aktifMi);
}
