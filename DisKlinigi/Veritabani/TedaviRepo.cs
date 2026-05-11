using DisKlinigi.Modeller;
using Microsoft.Data.SqlClient;

namespace DisKlinigi.Veritabani;

public static class TedaviRepo
{
    public static (Dictionary<string, int> Kodlar, Dictionary<string, decimal> Fiyatlar) KodlariYukle()
    {
        var kodlar = new Dictionary<string, int>();
        var fiyatlar = new Dictionary<string, decimal>();

        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand("SELECT Kod, KodId, Fiyat FROM dbo.TedaviKodlari", con);
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            kodlar[dr.GetString(0)] = dr.GetInt32(1);
            fiyatlar[dr.GetString(0)] = dr.GetDecimal(2);
        }
        return (kodlar, fiyatlar);
    }

    public static List<Tedavi> Tumunu()
    {
        var liste = new List<Tedavi>();
        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand(@"
            SELECT t.Id, t.HastaTC, h.Ad + ' ' + h.Soyad AS HastaAdSoyad,
                   t.DoktorAdSoyad, t.Tarih, t.TedaviKodu, t.TedaviAdi, t.Ucret, t.Notlar
            FROM dbo.Tedaviler t
            INNER JOIN dbo.Hastalar h ON h.TC = t.HastaTC
            ORDER BY t.Tarih DESC;", con);
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            liste.Add(new Tedavi
            {
                Id = dr.GetInt32(0),
                HastaTC = dr.GetString(1),
                HastaAdSoyad = dr.GetString(2),
                DoktorAdSoyad = dr.GetString(3),
                Tarih = dr.GetDateTime(4),
                TedaviKodu = dr.GetString(5),
                TedaviAdi = dr.GetString(6),
                Ucret = dr.GetDecimal(7),
                Notlar = dr.IsDBNull(8) ? "" : dr.GetString(8)
            });
        }
        return liste;
    }

    public static int Ekle(Tedavi t)
    {
        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand(@"
            INSERT INTO dbo.Tedaviler (HastaTC, DoktorAdSoyad, Tarih, TedaviKodu, TedaviAdi, Ucret, Notlar)
            OUTPUT INSERTED.Id
            VALUES (@tc, @dr, @tar, @kod, @ad, @uc, @not);", con);
        cmd.Parameters.AddWithValue("@tc", t.HastaTC);
        cmd.Parameters.AddWithValue("@dr", t.DoktorAdSoyad);
        cmd.Parameters.AddWithValue("@tar", t.Tarih);
        cmd.Parameters.AddWithValue("@kod", t.TedaviKodu);
        cmd.Parameters.AddWithValue("@ad", t.TedaviAdi);
        cmd.Parameters.AddWithValue("@uc", t.Ucret);
        cmd.Parameters.AddWithValue("@not", t.Notlar ?? "");
        return (int)cmd.ExecuteScalar();
    }

    public static void Guncelle(Tedavi t)
    {
        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand(@"
            UPDATE dbo.Tedaviler
            SET HastaTC=@tc, DoktorAdSoyad=@dr, Tarih=@tar,
                TedaviKodu=@kod, TedaviAdi=@ad, Ucret=@uc, Notlar=@not
            WHERE Id=@id;", con);
        cmd.Parameters.AddWithValue("@id", t.Id);
        cmd.Parameters.AddWithValue("@tc", t.HastaTC);
        cmd.Parameters.AddWithValue("@dr", t.DoktorAdSoyad);
        cmd.Parameters.AddWithValue("@tar", t.Tarih);
        cmd.Parameters.AddWithValue("@kod", t.TedaviKodu);
        cmd.Parameters.AddWithValue("@ad", t.TedaviAdi);
        cmd.Parameters.AddWithValue("@uc", t.Ucret);
        cmd.Parameters.AddWithValue("@not", t.Notlar ?? "");
        cmd.ExecuteNonQuery();
    }

    public static void Sil(int id)
    {
        using var con = Veritabani.BaglantiAc();
        using var cmd = new SqlCommand("DELETE FROM dbo.Tedaviler WHERE Id=@id;", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }
}
