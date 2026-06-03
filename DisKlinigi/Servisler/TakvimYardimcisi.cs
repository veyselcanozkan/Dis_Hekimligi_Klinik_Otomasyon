using DisKlinigi.Modeller;
using DisKlinigi.Veritabani;

namespace DisKlinigi.Servisler;

public static class TakvimYardimcisi
{
    public const int VarsayilanBaslangic = 9;
    public const int VarsayilanBitis = 17;
    public const int SlotDakika = 30;

    public static List<string> TumSaatDilimleri(int baslangic = VarsayilanBaslangic, int bitis = VarsayilanBitis)
    {
        var liste = new List<string>();
        var saat = new TimeSpan(baslangic, 0, 0);
        var bitisTs = new TimeSpan(bitis, 0, 0);
        while (saat < bitisTs)
        {
            liste.Add(saat.ToString(@"hh\:mm"));
            saat = saat.Add(TimeSpan.FromMinutes(SlotDakika));
        }
        return liste;
    }

    /// <summary>Genel takvim için: hafta sonu kontrolü.</summary>
    public static bool CalismaGunuMu(DateTime tarih) =>
        tarih.DayOfWeek != DayOfWeek.Saturday && tarih.DayOfWeek != DayOfWeek.Sunday;

    /// <summary>Doktor o gün çalışıyor mu? (Çalışma saatleri + izin tablosu)</summary>
    public static bool DoktorCalisiyorMu(int doktorId, DateTime tarih, out string sebep)
    {
        sebep = "";

        // İzinde mi?
        try
        {
            if (DoktorProgramRepo.DoktorIzinliMi(doktorId, tarih))
            {
                sebep = "Doktor bu tarihte izinli/tatilde.";
                return false;
            }
        }
        catch { /* tablo henüz yoksa atla */ }

        // O günkü çalışma programı
        var program = VeriYonetici.DoktorCalismaSaatleri
            .FirstOrDefault(s => s.DoktorId == doktorId && s.GunNo == GunNoBul(tarih));

        if (program == null)
        {
            sebep = "Doktorun bu gün için programı tanımlı değil.";
            return false;
        }
        if (!program.CalisiyorMu)
        {
            sebep = $"Doktor {program.GunAdi} günü çalışmıyor.";
            return false;
        }
        return true;
    }

    public static int GunNoBul(DateTime tarih)
    {
        int g = (int)tarih.DayOfWeek;
        return g == 0 ? 7 : g; // Pazar=7
    }

    public static List<string> DoluSaatler(int doktorId, DateTime tarih)
    {
        return VeriYonetici.Randevular
            .Where(r => r.DoktorId == doktorId
                     && r.Tarih.Date == tarih.Date
                     && r.Durum != RandevuDurumu.IptalEdildi)
            .Select(r => r.Saat)
            .ToList();
    }

    /// <summary>Doktorun o günkü çalışma saatleri içindeki tüm slotlar (dakika hassasiyetli).</summary>
    public static List<string> DoktorunSaatleri(int doktorId, DateTime tarih)
    {
        var prog = VeriYonetici.DoktorCalismaSaatleri
            .FirstOrDefault(s => s.DoktorId == doktorId && s.GunNo == GunNoBul(tarih));
        if (prog == null || !prog.CalisiyorMu) return new List<string>();

        if (!TimeSpan.TryParse(prog.BaslangicSaat, out var bas))
            bas = new TimeSpan(VarsayilanBaslangic, 0, 0);
        if (!TimeSpan.TryParse(prog.BitisSaat, out var bit))
            bit = new TimeSpan(VarsayilanBitis, 0, 0);

        var liste = new List<string>();
        var saat = bas;
        while (saat < bit)
        {
            liste.Add(saat.ToString(@"hh\:mm"));
            saat = saat.Add(TimeSpan.FromMinutes(SlotDakika));
        }
        return liste;
    }

    /// <summary>Slot saatinin geçmişte olup olmadığı (sadece bugün için anlamlı).</summary>
    public static bool GecmisSaatMi(DateTime tarih, string saat)
    {
        if (tarih.Date != DateTime.Today) return false;
        if (!TimeSpan.TryParse(saat, out var ts)) return false;
        return DateTime.Today.Add(ts) <= DateTime.Now;
    }

    public static List<string> BosSaatler(int doktorId, DateTime tarih)
    {
        if (!DoktorCalisiyorMu(doktorId, tarih, out _)) return new List<string>();
        var dolu = DoluSaatler(doktorId, tarih);
        var saatler = DoktorunSaatleri(doktorId, tarih);
        return saatler.Where(s => !dolu.Contains(s) && !GecmisSaatMi(tarih, s)).ToList();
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
        if (!DoktorCalisiyorMu(doktorId, tarih, out _)) return (0, 0, 0);
        var saatler = DoktorunSaatleri(doktorId, tarih);
        var dolu = DoluSaatler(doktorId, tarih).Count;
        return (saatler.Count, dolu, saatler.Count - dolu);
    }

    /// <summary>Hastanın aynı tarih/saatte başka bir doktorda randevusu var mı?</summary>
    public static Randevu? HastaninCakisanRandevusu(string hastaTC, DateTime tarih, string saat, int? haricRandevuId = null)
    {
        return VeriYonetici.Randevular.FirstOrDefault(r =>
            r.HastaTC == hastaTC &&
            r.Tarih.Date == tarih.Date &&
            r.Saat == saat &&
            r.Durum != RandevuDurumu.IptalEdildi &&
            (haricRandevuId == null || r.Id != haricRandevuId.Value));
    }
}
