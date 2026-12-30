using MySqlConnector;
using OtelRezervasyon.Varliklar;
using OtelRezervasyon.VeriErisim.Arayuzler;
using OtelRezervasyon.VeriErisim.Yapilandirma;

namespace OtelRezervasyon.VeriErisim.MySql;

/// <summary>
/// Rezervasyonlar tablosu için parametreli MySQL veri erişim sınıfı.
/// </summary>
public class MySqlRezervasyonDeposu : IRezervasyonDeposu
{
    private const string TemelSecimSorgusu = """
        SELECT r.rezervasyon_no, r.oda_no, r.misafir_no, r.giris_tarihi, r.cikis_tarihi,
               r.kisi_sayisi, r.hesaplanan_tutar, r.durum, r.notlar, r.olusturma_tarihi,
               r.gercek_giris_tarihi, r.gercek_cikis_tarihi, r.iptal_nedeni,
               o.oda_no AS o_oda_no, o.oda_numarasi AS o_oda_numarasi, o.oda_turu AS o_oda_turu,
               o.kat AS o_kat, o.kapasite AS o_kapasite, o.temel_gecelik_ucret AS o_temel_gecelik_ucret,
               o.jakuzi_var_mi AS o_jakuzi_var_mi, o.ek_yatak_sayisi AS o_ek_yatak_sayisi,
               o.ek_kisi_ucreti AS o_ek_kisi_ucreti, o.aktif_mi AS o_aktif_mi, o.aciklama AS o_aciklama,
               m.misafir_no AS m_misafir_no, m.ad AS m_ad, m.soyad AS m_soyad, m.kimlik_no AS m_kimlik_no,
               m.telefon AS m_telefon, m.eposta AS m_eposta, m.aktif_mi AS m_aktif_mi, m.kayit_tarihi AS m_kayit_tarihi
        FROM rezervasyonlar r
        INNER JOIN odalar o ON o.oda_no = r.oda_no
        INNER JOIN misafirler m ON m.misafir_no = r.misafir_no
        """;

    private readonly MySqlBaglantiFabrikasi _baglantiFabrikasi;

    public MySqlRezervasyonDeposu(MySqlBaglantiFabrikasi baglantiFabrikasi)
    {
        _baglantiFabrikasi = baglantiFabrikasi;
    }

    public List<Rezervasyon> TumunuGetir()
    {
        string sorgu = $"{TemelSecimSorgusu} ORDER BY r.giris_tarihi DESC, r.rezervasyon_no DESC;";

        var rezervasyonlar = new List<Rezervasyon>();
        using var baglanti = _baglantiFabrikasi.BaglantiOlustur();
        baglanti.Open();

        using var komut = new MySqlCommand(sorgu, baglanti);
        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            rezervasyonlar.Add(SatirdanRezervasyonOlustur(okuyucu));
        }

        return rezervasyonlar;
    }

    public Rezervasyon? NoIleGetir(int rezervasyonNo)
    {
        string sorgu = $"{TemelSecimSorgusu} WHERE r.rezervasyon_no = @RezervasyonNo;";

        using var baglanti = _baglantiFabrikasi.BaglantiOlustur();
        baglanti.Open();

        using var komut = new MySqlCommand(sorgu, baglanti);
        komut.Parameters.AddWithValue("@RezervasyonNo", rezervasyonNo);

        using var okuyucu = komut.ExecuteReader();
        return okuyucu.Read() ? SatirdanRezervasyonOlustur(okuyucu) : null;
    }

    public List<Rezervasyon> Filtrele(
        string? aramaMetni,
        RezervasyonDurumu? durum,
        DateTime? baslangicTarihi,
        DateTime? bitisTarihi)
    {
        var kosullar = new List<string>();
        using var baglanti = _baglantiFabrikasi.BaglantiOlustur();
        baglanti.Open();

        using var komut = new MySqlCommand();
        komut.Connection = baglanti;

        if (!string.IsNullOrWhiteSpace(aramaMetni))
        {
            kosullar.Add("(o.oda_numarasi LIKE @Arama OR m.ad LIKE @Arama OR m.soyad LIKE @Arama OR m.kimlik_no LIKE @Arama)");
            komut.Parameters.AddWithValue("@Arama", $"%{aramaMetni.Trim()}%");
        }

        if (durum.HasValue)
        {
            kosullar.Add("r.durum = @Durum");
            komut.Parameters.AddWithValue("@Durum", durum.Value.ToString());
        }

        if (baslangicTarihi.HasValue)
        {
            kosullar.Add("r.cikis_tarihi >= @BaslangicTarihi");
            komut.Parameters.AddWithValue("@BaslangicTarihi", baslangicTarihi.Value.Date);
        }

        if (bitisTarihi.HasValue)
        {
            kosullar.Add("r.giris_tarihi <= @BitisTarihi");
            komut.Parameters.AddWithValue("@BitisTarihi", bitisTarihi.Value.Date);
        }

        string whereBolumu = kosullar.Count > 0 ? " WHERE " + string.Join(" AND ", kosullar) : string.Empty;
        komut.CommandText = $"{TemelSecimSorgusu}{whereBolumu} ORDER BY r.giris_tarihi DESC, r.rezervasyon_no DESC;";

        var sonuclar = new List<Rezervasyon>();
        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            sonuclar.Add(SatirdanRezervasyonOlustur(okuyucu));
        }

        return sonuclar;
    }

    public bool CakisanAktifRezervasyonVarMi(
        int odaNo,
        DateTime girisTarihi,
        DateTime cikisTarihi,
        int? haricRezervasyonNo = null)
    {
        string sorgu = """
            SELECT COUNT(*)
            FROM rezervasyonlar
            WHERE oda_no = @OdaNo
              AND durum IN ('Beklemede', 'Onaylandi', 'GirisYapildi')
              AND giris_tarihi < @CikisTarihi
              AND cikis_tarihi > @GirisTarihi
            """;

        if (haricRezervasyonNo.HasValue)
            sorgu += " AND rezervasyon_no <> @HaricRezervasyonNo";

        sorgu += ";";

        using var baglanti = _baglantiFabrikasi.BaglantiOlustur();
        baglanti.Open();

        using var komut = new MySqlCommand(sorgu, baglanti);
        komut.Parameters.AddWithValue("@OdaNo", odaNo);
        komut.Parameters.AddWithValue("@GirisTarihi", girisTarihi.Date);
        komut.Parameters.AddWithValue("@CikisTarihi", cikisTarihi.Date);
        if (haricRezervasyonNo.HasValue)
            komut.Parameters.AddWithValue("@HaricRezervasyonNo", haricRezervasyonNo.Value);

        return Convert.ToInt32(komut.ExecuteScalar()) > 0;
    }

    public bool OdaninAktifRezervasyonuVarMi(int odaNo)
    {
        const string sorgu = """
            SELECT COUNT(*)
            FROM rezervasyonlar
            WHERE oda_no = @OdaNo
              AND durum IN ('Beklemede', 'Onaylandi', 'GirisYapildi');
            """;

        using var baglanti = _baglantiFabrikasi.BaglantiOlustur();
        baglanti.Open();

        using var komut = new MySqlCommand(sorgu, baglanti);
        komut.Parameters.AddWithValue("@OdaNo", odaNo);
        return Convert.ToInt32(komut.ExecuteScalar()) > 0;
    }

    public bool MisafirinAktifRezervasyonuVarMi(int misafirNo)
    {
        const string sorgu = """
            SELECT COUNT(*)
            FROM rezervasyonlar
            WHERE misafir_no = @MisafirNo
              AND durum IN ('Beklemede', 'Onaylandi', 'GirisYapildi');
            """;

        using var baglanti = _baglantiFabrikasi.BaglantiOlustur();
        baglanti.Open();

        using var komut = new MySqlCommand(sorgu, baglanti);
        komut.Parameters.AddWithValue("@MisafirNo", misafirNo);
        return Convert.ToInt32(komut.ExecuteScalar()) > 0;
    }

    public int Ekle(Rezervasyon rezervasyon)
    {
        const string sorgu = """
            INSERT INTO rezervasyonlar
                (oda_no, misafir_no, giris_tarihi, cikis_tarihi, kisi_sayisi,
                 hesaplanan_tutar, durum, notlar, olusturma_tarihi,
                 gercek_giris_tarihi, gercek_cikis_tarihi, iptal_nedeni)
            VALUES
                (@OdaNo, @MisafirNo, @GirisTarihi, @CikisTarihi, @KisiSayisi,
                 @HesaplananTutar, @Durum, @Notlar, @OlusturmaTarihi,
                 @GercekGirisTarihi, @GercekCikisTarihi, @IptalNedeni);
            SELECT LAST_INSERT_ID();
            """;

        using var baglanti = _baglantiFabrikasi.BaglantiOlustur();
        baglanti.Open();

        using var komut = new MySqlCommand(sorgu, baglanti);
        RezervasyonParametreleriniEkle(komut, rezervasyon);

        int yeniNo = Convert.ToInt32(komut.ExecuteScalar());
        rezervasyon.KimlikAta(yeniNo);
        return yeniNo;
    }

    public void Guncelle(Rezervasyon rezervasyon)
    {
        const string sorgu = """
            UPDATE rezervasyonlar
            SET oda_no = @OdaNo,
                misafir_no = @MisafirNo,
                giris_tarihi = @GirisTarihi,
                cikis_tarihi = @CikisTarihi,
                kisi_sayisi = @KisiSayisi,
                hesaplanan_tutar = @HesaplananTutar,
                durum = @Durum,
                notlar = @Notlar,
                gercek_giris_tarihi = @GercekGirisTarihi,
                gercek_cikis_tarihi = @GercekCikisTarihi,
                iptal_nedeni = @IptalNedeni
            WHERE rezervasyon_no = @RezervasyonNo;
            """;

        using var baglanti = _baglantiFabrikasi.BaglantiOlustur();
        baglanti.Open();

        using var komut = new MySqlCommand(sorgu, baglanti);
        komut.Parameters.AddWithValue("@RezervasyonNo", rezervasyon.RezervasyonNo);
        RezervasyonParametreleriniEkle(komut, rezervasyon);
        komut.ExecuteNonQuery();
    }

    private static void RezervasyonParametreleriniEkle(MySqlCommand komut, Rezervasyon rezervasyon)
    {
        komut.Parameters.AddWithValue("@OdaNo", rezervasyon.OdaNo);
        komut.Parameters.AddWithValue("@MisafirNo", rezervasyon.MisafirNo);
        komut.Parameters.AddWithValue("@GirisTarihi", rezervasyon.GirisTarihi.Date);
        komut.Parameters.AddWithValue("@CikisTarihi", rezervasyon.CikisTarihi.Date);
        komut.Parameters.AddWithValue("@KisiSayisi", rezervasyon.KisiSayisi);
        komut.Parameters.AddWithValue("@HesaplananTutar", rezervasyon.HesaplananTutar);
        komut.Parameters.AddWithValue("@Durum", rezervasyon.Durum.ToString());
        komut.Parameters.AddWithValue("@Notlar", rezervasyon.Notlar);
        komut.Parameters.AddWithValue("@OlusturmaTarihi", rezervasyon.OlusturmaTarihi);
        komut.Parameters.AddWithValue("@GercekGirisTarihi", (object?)rezervasyon.GercekGirisTarihi ?? DBNull.Value);
        komut.Parameters.AddWithValue("@GercekCikisTarihi", (object?)rezervasyon.GercekCikisTarihi ?? DBNull.Value);
        komut.Parameters.AddWithValue("@IptalNedeni", (object?)rezervasyon.IptalNedeni ?? DBNull.Value);
    }

    private static Rezervasyon SatirdanRezervasyonOlustur(MySqlDataReader okuyucu)
    {
        int notlarSirasi = okuyucu.GetOrdinal("notlar");
        int gercekGirisSirasi = okuyucu.GetOrdinal("gercek_giris_tarihi");
        int gercekCikisSirasi = okuyucu.GetOrdinal("gercek_cikis_tarihi");
        int iptalNedeniSirasi = okuyucu.GetOrdinal("iptal_nedeni");

        var rezervasyon = new Rezervasyon(
            rezervasyonNo: okuyucu.GetInt32("rezervasyon_no"),
            odaNo: okuyucu.GetInt32("oda_no"),
            misafirNo: okuyucu.GetInt32("misafir_no"),
            girisTarihi: okuyucu.GetDateTime("giris_tarihi"),
            cikisTarihi: okuyucu.GetDateTime("cikis_tarihi"),
            kisiSayisi: okuyucu.GetInt32("kisi_sayisi"),
            hesaplananTutar: okuyucu.GetDecimal("hesaplanan_tutar"),
            durum: Enum.Parse<RezervasyonDurumu>(okuyucu.GetString("durum"), ignoreCase: true),
            notlar: okuyucu.IsDBNull(notlarSirasi) ? string.Empty : okuyucu.GetString(notlarSirasi),
            olusturmaTarihi: okuyucu.GetDateTime("olusturma_tarihi"),
            gercekGirisTarihi: okuyucu.IsDBNull(gercekGirisSirasi) ? null : okuyucu.GetDateTime(gercekGirisSirasi),
            gercekCikisTarihi: okuyucu.IsDBNull(gercekCikisSirasi) ? null : okuyucu.GetDateTime(gercekCikisSirasi),
            iptalNedeni: okuyucu.IsDBNull(iptalNedeniSirasi) ? null : okuyucu.GetString(iptalNedeniSirasi));

        Oda oda = MySqlOdaDeposu.SatirdanOdaOlustur(okuyucu, "o_");
        Misafir misafir = MySqlMisafirDeposu.SatirdanMisafirOlustur(okuyucu, "m_");
        rezervasyon.IliskileriBagla(oda, misafir);
        return rezervasyon;
    }
}
