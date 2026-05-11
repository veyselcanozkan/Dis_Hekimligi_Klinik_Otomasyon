namespace DisKlinigi.Modeller;

public enum RandevuDurumu
{
    Bekliyor,
    Onaylandi,
    Tamamlandi,
    IptalEdildi
}

public class Randevu
{
    public int Id { get; set; }
    public string HastaTC { get; set; } = string.Empty;
    public string HastaAdSoyad { get; set; } = string.Empty;
    public int DoktorId { get; set; }
    public string DoktorAdSoyad { get; set; } = string.Empty;
    public DateTime Tarih { get; set; }
    public string Saat { get; set; } = string.Empty;
    public string Sikayet { get; set; } = string.Empty;
    public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;
    public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;

    public override string ToString() =>
        $"{Tarih:dd.MM.yyyy} {Saat} - {HastaAdSoyad} / {DoktorAdSoyad}";
}
