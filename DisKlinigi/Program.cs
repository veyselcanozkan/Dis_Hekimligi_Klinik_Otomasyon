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
            Veritabani.Veritabani.BaglantiyiHazirla();
            Veritabani.Veritabani.SemayiOlustur();
            VeriYonetici.TumVeriyiYukle();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Veritabanına bağlanılamadı.\n\n" +
                "SQL Server'ın kurulu ve çalışır durumda olduğunu kontrol edin.\n" +
                "Farklı bir sunucu kullanıyorsanız şu dosyadaki \"VeritabaniSunucusu\" değerini düzenleyin:\n" +
                Veritabani.Veritabani.AyarDosyasiYolu + "\n\n" +
                "Hata: " + ex.Message,
                "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new GirisForm());
    }
}
