namespace DisKlinigi.Modeller;

public class DoktorCalismaSaati
{
    public int Id { get; set; }
    public int DoktorId { get; set; }
    public int GunNo { get; set; } // 1=Pzt .. 7=Paz
    public bool CalisiyorMu { get; set; } = true;
    public string BaslangicSaat { get; set; } = "09:00";
    public string BitisSaat { get; set; } = "17:00";

    public string GunAdi => GunNo switch
    {
        1 => "Pazartesi",
        2 => "Salı",
        3 => "Çarşamba",
        4 => "Perşembe",
        5 => "Cuma",
        6 => "Cumartesi",
        7 => "Pazar",
        _ => ""
    };
}

public class DoktorIzin
{
    public int Id { get; set; }
    public int DoktorId { get; set; }
    public string DoktorAdSoyad { get; set; } = "";
    public DateTime BaslangicTarihi { get; set; }
    public DateTime BitisTarihi { get; set; }
    public string Aciklama { get; set; } = "";

    public int GunSayisi => (int)(BitisTarihi - BaslangicTarihi).TotalDays + 1;
}
