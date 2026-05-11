namespace DisKlinigi.Modeller;

public class Hasta
{
    public string TC { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public DateTime DogumTarihi { get; set; }
    public string Cinsiyet { get; set; } = "Belirtilmedi";
    public string Adres { get; set; } = string.Empty;
    public DateTime KayitTarihi { get; set; } = DateTime.Now;
    public string Sifre { get; set; } = "123456";

    public string AdSoyad => $"{Ad} {Soyad}";

    public int Yas
    {
        get
        {
            var bugun = DateTime.Today;
            int yas = bugun.Year - DogumTarihi.Year;
            if (DogumTarihi.Date > bugun.AddYears(-yas)) yas--;
            return yas;
        }
    }

    public override string ToString() => $"{TC} - {AdSoyad}";
}
