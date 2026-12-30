using OtelRezervasyon.IsMantigi;
using OtelRezervasyon.Varliklar;

namespace OtelRezervasyon.Arayuz.Kontroller;

/// <summary>
/// Yeni rezervasyon oluşturma, müsait oda sorgulama, ücret önizleme ve
/// onay / giriş (Check-In) / çıkış (Check-Out) / iptal iş akışı ekranı.
/// </summary>
public class RezervasyonlarKontrol : UserControl
{
    private readonly RezervasyonServisi _rezervasyonServisi;
    private readonly OdaServisi _odaServisi;
    private readonly MisafirServisi _misafirServisi;
    private readonly Action _veriDegistiOlayi;

    private readonly ComboBox _cmbMisafir;
    private readonly DateTimePicker _dtpGirisTarihi;
    private readonly DateTimePicker _dtpCikisTarihi;
    private readonly NumericUpDown _nudKisiSayisi;
    private readonly ComboBox _cmbOda;
    private readonly TextBox _txtNotlar;
    private readonly Label _lblTahminiTutar;
    private readonly Label _lblOdaOzellik;

    private readonly TextBox _txtArama;
    private readonly ComboBox _cmbDurumFiltresi;
    private readonly DataGridView _dgvRezervasyonlar;

    public RezervasyonlarKontrol(
        RezervasyonServisi rezervasyonServisi,
        OdaServisi odaServisi,
        MisafirServisi misafirServisi,
        Action veriDegistiOlayi)
    {
        _rezervasyonServisi = rezervasyonServisi;
        _odaServisi = odaServisi;
        _misafirServisi = misafirServisi;
        _veriDegistiOlayi = veriDegistiOlayi;

        Dock = DockStyle.Fill;
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5f);

        var anaBolum = new SplitContainer
        {
            Dock = DockStyle.Fill,
            SplitterDistance = 390,
            FixedPanel = FixedPanel.Panel1,
            Padding = new Padding(10)
        };

        // --- SOL PANEL: YENİ REZERVASYON ---
        var solGrup = new GroupBox
        {
            Text = "Yeni Rezervasyon Oluştur",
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
        formTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
        formTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));

        _cmbMisafir = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        _dtpGirisTarihi = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(1) };
        _dtpCikisTarihi = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(3) };
        _nudKisiSayisi = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 1, Maximum = 10, Value = 2 };
        _cmbOda = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        _txtNotlar = new TextBox { Dock = DockStyle.Fill, Multiline = true, Height = 58, ScrollBars = ScrollBars.Vertical };

        _dtpGirisTarihi.ValueChanged += (_, _) => TahminiUcretiGuncelle();
        _dtpCikisTarihi.ValueChanged += (_, _) => TahminiUcretiGuncelle();
        _nudKisiSayisi.ValueChanged += (_, _) => TahminiUcretiGuncelle();
        _cmbOda.SelectedIndexChanged += (_, _) => TahminiUcretiGuncelle();

        int satir = 0;
        SatirEkle(formTablo, satir++, "Misafir:", _cmbMisafir);
        SatirEkle(formTablo, satir++, "Giriş Tarihi:", _dtpGirisTarihi);
        SatirEkle(formTablo, satir++, "Çıkış Tarihi:", _dtpCikisTarihi);
        SatirEkle(formTablo, satir++, "Kişi Sayısı:", _nudKisiSayisi);
        SatirEkle(formTablo, satir++, "Oda Seçimi:", _cmbOda);
        SatirEkle(formTablo, satir++, "Notlar:", _txtNotlar);

        var btnMusaitleriGetir = StilButonOlustur("Seçili Tarihler İçin Müsait Odaları Getir", Color.FromArgb(41, 128, 185));
        btnMusaitleriGetir.Dock = DockStyle.Top;
        btnMusaitleriGetir.Height = 32;
        btnMusaitleriGetir.Click += (_, _) => MusaitOdalariYukle();

        var tutarPaneli = new Panel
        {
            Dock = DockStyle.Top,
            Height = 76,
            BackColor = Color.FromArgb(236, 245, 255),
            Padding = new Padding(10),
            Margin = new Padding(0, 8, 0, 8)
        };

        _lblTahminiTutar = new Label
        {
            Text = "Tahmini Tutar: -",
            Dock = DockStyle.Top,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(24, 78, 138),
            AutoSize = true
        };

        _lblOdaOzellik = new Label
        {
            Text = "Oda tarifesi seçime göre otomatik hesaplanır.",
            Dock = DockStyle.Bottom,
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = Color.FromArgb(70, 90, 110),
            AutoSize = true
        };

        tutarPaneli.Controls.Add(_lblTahminiTutar);
        tutarPaneli.Controls.Add(_lblOdaOzellik);

        var btnOlustur = StilButonOlustur("Rezervasyon Oluştur", Color.FromArgb(39, 174, 96));
        btnOlustur.Dock = DockStyle.Top;
        btnOlustur.Height = 38;
        btnOlustur.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        btnOlustur.Click += (_, _) => RezervasyonOlustur();

        solGrup.Controls.Add(btnOlustur);
        solGrup.Controls.Add(tutarPaneli);
        solGrup.Controls.Add(btnMusaitleriGetir);
        solGrup.Controls.Add(formTablo);
        anaBolum.Panel1.Controls.Add(solGrup);

        // --- SAĞ PANEL: LİSTE, FİLTRE VE İŞ AKIŞI BUTONLARI ---
        var sagPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8, 0, 0, 0) };

        var filtrePaneli = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 46,
            BackColor = Color.White,
            Padding = new Padding(8, 8, 8, 4)
        };

        _txtArama = new TextBox { Width = 200, PlaceholderText = "Misafir adı, kimlik veya oda no..." };
        _txtArama.TextChanged += (_, _) => RezervasyonListesiniYenile();

        _cmbDurumFiltresi = new ComboBox { Width = 145, DropDownStyle = ComboBoxStyle.DropDownList };
        _cmbDurumFiltresi.Items.AddRange([
            "Tüm Durumlar",
            "Beklemede",
            "Onaylandı",
            "Giriş Yapıldı",
            "Çıkış Yapıldı",
            "İptal Edildi"
        ]);
        _cmbDurumFiltresi.SelectedIndex = 0;
        _cmbDurumFiltresi.SelectedIndexChanged += (_, _) => RezervasyonListesiniYenile();

        var btnYenile = StilButonOlustur("Yenile", Color.FromArgb(52, 73, 94));
        btnYenile.Height = 28;
        btnYenile.Click += (_, _) => TumVerileriYenile();

        filtrePaneli.Controls.AddRange([
            new Label { Text = "Ara:", AutoSize = true, Padding = new Padding(0, 6, 4, 0) },
            _txtArama,
            new Label { Text = "Durum:", AutoSize = true, Padding = new Padding(8, 6, 4, 0) },
            _cmbDurumFiltresi,
            btnYenile
        ]);

        var islemPaneli = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 52,
            BackColor = Color.White,
            Padding = new Padding(8, 8, 8, 8)
        };

        var btnOnayla = StilButonOlustur("1. Onayla", Color.FromArgb(41, 128, 185));
        btnOnayla.Click += (_, _) => SeciliRezervasyondaIslemYap(_rezervasyonServisi.RezervasyonOnayla);

        var btnGirisYap = StilButonOlustur("2. Giriş Yap (Check-In)", Color.FromArgb(39, 174, 96));
        btnGirisYap.Click += (_, _) => SeciliRezervasyondaIslemYap(no => _rezervasyonServisi.GirisYap(no));

        var btnCikisYap = StilButonOlustur("3. Çıkış Yap (Check-Out)", Color.FromArgb(142, 68, 173));
        btnCikisYap.Click += (_, _) => SeciliRezervasyondaIslemYap(no => _rezervasyonServisi.CikisYap(no));

        var btnIptalEt = StilButonOlustur("İptal Et", Color.FromArgb(192, 57, 43));
        btnIptalEt.Click += (_, _) => SeciliRezervasyonuIptalEt();

        islemPaneli.Controls.AddRange([btnOnayla, btnGirisYap, btnCikisYap, btnIptalEt]);

        _dgvRezervasyonlar = new DataGridView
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

        sagPanel.Controls.Add(_dgvRezervasyonlar);
        sagPanel.Controls.Add(filtrePaneli);
        sagPanel.Controls.Add(islemPaneli);
        anaBolum.Panel2.Controls.Add(sagPanel);

        Controls.Add(anaBolum);
        TumVerileriYenile();
    }

    public void TumVerileriYenile()
    {
        var aktifMisafirler = _misafirServisi.TumMisafirleriGetir(sadeceAktifler: true);
        _cmbMisafir.DataSource = null;
        _cmbMisafir.DataSource = aktifMisafirler;

        var aktifOdalar = _odaServisi.TumOdalariGetir(sadeceAktifler: true);
        _cmbOda.DataSource = null;
        _cmbOda.DataSource = aktifOdalar;

        RezervasyonListesiniYenile();
        TahminiUcretiGuncelle();
    }

    private void MusaitOdalariYukle()
    {
        var sonuc = _rezervasyonServisi.MusaitOdalariGetir(
            _dtpGirisTarihi.Value.Date,
            _dtpCikisTarihi.Value.Date,
            enAzKapasite: (int)_nudKisiSayisi.Value);

        if (!sonuc.BasariliMi)
        {
            MessageBox.Show(sonuc.Mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _cmbOda.DataSource = null;
        _cmbOda.DataSource = sonuc.Veri;
        TahminiUcretiGuncelle();

        MessageBox.Show(sonuc.Mesaj, "Müsait Odalar", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void TahminiUcretiGuncelle()
    {
        if (_cmbOda.SelectedItem is not Oda secilenOda)
        {
            _lblTahminiTutar.Text = "Tahmini Tutar: Oda seçiniz";
            _lblOdaOzellik.Text = string.Empty;
            return;
        }

        _lblOdaOzellik.Text = $"Tarife: {secilenOda.OzellikOzeti()}";
        var sonuc = _rezervasyonServisi.TahminiUcretHesapla(
            secilenOda.OdaNo,
            _dtpGirisTarihi.Value.Date,
            _dtpCikisTarihi.Value.Date,
            (int)_nudKisiSayisi.Value);

        _lblTahminiTutar.Text = sonuc.BasariliMi
            ? $"Tahmini Tutar: {sonuc.Veri:N2} TL"
            : $"Uyarı: {sonuc.Mesaj}";
    }

    private void RezervasyonOlustur()
    {
        if (_cmbMisafir.SelectedItem is not Misafir secilenMisafir)
        {
            MessageBox.Show("Lütfen bir misafir seçin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_cmbOda.SelectedItem is not Oda secilenOda)
        {
            MessageBox.Show("Lütfen bir oda seçin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var sonuc = _rezervasyonServisi.RezervasyonOlustur(
            secilenOda.OdaNo,
            secilenMisafir.MisafirNo,
            _dtpGirisTarihi.Value.Date,
            _dtpCikisTarihi.Value.Date,
            (int)_nudKisiSayisi.Value,
            _txtNotlar.Text);

        MessageBox.Show(
            sonuc.Mesaj,
            sonuc.BasariliMi ? "Rezervasyon Oluşturuldu" : "İşlem Reddedildi",
            MessageBoxButtons.OK,
            sonuc.BasariliMi ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (sonuc.BasariliMi)
        {
            _txtNotlar.Clear();
            RezervasyonListesiniYenile();
            _veriDegistiOlayi();
        }
    }

    private void RezervasyonListesiniYenile()
    {
        RezervasyonDurumu? durumFiltresi = _cmbDurumFiltresi.SelectedIndex switch
        {
            1 => RezervasyonDurumu.Beklemede,
            2 => RezervasyonDurumu.Onaylandi,
            3 => RezervasyonDurumu.GirisYapildi,
            4 => RezervasyonDurumu.CikisYapildi,
            5 => RezervasyonDurumu.IptalEdildi,
            _ => null
        };

        var liste = _rezervasyonServisi.RezervasyonFiltrele(_txtArama.Text, durumFiltresi);

        _dgvRezervasyonlar.DataSource = liste.Select(r => new
        {
            No = r.RezervasyonNo,
            Oda = r.OdaNumarasi,
            OdaTuru = r.OdaTuruAdi,
            Misafir = r.MisafirAdSoyad,
            Giris = r.GirisTarihi.ToString("dd.MM.yyyy"),
            Cikis = r.CikisTarihi.ToString("dd.MM.yyyy"),
            Gece = r.GeceSayisi,
            Kisi = r.KisiSayisi,
            Tutar = $"{r.HesaplananTutar:N2} TL",
            Durum = r.DurumAdi,
            Aciklama = string.IsNullOrWhiteSpace(r.IptalNedeni) ? r.Notlar : $"İptal: {r.IptalNedeni}"
        }).ToList();
    }

    private void SeciliRezervasyondaIslemYap(Func<int, IslemSonucu> islem)
    {
        if (_dgvRezervasyonlar.CurrentRow?.Cells["No"]?.Value is not int rezervasyonNo)
        {
            MessageBox.Show("Lütfen listeden bir rezervasyon seçin.", "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var sonuc = islem(rezervasyonNo);
        MessageBox.Show(
            sonuc.Mesaj,
            sonuc.BasariliMi ? "Bilgi" : "İşlem Reddedildi",
            MessageBoxButtons.OK,
            sonuc.BasariliMi ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (sonuc.BasariliMi)
        {
            RezervasyonListesiniYenile();
            _veriDegistiOlayi();
        }
    }

    private void SeciliRezervasyonuIptalEt()
    {
        if (_dgvRezervasyonlar.CurrentRow?.Cells["No"]?.Value is not int rezervasyonNo)
        {
            MessageBox.Show("Lütfen iptal etmek istediğiniz rezervasyonu seçin.", "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var iptalFormu = new IptalNedeniFormu(rezervasyonNo);
        if (iptalFormu.ShowDialog(this) != DialogResult.OK)
            return;

        var sonuc = _rezervasyonServisi.RezervasyonIptalEt(rezervasyonNo, iptalFormu.IptalNedeni);
        MessageBox.Show(
            sonuc.Mesaj,
            sonuc.BasariliMi ? "İptal Edildi" : "İşlem Reddedildi",
            MessageBoxButtons.OK,
            sonuc.BasariliMi ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (sonuc.BasariliMi)
        {
            RezervasyonListesiniYenile();
            _veriDegistiOlayi();
        }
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
            MinimumSize = new Size(100, 32),
            BackColor = arkaPlan,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Margin = new Padding(4)
        };
        buton.FlatAppearance.BorderSize = 0;
        return buton;
    }
}
