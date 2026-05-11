using DisKlinigi.Modeller;
using Microsoft.Data.SqlClient;

namespace DisKlinigi.Veritabani;

public static class DoktorRepo
{
    public static List<Doktor> Tumunu()
    {
        var liste = new List<Doktor>();
        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand("SELECT Id, Ad, Soyad, Uzmanlik, KullaniciAdi, Sifre FROM dbo.Doktorlar ORDER BY Ad", con);
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            liste.Add(new Doktor
            {
                Id = dr.GetInt32(0),
                Ad = dr.GetString(1),
                Soyad = dr.GetString(2),
                Uzmanlik = dr.GetString(3),
                KullaniciAdi = dr.IsDBNull(4) ? "" : dr.GetString(4),
                Sifre = dr.IsDBNull(5) ? "" : dr.GetString(5)
            });
        }
        return liste;
    }

    public static Doktor? GirisYap(string kullaniciAdi, string sifre)
    {
        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand(
            "SELECT Id, Ad, Soyad, Uzmanlik, KullaniciAdi, Sifre FROM dbo.Doktorlar WHERE KullaniciAdi=@k AND Sifre=@s", con);
        cmd.Parameters.AddWithValue("@k", kullaniciAdi);
        cmd.Parameters.AddWithValue("@s", sifre);
        using var dr = cmd.ExecuteReader();
        if (!dr.Read()) return null;
        return new Doktor
        {
            Id = dr.GetInt32(0),
            Ad = dr.GetString(1),
            Soyad = dr.GetString(2),
            Uzmanlik = dr.GetString(3),
            KullaniciAdi = dr.GetString(4),
            Sifre = dr.GetString(5)
        };
    }
}
