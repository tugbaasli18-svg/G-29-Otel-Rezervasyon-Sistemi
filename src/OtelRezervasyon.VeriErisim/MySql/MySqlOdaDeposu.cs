using MySqlConnector;
using OtelRezervasyon.Varliklar;
using OtelRezervasyon.VeriErisim.Arayuzler;
using OtelRezervasyon.VeriErisim.Yapilandirma;

namespace OtelRezervasyon.VeriErisim.MySql;

/// <summary>
/// Odalar tablosu için parametreli MySQL veri erişim sınıfı.
/// </summary>
public class MySqlOdaDeposu : IOdaDeposu
{
    private readonly MySqlBaglantiFabrikasi _baglantiFabrikasi;

    public MySqlOdaDeposu(MySqlBaglantiFabrikasi baglantiFabrikasi)
    {
        _baglantiFabrikasi = baglantiFabrikasi;
    }

    public List<Oda> TumunuGetir(bool sadeceAktifler = false)
    {
        string sorgu = """
            SELECT oda_no, oda_numarasi, oda_turu, kat, kapasite, temel_gecelik_ucret,
                   jakuzi_var_mi, ek_yatak_sayisi, ek_kisi_ucreti, aktif_mi, aciklama
            FROM odalar
            """;

        if (sadeceAktifler)
            sorgu += " WHERE aktif_mi = 1";

        sorgu += " ORDER BY oda_numarasi ASC;";

        var odalar = new List<Oda>();
        using var baglanti = _baglantiFabrikasi.BaglantiOlustur();
        baglanti.Open();

        using var komut = new MySqlCommand(sorgu, baglanti);
        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            odalar.Add(SatirdanOdaOlustur(okuyucu));
        }

        return odalar;
    }

    public Oda? NoIleGetir(int odaNo)
    {
        const string sorgu = """
            SELECT oda_no, oda_numarasi, oda_turu, kat, kapasite, temel_gecelik_ucret,
                   jakuzi_var_mi, ek_yatak_sayisi, ek_kisi_ucreti, aktif_mi, aciklama
            FROM odalar
            WHERE oda_no = @OdaNo;
            """;

        using var baglanti = _baglantiFabrikasi.BaglantiOlustur();
        baglanti.Open();

        using var komut = new MySqlCommand(sorgu, baglanti);
        komut.Parameters.AddWithValue("@OdaNo", odaNo);

        using var okuyucu = komut.ExecuteReader();
        return okuyucu.Read() ? SatirdanOdaOlustur(okuyucu) : null;
    }

    public Oda? OdaNumarasiIleGetir(string odaNumarasi)
    {
        const string sorgu = """
            SELECT oda_no, oda_numarasi, oda_turu, kat, kapasite, temel_gecelik_ucret,
                   jakuzi_var_mi, ek_yatak_sayisi, ek_kisi_ucreti, aktif_mi, aciklama
            FROM odalar
            WHERE oda_numarasi = @OdaNumarasi;
            """;

        using var baglanti = _baglantiFabrikasi.BaglantiOlustur();
        baglanti.Open();

        using var komut = new MySqlCommand(sorgu, baglanti);
        komut.Parameters.AddWithValue("@OdaNumarasi", odaNumarasi.Trim().ToUpperInvariant());

        using var okuyucu = komut.ExecuteReader();
        return okuyucu.Read() ? SatirdanOdaOlustur(okuyucu) : null;
    }

    public List<Oda> Ara(string? aramaMetni, OdaTuru? odaTuru, bool sadeceAktifler)
    {
        var kosullar = new List<string>();
        using var baglanti = _baglantiFabrikasi.BaglantiOlustur();
        baglanti.Open();

        using var komut = new MySqlCommand();
        komut.Connection = baglanti;

        if (sadeceAktifler)
            kosullar.Add("aktif_mi = 1");

        if (odaTuru.HasValue)
        {
            kosullar.Add("oda_turu = @OdaTuru");
            komut.Parameters.AddWithValue("@OdaTuru", odaTuru.Value.ToString());
        }

        if (!string.IsNullOrWhiteSpace(aramaMetni))
        {
            kosullar.Add("(oda_numarasi LIKE @Arama OR aciklama LIKE @Arama)");
            komut.Parameters.AddWithValue("@Arama", $"%{aramaMetni.Trim()}%");
        }

        string whereBolumu = kosullar.Count > 0 ? " WHERE " + string.Join(" AND ", kosullar) : string.Empty;
        komut.CommandText = $"""
            SELECT oda_no, oda_numarasi, oda_turu, kat, kapasite, temel_gecelik_ucret,
                   jakuzi_var_mi, ek_yatak_sayisi, ek_kisi_ucreti, aktif_mi, aciklama
            FROM odalar
            {whereBolumu}
            ORDER BY oda_numarasi ASC;
            """;

        var sonuclar = new List<Oda>();
        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            sonuclar.Add(SatirdanOdaOlustur(okuyucu));
        }

        return sonuclar;
    }

    public int Ekle(Oda oda)
    {
        const string sorgu = """
            INSERT INTO odalar
                (oda_numarasi, oda_turu, kat, kapasite, temel_gecelik_ucret,
                 jakuzi_var_mi, ek_yatak_sayisi, ek_kisi_ucreti, aktif_mi, aciklama)
            VALUES
                (@OdaNumarasi, @OdaTuru, @Kat, @Kapasite, @TemelGecelikUcret,
                 @JakuziVarMi, @EkYatakSayisi, @EkKisiUcreti, @AktifMi, @Aciklama);
            SELECT LAST_INSERT_ID();
            """;

        using var baglanti = _baglantiFabrikasi.BaglantiOlustur();
        baglanti.Open();

        using var komut = new MySqlCommand(sorgu, baglanti);
        OdaParametreleriniEkle(komut, oda);

        int yeniNo = Convert.ToInt32(komut.ExecuteScalar());
        oda.KimlikAta(yeniNo);
        return yeniNo;
    }

    public void Guncelle(Oda oda)
    {
        const string sorgu = """
            UPDATE odalar
            SET oda_numarasi = @OdaNumarasi,
                oda_turu = @OdaTuru,
                kat = @Kat,
                kapasite = @Kapasite,
                temel_gecelik_ucret = @TemelGecelikUcret,
                jakuzi_var_mi = @JakuziVarMi,
                ek_yatak_sayisi = @EkYatakSayisi,
                ek_kisi_ucreti = @EkKisiUcreti,
                aktif_mi = @AktifMi,
                aciklama = @Aciklama
            WHERE oda_no = @OdaNo;
            """;

        using var baglanti = _baglantiFabrikasi.BaglantiOlustur();
        baglanti.Open();

        using var komut = new MySqlCommand(sorgu, baglanti);
        komut.Parameters.AddWithValue("@OdaNo", oda.OdaNo);
        OdaParametreleriniEkle(komut, oda);
        komut.ExecuteNonQuery();
    }

    public void DurumGuncelle(int odaNo, bool aktifMi)
    {
        const string sorgu = "UPDATE odalar SET aktif_mi = @AktifMi WHERE oda_no = @OdaNo;";

        using var baglanti = _baglantiFabrikasi.BaglantiOlustur();
        baglanti.Open();

        using var komut = new MySqlCommand(sorgu, baglanti);
        komut.Parameters.AddWithValue("@OdaNo", odaNo);
        komut.Parameters.AddWithValue("@AktifMi", aktifMi ? 1 : 0);
        komut.ExecuteNonQuery();
    }

    private static void OdaParametreleriniEkle(MySqlCommand komut, Oda oda)
    {
        komut.Parameters.AddWithValue("@OdaNumarasi", oda.OdaNumarasi);
        komut.Parameters.AddWithValue("@OdaTuru", oda.OdaTuru.ToString());
        komut.Parameters.AddWithValue("@Kat", oda.Kat);
        komut.Parameters.AddWithValue("@Kapasite", oda.Kapasite);
        komut.Parameters.AddWithValue("@TemelGecelikUcret", oda.TemelGecelikUcret);
        komut.Parameters.AddWithValue("@AktifMi", oda.AktifMi ? 1 : 0);
        komut.Parameters.AddWithValue("@Aciklama", oda.Aciklama);

        if (oda is SuitOda suitOda)
        {
            komut.Parameters.AddWithValue("@JakuziVarMi", suitOda.JakuziVarMi ? 1 : 0);
            komut.Parameters.AddWithValue("@EkYatakSayisi", DBNull.Value);
            komut.Parameters.AddWithValue("@EkKisiUcreti", DBNull.Value);
        }
        else if (oda is AileOdasi aileOdasi)
        {
            komut.Parameters.AddWithValue("@JakuziVarMi", DBNull.Value);
            komut.Parameters.AddWithValue("@EkYatakSayisi", aileOdasi.EkYatakSayisi);
            komut.Parameters.AddWithValue("@EkKisiUcreti", aileOdasi.EkKisiUcreti);
        }
        else
        {
            komut.Parameters.AddWithValue("@JakuziVarMi", DBNull.Value);
            komut.Parameters.AddWithValue("@EkYatakSayisi", DBNull.Value);
            komut.Parameters.AddWithValue("@EkKisiUcreti", DBNull.Value);
        }
    }

    internal static Oda SatirdanOdaOlustur(MySqlDataReader okuyucu, string onek = "")
    {
        int odaNo = okuyucu.GetInt32($"{onek}oda_no");
        string odaNumarasi = okuyucu.GetString($"{onek}oda_numarasi");
        string odaTuruMetni = okuyucu.GetString($"{onek}oda_turu");
        int kat = okuyucu.GetInt32($"{onek}kat");
        int kapasite = okuyucu.GetInt32($"{onek}kapasite");
        decimal temelUcret = okuyucu.GetDecimal($"{onek}temel_gecelik_ucret");
        bool aktifMi = okuyucu.GetBoolean($"{onek}aktif_mi");

        int aciklamaSirasi = okuyucu.GetOrdinal($"{onek}aciklama");
        string aciklama = okuyucu.IsDBNull(aciklamaSirasi) ? string.Empty : okuyucu.GetString(aciklamaSirasi);

        OdaTuru odaTuru = Enum.Parse<OdaTuru>(odaTuruMetni, ignoreCase: true);

        return odaTuru switch
        {
            OdaTuru.Suit => new SuitOda(
                odaNo,
                odaNumarasi,
                kat,
                kapasite,
                temelUcret,
                jakuziVarMi: !okuyucu.IsDBNull(okuyucu.GetOrdinal($"{onek}jakuzi_var_mi"))
                    && okuyucu.GetBoolean($"{onek}jakuzi_var_mi"),
                aktifMi: aktifMi,
                aciklama: aciklama),

            OdaTuru.Aile => new AileOdasi(
                odaNo,
                odaNumarasi,
                kat,
                kapasite,
                temelUcret,
                ekYatakSayisi: okuyucu.IsDBNull(okuyucu.GetOrdinal($"{onek}ek_yatak_sayisi"))
                    ? 1
                    : okuyucu.GetInt32($"{onek}ek_yatak_sayisi"),
                ekKisiUcreti: okuyucu.IsDBNull(okuyucu.GetOrdinal($"{onek}ek_kisi_ucreti"))
                    ? 400m
                    : okuyucu.GetDecimal($"{onek}ek_kisi_ucreti"),
                aktifMi: aktifMi,
                aciklama: aciklama),

            _ => new StandartOda(
                odaNo,
                odaNumarasi,
                kat,
                kapasite,
                temelUcret,
                aktifMi: aktifMi,
                aciklama: aciklama)
        };
    }
}
