using DisKlinigi.Modeller;
using DisKlinigi.Veritabani;

namespace DisKlinigi.Servisler;

public static class VeriYonetici
{
    // ---- Collection yapıları (ödev gereği) ----
    public static List<Hasta> Hastalar { get; private set; } = new();
    public static List<Doktor> Doktorlar { get; private set; } = new();
    public static List<Randevu> Randevular { get; private set; } = new();
    public static List<Tedavi> Tedaviler { get; private set; } = new();

    public static Dictionary<string, int> TedaviKodlari { get; private set; } = new();
    public static Dictionary<string, decimal> TedaviFiyatlari { get; private set; } = new();

    public static List<DoktorCalismaSaati> DoktorCalismaSaatleri { get; private set; } = new();

    public static Queue<Randevu> BekleyenRandevuKuyrugu { get; } = new();
    public static Stack<Hasta> SilinenHastalar { get; } = new();
    public static Stack<Randevu> SilinenRandevular { get; } = new();

    // ---- Veritabanından yükleme ----
    public static void TumVeriyiYukle()
    {
        Doktorlar = DoktorRepo.Tumunu();
        Hastalar = HastaRepo.Tumunu();
        Randevular = RandevuRepo.Tumunu();
        Tedaviler = TedaviRepo.Tumunu();

        var (kodlar, fiyatlar) = TedaviRepo.KodlariYukle();
        TedaviKodlari = kodlar;
        TedaviFiyatlari = fiyatlar;

        try { DoktorCalismaSaatleri = DoktorProgramRepo.CalismaSaatleri(); }
        catch { DoktorCalismaSaatleri = new List<DoktorCalismaSaati>(); }

        BekleyenRandevuKuyrugu.Clear();
        foreach (var r in Randevular.Where(r => r.Durum == RandevuDurumu.Bekliyor)
                                    .OrderBy(r => r.Tarih).ThenBy(r => r.Saat))
        {
            BekleyenRandevuKuyrugu.Enqueue(r);
        }
    }

    // ---- Hasta işlemleri ----
    public static Hasta? HastaBul(string tc) =>
        Hastalar.FirstOrDefault(h => h.TC == tc);

    public static void HastaEkle(Hasta h)
    {
        HastaRepo.Ekle(h);
        Hastalar.Add(h);
    }

    public static void HastaGuncelle(Hasta h)
    {
        HastaRepo.Guncelle(h);
    }

    public static bool HastaSil(string tc)
    {
        var hasta = HastaBul(tc);
        if (hasta == null) return false;
        HastaRepo.Sil(tc);
        Hastalar.Remove(hasta);
        SilinenHastalar.Push(hasta);

        var temizlenecek = Randevular.Where(r => r.HastaTC == tc).ToList();
        foreach (var r in temizlenecek)
        {
            Randevular.Remove(r);
            var kuyruk = BekleyenRandevuKuyrugu.ToList();
            kuyruk.RemoveAll(x => x.Id == r.Id);
            BekleyenRandevuKuyrugu.Clear();
            foreach (var k in kuyruk) BekleyenRandevuKuyrugu.Enqueue(k);
        }
        Tedaviler.RemoveAll(t => t.HastaTC == tc);
        return true;
    }

    public static Hasta? SonSilinenHastayiGeriAl()
    {
        if (SilinenHastalar.Count == 0) return null;
        var hasta = SilinenHastalar.Pop();
        HastaRepo.Ekle(hasta);
        Hastalar.Add(hasta);
        return hasta;
    }

    // ---- Doktor işlemleri ----
    public static Doktor? DoktorBul(int id) =>
        Doktorlar.FirstOrDefault(d => d.Id == id);

    public static void DoktorEkle(Doktor d)
    {
        if (DoktorRepo.KullaniciAdiVarMi(d.KullaniciAdi))
            throw new InvalidOperationException("Bu kullanıcı adı zaten kullanılıyor.");
        d.Id = DoktorRepo.Ekle(d);
        Doktorlar.Add(d);
        DoktorCalismaSaatleri = DoktorProgramRepo.CalismaSaatleri();
    }

    public static void DoktorGuncelle(Doktor d)
    {
        if (DoktorRepo.KullaniciAdiVarMi(d.KullaniciAdi, d.Id))
            throw new InvalidOperationException("Bu kullanıcı adı başka bir doktorda kullanılıyor.");
        DoktorRepo.Guncelle(d);
    }

    public static void DoktorSil(int id, bool randevulariSil = false)
    {
        var aktifRandevu = DoktorRepo.AktifRandevuSayisi(id);
        if (aktifRandevu > 0 && !randevulariSil)
            throw new InvalidOperationException(
                $"Bu doktorun {aktifRandevu} adet aktif (bekleyen/onaylı) randevusu var. " +
                "Önce randevuları iptal edin veya 'randevuları da sil' seçeneğini kullanın.");

        DoktorRepo.Sil(id, randevulariSil);
        var hafiza = DoktorBul(id);
        if (hafiza != null) Doktorlar.Remove(hafiza);

        if (randevulariSil)
            Randevular.RemoveAll(r => r.DoktorId == id);

        DoktorCalismaSaatleri = DoktorProgramRepo.CalismaSaatleri();
    }

    // ---- Randevu işlemleri ----
    public static void RandevuEkle(Randevu r)
    {
        // Geçmiş tarih/saat engeli
        if (r.Tarih.Date < DateTime.Today)
            throw new InvalidOperationException("Geçmiş bir tarihe randevu alınamaz.");
        if (TakvimYardimcisi.GecmisSaatMi(r.Tarih, r.Saat))
            throw new InvalidOperationException("Bugünün geçmiş bir saatine randevu alınamaz.");

        // Doktor o gün çalışıyor mu?
        if (!TakvimYardimcisi.DoktorCalisiyorMu(r.DoktorId, r.Tarih, out var sebep))
            throw new InvalidOperationException(sebep);

        // Saat doktorun çalışma saati aralığında mı?
        var doktorSaatleri = TakvimYardimcisi.DoktorunSaatleri(r.DoktorId, r.Tarih);
        if (!doktorSaatleri.Contains(r.Saat))
            throw new InvalidOperationException(
                $"Seçilen saat ({r.Saat}) doktorun çalışma saatleri dışında.");

        // Aynı doktor + aynı saat dolu mu?
        if (TakvimYardimcisi.RandevuBul(r.DoktorId, r.Tarih, r.Saat) != null)
            throw new InvalidOperationException("Bu doktorun bu saati zaten dolu.");

        // Hastanın aynı saatte başka doktorla randevusu var mı?
        var cakisan = TakvimYardimcisi.HastaninCakisanRandevusu(r.HastaTC, r.Tarih, r.Saat);
        if (cakisan != null)
            throw new InvalidOperationException(
                $"Aynı saatte başka bir randevunuz var: {cakisan.DoktorAdSoyad} ({cakisan.Tarih:dd.MM.yyyy} {cakisan.Saat})");

        r.Id = RandevuRepo.Ekle(r);
        Randevular.Add(r);
        if (r.Durum == RandevuDurumu.Bekliyor)
            BekleyenRandevuKuyrugu.Enqueue(r);
    }

    public static void RandevuGuncelle(Randevu r)
    {
        // Tamamlanan / iptal edilen randevuların durum dışı bilgileri değiştirilmesin diye
        // sadece "aktif" (Bekliyor/Onaylandi) ya da yeni saat değişikliği yapılan durumlarda
        // çakışma kontrollerini çalıştırıyoruz.

        // Geçmiş tarih/saat engeli (sadece aktif randevu için)
        if (r.Durum == RandevuDurumu.Bekliyor || r.Durum == RandevuDurumu.Onaylandi)
        {
            if (r.Tarih.Date < DateTime.Today)
                throw new InvalidOperationException("Randevu geçmiş bir tarihe taşınamaz.");
            if (TakvimYardimcisi.GecmisSaatMi(r.Tarih, r.Saat))
                throw new InvalidOperationException("Bugünün geçmiş bir saatine randevu taşınamaz.");

            if (!TakvimYardimcisi.DoktorCalisiyorMu(r.DoktorId, r.Tarih, out var sebep))
                throw new InvalidOperationException(sebep);

            var doktorSaatleri = TakvimYardimcisi.DoktorunSaatleri(r.DoktorId, r.Tarih);
            if (!doktorSaatleri.Contains(r.Saat))
                throw new InvalidOperationException(
                    $"Seçilen saat ({r.Saat}) doktorun çalışma saatleri dışında.");

            // Aynı saat dolu mu? (kendisi hariç)
            var ayniSaat = Randevular.FirstOrDefault(x =>
                x.Id != r.Id &&
                x.DoktorId == r.DoktorId &&
                x.Tarih.Date == r.Tarih.Date &&
                x.Saat == r.Saat &&
                x.Durum != RandevuDurumu.IptalEdildi);
            if (ayniSaat != null)
                throw new InvalidOperationException("Bu doktorun bu saati zaten dolu.");

            // Hastanın başka doktorla çakışması (kendisi hariç)
            var cakisan = TakvimYardimcisi.HastaninCakisanRandevusu(r.HastaTC, r.Tarih, r.Saat, r.Id);
            if (cakisan != null)
                throw new InvalidOperationException(
                    $"Bu hastanın aynı saatte başka randevusu var: {cakisan.DoktorAdSoyad}");
        }

        RandevuRepo.Guncelle(r);
    }

    public static void RandevuSil(int id)
    {
        var r = Randevular.FirstOrDefault(x => x.Id == id);
        if (r == null) return;
        RandevuRepo.Sil(id);
        Randevular.Remove(r);
        SilinenRandevular.Push(r);

        var kuyruk = BekleyenRandevuKuyrugu.ToList();
        kuyruk.RemoveAll(x => x.Id == id);
        BekleyenRandevuKuyrugu.Clear();
        foreach (var k in kuyruk) BekleyenRandevuKuyrugu.Enqueue(k);
    }

    public static Randevu? KuyrukdanSiradakiCagir()
    {
        if (BekleyenRandevuKuyrugu.Count == 0) return null;
        var r = BekleyenRandevuKuyrugu.Dequeue();
        r.Durum = RandevuDurumu.Onaylandi;
        RandevuRepo.Guncelle(r);
        return r;
    }

    // ---- Tedavi işlemleri ----
    public static void TedaviEkle(Tedavi t)
    {
        t.Id = TedaviRepo.Ekle(t);
        Tedaviler.Add(t);

        // Manuel girilen tedaviler için randevu senkronizasyonu:
        // - Aynı hasta/doktor/tarih için aktif randevu varsa "Tamamlandı"ya çek
        // - Yoksa Tamamlandı durumunda bir randevu oluştur
        // Böylece raporlardaki "Tamamlanan Randevu" / "Tamamlanan Hasta" sayıları da artar.
        TedaviIcinRandevuSenkronla(t);
    }

    private static void TedaviIcinRandevuSenkronla(Tedavi t)
    {
        var doktor = Doktorlar.FirstOrDefault(d => d.AdSoyad == t.DoktorAdSoyad);
        if (doktor == null) return;

        // 1) Eşleşen aktif randevu var mı?
        var mevcut = Randevular.FirstOrDefault(r =>
            r.HastaTC == t.HastaTC &&
            r.DoktorId == doktor.Id &&
            r.Tarih.Date == t.Tarih.Date &&
            r.Durum != RandevuDurumu.IptalEdildi &&
            r.Durum != RandevuDurumu.Tamamlandi);

        if (mevcut != null)
        {
            mevcut.Durum = RandevuDurumu.Tamamlandi;
            RandevuRepo.Guncelle(mevcut);
            return;
        }

        // 2) Yoksa yeni "Tamamlandı" randevusu oluştur
        var saat = BosSaatBul(doktor.Id, t.Tarih);
        var yeni = new Randevu
        {
            HastaTC = t.HastaTC,
            HastaAdSoyad = t.HastaAdSoyad,
            DoktorId = doktor.Id,
            DoktorAdSoyad = t.DoktorAdSoyad,
            Tarih = t.Tarih,
            Saat = saat,
            Sikayet = $"(Manuel tedavi: {t.TedaviAdi})",
            Durum = RandevuDurumu.Tamamlandi
        };

        try
        {
            yeni.Id = RandevuRepo.Ekle(yeni);
            Randevular.Add(yeni);
        }
        catch
        {
            // Saat çakıştıysa (UNIQUE constraint) — sessizce vazgeç,
            // tedavi yine kayıtlı, gelir raporda görünür
        }
    }

    private static string BosSaatBul(int doktorId, DateTime tarih)
    {
        // Doktor saatleri içinden boş olanı dene
        var saatler = TakvimYardimcisi.DoktorunSaatleri(doktorId, tarih);
        if (saatler.Count == 0) saatler = TakvimYardimcisi.TumSaatDilimleri();

        var kullanilan = Randevular
            .Where(r => r.DoktorId == doktorId && r.Tarih.Date == tarih.Date)
            .Select(r => r.Saat)
            .ToHashSet();

        foreach (var s in saatler)
            if (!kullanilan.Contains(s)) return s;

        // Tüm normal slotlar dolu — manuel saat üret (23:00..23:59)
        for (int dk = 0; dk < 60; dk++)
        {
            var s = $"23:{dk:D2}";
            if (!kullanilan.Contains(s)) return s;
        }
        return $"00:{DateTime.Now.Millisecond % 60:D2}";
    }

    public static void TedaviGuncelle(Tedavi t)
    {
        TedaviRepo.Guncelle(t);
    }

    public static void TedaviSil(int id)
    {
        var t = Tedaviler.FirstOrDefault(x => x.Id == id);
        if (t == null) return;
        TedaviRepo.Sil(id);
        Tedaviler.Remove(t);
    }
}
