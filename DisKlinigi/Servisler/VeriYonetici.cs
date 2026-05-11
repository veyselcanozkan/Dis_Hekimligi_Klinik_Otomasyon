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

    // ---- Randevu işlemleri ----
    public static void RandevuEkle(Randevu r)
    {
        r.Id = RandevuRepo.Ekle(r);
        Randevular.Add(r);
        if (r.Durum == RandevuDurumu.Bekliyor)
            BekleyenRandevuKuyrugu.Enqueue(r);
    }

    public static void RandevuGuncelle(Randevu r)
    {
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
