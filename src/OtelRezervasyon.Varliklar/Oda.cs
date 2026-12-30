namespace OtelRezervasyon.Varliklar;

/// <summary>
/// Oteldeki tüm oda türleri için ortak soyut taban sınıf.
/// Kalıtım ve çok biçimlilik (konaklama ücreti hesabı) bu sınıf üzerinden sağlanır.
/// </summary>
public abstract class Oda
{
    public int OdaNo { get; private set; }
    public string OdaNumarasi { get; private set; }
    public int Kat { get; private set; }
    public int Kapasite { get; private set; }
    public decimal TemelGecelikUcret { get; private set; }
    public bool AktifMi { get; private set; }
    public string Aciklama { get; private set; }

    public abstract OdaTuru OdaTuru { get; }
    public abstract string OdaTuruAdi { get; }

    protected Oda(
        int odaNo,
        string odaNumarasi,
        int kat,
        int kapasite,
        decimal temelGecelikUcret,
        bool aktifMi = true,
        string aciklama = "")
    {
        AlanlariDogrula(odaNumarasi, kat, kapasite, temelGecelikUcret);

        OdaNo = odaNo;
        OdaNumarasi = odaNumarasi.Trim().ToUpperInvariant();
        Kat = kat;
        Kapasite = kapasite;
        TemelGecelikUcret = temelGecelikUcret;
        AktifMi = aktifMi;
        Aciklama = (aciklama ?? string.Empty).Trim();
    }

    /// <summary>
    /// Veritabanına yeni eklenen kaydın birincil anahtarını atar.
    /// </summary>
    public void KimlikAta(int odaNo)
    {
        if (odaNo <= 0)
            throw new ArgumentException("Oda kimliği sıfırdan büyük olmalıdır.", nameof(odaNo));

        OdaNo = odaNo;
    }

    /// <summary>
    /// Oda temel bilgilerini kuralları denetleyerek günceller.
    /// </summary>
    public void TemelBilgileriGuncelle(
        string odaNumarasi,
        int kat,
        int kapasite,
        decimal temelGecelikUcret,
        string aciklama)
    {
        AlanlariDogrula(odaNumarasi, kat, kapasite, temelGecelikUcret);

        OdaNumarasi = odaNumarasi.Trim().ToUpperInvariant();
        Kat = kat;
        Kapasite = kapasite;
        TemelGecelikUcret = temelGecelikUcret;
        Aciklama = (aciklama ?? string.Empty).Trim();
    }

    public void PasifeAl()
    {
        AktifMi = false;
    }

    public void AktifeAl()
    {
        AktifMi = true;
    }

    /// <summary>
    /// Çok biçimli (polymorphic) ücret hesaplama metodu.
    /// Her oda türü kendi iş kuralına göre toplam konaklama tutarını hesaplar.
    /// </summary>
    public abstract decimal KonaklamaUcretiHesapla(int geceSayisi, int kisiSayisi);

    /// <summary>
    /// Odanın türüne özgü ek özellik özetini döndürür.
    /// </summary>
    public abstract string OzellikOzeti();

    protected void HesaplamaGirdileriniDogrula(int geceSayisi, int kisiSayisi)
    {
        if (geceSayisi <= 0)
            throw new ArgumentException("Gece sayısı en az 1 olmalıdır.", nameof(geceSayisi));

        if (kisiSayisi <= 0)
            throw new ArgumentException("Kişi sayısı en az 1 olmalıdır.", nameof(kisiSayisi));

        if (kisiSayisi > Kapasite)
            throw new InvalidOperationException(
                $"Kişi sayısı ({kisiSayisi}), {OdaNumarasi} numaralı odanın kapasitesini ({Kapasite}) aşamaz.");
    }

    private static void AlanlariDogrula(
        string odaNumarasi,
        int kat,
        int kapasite,
        decimal temelGecelikUcret)
    {
        if (string.IsNullOrWhiteSpace(odaNumarasi))
            throw new ArgumentException("Oda numarası boş bırakılamaz.", nameof(odaNumarasi));

        if (kat < 0 || kat > 50)
            throw new ArgumentException("Kat bilgisi 0 ile 50 arasında olmalıdır.", nameof(kat));

        if (kapasite <= 0 || kapasite > 10)
            throw new ArgumentException("Oda kapasitesi 1 ile 10 arasında olmalıdır.", nameof(kapasite));

        if (temelGecelikUcret <= 0)
            throw new ArgumentException("Temel gecelik ücret sıfırdan büyük olmalıdır.", nameof(temelGecelikUcret));
    }

    public override string ToString() =>
        $"{OdaNumarasi} - {OdaTuruAdi} (Kapasite: {Kapasite}, {TemelGecelikUcret:N2} TL/gece)";
}
