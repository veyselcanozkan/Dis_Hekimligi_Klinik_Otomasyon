using Microsoft.Data.SqlClient;

namespace DisKlinigi.Veritabani;

public static class Veritabani
{
    // =====================================================
    // BAĞLANTI AYARLARI
    // Kendi MSSQL kurulumunuza göre düzenleyin:
    //
    //  LocalDB:        Server=(localdb)\\MSSQLLocalDB;...
    //  SQL Express:    Server=.\\SQLEXPRESS;...
    //  Tam Sunucu:     Server=localhost;...  veya  Server=BILGISAYAR_ADI;...
    //  SQL Auth:       ...;User Id=sa;Password=xxx;TrustServerCertificate=True;
    // =====================================================
    public static string SunucuConnectionString { get; set; } =
        @"Server=.\SQLEXPRESS;Database=master;Trusted_Connection=True;TrustServerCertificate=True;";

    public static string DbConnectionString { get; set; } =
        @"Server=.\SQLEXPRESS;Database=DisKlinigiDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public static SqlConnection BaglantiAc()
    {
        var con = new SqlConnection(DbConnectionString);
        con.Open();
        return con;
    }

    public static bool BaglantiTesti(out string mesaj)
    {
        try
        {
            using var con = new SqlConnection(SunucuConnectionString);
            con.Open();
            mesaj = "Bağlantı başarılı: " + con.DataSource;
            return true;
        }
        catch (Exception ex)
        {
            mesaj = "Bağlantı hatası: " + ex.Message;
            return false;
        }
    }

    public static void SemayiOlustur()
    {
        var sqlYolu = Path.Combine(AppContext.BaseDirectory, "Veritabani", "SchemaOlustur.sql");
        if (!File.Exists(sqlYolu))
            throw new FileNotFoundException("SchemaOlustur.sql bulunamadı.", sqlYolu);

        var script = File.ReadAllText(sqlYolu);
        var batchler = script.Split(new[] { "\r\nGO", "\nGO", "GO\r\n", "GO\n" },
            StringSplitOptions.RemoveEmptyEntries);

        using var con = new SqlConnection(SunucuConnectionString);
        con.Open();

        foreach (var batch in batchler)
        {
            var komut = batch.Trim();
            if (string.IsNullOrEmpty(komut)) continue;

            using var cmd = new SqlCommand(komut, con);
            cmd.CommandTimeout = 60;
            cmd.ExecuteNonQuery();
        }
    }
}
