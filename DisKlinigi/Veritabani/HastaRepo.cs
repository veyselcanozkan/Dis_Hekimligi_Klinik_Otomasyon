using DisKlinigi.Modeller;
using Microsoft.Data.SqlClient;

namespace DisKlinigi.Veritabani;

public static class HastaRepo
{
    public static List<Hasta> Tumunu()
    {
        var liste = new List<Hasta>();
        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand(
            "SELECT TC, Ad, Soyad, Telefon, DogumTarihi, Cinsiyet, Adres, KayitTarihi, Sifre FROM dbo.Hastalar", con);
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            liste.Add(new Hasta
            {
                TC = dr.GetString(0),
                Ad = dr.GetString(1),
                Soyad = dr.GetString(2),
                Telefon = dr.IsDBNull(3) ? "" : dr.GetString(3),
                DogumTarihi = dr.GetDateTime(4),
                Cinsiyet = dr.GetString(5),
                Adres = dr.IsDBNull(6) ? "" : dr.GetString(6),
                KayitTarihi = dr.GetDateTime(7),
                Sifre = dr.IsDBNull(8) ? "123456" : dr.GetString(8)
            });
        }
        return liste;
    }

    public static Hasta? GirisYap(string tc, string sifre)
    {
        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand(
            "SELECT TC, Ad, Soyad, Telefon, DogumTarihi, Cinsiyet, Adres, KayitTarihi, Sifre FROM dbo.Hastalar WHERE TC=@tc AND Sifre=@s", con);
        cmd.Parameters.AddWithValue("@tc", tc);
        cmd.Parameters.AddWithValue("@s", sifre);
        using var dr = cmd.ExecuteReader();
        if (!dr.Read()) return null;
        return new Hasta
        {
            TC = dr.GetString(0),
            Ad = dr.GetString(1),
            Soyad = dr.GetString(2),
            Telefon = dr.IsDBNull(3) ? "" : dr.GetString(3),
            DogumTarihi = dr.GetDateTime(4),
            Cinsiyet = dr.GetString(5),
            Adres = dr.IsDBNull(6) ? "" : dr.GetString(6),
            KayitTarihi = dr.GetDateTime(7),
            Sifre = dr.GetString(8)
        };
    }

    public static void Ekle(Hasta h)
    {
        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand(@"
            INSERT INTO dbo.Hastalar (TC, Ad, Soyad, Telefon, DogumTarihi, Cinsiyet, Adres, KayitTarihi, Sifre)
            VALUES (@tc, @ad, @sa, @tel, @dt, @cs, @ad2, @kt, @sf);", con);
        cmd.Parameters.AddWithValue("@tc", h.TC);
        cmd.Parameters.AddWithValue("@ad", h.Ad);
        cmd.Parameters.AddWithValue("@sa", h.Soyad);
        cmd.Parameters.AddWithValue("@tel", h.Telefon ?? "");
        cmd.Parameters.AddWithValue("@dt", h.DogumTarihi);
        cmd.Parameters.AddWithValue("@cs", h.Cinsiyet);
        cmd.Parameters.AddWithValue("@ad2", h.Adres ?? "");
        cmd.Parameters.AddWithValue("@kt", h.KayitTarihi);
        cmd.Parameters.AddWithValue("@sf", string.IsNullOrEmpty(h.Sifre) ? "123456" : h.Sifre);
        cmd.ExecuteNonQuery();
    }

    public static void Guncelle(Hasta h)
    {
        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand(@"
            UPDATE dbo.Hastalar
            SET Ad=@ad, Soyad=@sa, Telefon=@tel, DogumTarihi=@dt, Cinsiyet=@cs, Adres=@ad2
            WHERE TC=@tc;", con);
        cmd.Parameters.AddWithValue("@tc", h.TC);
        cmd.Parameters.AddWithValue("@ad", h.Ad);
        cmd.Parameters.AddWithValue("@sa", h.Soyad);
        cmd.Parameters.AddWithValue("@tel", h.Telefon ?? "");
        cmd.Parameters.AddWithValue("@dt", h.DogumTarihi);
        cmd.Parameters.AddWithValue("@cs", h.Cinsiyet);
        cmd.Parameters.AddWithValue("@ad2", h.Adres ?? "");
        cmd.ExecuteNonQuery();
    }

    public static void Sil(string tc)
    {
        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand("DELETE FROM dbo.Hastalar WHERE TC=@tc;", con);
        cmd.Parameters.AddWithValue("@tc", tc);
        cmd.ExecuteNonQuery();
    }

    public static bool SifreDegistir(string tc, string eskiSifre, string yeniSifre)
    {
        using var con = Veritabani.BaglantiAc();
        using var kontrol = new SqlCommand("SELECT COUNT(*) FROM dbo.Hastalar WHERE TC=@tc AND Sifre=@s", con);
        kontrol.Parameters.AddWithValue("@tc", tc);
        kontrol.Parameters.AddWithValue("@s", eskiSifre);
        if ((int)kontrol.ExecuteScalar() == 0) return false;

        using var cmd = new SqlCommand("UPDATE dbo.Hastalar SET Sifre=@y WHERE TC=@tc", con);
        cmd.Parameters.AddWithValue("@y", yeniSifre);
        cmd.Parameters.AddWithValue("@tc", tc);
        cmd.ExecuteNonQuery();
        return true;
    }
}
