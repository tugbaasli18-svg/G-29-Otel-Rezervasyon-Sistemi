using MySqlConnector;

namespace OtelRezervasyon.VeriErisim.Yapilandirma;

/// <summary>
/// MySQL bağlantı nesnelerini merkezi olarak üretir.
/// </summary>
public class MySqlBaglantiFabrikasi
{
    private readonly string _baglantiCumlesi;

    public MySqlBaglantiFabrikasi(string baglantiCumlesi)
    {
        if (string.IsNullOrWhiteSpace(baglantiCumlesi))
            throw new InvalidOperationException(
                "MySQL bağlantı cümlesi yapılandırılmamış. Lütfen appsettings.json dosyasını doldurun.");

        _baglantiCumlesi = baglantiCumlesi;
    }

    public MySqlConnection BaglantiOlustur()
    {
        return new MySqlConnection(_baglantiCumlesi);
    }
}
