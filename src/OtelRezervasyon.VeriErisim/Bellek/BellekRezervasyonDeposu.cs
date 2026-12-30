using OtelRezervasyon.Varliklar;
using OtelRezervasyon.VeriErisim.Arayuzler;

namespace OtelRezervasyon.VeriErisim.Bellek;

public class BellekRezervasyonDeposu : IRezervasyonDeposu
{
    private readonly BellekVeriKaynagi _kaynak;

    public BellekRezervasyonDeposu(BellekVeriKaynagi kaynak)
    {
        _kaynak = kaynak;
    }

    public List<Rezervasyon> TumunuGetir()
    {
        IliskileriTazele();
        return _kaynak.Rezervasyonlar
            .OrderByDescending(r => r.GirisTarihi)
            .ThenByDescending(r => r.RezervasyonNo)
            .ToList();
    }

    public Rezervasyon? NoIleGetir(int rezervasyonNo)
    {
        var rezervasyon = _kaynak.Rezervasyonlar.FirstOrDefault(r => r.RezervasyonNo == rezervasyonNo);
        if (rezervasyon is not null)
        {
            var oda = _kaynak.Odalar.FirstOrDefault(o => o.OdaNo == rezervasyon.OdaNo);
            var misafir = _kaynak.Misafirler.FirstOrDefault(m => m.MisafirNo == rezervasyon.MisafirNo);
            rezervasyon.IliskileriBagla(oda, misafir);
        }
        return rezervasyon;
    }

    public List<Rezervasyon> Filtrele(
        string? aramaMetni,
        RezervasyonDurumu? durum,
        DateTime? baslangicTarihi,
        DateTime? bitisTarihi)
    {
        IliskileriTazele();
        IEnumerable<Rezervasyon> sorgu = _kaynak.Rezervasyonlar;

        if (!string.IsNullOrWhiteSpace(aramaMetni))
        {
            string metin = aramaMetni.Trim();
            sorgu = sorgu.Where(r =>
                r.OdaNumarasi.Contains(metin, StringComparison.OrdinalIgnoreCase)
                || r.MisafirAdSoyad.Contains(metin, StringComparison.OrdinalIgnoreCase)
                || (r.Misafir?.KimlikNo.Contains(metin, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        if (durum.HasValue)
            sorgu = sorgu.Where(r => r.Durum == durum.Value);

        if (baslangicTarihi.HasValue)
            sorgu = sorgu.Where(r => r.CikisTarihi.Date >= baslangicTarihi.Value.Date);

        if (bitisTarihi.HasValue)
            sorgu = sorgu.Where(r => r.GirisTarihi.Date <= bitisTarihi.Value.Date);

        return sorgu
            .OrderByDescending(r => r.GirisTarihi)
            .ThenByDescending(r => r.RezervasyonNo)
            .ToList();
    }

    public bool CakisanAktifRezervasyonVarMi(
        int odaNo,
        DateTime girisTarihi,
        DateTime cikisTarihi,
        int? haricRezervasyonNo = null)
    {
        return _kaynak.Rezervasyonlar.Any(r =>
            r.OdaNo == odaNo
            && (!haricRezervasyonNo.HasValue || r.RezervasyonNo != haricRezervasyonNo.Value)
            && r.TarihAraligiCakisiyorMu(girisTarihi, cikisTarihi));
    }

    public bool OdaninAktifRezervasyonuVarMi(int odaNo) =>
        _kaynak.Rezervasyonlar.Any(r => r.OdaNo == odaNo && r.Durum.AktifMi());

    public bool MisafirinAktifRezervasyonuVarMi(int misafirNo) =>
        _kaynak.Rezervasyonlar.Any(r => r.MisafirNo == misafirNo && r.Durum.AktifMi());

    public int Ekle(Rezervasyon rezervasyon)
    {
        int yeniNo = _kaynak.SonrakiRezervasyonNo();
        rezervasyon.KimlikAta(yeniNo);
        _kaynak.Rezervasyonlar.Add(rezervasyon);
        return yeniNo;
    }

    public void Guncelle(Rezervasyon rezervasyon)
    {
        int indeks = _kaynak.Rezervasyonlar.FindIndex(r => r.RezervasyonNo == rezervasyon.RezervasyonNo);
        if (indeks >= 0)
            _kaynak.Rezervasyonlar[indeks] = rezervasyon;
    }

    private void IliskileriTazele()
    {
        foreach (var rezervasyon in _kaynak.Rezervasyonlar)
        {
            var oda = _kaynak.Odalar.FirstOrDefault(o => o.OdaNo == rezervasyon.OdaNo);
            var misafir = _kaynak.Misafirler.FirstOrDefault(m => m.MisafirNo == rezervasyon.MisafirNo);
            rezervasyon.IliskileriBagla(oda, misafir);
        }
    }
}
