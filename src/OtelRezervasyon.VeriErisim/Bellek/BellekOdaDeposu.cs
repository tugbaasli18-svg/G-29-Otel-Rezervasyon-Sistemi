using OtelRezervasyon.Varliklar;
using OtelRezervasyon.VeriErisim.Arayuzler;

namespace OtelRezervasyon.VeriErisim.Bellek;

public class BellekOdaDeposu : IOdaDeposu
{
    private readonly BellekVeriKaynagi _kaynak;

    public BellekOdaDeposu(BellekVeriKaynagi kaynak)
    {
        _kaynak = kaynak;
    }

    public List<Oda> TumunuGetir(bool sadeceAktifler = false)
    {
        IEnumerable<Oda> sorgu = _kaynak.Odalar;
        if (sadeceAktifler)
            sorgu = sorgu.Where(o => o.AktifMi);

        return sorgu.OrderBy(o => o.OdaNumarasi).ToList();
    }

    public Oda? NoIleGetir(int odaNo) =>
        _kaynak.Odalar.FirstOrDefault(o => o.OdaNo == odaNo);

    public Oda? OdaNumarasiIleGetir(string odaNumarasi) =>
        _kaynak.Odalar.FirstOrDefault(o =>
            string.Equals(o.OdaNumarasi, odaNumarasi.Trim(), StringComparison.OrdinalIgnoreCase));

    public List<Oda> Ara(string? aramaMetni, OdaTuru? odaTuru, bool sadeceAktifler)
    {
        IEnumerable<Oda> sorgu = _kaynak.Odalar;

        if (sadeceAktifler)
            sorgu = sorgu.Where(o => o.AktifMi);

        if (odaTuru.HasValue)
            sorgu = sorgu.Where(o => o.OdaTuru == odaTuru.Value);

        if (!string.IsNullOrWhiteSpace(aramaMetni))
        {
            string metin = aramaMetni.Trim();
            sorgu = sorgu.Where(o =>
                o.OdaNumarasi.Contains(metin, StringComparison.OrdinalIgnoreCase)
                || o.Aciklama.Contains(metin, StringComparison.OrdinalIgnoreCase));
        }

        return sorgu.OrderBy(o => o.OdaNumarasi).ToList();
    }

    public int Ekle(Oda oda)
    {
        int yeniNo = _kaynak.SonrakiOdaNo();
        oda.KimlikAta(yeniNo);
        _kaynak.Odalar.Add(oda);
        return yeniNo;
    }

    public void Guncelle(Oda oda)
    {
        int indeks = _kaynak.Odalar.FindIndex(o => o.OdaNo == oda.OdaNo);
        if (indeks >= 0)
            _kaynak.Odalar[indeks] = oda;
    }

    public void DurumGuncelle(int odaNo, bool aktifMi)
    {
        var oda = NoIleGetir(odaNo);
        if (oda is null) return;

        if (aktifMi)
            oda.AktifeAl();
        else
            oda.PasifeAl();
    }
}
