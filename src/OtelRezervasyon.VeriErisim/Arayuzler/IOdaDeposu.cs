using OtelRezervasyon.Varliklar;

namespace OtelRezervasyon.VeriErisim.Arayuzler;

/// <summary>
/// Oda verileri için soyut veri erişim sözleşmesi.
/// </summary>
public interface IOdaDeposu
{
    List<Oda> TumunuGetir(bool sadeceAktifler = false);
    Oda? NoIleGetir(int odaNo);
    Oda? OdaNumarasiIleGetir(string odaNumarasi);
    List<Oda> Ara(string? aramaMetni, OdaTuru? odaTuru, bool sadeceAktifler);
    int Ekle(Oda oda);
    void Guncelle(Oda oda);
    void DurumGuncelle(int odaNo, bool aktifMi);
}
