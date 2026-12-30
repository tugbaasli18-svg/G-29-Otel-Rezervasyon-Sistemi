using System.Text.Json;

namespace OtelRezervasyon.VeriErisim.Yapilandirma;

/// <summary>
/// Uygulamanın veri tabanı ayarlarını appsettings.json yapılandırma dosyasından okur.
/// Gerçek bağlantı bilgileri depoya eklenmez; yalnızca yerel dosyadan okunur.
/// </summary>
public class VeriTabaniAyarlari
{
    public string VeriKaynagi { get; set; } = "Bellek";
    public string BaglantiCumlesi { get; set; } = string.Empty;

    public bool MySqlKullaniliyorMu =>
        string.Equals(VeriKaynagi, "MySql", StringComparison.OrdinalIgnoreCase);

    public static VeriTabaniAyarlari DosyadanYukle(string? dosyaYolu = null)
    {
        string hedefYol = dosyaYolu ?? Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(hedefYol))
        {
            return new VeriTabaniAyarlari
            {
                VeriKaynagi = "Bellek",
                BaglantiCumlesi = string.Empty
            };
        }

        string icerik = File.ReadAllText(hedefYol);
        var ayarlar = JsonSerializer.Deserialize<VeriTabaniAyarlari>(
            icerik,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return ayarlar ?? new VeriTabaniAyarlari();
    }
}
