using OtelRezervasyon.IsMantigi;
using OtelRezervasyon.Varliklar;

namespace OtelRezervasyon.Arayuz.Kontroller;

/// <summary>
/// Misafir ekleme, güncelleme, pasife/aktife alma ve arama ekranı.
/// </summary>
public class MisafirlerKontrol : UserControl
{
    private readonly MisafirServisi _misafirServisi;
    private readonly Action _veriDegistiOlayi;

    private int? _seciliMisafirNo;
    private bool _listeYukleniyor;

    private readonly TextBox _txtArama;
    private readonly CheckBox _chkSadeceAktifler;
    private readonly DataGridView _dgvMisafirler;

    private readonly TextBox _txtAd;
    private readonly TextBox _txtSoyad;
    private readonly TextBox _txtKimlikNo;
    private readonly TextBox _txtTelefon;
    private readonly TextBox _txtEposta;
    private readonly Button _btnKaydet;
    private readonly Button _btnDurumDegistir;

    public MisafirlerKontrol(MisafirServisi misafirServisi, Action veriDegistiOlayi)
    {
        _misafirServisi = misafirServisi;
        _veriDegistiOlayi = veriDegistiOlayi;

        Dock = DockStyle.Fill;
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5f);

        var anaBolum = new SplitContainer
        {
            Dock = DockStyle.Fill,
            SplitterDistance = 350,
            FixedPanel = FixedPanel.Panel1,
            Padding = new Padding(10)
        };

        // --- SOL PANEL: MİSAFİR FORMU ---
        var solGrup = new GroupBox
        {
            Text = "Misafir Bilgileri",
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            BackColor = Color.White
        };

        var formTablo = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2,
            Padding = new Padding(4)
        };
        formTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        formTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));

        _txtAd = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Örn: Deniz" };
        _txtSoyad = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Örn: Aydın" };
        _txtKimlikNo = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Örn: KRG100005" };
        _txtTelefon = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Örn: 0500 000 05 05" };
        _txtEposta = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "ornek@test.local" };

        int satir = 0;
        SatirEkle(formTablo, satir++, "Ad:", _txtAd);
        SatirEkle(formTablo, satir++, "Soyad:", _txtSoyad);
        SatirEkle(formTablo, satir++, "Kimlik / Pasaport:", _txtKimlikNo);
        SatirEkle(formTablo, satir++, "Telefon:", _txtTelefon);
        SatirEkle(formTablo, satir++, "E-posta:", _txtEposta);

        var butonPaneli = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(4, 12, 4, 4)
        };

        _btnKaydet = StilButonOlustur("Misafir Ekle", Color.FromArgb(39, 117, 202));
        _btnKaydet.Click += (_, _) => MisafirKaydetVeyaGuncelle();

        var btnTemizle = StilButonOlustur("Yeni / Temizle", Color.FromArgb(108, 117, 125));
        btnTemizle.Click += (_, _) => FormuTemizle();

        _btnDurumDegistir = StilButonOlustur("Pasife Al", Color.FromArgb(192, 57, 43));
        _btnDurumDegistir.Enabled = false;
        _btnDurumDegistir.Click += (_, _) => MisafirDurumDegistir();

        butonPaneli.Controls.AddRange([_btnKaydet, btnTemizle, _btnDurumDegistir]);

        solGrup.Controls.Add(butonPaneli);
        solGrup.Controls.Add(formTablo);
        anaBolum.Panel1.Controls.Add(solGrup);

        // --- SAĞ PANEL: ARAMA VE LİSTE ---
        var sagPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8, 0, 0, 0) };

        var filtrePaneli = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 46,
            BackColor = Color.White,
            Padding = new Padding(8, 8, 8, 4)
        };

        _txtArama = new TextBox { Width = 240, PlaceholderText = "Ad, soyad, kimlik no veya telefon ara..." };
        _txtArama.TextChanged += (_, _) => ListeyiYenile();

        _chkSadeceAktifler = new CheckBox { Text = "Sadece Aktifler", AutoSize = true, Padding = new Padding(6, 4, 6, 0) };
        _chkSadeceAktifler.CheckedChanged += (_, _) => ListeyiYenile();

        var btnYenile = StilButonOlustur("Listeyi Yenile", Color.FromArgb(52, 73, 94));
        btnYenile.Height = 28;
        btnYenile.Click += (_, _) => ListeyiYenile();

        filtrePaneli.Controls.AddRange([
            new Label { Text = "Ara:", AutoSize = true, Padding = new Padding(0, 6, 4, 0) },
            _txtArama,
            _chkSadeceAktifler,
            btnYenile
        ]);

        _dgvMisafirler = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            RowHeadersVisible = false
        };
        _dgvMisafirler.CellClick += (_, _) => SeciliMisafiriFormaYukle();

        sagPanel.Controls.Add(_dgvMisafirler);
        sagPanel.Controls.Add(filtrePaneli);
        anaBolum.Panel2.Controls.Add(sagPanel);

        Controls.Add(anaBolum);
        ListeyiYenile();
    }

    public void ListeyiYenile()
    {
        _listeYukleniyor = true;
        try
        {
            var misafirler = _misafirServisi.MisafirAra(_txtArama.Text, _chkSadeceAktifler.Checked);

            _dgvMisafirler.DataSource = misafirler.Select(m => new
            {
                m.MisafirNo,
                AdSoyad = m.AdSoyad,
                KimlikNo = m.KimlikNo,
                m.Telefon,
                m.Eposta,
                KayitTarihi = m.KayitTarihi.ToString("dd.MM.yyyy"),
                Durum = m.AktifMi ? "Aktif" : "Pasif"
            }).ToList();

            if (_dgvMisafirler.Columns["MisafirNo"] is not null)
                _dgvMisafirler.Columns["MisafirNo"]!.Visible = false;

            _dgvMisafirler.ClearSelection();
        }
        finally
        {
            _listeYukleniyor = false;
        }
    }

    private void MisafirKaydetVeyaGuncelle()
    {
        IslemSonucu<Misafir> sonuc = _seciliMisafirNo.HasValue
            ? _misafirServisi.MisafirGuncelle(
                _seciliMisafirNo.Value,
                _txtAd.Text,
                _txtSoyad.Text,
                _txtKimlikNo.Text,
                _txtTelefon.Text,
                _txtEposta.Text)
            : _misafirServisi.MisafirEkle(
                _txtAd.Text,
                _txtSoyad.Text,
                _txtKimlikNo.Text,
                _txtTelefon.Text,
                _txtEposta.Text);

        MessageBox.Show(
            sonuc.Mesaj,
            sonuc.BasariliMi ? "Bilgi" : "Uyarı",
            MessageBoxButtons.OK,
            sonuc.BasariliMi ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (sonuc.BasariliMi)
        {
            FormuTemizle();
            ListeyiYenile();
            _veriDegistiOlayi();
        }
    }

    private void MisafirDurumDegistir()
    {
        if (!_seciliMisafirNo.HasValue) return;

        var misafir = _misafirServisi.MisafirGetir(_seciliMisafirNo.Value);
        if (misafir is null) return;

        var sonuc = misafir.AktifMi
            ? _misafirServisi.MisafirPasifeAl(misafir.MisafirNo)
            : _misafirServisi.MisafirAktifeAl(misafir.MisafirNo);

        MessageBox.Show(
            sonuc.Mesaj,
            sonuc.BasariliMi ? "Bilgi" : "Uyarı",
            MessageBoxButtons.OK,
            sonuc.BasariliMi ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (sonuc.BasariliMi)
        {
            FormuTemizle();
            ListeyiYenile();
            _veriDegistiOlayi();
        }
    }

    private void SeciliMisafiriFormaYukle()
    {
        if (_listeYukleniyor) return;
        if (_dgvMisafirler.CurrentRow?.Cells["MisafirNo"]?.Value is not int misafirNo)
            return;

        var misafir = _misafirServisi.MisafirGetir(misafirNo);
        if (misafir is null) return;

        _seciliMisafirNo = misafir.MisafirNo;
        _txtAd.Text = misafir.Ad;
        _txtSoyad.Text = misafir.Soyad;
        _txtKimlikNo.Text = misafir.KimlikNo;
        _txtTelefon.Text = misafir.Telefon;
        _txtEposta.Text = misafir.Eposta;

        _btnKaydet.Text = "Misafiri Güncelle";
        _btnDurumDegistir.Enabled = true;
        _btnDurumDegistir.Text = misafir.AktifMi ? "Pasife Al" : "Aktife Al";
        _btnDurumDegistir.BackColor = misafir.AktifMi
            ? Color.FromArgb(192, 57, 43)
            : Color.FromArgb(39, 174, 96);
    }

    private void FormuTemizle()
    {
        _seciliMisafirNo = null;
        _txtAd.Clear();
        _txtSoyad.Clear();
        _txtKimlikNo.Clear();
        _txtTelefon.Clear();
        _txtEposta.Clear();
        _btnKaydet.Text = "Misafir Ekle";
        _btnDurumDegistir.Enabled = false;
        _dgvMisafirler.ClearSelection();
    }

    private static void SatirEkle(TableLayoutPanel tablo, int satir, string etiket, Control kontrol)
    {
        tablo.Controls.Add(new Label
        {
            Text = etiket,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(0, 4, 0, 4)
        }, 0, satir);
        tablo.Controls.Add(kontrol, 1, satir);
    }

    private static Button StilButonOlustur(string metin, Color arkaPlan)
    {
        var buton = new Button
        {
            Text = metin,
            AutoSize = true,
            MinimumSize = new Size(96, 32),
            BackColor = arkaPlan,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Margin = new Padding(3)
        };
        buton.FlatAppearance.BorderSize = 0;
        return buton;
    }
}
