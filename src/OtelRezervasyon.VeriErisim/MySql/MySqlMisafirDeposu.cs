using MySqlConnector;
using OtelRezervasyon.Varliklar;
using OtelRezervasyon.VeriErisim.Arayuzler;
using OtelRezervasyon.VeriErisim.Yapilandirma;

namespace OtelRezervasyon.VeriErisim.MySql;

/// <summary>
/// Misafirler tablosu için parametreli MySQL veri erişim sınıfı.
/// </summary>
public class MySqlMisafirDeposu : IMisafirDeposu
{
    private readonly MySqlBaglantiFabrikasi _baglantiFabrikasi;

    public MySqlMisafirDeposu(MySqlBaglantiFabrikasi baglantiFabrikasi)
    {
        _baglantiFabrikasi = baglantiFabrikasi;
    }

    public List<Misafir> TumunuGetir(bool sadeceAktifler = false)
    {
        string sorgu = """
            SELECT misafir_no, ad, soyad, kimlik_no, telefon, eposta, aktif_mi, kayit_tarihi
            FROM misafirler
            """;

        if (sadeceAktifler)
            sorgu += " WHERE aktif_mi = 1";

        sorgu += " ORDER BY ad ASC, soyad ASC;";

        var misafirler = new List<Misafir>();
        using var baglanti = _baglantiFabrikasi.BaglantiOlustur();
        baglanti.Open();

        using var komut = new MySqlCommand(sorgu, baglanti);
        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            misafirler.Add(SatirdanMisafirOlustur(okuyucu));
        }

        return misafirler;
    }

    public Misafir? NoIleGetir(int misafirNo)
    {
        const string sorgu = """
            SELECT misafir_no, ad, soyad, kimlik_no, telefon, eposta, aktif_mi, kayit_tarihi
            FROM misafirler
            WHERE misafir_no = @MisafirNo;
            """;

        using var baglanti = _baglantiFabrikasi.BaglantiOlustur();
        baglanti.Open();

        using var komut = new MySqlCommand(sorgu, baglanti);
        komut.Parameters.AddWithValue("@MisafirNo", misafirNo);

        using var okuyucu = komut.ExecuteReader();
        return okuyucu.Read() ? SatirdanMisafirOlustur(okuyucu) : null;
    }

    public Misafir? KimlikNoIleGetir(string kimlikNo)
    {
        const string sorgu = """
            SELECT misafir_no, ad, soyad, kimlik_no, telefon, eposta, aktif_mi, kayit_tarihi
            FROM misafirler
            WHERE kimlik_no = @KimlikNo;
            """;

        using var baglanti = _baglantiFabrikasi.BaglantiOlustur();
        baglanti.Open();

        using var komut = new MySqlCommand(sorgu, baglanti);
        komut.Parameters.AddWithValue("@KimlikNo", kimlikNo.Trim().ToUpperInvariant());

        using var okuyucu = komut.ExecuteReader();
        return okuyucu.Read() ? SatirdanMisafirOlustur(okuyucu) : null;
    }

    public List<Misafir> Ara(string? aramaMetni, bool sadeceAktifler)
    {
        var kosullar = new List<string>();
        using var baglanti = _baglantiFabrikasi.BaglantiOlustur();
        baglanti.Open();

        using var komut = new MySqlCommand();
        komut.Connection = baglanti;

        if (sadeceAktifler)
            kosullar.Add("aktif_mi = 1");

        if (!string.IsNullOrWhiteSpace(aramaMetni))
        {
            kosullar.Add("(ad LIKE @Arama OR soyad LIKE @Arama OR kimlik_no LIKE @Arama OR telefon LIKE @Arama)");
            komut.Parameters.AddWithValue("@Arama", $"%{aramaMetni.Trim()}%");
        }

        string whereBolumu = kosullar.Count > 0 ? " WHERE " + string.Join(" AND ", kosullar) : string.Empty;
        komut.CommandText = $"""
            SELECT misafir_no, ad, soyad, kimlik_no, telefon, eposta, aktif_mi, kayit_tarihi
            FROM misafirler
            {whereBolumu}
            ORDER BY ad ASC, soyad ASC;
            """;

        var sonuclar = new List<Misafir>();
        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            sonuclar.Add(SatirdanMisafirOlustur(okuyucu));
        }

        return sonuclar;
    }

    public int Ekle(Misafir misafir)
    {
        const string sorgu = """
            INSERT INTO misafirler (ad, soyad, kimlik_no, telefon, eposta, aktif_mi, kayit_tarihi)
            VALUES (@Ad, @Soyad, @KimlikNo, @Telefon, @Eposta, @AktifMi, @KayitTarihi);
            SELECT LAST_INSERT_ID();
            """;

        using var baglanti = _baglantiFabrikasi.BaglantiOlustur();
        baglanti.Open();

        using var komut = new MySqlCommand(sorgu, baglanti);
        komut.Parameters.AddWithValue("@Ad", misafir.Ad);
        komut.Parameters.AddWithValue("@Soyad", misafir.Soyad);
        komut.Parameters.AddWithValue("@KimlikNo", misafir.KimlikNo);
        komut.Parameters.AddWithValue("@Telefon", misafir.Telefon);
        komut.Parameters.AddWithValue("@Eposta", misafir.Eposta);
        komut.Parameters.AddWithValue("@AktifMi", misafir.AktifMi ? 1 : 0);
        komut.Parameters.AddWithValue("@KayitTarihi", misafir.KayitTarihi);

        int yeniNo = Convert.ToInt32(komut.ExecuteScalar());
        misafir.KimlikAta(yeniNo);
        return yeniNo;
    }

    public void Guncelle(Misafir misafir)
    {
        const string sorgu = """
            UPDATE misafirler
            SET ad = @Ad,
                soyad = @Soyad,
                kimlik_no = @KimlikNo,
                telefon = @Telefon,
                eposta = @Eposta,
                aktif_mi = @AktifMi
            WHERE misafir_no = @MisafirNo;
            """;

        using var baglanti = _baglantiFabrikasi.BaglantiOlustur();
        baglanti.Open();

        using var komut = new MySqlCommand(sorgu, baglanti);
        komut.Parameters.AddWithValue("@MisafirNo", misafir.MisafirNo);
        komut.Parameters.AddWithValue("@Ad", misafir.Ad);
        komut.Parameters.AddWithValue("@Soyad", misafir.Soyad);
        komut.Parameters.AddWithValue("@KimlikNo", misafir.KimlikNo);
        komut.Parameters.AddWithValue("@Telefon", misafir.Telefon);
        komut.Parameters.AddWithValue("@Eposta", misafir.Eposta);
        komut.Parameters.AddWithValue("@AktifMi", misafir.AktifMi ? 1 : 0);
        komut.ExecuteNonQuery();
    }

    public void DurumGuncelle(int misafirNo, bool aktifMi)
    {
        const string sorgu = "UPDATE misafirler SET aktif_mi = @AktifMi WHERE misafir_no = @MisafirNo;";

        using var baglanti = _baglantiFabrikasi.BaglantiOlustur();
        baglanti.Open();

        using var komut = new MySqlCommand(sorgu, baglanti);
        komut.Parameters.AddWithValue("@MisafirNo", misafirNo);
        komut.Parameters.AddWithValue("@AktifMi", aktifMi ? 1 : 0);
        komut.ExecuteNonQuery();
    }

    internal static Misafir SatirdanMisafirOlustur(MySqlDataReader okuyucu, string onek = "")
    {
        int epostaSirasi = okuyucu.GetOrdinal($"{onek}eposta");
        string eposta = okuyucu.IsDBNull(epostaSirasi) ? string.Empty : okuyucu.GetString(epostaSirasi);

        return new Misafir(
            misafirNo: okuyucu.GetInt32($"{onek}misafir_no"),
            ad: okuyucu.GetString($"{onek}ad"),
            soyad: okuyucu.GetString($"{onek}soyad"),
            kimlikNo: okuyucu.GetString($"{onek}kimlik_no"),
            telefon: okuyucu.GetString($"{onek}telefon"),
            eposta: eposta,
            aktifMi: okuyucu.GetBoolean($"{onek}aktif_mi"),
            kayitTarihi: okuyucu.GetDateTime($"{onek}kayit_tarihi"));
    }
}
