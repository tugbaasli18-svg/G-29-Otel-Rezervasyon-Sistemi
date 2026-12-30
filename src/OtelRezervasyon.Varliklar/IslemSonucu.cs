namespace OtelRezervasyon.Varliklar;

/// <summary>
/// İş mantığı katmanından arayüze dönen standart işlem sonucu nesnesi.
/// </summary>
public class IslemSonucu
{
    public bool BasariliMi { get; private set; }
    public string Mesaj { get; private set; }

    protected IslemSonucu(bool basariliMi, string mesaj)
    {
        BasariliMi = basariliMi;
        Mesaj = mesaj;
    }

    public static IslemSonucu Basarili(string mesaj = "İşlem başarıyla tamamlandı.") =>
        new(true, mesaj);

    public static IslemSonucu Basarisiz(string mesaj) =>
        new(false, mesaj);
}

/// <summary>
/// Veri döndüren işlemler için genel sonuç sınıfı.
/// </summary>
public class IslemSonucu<T> : IslemSonucu
{
    public T? Veri { get; private set; }

    private IslemSonucu(bool basariliMi, string mesaj, T? veri)
        : base(basariliMi, mesaj)
    {
        Veri = veri;
    }

    public static IslemSonucu<T> Basarili(T veri, string mesaj = "İşlem başarıyla tamamlandı.") =>
        new(true, mesaj, veri);

    public new static IslemSonucu<T> Basarisiz(string mesaj) =>
        new(false, mesaj, default);
}
