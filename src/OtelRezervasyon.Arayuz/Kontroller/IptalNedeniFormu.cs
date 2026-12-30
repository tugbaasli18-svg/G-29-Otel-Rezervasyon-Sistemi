namespace OtelRezervasyon.Arayuz.Kontroller;

/// <summary>
/// Rezervasyon iptali sırasında kullanıcıdan zorunlu iptal nedeni alan diyalog formu.
/// </summary>
public class IptalNedeniFormu : Form
{
    private readonly TextBox _txtIptalNedeni;

    public string IptalNedeni => _txtIptalNedeni.Text.Trim();

    public IptalNedeniFormu(int rezervasyonNo)
    {
        Text = $"Rezervasyon İptali (#{rezervasyonNo})";
        Size = new Size(440, 210);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Font = new Font("Segoe UI", 9.5f);

        var lblAciklama = new Label
        {
            Text = $"#{rezervasyonNo} numaralı rezervasyonun iptal nedenini yazınız:",
            Location = new Point(16, 16),
            AutoSize = true
        };

        _txtIptalNedeni = new TextBox
        {
            Location = new Point(16, 44),
            Size = new Size(390, 68),
            Multiline = true,
            ScrollBars = ScrollBars.Vertical
        };

        var btnOnayla = new Button
        {
            Text = "İptali Onayla",
            Location = new Point(216, 124),
            Size = new Size(105, 32),
            BackColor = Color.FromArgb(192, 57, 43),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnOnayla.FlatAppearance.BorderSize = 0;
        btnOnayla.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(_txtIptalNedeni.Text))
            {
                MessageBox.Show(
                    "İptal nedeni boş bırakılamaz.",
                    "Eksik Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        };

        var btnVazgec = new Button
        {
            Text = "Vazgeç",
            Location = new Point(328, 124),
            Size = new Size(78, 32),
            DialogResult = DialogResult.Cancel
        };

        Controls.AddRange([lblAciklama, _txtIptalNedeni, btnOnayla, btnVazgec]);
        AcceptButton = btnOnayla;
        CancelButton = btnVazgec;
    }
}
