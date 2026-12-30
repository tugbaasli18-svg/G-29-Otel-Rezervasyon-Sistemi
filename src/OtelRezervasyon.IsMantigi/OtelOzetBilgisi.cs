namespace OtelRezervasyon.IsMantigi;

/// <summary>
/// Ana ekranda gösterilecek özet otel istatistiklerini taşır.
/// </summary>
public class OtelOzetBilgisi
{
    public int ToplamAktifOdaSayisi { get; init; }
    public int ToplamAktifMisafirSayisi { get; init; }
    public int BekleyenRezervasyonSayisi { get; init; }
    public int OnayliRezervasyonSayisi { get; init; }
    public int KonaklayanRezervasyonSayisi { get; init; }
    public decimal AktifVeTamamlananToplamGelir { get; init; }
}
