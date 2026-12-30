using OtelRezervasyon.IsMantigi;
using OtelRezervasyon.Varliklar;

namespace OtelRezervasyon.Arayuz.Kontroller;

/// <summary>
/// Oda ekleme, güncelleme, pasife/aktife alma ve filtreleme ekranı.
/// </summary>
public class OdalarKontrol : UserControl
{
    private readonly OdaServisi _odaServisi;
    private readonly Action _veriDegistiOlayi;

    private int? _seciliOdaNo;
    private bool _listeYukleniyor;

    private readonly TextBox _txtArama;
    private readonly ComboBox _cmbFiltreOdaTuru;
    private readonly CheckBox _chkSadeceAktifler;
    private readonly DataGridView _dgvOdalar;

    private readonly TextBox _txtOdaNumarasi;
    private readonly ComboBox _cmbOdaTuru;
    private readonly NumericUpDown _nudKat;
    private readonly NumericUpDown _nudKapasite;
    private readonly NumericUpDown _nudGecelikUcret;
    private readonly CheckBox _chkJakuziVarMi;
    private readonly Label _lblEkYatak;
    private readonly NumericUpDown _nudEkYatakSayisi;
    private readonly Label _lblEkKisiUcreti;
    private readonly NumericUpDown _nudEkKisiUcreti;
    private readonly TextBox _txtAciklama;
    private readonly Button _btnKaydet;
    private readonly Button _btnDurumDegistir;

    public OdalarKontrol(OdaServisi odaServisi, Action veriDegistiOlayi)
    {
        _odaServisi = odaServisi;
        _veriDegistiOlayi = veriDegistiOlayi;

        Dock = DockStyle.Fill;
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5f);

        var anaBolum = new SplitContainer
        {
            Dock = DockStyle.Fill,
            SplitterDistance = 360,
            FixedPanel = FixedPanel.Panel1,
            Padding = new Padding(10)
        };

        // --- SOL PANEL: ODA FORMU ---
        var solGrup = new GroupBox
        {
            Text = "Oda Bilgileri",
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
        formTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        formTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));

        _txtOdaNumarasi = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Örn: 103" };
        _cmbOdaTuru = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        _cmbOdaTuru.Items.AddRange(["Standart Oda", "Suit Oda", "Aile Odası"]);
        _cmbOdaTuru.SelectedIndex = 0;
        _cmbOdaTuru.SelectedIndexChanged += (_, _) => OdaTuruAlanlariniGuncelle();

        _nudKat = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 0, Maximum = 50, Value = 1 };
        _nudKapasite = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 1, Maximum = 10, Value = 2 };
        _nudGecelikUcret = new NumericUpDown
        {
            Dock = DockStyle.Fill,
            Minimum = 100,
            Maximum = 100000,
            DecimalPlaces = 2,
            Increment = 100,
            Value = 1500
        };

        _chkJakuziVarMi = new CheckBox { Text = "Jakuzi Mevcut", Dock = DockStyle.Fill, Checked = true };
        _lblEkYatak = new Label { Text = "Ek Yatak Sayısı:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        _nudEkYatakSayisi = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 0, Maximum = 4, Value = 1 };
        _lblEkKisiUcreti = new Label { Text = "Ek Kişi Ücreti (TL):", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        _nudEkKisiUcreti = new NumericUpDown
        {
            Dock = DockStyle.Fill,
            Minimum = 0,
            Maximum = 20000,
            DecimalPlaces = 2,
            Increment = 50,
            Value = 400
        };

        _txtAciklama = new TextBox { Dock = DockStyle.Fill, Multiline = true, Height = 64, ScrollBars = ScrollBars.Vertical };

        int satir = 0;
        SatirEkle(formTablo, satir++, "Oda Numarası:", _txtOdaNumarasi);
        SatirEkle(formTablo, satir++, "Oda Türü:", _cmbOdaTuru);
        SatirEkle(formTablo, satir++, "Kat:", _nudKat);
        SatirEkle(formTablo, satir++, "Kapasite (Kişi):", _nudKapasite);
        SatirEkle(formTablo, satir++, "Gecelik Ücret (TL):", _nudGecelikUcret);
        SatirEkle(formTablo, satir++, "Suit Özelliği:", _chkJakuziVarMi);
        formTablo.Controls.Add(_lblEkYatak, 0, satir);
        formTablo.Controls.Add(_nudEkYatakSayisi, 1, satir++);
        formTablo.Controls.Add(_lblEkKisiUcreti, 0, satir);
        formTablo.Controls.Add(_nudEkKisiUcreti, 1, satir++);
        SatirEkle(formTablo, satir++, "Açıklama:", _txtAciklama);

        var butonPaneli = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(4, 12, 4, 4)
        };

        _btnKaydet = StilButonOlustur("Oda Ekle", Color.FromArgb(39, 117, 202));
        _btnKaydet.Click += (_, _) => OdaKaydetVeyaGuncelle();

        var btnTemizle = StilButonOlustur("Yeni / Temizle", Color.FromArgb(108, 117, 125));
        btnTemizle.Click += (_, _) => FormuTemizle();

        _btnDurumDegistir = StilButonOlustur("Pasife Al", Color.FromArgb(192, 57, 43));
        _btnDurumDegistir.Enabled = false;
        _btnDurumDegistir.Click += (_, _) => OdaDurumDegistir();

        butonPaneli.Controls.AddRange([_btnKaydet, btnTemizle, _btnDurumDegistir]);

        solGrup.Controls.Add(butonPaneli);
        solGrup.Controls.Add(formTablo);
        anaBolum.Panel1.Controls.Add(solGrup);

        // --- SAĞ PANEL: FİLTRE VE LİSTE ---
        var sagPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8, 0, 0, 0) };

        var filtrePaneli = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 46,
            BackColor = Color.White,
            Padding = new Padding(8, 8, 8, 4)
        };

        _txtArama = new TextBox { Width = 180, PlaceholderText = "Oda no veya açıklama ara..." };
        _txtArama.TextChanged += (_, _) => ListeyiYenile();

        _cmbFiltreOdaTuru = new ComboBox { Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
        _cmbFiltreOdaTuru.Items.AddRange(["Tüm Türler", "Standart Oda", "Suit Oda", "Aile Odası"]);
        _cmbFiltreOdaTuru.SelectedIndex = 0;
        _cmbFiltreOdaTuru.SelectedIndexChanged += (_, _) => ListeyiYenile();

        _chkSadeceAktifler = new CheckBox { Text = "Sadece Aktifler", AutoSize = true, Padding = new Padding(6, 4, 6, 0) };
        _chkSadeceAktifler.CheckedChanged += (_, _) => ListeyiYenile();

        var btnYenile = StilButonOlustur("Listeyi Yenile", Color.FromArgb(52, 73, 94));
        btnYenile.Height = 28;
        btnYenile.Click += (_, _) => ListeyiYenile();

        filtrePaneli.Controls.AddRange([
            new Label { Text = "Ara:", AutoSize = true, Padding = new Padding(0, 6, 4, 0) },
            _txtArama,
            new Label { Text = "Tür:", AutoSize = true, Padding = new Padding(8, 6, 4, 0) },
            _cmbFiltreOdaTuru,
            _chkSadeceAktifler,
            btnYenile
        ]);

        _dgvOdalar = new DataGridView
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
        _dgvOdalar.CellClick += (_, _) => SeciliOdayiFormaYukle();

        sagPanel.Controls.Add(_dgvOdalar);
        sagPanel.Controls.Add(filtrePaneli);
        anaBolum.Panel2.Controls.Add(sagPanel);

        Controls.Add(anaBolum);

        OdaTuruAlanlariniGuncelle();
        ListeyiYenile();
    }

    public void ListeyiYenile()
    {
        _listeYukleniyor = true;
        try
        {
            OdaTuru? secilenTur = _cmbFiltreOdaTuru.SelectedIndex switch
            {
                1 => OdaTuru.Standart,
                2 => OdaTuru.Suit,
                3 => OdaTuru.Aile,
                _ => null
            };

            var odalar = _odaServisi.OdaAra(_txtArama.Text, secilenTur, _chkSadeceAktifler.Checked);

            _dgvOdalar.DataSource = odalar.Select(o => new
            {
                o.OdaNo,
                OdaNumarasi = o.OdaNumarasi,
                OdaTuru = o.OdaTuruAdi,
                o.Kat,
                o.Kapasite,
                GecelikUcret = $"{o.TemelGecelikUcret:N2} TL",
                Ozellikler = o.OzellikOzeti(),
                Durum = o.AktifMi ? "Aktif" : "Pasif"
            }).ToList();

            if (_dgvOdalar.Columns["OdaNo"] is not null)
                _dgvOdalar.Columns["OdaNo"]!.Visible = false;

            _dgvOdalar.ClearSelection();
        }
        finally
        {
            _listeYukleniyor = false;
        }
    }

    private void OdaKaydetVeyaGuncelle()
    {
        OdaTuru odaTuru = SeciliFormOdaTuru();
        IslemSonucu<Oda> sonuc;

        if (_seciliOdaNo.HasValue)
        {
            sonuc = _odaServisi.OdaGuncelle(
                _seciliOdaNo.Value,
                _txtOdaNumarasi.Text,
                odaTuru,
                (int)_nudKat.Value,
                (int)_nudKapasite.Value,
                _nudGecelikUcret.Value,
                _chkJakuziVarMi.Checked,
                (int)_nudEkYatakSayisi.Value,
                _nudEkKisiUcreti.Value,
                _txtAciklama.Text);
        }
        else
        {
            sonuc = _odaServisi.OdaEkle(
                _txtOdaNumarasi.Text,
                odaTuru,
                (int)_nudKat.Value,
                (int)_nudKapasite.Value,
                _nudGecelikUcret.Value,
                _chkJakuziVarMi.Checked,
                (int)_nudEkYatakSayisi.Value,
                _nudEkKisiUcreti.Value,
                _txtAciklama.Text);
        }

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

    private void OdaDurumDegistir()
    {
        if (!_seciliOdaNo.HasValue) return;

        var oda = _odaServisi.OdaGetir(_seciliOdaNo.Value);
        if (oda is null) return;

        var sonuc = oda.AktifMi
            ? _odaServisi.OdaPasifeAl(oda.OdaNo)
            : _odaServisi.OdaAktifeAl(oda.OdaNo);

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

    private void SeciliOdayiFormaYukle()
    {
        if (_listeYukleniyor) return;
        if (_dgvOdalar.CurrentRow?.Cells["OdaNo"]?.Value is not int odaNo)
            return;

        var oda = _odaServisi.OdaGetir(odaNo);
        if (oda is null) return;

        _seciliOdaNo = oda.OdaNo;
        _txtOdaNumarasi.Text = oda.OdaNumarasi;
        _cmbOdaTuru.SelectedIndex = oda.OdaTuru switch
        {
            OdaTuru.Suit => 1,
            OdaTuru.Aile => 2,
            _ => 0
        };
        _nudKat.Value = oda.Kat;
        _nudKapasite.Value = oda.Kapasite;
        _nudGecelikUcret.Value = oda.TemelGecelikUcret;
        _txtAciklama.Text = oda.Aciklama;

        if (oda is SuitOda suit)
            _chkJakuziVarMi.Checked = suit.JakuziVarMi;

        if (oda is AileOdasi aile)
        {
            _nudEkYatakSayisi.Value = aile.EkYatakSayisi;
            _nudEkKisiUcreti.Value = aile.EkKisiUcreti;
        }

        _btnKaydet.Text = "Odayı Güncelle";
        _btnDurumDegistir.Enabled = true;
        _btnDurumDegistir.Text = oda.AktifMi ? "Pasife Al" : "Aktife Al";
        _btnDurumDegistir.BackColor = oda.AktifMi
            ? Color.FromArgb(192, 57, 43)
            : Color.FromArgb(39, 174, 96);

        OdaTuruAlanlariniGuncelle();
    }

    private void FormuTemizle()
    {
        _seciliOdaNo = null;
        _txtOdaNumarasi.Clear();
        _cmbOdaTuru.SelectedIndex = 0;
        _nudKat.Value = 1;
        _nudKapasite.Value = 2;
        _nudGecelikUcret.Value = 1500;
        _chkJakuziVarMi.Checked = true;
        _nudEkYatakSayisi.Value = 1;
        _nudEkKisiUcreti.Value = 400;
        _txtAciklama.Clear();
        _btnKaydet.Text = "Oda Ekle";
        _btnDurumDegistir.Enabled = false;
        _dgvOdalar.ClearSelection();
        OdaTuruAlanlariniGuncelle();
    }

    private void OdaTuruAlanlariniGuncelle()
    {
        OdaTuru tur = SeciliFormOdaTuru();
        _chkJakuziVarMi.Enabled = tur == OdaTuru.Suit;
        _lblEkYatak.Enabled = _nudEkYatakSayisi.Enabled = tur == OdaTuru.Aile;
        _lblEkKisiUcreti.Enabled = _nudEkKisiUcreti.Enabled = tur == OdaTuru.Aile;
    }

    private OdaTuru SeciliFormOdaTuru() => _cmbOdaTuru.SelectedIndex switch
    {
        1 => OdaTuru.Suit,
        2 => OdaTuru.Aile,
        _ => OdaTuru.Standart
    };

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
