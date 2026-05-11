using DisKlinigi.Formlar;
using DisKlinigi.Servisler;

namespace DisKlinigi;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            Veritabani.Veritabani.SemayiOlustur();
            VeriYonetici.TumVeriyiYukle();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Veritabanına bağlanılamadı.\n\n" +
                "Bağlantı dizesini kontrol edin:\n" +
                "DisKlinigi\\Veritabani\\Veritabani.cs içindeki DbConnectionString.\n\n" +
                "Hata: " + ex.Message,
                "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new GirisForm());
    }
}
