namespace OtelRezervasyon.Varliklar;

/// <summary>
/// Otelde konaklayacak misafir bilgisini temsil eder.
/// </summary>
public class Misafir
{
    public int MisafirNo { get; private set; }
    public string Ad { get; private set; }
    public string Soyad { get; private set; }
    public string KimlikNo { get; private set; }
    public string Telefon { get; private set; }
    public string Eposta { get; private set; }
    public bool AktifMi { get; private set; }
    public DateTime KayitTarihi { get; private set; }

    public string AdSoyad => $"{Ad} {Soyad}";

    public Misafir(
        int misafirNo,
        string ad,
        string soyad,
        string kimlikNo,
        string telefon,
        string eposta = "",
        bool aktifMi = true,
        DateTime? kayitTarihi = null)
    {
        AlanlariDogrula(ad, soyad, kimlikNo, telefon, eposta);

        MisafirNo = misafirNo;
        Ad = ad.Trim();
        Soyad = soyad.Trim();
        KimlikNo = kimlikNo.Trim().ToUpperInvariant();
        Telefon = telefon.Trim();
        Eposta = (eposta ?? string.Empty).Trim();
        AktifMi = aktifMi;
        KayitTarihi = kayitTarihi ?? DateTime.Now;
    }

    public void KimlikAta(int misafirNo)
    {
        if (misafirNo <= 0)
            throw new ArgumentException("Misafir kimliği sıfırdan büyük olmalıdır.", nameof(misafirNo));

        MisafirNo = misafirNo;
    }

    public void BilgileriGuncelle(
        string ad,
        string soyad,
        string kimlikNo,
        string telefon,
        string eposta)
    {
        AlanlariDogrula(ad, soyad, kimlikNo, telefon, eposta);

        Ad = ad.Trim();
        Soyad = soyad.Trim();
        KimlikNo = kimlikNo.Trim().ToUpperInvariant();
        Telefon = telefon.Trim();
        Eposta = (eposta ?? string.Empty).Trim();
    }

    public void PasifeAl() => AktifMi = false;

    public void AktifeAl() => AktifMi = true;

    private static void AlanlariDogrula(
        string ad,
        string soyad,
        string kimlikNo,
        string telefon,
        string eposta)
    {
        if (string.IsNullOrWhiteSpace(ad))
            throw new ArgumentException("Misafir adı boş bırakılamaz.", nameof(ad));

        if (string.IsNullOrWhiteSpace(soyad))
            throw new ArgumentException("Misafir soyadı boş bırakılamaz.", nameof(soyad));

        if (string.IsNullOrWhiteSpace(kimlikNo) || kimlikNo.Trim().Length < 5)
            throw new ArgumentException("Kimlik/Pasaport numarası en az 5 karakter olmalıdır.", nameof(kimlikNo));

        if (string.IsNullOrWhiteSpace(telefon) || telefon.Trim().Length < 7)
            throw new ArgumentException("Geçerli bir telefon numarası girilmelidir.", nameof(telefon));

        if (!string.IsNullOrWhiteSpace(eposta) && !eposta.Contains('@'))
            throw new ArgumentException("E-posta adresi geçerli formatta olmalıdır.", nameof(eposta));
    }

    public override string ToString() => $"{AdSoyad} ({KimlikNo})";
}
