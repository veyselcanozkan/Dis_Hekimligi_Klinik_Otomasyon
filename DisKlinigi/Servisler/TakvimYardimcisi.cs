using DisKlinigi.Modeller;

namespace DisKlinigi.Servisler;

public static class TakvimYardimcisi
{
    public const int BaslangicSaat = 9;
    public const int BitisSaat = 17;
    public const int SlotDakika = 30;

    public static List<string> TumSaatDilimleri()
    {
        var liste = new List<string>();
        var saat = new TimeSpan(BaslangicSaat, 0, 0);
        var bitis = new TimeSpan(BitisSaat, 0, 0);
        while (saat < bitis)
        {
            liste.Add(saat.ToString(@"hh\:mm"));
            saat = saat.Add(TimeSpan.FromMinutes(SlotDakika));
        }
        return liste;
    }

    public static bool CalismaGunuMu(DateTime tarih) =>
        tarih.DayOfWeek != DayOfWeek.Saturday && tarih.DayOfWeek != DayOfWeek.Sunday;

    public static List<string> DoluSaatler(int doktorId, DateTime tarih)
    {
        return VeriYonetici.Randevular
            .Where(r => r.DoktorId == doktorId
                     && r.Tarih.Date == tarih.Date
                     && r.Durum != RandevuDurumu.IptalEdildi)
            .Select(r => r.Saat)
            .ToList();
    }

    public static List<string> BosSaatler(int doktorId, DateTime tarih)
    {
        if (!CalismaGunuMu(tarih)) return new List<string>();
        var dolu = DoluSaatler(doktorId, tarih);
        return TumSaatDilimleri().Where(s => !dolu.Contains(s)).ToList();
    }

    public static Randevu? RandevuBul(int doktorId, DateTime tarih, string saat)
    {
        return VeriYonetici.Randevular.FirstOrDefault(r =>
            r.DoktorId == doktorId &&
            r.Tarih.Date == tarih.Date &&
            r.Saat == saat &&
            r.Durum != RandevuDurumu.IptalEdildi);
    }

    public static (int Toplam, int Dolu, int Bos) GunIstatistik(int doktorId, DateTime tarih)
    {
        if (!CalismaGunuMu(tarih)) return (0, 0, 0);
        var toplam = TumSaatDilimleri().Count;
        var dolu = DoluSaatler(doktorId, tarih).Count;
        return (toplam, dolu, toplam - dolu);
    }
}
