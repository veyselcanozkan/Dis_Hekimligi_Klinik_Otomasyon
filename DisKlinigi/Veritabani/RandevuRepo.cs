using DisKlinigi.Modeller;
using Microsoft.Data.SqlClient;

namespace DisKlinigi.Veritabani;

public static class RandevuRepo
{
    public static List<Randevu> Tumunu()
    {
        var liste = new List<Randevu>();
        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand(@"
            SELECT r.Id, r.HastaTC, h.Ad + ' ' + h.Soyad AS HastaAdSoyad,
                   r.DoktorId, 'Dr. ' + d.Ad + ' ' + d.Soyad AS DoktorAdSoyad,
                   r.Tarih, r.Saat, r.Sikayet, r.Durum, r.OlusturulmaTarihi
            FROM dbo.Randevular r
            INNER JOIN dbo.Hastalar  h ON h.TC = r.HastaTC
            INNER JOIN dbo.Doktorlar d ON d.Id = r.DoktorId
            ORDER BY r.Tarih, r.Saat;", con);
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            liste.Add(new Randevu
            {
                Id = dr.GetInt32(0),
                HastaTC = dr.GetString(1),
                HastaAdSoyad = dr.GetString(2),
                DoktorId = dr.GetInt32(3),
                DoktorAdSoyad = dr.GetString(4),
                Tarih = dr.GetDateTime(5),
                Saat = dr.GetString(6),
                Sikayet = dr.IsDBNull(7) ? "" : dr.GetString(7),
                Durum = Enum.Parse<RandevuDurumu>(dr.GetString(8)),
                OlusturulmaTarihi = dr.GetDateTime(9)
            });
        }
        return liste;
    }

    public static int Ekle(Randevu r)
    {
        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand(@"
            INSERT INTO dbo.Randevular (HastaTC, DoktorId, Tarih, Saat, Sikayet, Durum, OlusturulmaTarihi)
            OUTPUT INSERTED.Id
            VALUES (@tc, @did, @tar, @saat, @sk, @dr, @ot);", con);
        cmd.Parameters.AddWithValue("@tc", r.HastaTC);
        cmd.Parameters.AddWithValue("@did", r.DoktorId);
        cmd.Parameters.AddWithValue("@tar", r.Tarih);
        cmd.Parameters.AddWithValue("@saat", r.Saat);
        cmd.Parameters.AddWithValue("@sk", r.Sikayet ?? "");
        cmd.Parameters.AddWithValue("@dr", r.Durum.ToString());
        cmd.Parameters.AddWithValue("@ot", r.OlusturulmaTarihi);
        return (int)cmd.ExecuteScalar();
    }

    public static void Guncelle(Randevu r)
    {
        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand(@"
            UPDATE dbo.Randevular
            SET HastaTC=@tc, DoktorId=@did, Tarih=@tar, Saat=@saat, Sikayet=@sk, Durum=@dr
            WHERE Id=@id;", con);
        cmd.Parameters.AddWithValue("@id", r.Id);
        cmd.Parameters.AddWithValue("@tc", r.HastaTC);
        cmd.Parameters.AddWithValue("@did", r.DoktorId);
        cmd.Parameters.AddWithValue("@tar", r.Tarih);
        cmd.Parameters.AddWithValue("@saat", r.Saat);
        cmd.Parameters.AddWithValue("@sk", r.Sikayet ?? "");
        cmd.Parameters.AddWithValue("@dr", r.Durum.ToString());
        cmd.ExecuteNonQuery();
    }

    public static void Sil(int id)
    {
        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand("DELETE FROM dbo.Randevular WHERE Id=@id;", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }
}
