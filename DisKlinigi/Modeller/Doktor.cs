namespace DisKlinigi.Modeller;

public class Doktor
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Uzmanlik { get; set; } = string.Empty;
    public string KullaniciAdi { get; set; } = string.Empty;
    public string Sifre { get; set; } = "1234";

    public string AdSoyad => $"Dr. {Ad} {Soyad}";

    public override string ToString() => $"{AdSoyad} ({Uzmanlik})";
}
