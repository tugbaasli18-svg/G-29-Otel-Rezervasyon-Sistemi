using OtelRezervasyon.Varliklar;
using OtelRezervasyon.VeriErisim.Arayuzler;

namespace OtelRezervasyon.VeriErisim.Bellek;

public class BellekMisafirDeposu : IMisafirDeposu
{
    private readonly BellekVeriKaynagi _kaynak;

    public BellekMisafirDeposu(BellekVeriKaynagi kaynak)
    {
        _kaynak = kaynak;
    }

    public List<Misafir> TumunuGetir(bool sadeceAktifler = false)
    {
        IEnumerable<Misafir> sorgu = _kaynak.Misafirler;
        if (sadeceAktifler)
            sorgu = sorgu.Where(m => m.AktifMi);

        return sorgu.OrderBy(m => m.Ad).ThenBy(m => m.Soyad).ToList();
    }

    public Misafir? NoIleGetir(int misafirNo) =>
        _kaynak.Misafirler.FirstOrDefault(m => m.MisafirNo == misafirNo);

    public Misafir? KimlikNoIleGetir(string kimlikNo) =>
        _kaynak.Misafirler.FirstOrDefault(m =>
            string.Equals(m.KimlikNo, kimlikNo.Trim(), StringComparison.OrdinalIgnoreCase));

    public List<Misafir> Ara(string? aramaMetni, bool sadeceAktifler)
    {
        IEnumerable<Misafir> sorgu = _kaynak.Misafirler;

        if (sadeceAktifler)
            sorgu = sorgu.Where(m => m.AktifMi);

        if (!string.IsNullOrWhiteSpace(aramaMetni))
        {
            string metin = aramaMetni.Trim();
            sorgu = sorgu.Where(m =>
                m.Ad.Contains(metin, StringComparison.OrdinalIgnoreCase)
                || m.Soyad.Contains(metin, StringComparison.OrdinalIgnoreCase)
                || m.AdSoyad.Contains(metin, StringComparison.OrdinalIgnoreCase)
                || m.KimlikNo.Contains(metin, StringComparison.OrdinalIgnoreCase)
                || m.Telefon.Contains(metin, StringComparison.OrdinalIgnoreCase));
        }

        return sorgu.OrderBy(m => m.Ad).ThenBy(m => m.Soyad).ToList();
    }

    public int Ekle(Misafir misafir)
    {
        int yeniNo = _kaynak.SonrakiMisafirNo();
        misafir.KimlikAta(yeniNo);
        _kaynak.Misafirler.Add(misafir);
        return yeniNo;
    }

    public void Guncelle(Misafir misafir)
    {
        int indeks = _kaynak.Misafirler.FindIndex(m => m.MisafirNo == misafir.MisafirNo);
        if (indeks >= 0)
            _kaynak.Misafirler[indeks] = misafir;
    }

    public void DurumGuncelle(int misafirNo, bool aktifMi)
    {
        var misafir = NoIleGetir(misafirNo);
        if (misafir is null) return;

        if (aktifMi)
            misafir.AktifeAl();
        else
            misafir.PasifeAl();
    }
}
