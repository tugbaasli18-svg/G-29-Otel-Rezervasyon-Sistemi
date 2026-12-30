using OtelRezervasyon.Arayuz.Kontroller;
using OtelRezervasyon.IsMantigi;

namespace OtelRezervasyon.Arayuz;

/// <summary>
/// Otel Rezervasyon Sistemi ana penceresi.
/// Üst özet kartları ve modül sekmelerini barındırır.
/// </summary>
public class AnaForm : Form
{
    private readonly RezervasyonServisi _rezervasyonServisi;
    private readonly RezervasyonlarKontrol _rezervasyonlarKontrol;
    private readonly OdalarKontrol _odalarKontrol;
    private readonly MisafirlerKontrol _misafirlerKontrol;

    private readonly Label _lblAktifOdaDeger;
    private readonly Label _lblAktifMisafirDeger;
    private readonly Label _lblBekleyenDeger;
    private readonly Label _lblOnayliDeger;
    private readonly Label _lblKonaklayanDeger;
    private readonly Label _lblToplamGelirDeger;

    public AnaForm(
        OdaServisi odaServisi,
        MisafirServisi misafirServisi,
        RezervasyonServisi rezervasyonServisi,
        string veriKaynagiAciklamasi)
    {
        _rezervasyonServisi = rezervasyonServisi;

        Text = "Otel Rezervasyon Sistemi";
        Size = new Size(1280, 780);
        MinimumSize = new Size(1060, 660);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5f);

        // --- ÜST BAŞLIK ÇUBUĞU ---
        var baslikPaneli = new Panel
        {
            Dock = DockStyle.Top,
            Height = 56,
            BackColor = Color.FromArgb(24, 52, 92),
            Padding = new Padding(16, 10, 16, 10)
        };

        var lblBaslik = new Label
        {
            Text = "Otel Rezervasyon ve Konaklama Yönetim Sistemi",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
            AutoSize = true,
            Dock = DockStyle.Left,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var lblVeriKaynagi = new Label
        {
            Text = $"Veri Kaynağı: {veriKaynagiAciklamasi}",
            ForeColor = Color.FromArgb(196, 220, 255),
            Font = new Font("Segoe UI", 9.5f),
            AutoSize = true,
            Dock = DockStyle.Right,
            TextAlign = ContentAlignment.MiddleRight
        };

        baslikPaneli.Controls.Add(lblVeriKaynagi);
        baslikPaneli.Controls.Add(lblBaslik);

        // --- ÖZET İSTATİSTİK KARTLARI ---
        var ozetTablo = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 84,
            ColumnCount = 6,
            Padding = new Padding(12, 8, 12, 8),
            BackColor = Color.FromArgb(245, 247, 250)
        };

        for (int i = 0; i < 6; i++)
            ozetTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 6f));

        _lblAktifOdaDeger = KartEkle(ozetTablo, 0, "Aktif Odalar", Color.FromArgb(41, 128, 185));
        _lblAktifMisafirDeger = KartEkle(ozetTablo, 1, "Aktif Misafirler", Color.FromArgb(22, 160, 133));
        _lblBekleyenDeger = KartEkle(ozetTablo, 2, "Bekleyen", Color.FromArgb(230, 126, 34));
        _lblOnayliDeger = KartEkle(ozetTablo, 3, "Onaylandı", Color.FromArgb(52, 152, 219));
        _lblKonaklayanDeger = KartEkle(ozetTablo, 4, "Konaklayan", Color.FromArgb(39, 174, 96));
        _lblToplamGelirDeger = KartEkle(ozetTablo, 5, "Toplam Tutar", Color.FromArgb(142, 68, 173));

        // --- SEKMELER ---
        _rezervasyonlarKontrol = new RezervasyonlarKontrol(
            rezervasyonServisi,
            odaServisi,
            misafirServisi,
            OzetVeListeleriGuncelle);

        _odalarKontrol = new OdalarKontrol(odaServisi, OzetVeListeleriGuncelle);
        _misafirlerKontrol = new MisafirlerKontrol(misafirServisi, OzetVeListeleriGuncelle);

        var sekmeler = new TabControl
        {
            Dock = DockStyle.Fill,
            Padding = new Point(14, 6),
            Font = new Font("Segoe UI", 10f)
        };

        var sekmeRezervasyon = new TabPage("Rezervasyon Yönetimi");
        sekmeRezervasyon.Controls.Add(_rezervasyonlarKontrol);

        var sekmeOdalar = new TabPage("Oda Yönetimi");
        sekmeOdalar.Controls.Add(_odalarKontrol);

        var sekmeMisafirler = new TabPage("Misafir Yönetimi");
        sekmeMisafirler.Controls.Add(_misafirlerKontrol);

        sekmeler.TabPages.AddRange([sekmeRezervasyon, sekmeOdalar, sekmeMisafirler]);

        Controls.Add(sekmeler);
        Controls.Add(ozetTablo);
        Controls.Add(baslikPaneli);

        OzetKartlariniGuncelle();
    }

    private void OzetVeListeleriGuncelle()
    {
        _rezervasyonlarKontrol.TumVerileriYenile();
        _odalarKontrol.ListeyiYenile();
        _misafirlerKontrol.ListeyiYenile();
        OzetKartlariniGuncelle();
    }

    private void OzetKartlariniGuncelle()
    {
        var ozet = _rezervasyonServisi.OzetIstatistikGetir();
        _lblAktifOdaDeger.Text = ozet.ToplamAktifOdaSayisi.ToString();
        _lblAktifMisafirDeger.Text = ozet.ToplamAktifMisafirSayisi.ToString();
        _lblBekleyenDeger.Text = ozet.BekleyenRezervasyonSayisi.ToString();
        _lblOnayliDeger.Text = ozet.OnayliRezervasyonSayisi.ToString();
        _lblKonaklayanDeger.Text = ozet.KonaklayanRezervasyonSayisi.ToString();
        _lblToplamGelirDeger.Text = $"{ozet.AktifVeTamamlananToplamGelir:N0} TL";
    }

    private static Label KartEkle(TableLayoutPanel tablo, int sutun, string baslik, Color seritRengi)
    {
        var kart = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(4),
            Padding = new Padding(10, 6, 10, 6)
        };

        var ustSerit = new Panel
        {
            Dock = DockStyle.Top,
            Height = 4,
            BackColor = seritRengi
        };

        var lblBaslik = new Label
        {
            Text = baslik,
            Dock = DockStyle.Top,
            ForeColor = Color.FromArgb(100, 110, 125),
            Font = new Font("Segoe UI", 8.5f),
            AutoSize = true,
            Padding = new Padding(0, 4, 0, 0)
        };

        var lblDeger = new Label
        {
            Text = "0",
            Dock = DockStyle.Bottom,
            ForeColor = Color.FromArgb(30, 40, 55),
            Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
            AutoSize = true
        };

        kart.Controls.Add(lblDeger);
        kart.Controls.Add(lblBaslik);
        kart.Controls.Add(ustSerit);
        tablo.Controls.Add(kart, sutun, 0);
        return lblDeger;
    }
}
