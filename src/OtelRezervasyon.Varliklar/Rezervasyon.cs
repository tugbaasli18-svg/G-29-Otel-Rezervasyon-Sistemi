namespace OtelRezervasyon.Varliklar;

/// <summary>
/// Bir misafirin belirli tarihler arasında bir odayı ayırtma işlemini temsil eder.
/// Durum geçişleri kapsüllenmiştir; dışarıdan doğrudan durum ataması yapılamaz.
/// </summary>
public class Rezervasyon
{
    public int RezervasyonNo { get; private set; }
    public int OdaNo { get; private set; }
    public int MisafirNo { get; private set; }
    public DateTime GirisTarihi { get; private set; }
    public DateTime CikisTarihi { get; private set; }
    public int KisiSayisi { get; private set; }
    public decimal HesaplananTutar { get; private set; }
    public RezervasyonDurumu Durum { get; private set; }
    public string Notlar { get; private set; }
    public DateTime OlusturmaTarihi { get; private set; }
    public DateTime? GercekGirisTarihi { get; private set; }
    public DateTime? GercekCikisTarihi { get; private set; }
    public string? IptalNedeni { get; private set; }

    // İlişkili nesneler ve arayüzde listeleme kolaylığı için okunur alanlar
    public Oda? Oda { get; private set; }
    public Misafir? Misafir { get; private set; }
    public string OdaNumarasi => Oda?.OdaNumarasi ?? $"#{OdaNo}";
    public string OdaTuruAdi => Oda?.OdaTuruAdi ?? "-";
    public string MisafirAdSoyad => Misafir?.AdSoyad ?? $"#{MisafirNo}";
    public string DurumAdi => Durum.TurkceAd();
    public int GeceSayisi => (CikisTarihi.Date - GirisTarihi.Date).Days;

    public Rezervasyon(
        int rezervasyonNo,
        int odaNo,
        int misafirNo,
        DateTime girisTarihi,
        DateTime cikisTarihi,
        int kisiSayisi,
        decimal hesaplananTutar,
        RezervasyonDurumu durum = RezervasyonDurumu.Beklemede,
        string notlar = "",
        DateTime? olusturmaTarihi = null,
        DateTime? gercekGirisTarihi = null,
        DateTime? gercekCikisTarihi = null,
        string? iptalNedeni = null)
    {
        if (odaNo <= 0)
            throw new ArgumentException("Geçerli bir oda seçilmelidir.", nameof(odaNo));

        if (misafirNo <= 0)
            throw new ArgumentException("Geçerli bir misafir seçilmelidir.", nameof(misafirNo));

        if (cikisTarihi.Date <= girisTarihi.Date)
            throw new ArgumentException("Çıkış tarihi giriş tarihinden sonra olmalıdır.", nameof(cikisTarihi));

        if (kisiSayisi <= 0)
            throw new ArgumentException("Kişi sayısı en az 1 olmalıdır.", nameof(kisiSayisi));

        if (hesaplananTutar <= 0)
            throw new ArgumentException("Hesaplanan tutar sıfırdan büyük olmalıdır.", nameof(hesaplananTutar));

        RezervasyonNo = rezervasyonNo;
        OdaNo = odaNo;
        MisafirNo = misafirNo;
        GirisTarihi = girisTarihi.Date;
        CikisTarihi = cikisTarihi.Date;
        KisiSayisi = kisiSayisi;
        HesaplananTutar = Math.Round(hesaplananTutar, 2, MidpointRounding.AwayFromZero);
        Durum = durum;
        Notlar = (notlar ?? string.Empty).Trim();
        OlusturmaTarihi = olusturmaTarihi ?? DateTime.Now;
        GercekGirisTarihi = gercekGirisTarihi;
        GercekCikisTarihi = gercekCikisTarihi;
        IptalNedeni = string.IsNullOrWhiteSpace(iptalNedeni) ? null : iptalNedeni.Trim();
    }

    /// <summary>
    /// Oda ve misafir nesneleriyle birlikte çok biçimli ücret hesabı yaparak yeni rezervasyon üretir.
    /// </summary>
    public static Rezervasyon Olustur(
        Oda oda,
        Misafir misafir,
        DateTime girisTarihi,
        DateTime cikisTarihi,
        int kisiSayisi,
        string notlar = "")
    {
        ArgumentNullException.ThrowIfNull(oda);
        ArgumentNullException.ThrowIfNull(misafir);

        if (!oda.AktifMi)
            throw new InvalidOperationException($"{oda.OdaNumarasi} numaralı oda pasif durumda olduğu için rezervasyon açılamaz.");

        if (!misafir.AktifMi)
            throw new InvalidOperationException($"{misafir.AdSoyad} pasif misafir olduğu için rezervasyon açılamaz.");

        int geceSayisi = (cikisTarihi.Date - girisTarihi.Date).Days;
        if (geceSayisi <= 0)
            throw new ArgumentException("Çıkış tarihi giriş tarihinden en az 1 gün sonra olmalıdır.");

        // Çok biçimlilik: Oda türüne göre doğru fiyat kuralı otomatik çalışır.
        decimal tutar = oda.KonaklamaUcretiHesapla(geceSayisi, kisiSayisi);

        var rezervasyon = new Rezervasyon(
            rezervasyonNo: 0,
            odaNo: oda.OdaNo,
            misafirNo: misafir.MisafirNo,
            girisTarihi: girisTarihi,
            cikisTarihi: cikisTarihi,
            kisiSayisi: kisiSayisi,
            hesaplananTutar: tutar,
            durum: RezervasyonDurumu.Beklemede,
            notlar: notlar);

        rezervasyon.IliskileriBagla(oda, misafir);
        return rezervasyon;
    }

    public void KimlikAta(int rezervasyonNo)
    {
        if (rezervasyonNo <= 0)
            throw new ArgumentException("Rezervasyon kimliği sıfırdan büyük olmalıdır.", nameof(rezervasyonNo));

        RezervasyonNo = rezervasyonNo;
    }

    public void IliskileriBagla(Oda? oda, Misafir? misafir)
    {
        Oda = oda;
        Misafir = misafir;
    }

    /// <summary>
    /// Verilen tarih aralığı ile bu rezervasyonun tarihlerinin kesişip kesişmediğini denetler.
    /// Bitişik tarihler (ör. 10-12 ve 12-14) çakışma sayılmaz.
    /// </summary>
    public bool TarihAraligiCakisiyorMu(DateTime yeniGiris, DateTime yeniCikis)
    {
        if (!Durum.AktifMi())
            return false;

        return yeniGiris.Date < CikisTarihi.Date && yeniCikis.Date > GirisTarihi.Date;
    }

    /// <summary>
    /// Beklemedeki rezervasyonu onaylar.
    /// </summary>
    public void Onayla()
    {
        if (Durum != RezervasyonDurumu.Beklemede)
            throw new InvalidOperationException(
                $"Yalnızca 'Beklemede' durumundaki rezervasyon onaylanabilir. Mevcut durum: {DurumAdi}.");

        Durum = RezervasyonDurumu.Onaylandi;
    }

    /// <summary>
    /// Onaylanmış rezervasyon için misafir girişini (Check-In) gerçekleştirir.
    /// </summary>
    public void GirisYap(DateTime? islemZamani = null)
    {
        if (Durum != RezervasyonDurumu.Onaylandi)
            throw new InvalidOperationException(
                $"Yalnızca 'Onaylandı' durumundaki rezervasyon için giriş (Check-In) yapılabilir. Mevcut durum: {DurumAdi}.");

        Durum = RezervasyonDurumu.GirisYapildi;
        GercekGirisTarihi = islemZamani ?? DateTime.Now;
    }

    /// <summary>
    /// Giriş yapılmış rezervasyon için misafir çıkışını (Check-Out) gerçekleştirir.
    /// </summary>
    public void CikisYap(DateTime? islemZamani = null)
    {
        if (Durum != RezervasyonDurumu.GirisYapildi)
            throw new InvalidOperationException(
                $"Yalnızca 'Giriş Yapıldı' durumundaki rezervasyon için çıkış (Check-Out) yapılabilir. Mevcut durum: {DurumAdi}.");

        Durum = RezervasyonDurumu.CikisYapildi;
        GercekCikisTarihi = islemZamani ?? DateTime.Now;
    }

    /// <summary>
    /// Beklemede veya Onaylandı durumundaki rezervasyonu gerekçeli olarak iptal eder.
    /// </summary>
    public void IptalEt(string iptalNedeni)
    {
        if (Durum is not (RezervasyonDurumu.Beklemede or RezervasyonDurumu.Onaylandi))
            throw new InvalidOperationException(
                $"Yalnızca 'Beklemede' veya 'Onaylandı' durumundaki rezervasyonlar iptal edilebilir. Mevcut durum: {DurumAdi}.");

        if (string.IsNullOrWhiteSpace(iptalNedeni))
            throw new ArgumentException("İptal nedeni girilmeden rezervasyon iptal edilemez.", nameof(iptalNedeni));

        Durum = RezervasyonDurumu.IptalEdildi;
        IptalNedeni = iptalNedeni.Trim();
    }
}
