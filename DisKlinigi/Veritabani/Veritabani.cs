using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace DisKlinigi.Veritabani;

public static class Veritabani
{
    public const string VeritabaniAdi = "DisKlinigiDB";
    private const string AyarDosyasiAdi = "appsettings.json";
    private const string AyarAnahtari = "VeritabaniSunucusu";

    private static readonly string[] VarsayilanSunucular =
    {
        @"Server=.\SQLEXPRESS;Trusted_Connection=True;TrustServerCertificate=True;",
        @"Server=(localdb)\MSSQLLocalDB;Trusted_Connection=True;TrustServerCertificate=True;",
        @"Server=localhost;Trusted_Connection=True;TrustServerCertificate=True;"
    };

    public static string SunucuConnectionString { get; set; } =
        @"Server=.\SQLEXPRESS;Database=master;Trusted_Connection=True;TrustServerCertificate=True;";

    public static string DbConnectionString { get; set; } =
        @"Server=.\SQLEXPRESS;Database=DisKlinigiDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public static string AktifSunucu { get; private set; } = "";

    public static string AyarDosyasiYolu => Path.Combine(AppContext.BaseDirectory, AyarDosyasiAdi);

    public static void BaglantiyiHazirla()
    {
        var adaylar = new List<string>();
        var ayardaki = AyardanSunucuOku();
        if (!string.IsNullOrWhiteSpace(ayardaki)) adaylar.Add(ayardaki);
        foreach (var s in VarsayilanSunucular)
            if (!adaylar.Contains(s, StringComparer.OrdinalIgnoreCase)) adaylar.Add(s);

        var hatalar = new List<string>();
        foreach (var aday in adaylar)
        {
            SqlConnectionStringBuilder sunucu;
            try
            {
                sunucu = new SqlConnectionStringBuilder(aday) { InitialCatalog = "master" };
            }
            catch (Exception ex)
            {
                hatalar.Add($"- Geçersiz bağlantı dizesi ({aday}): {ex.Message}");
                continue;
            }

            try
            {
                using var con = new SqlConnection(sunucu.ConnectionString);
                con.Open();
            }
            catch (Exception ex)
            {
                hatalar.Add($"- {sunucu.DataSource}: {ex.Message}");
                continue;
            }

            SunucuConnectionString = sunucu.ConnectionString;
            DbConnectionString = new SqlConnectionStringBuilder(sunucu.ConnectionString)
            {
                InitialCatalog = VeritabaniAdi
            }.ConnectionString;
            AktifSunucu = sunucu.DataSource;
            return;
        }

        throw new InvalidOperationException(
            "Hiçbir SQL Server sunucusuna bağlanılamadı. Denenenler:\n" + string.Join("\n", hatalar));
    }

    private static string? AyardanSunucuOku()
    {
        if (!File.Exists(AyarDosyasiYolu)) return null;

        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(AyarDosyasiYolu), new JsonDocumentOptions
            {
                CommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true
            });
            if (doc.RootElement.ValueKind == JsonValueKind.Object &&
                doc.RootElement.TryGetProperty(AyarAnahtari, out var deger) &&
                deger.ValueKind == JsonValueKind.String)
            {
                return deger.GetString();
            }
        }
        catch (JsonException)
        {
        }
        return null;
    }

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
