using DisKlinigi.Modeller;
using Microsoft.Data.SqlClient;

namespace DisKlinigi.Veritabani;

public static class DoktorProgramRepo
{
    // ===== Çalışma Saatleri =====
    public static List<DoktorCalismaSaati> CalismaSaatleri()
    {
        var liste = new List<DoktorCalismaSaati>();
        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand(
            "SELECT Id, DoktorId, GunNo, CalisiyorMu, BaslangicSaat, BitisSaat FROM dbo.DoktorCalismaSaati", con);
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            liste.Add(new DoktorCalismaSaati
            {
                Id = dr.GetInt32(0),
                DoktorId = dr.GetInt32(1),
                GunNo = dr.GetInt32(2),
                CalisiyorMu = dr.GetBoolean(3),
                BaslangicSaat = dr.GetString(4),
                BitisSaat = dr.GetString(5)
            });
        }
        return liste;
    }

    public static List<DoktorCalismaSaati> DoktorunSaatleri(int doktorId)
    {
        var liste = new List<DoktorCalismaSaati>();
        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand(
            "SELECT Id, DoktorId, GunNo, CalisiyorMu, BaslangicSaat, BitisSaat FROM dbo.DoktorCalismaSaati WHERE DoktorId=@id ORDER BY GunNo", con);
        cmd.Parameters.AddWithValue("@id", doktorId);
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            liste.Add(new DoktorCalismaSaati
            {
                Id = dr.GetInt32(0),
                DoktorId = dr.GetInt32(1),
                GunNo = dr.GetInt32(2),
                CalisiyorMu = dr.GetBoolean(3),
                BaslangicSaat = dr.GetString(4),
                BitisSaat = dr.GetString(5)
            });
        }
        return liste;
    }

    public static void SaatiKaydet(DoktorCalismaSaati s)
    {
        using var con = Veritabani.BaglantiAc();
        if (s.Id == 0)
        {
            using var cmd = new SqlCommand(@"
                INSERT INTO dbo.DoktorCalismaSaati (DoktorId, GunNo, CalisiyorMu, BaslangicSaat, BitisSaat)
                VALUES (@d, @g, @c, @b, @bt);", con);
            cmd.Parameters.AddWithValue("@d", s.DoktorId);
            cmd.Parameters.AddWithValue("@g", s.GunNo);
            cmd.Parameters.AddWithValue("@c", s.CalisiyorMu);
            cmd.Parameters.AddWithValue("@b", s.BaslangicSaat);
            cmd.Parameters.AddWithValue("@bt", s.BitisSaat);
            cmd.ExecuteNonQuery();
        }
        else
        {
            using var cmd = new SqlCommand(@"
                UPDATE dbo.DoktorCalismaSaati
                SET CalisiyorMu=@c, BaslangicSaat=@b, BitisSaat=@bt
                WHERE Id=@id;", con);
            cmd.Parameters.AddWithValue("@id", s.Id);
            cmd.Parameters.AddWithValue("@c", s.CalisiyorMu);
            cmd.Parameters.AddWithValue("@b", s.BaslangicSaat);
            cmd.Parameters.AddWithValue("@bt", s.BitisSaat);
            cmd.ExecuteNonQuery();
        }
    }

    // ===== İzinler =====
    public static List<DoktorIzin> TumIzinler()
    {
        var liste = new List<DoktorIzin>();
        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand(@"
            SELECT i.Id, i.DoktorId, 'Dr. ' + d.Ad + ' ' + d.Soyad,
                   i.BaslangicTarihi, i.BitisTarihi, ISNULL(i.Aciklama,'')
            FROM dbo.DoktorIzin i
            INNER JOIN dbo.Doktorlar d ON d.Id = i.DoktorId
            ORDER BY i.BaslangicTarihi DESC", con);
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            liste.Add(new DoktorIzin
            {
                Id = dr.GetInt32(0),
                DoktorId = dr.GetInt32(1),
                DoktorAdSoyad = dr.GetString(2),
                BaslangicTarihi = dr.GetDateTime(3),
                BitisTarihi = dr.GetDateTime(4),
                Aciklama = dr.GetString(5)
            });
        }
        return liste;
    }

    public static void IzinEkle(DoktorIzin izin)
    {
        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand(@"
            INSERT INTO dbo.DoktorIzin (DoktorId, BaslangicTarihi, BitisTarihi, Aciklama)
            VALUES (@d, @b, @bi, @a);", con);
        cmd.Parameters.AddWithValue("@d", izin.DoktorId);
        cmd.Parameters.AddWithValue("@b", izin.BaslangicTarihi);
        cmd.Parameters.AddWithValue("@bi", izin.BitisTarihi);
        cmd.Parameters.AddWithValue("@a", izin.Aciklama ?? "");
        cmd.ExecuteNonQuery();
    }

    public static void IzinSil(int id)
    {
        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand("DELETE FROM dbo.DoktorIzin WHERE Id=@id;", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public static bool DoktorIzinliMi(int doktorId, DateTime tarih)
    {
        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand(@"
            SELECT COUNT(*) FROM dbo.DoktorIzin
            WHERE DoktorId=@d AND @t BETWEEN BaslangicTarihi AND BitisTarihi", con);
        cmd.Parameters.AddWithValue("@d", doktorId);
        cmd.Parameters.AddWithValue("@t", tarih.Date);
        return (int)cmd.ExecuteScalar() > 0;
    }
}
