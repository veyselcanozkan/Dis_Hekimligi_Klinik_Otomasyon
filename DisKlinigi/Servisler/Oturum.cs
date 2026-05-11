using DisKlinigi.Modeller;

namespace DisKlinigi.Servisler;

public enum KullaniciTipi { Yok, Hasta, Doktor, Yonetici }

public static class Oturum
{
    public static KullaniciTipi Tip { get; private set; } = KullaniciTipi.Yok;
    public static Hasta? AktifHasta { get; private set; }
    public static Doktor? AktifDoktor { get; private set; }

    public static void HastaOlarakGir(Hasta h)
    {
        Tip = KullaniciTipi.Hasta;
        AktifHasta = h;
        AktifDoktor = null;
    }

    public static void DoktorOlarakGir(Doktor d)
    {
        Tip = KullaniciTipi.Doktor;
        AktifDoktor = d;
        AktifHasta = null;
    }

    public static void YoneticiOlarakGir()
    {
        Tip = KullaniciTipi.Yonetici;
        AktifHasta = null;
        AktifDoktor = null;
    }

    public static void CikisYap()
    {
        Tip = KullaniciTipi.Yok;
        AktifHasta = null;
        AktifDoktor = null;
    }
}
