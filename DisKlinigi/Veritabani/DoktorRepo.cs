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

    public static bool KullaniciAdiVarMi(string kullaniciAdi, int? haricId = null)
    {
        using var con = Veritabani.BaglantiAc();
        var sql = "SELECT COUNT(*) FROM dbo.Doktorlar WHERE KullaniciAdi=@k";
        if (haricId != null) sql += " AND Id<>@id";
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@k", kullaniciAdi);
        if (haricId != null) cmd.Parameters.AddWithValue("@id", haricId.Value);
        return (int)cmd.ExecuteScalar() > 0;
    }

    public static int Ekle(Doktor d)
    {
        using var con = Veritabani.BaglantiAc();
        using var tx = con.BeginTransaction();
        try
        {
            using var cmd = new SqlCommand(@"
                INSERT INTO dbo.Doktorlar (Ad, Soyad, Uzmanlik, KullaniciAdi, Sifre)
                OUTPUT INSERTED.Id
                VALUES (@ad, @sa, @uz, @k, @s);", con, tx);
            cmd.Parameters.AddWithValue("@ad", d.Ad);
            cmd.Parameters.AddWithValue("@sa", d.Soyad);
            cmd.Parameters.AddWithValue("@uz", d.Uzmanlik);
            cmd.Parameters.AddWithValue("@k", d.KullaniciAdi);
            cmd.Parameters.AddWithValue("@s", d.Sifre);
            int yeniId = (int)cmd.ExecuteScalar();

            // Varsayılan çalışma saatleri (Pzt-Cum 09:00-17:00)
            for (int g = 1; g <= 7; g++)
            {
                using var cmd2 = new SqlCommand(@"
                    INSERT INTO dbo.DoktorCalismaSaati (DoktorId, GunNo, CalisiyorMu, BaslangicSaat, BitisSaat)
                    VALUES (@d, @g, @c, '09:00', '17:00');", con, tx);
                cmd2.Parameters.AddWithValue("@d", yeniId);
                cmd2.Parameters.AddWithValue("@g", g);
                cmd2.Parameters.AddWithValue("@c", g <= 5);
                cmd2.ExecuteNonQuery();
            }

            tx.Commit();
            return yeniId;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public static void Guncelle(Doktor d)
    {
        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand(@"
            UPDATE dbo.Doktorlar
            SET Ad=@ad, Soyad=@sa, Uzmanlik=@uz, KullaniciAdi=@k, Sifre=@s
            WHERE Id=@id;", con);
        cmd.Parameters.AddWithValue("@id", d.Id);
        cmd.Parameters.AddWithValue("@ad", d.Ad);
        cmd.Parameters.AddWithValue("@sa", d.Soyad);
        cmd.Parameters.AddWithValue("@uz", d.Uzmanlik);
        cmd.Parameters.AddWithValue("@k", d.KullaniciAdi);
        cmd.Parameters.AddWithValue("@s", d.Sifre);
        cmd.ExecuteNonQuery();
    }

    public static int AktifRandevuSayisi(int doktorId)
    {
        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand(@"
            SELECT COUNT(*) FROM dbo.Randevular
            WHERE DoktorId=@d AND Durum NOT IN ('Tamamlandi','IptalEdildi')", con);
        cmd.Parameters.AddWithValue("@d", doktorId);
        return (int)cmd.ExecuteScalar();
    }

    public static void Sil(int id, bool randevulariSil = false)
    {
        using var con = Veritabani.BaglantiAc();
        using var tx = con.BeginTransaction();
        try
        {
            if (randevulariSil)
            {
                using var c1 = new SqlCommand("DELETE FROM dbo.Randevular WHERE DoktorId=@id", con, tx);
                c1.Parameters.AddWithValue("@id", id);
                c1.ExecuteNonQuery();
            }

            using var cmd = new SqlCommand("DELETE FROM dbo.Doktorlar WHERE Id=@id", con, tx);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }
}
