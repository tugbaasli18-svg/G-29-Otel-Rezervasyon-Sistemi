using OtelRezervasyon.IsMantigi;
using OtelRezervasyon.VeriErisim;
using OtelRezervasyon.VeriErisim.Yapilandirma;

namespace OtelRezervasyon.Arayuz;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            var veriTabaniAyarlari = VeriTabaniAyarlari.DosyadanYukle();
            var depoPaketi = DepoPaketi.Olustur(veriTabaniAyarlari);

            var odaServisi = new OdaServisi(depoPaketi.OdaDeposu, depoPaketi.RezervasyonDeposu);
            var misafirServisi = new MisafirServisi(depoPaketi.MisafirDeposu, depoPaketi.RezervasyonDeposu);
            var rezervasyonServisi = new RezervasyonServisi(
                depoPaketi.RezervasyonDeposu,
                depoPaketi.OdaDeposu,
                depoPaketi.MisafirDeposu);

            Application.Run(new AnaForm(
                odaServisi,
                misafirServisi,
                rezervasyonServisi,
                depoPaketi.VeriKaynagiAciklamasi));
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                $"Uygulama başlatılırken bir hata oluştu:\n\n{hata.Message}\n\n" +
                "Lütfen appsettings.json yapılandırma dosyanızı kontrol edin.",
                "Başlatma Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}