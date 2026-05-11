namespace DisKlinigi.Modeller;

public class Tedavi
{
    public int Id { get; set; }
    public string HastaTC { get; set; } = string.Empty;
    public string HastaAdSoyad { get; set; } = string.Empty;
    public string DoktorAdSoyad { get; set; } = string.Empty;
    public DateTime Tarih { get; set; } = DateTime.Now;
    public string TedaviKodu { get; set; } = string.Empty;
    public string TedaviAdi { get; set; } = string.Empty;
    public decimal Ucret { get; set; }
    public string Notlar { get; set; } = string.Empty;

    public override string ToString() =>
        $"{Tarih:dd.MM.yyyy} - {TedaviAdi} ({Ucret:C0})";
}
