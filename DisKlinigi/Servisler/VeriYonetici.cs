using DisKlinigi.Modeller;
using DisKlinigi.Veritabani;

namespace DisKlinigi.Servisler;

public sealed record SilinenHastaKaydi(Hasta Hasta, List<Randevu> Randevular, List<Tedavi> Tedaviler);

public sealed record GeriAlmaSonucu(Hasta Hasta, int GeriYuklenenRandevu, int AtlananRandevu, int GeriYuklenenTedavi);

public static class VeriYonetici
{
    public static List<Hasta> Hastalar { get; private set; } = new();
    public static List<Doktor> Doktorlar { get; private set; } = new();
    public static List<Randevu> Randevular { get; private set; } = new();
    public static List<Tedavi> Tedaviler { get; private set; } = new();

    private static Dictionary<string, Hasta> _hastaIndeksi = new();
    private static Dictionary<int, Doktor> _doktorIndeksi = new();
    private static Dictionary<int, Randevu> _randevuIndeksi = new();

    public static Dictionary<string, TedaviKodu> TedaviKodlari { get; private set; } = new();

    public static List<DoktorCalismaSaati> DoktorCalismaSaatleri { get; private set; } = new();

    private static readonly PriorityQueue<Randevu, (DateTime Tarih, TimeSpan Saat, int Id)> _bekleyenKuyruk = new();

    public static Stack<SilinenHastaKaydi> SilinenHastalar { get; } = new();
    public static Stack<Randevu> SilinenRandevular { get; } = new();

    public static void TumVeriyiYukle()
    {
        Doktorlar = DoktorRepo.Tumunu();
        Hastalar = HastaRepo.Tumunu();
        Randevular = RandevuRepo.Tumunu();
        Tedaviler = TedaviRepo.Tumunu();
        TedaviKodlari = TedaviRepo.KodlariYukle();

        _hastaIndeksi = Hastalar.ToDictionary(h => h.TC);
        _doktorIndeksi = Doktorlar.ToDictionary(d => d.Id);
        _randevuIndeksi = Randevular.ToDictionary(r => r.Id);

        try { DoktorCalismaSaatleri = DoktorProgramRepo.CalismaSaatleri(); }
        catch { DoktorCalismaSaatleri = new List<DoktorCalismaSaati>(); }

        _bekleyenKuyruk.Clear();
        foreach (var r in Randevular.Where(r => r.Durum == RandevuDurumu.Bekliyor))
            KuyrugaEkle(r);
    }

    public static string TedaviAdiBul(string kod) =>
        TedaviKodlari.TryGetValue(kod, out var k) ? k.Ad : "Bilinmeyen";

    public static Hasta? HastaBul(string tc) =>
        _hastaIndeksi.TryGetValue(tc, out var h) ? h : null;

    public static void HastaEkle(Hasta h)
    {
        HastaRepo.Ekle(h);
        Hastalar.Add(h);
        _hastaIndeksi[h.TC] = h;
    }

    public static void HastaGuncelle(Hasta h)
    {
        HastaRepo.Guncelle(h);
    }

    public static bool HastaSil(string tc)
    {
        var hasta = HastaBul(tc);
        if (hasta == null) return false;

        var randevular = Randevular.Where(r => r.HastaTC == tc).ToList();
        var tedaviler = Tedaviler.Where(t => t.HastaTC == tc).ToList();

        HastaRepo.Sil(tc);
        Hastalar.Remove(hasta);
        _hastaIndeksi.Remove(tc);

        Randevular.RemoveAll(r => r.HastaTC == tc);
        foreach (var r in randevular) _randevuIndeksi.Remove(r.Id);
        Tedaviler.RemoveAll(t => t.HastaTC == tc);

        SilinenHastalar.Push(new SilinenHastaKaydi(hasta, randevular, tedaviler));
        return true;
    }

    public static GeriAlmaSonucu? SonSilinenHastayiGeriAl()
    {
        if (SilinenHastalar.Count == 0) return null;
        var kayit = SilinenHastalar.Pop();

        try
        {
            HastaRepo.Ekle(kayit.Hasta);
        }
        catch
        {
            SilinenHastalar.Push(kayit);   
            throw;
        }
        Hastalar.Add(kayit.Hasta);
        _hastaIndeksi[kayit.Hasta.TC] = kayit.Hasta;

        int yuklenenRandevu = 0, atlananRandevu = 0;
        foreach (var r in kayit.Randevular)
        {
            try
            {
                RandevuyuListeyeGeriYukle(r);
                yuklenenRandevu++;
            }
            catch
            {
                atlananRandevu++;
            }
        }

        foreach (var t in kayit.Tedaviler)
        {
            t.Id = TedaviRepo.Ekle(t);
            Tedaviler.Add(t);
        }

        return new GeriAlmaSonucu(kayit.Hasta, yuklenenRandevu, atlananRandevu, kayit.Tedaviler.Count);
    }

    public static Doktor? DoktorBul(int id) =>
        _doktorIndeksi.TryGetValue(id, out var d) ? d : null;

    public static void DoktorEkle(Doktor d)
    {
        if (DoktorRepo.KullaniciAdiVarMi(d.KullaniciAdi))
            throw new InvalidOperationException("Bu kullanıcı adı zaten kullanılıyor.");
        d.Id = DoktorRepo.Ekle(d);
        Doktorlar.Add(d);
        _doktorIndeksi[d.Id] = d;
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
        _doktorIndeksi.Remove(id);

        if (randevulariSil)
        {
            foreach (var r in Randevular.Where(r => r.DoktorId == id))
                _randevuIndeksi.Remove(r.Id);
            Randevular.RemoveAll(r => r.DoktorId == id);
        }

        DoktorCalismaSaatleri = DoktorProgramRepo.CalismaSaatleri();
    }

    public static void RandevuEkle(Randevu r)
    {
        if (r.Tarih.Date < DateTime.Today)
            throw new InvalidOperationException("Geçmiş bir tarihe randevu alınamaz.");
        if (TakvimYardimcisi.GecmisSaatMi(r.Tarih, r.Saat))
            throw new InvalidOperationException("Bugünün geçmiş bir saatine randevu alınamaz.");

        if (!TakvimYardimcisi.DoktorCalisiyorMu(r.DoktorId, r.Tarih, out var sebep))
            throw new InvalidOperationException(sebep);

        var doktorSaatleri = TakvimYardimcisi.DoktorunSaatleri(r.DoktorId, r.Tarih);
        if (!doktorSaatleri.Contains(r.Saat))
            throw new InvalidOperationException(
                $"Seçilen saat ({r.Saat}) doktorun çalışma saatleri dışında.");

        if (TakvimYardimcisi.RandevuBul(r.DoktorId, r.Tarih, r.Saat) != null)
            throw new InvalidOperationException("Bu doktorun bu saati zaten dolu.");

        var cakisan = TakvimYardimcisi.HastaninCakisanRandevusu(r.HastaTC, r.Tarih, r.Saat);
        if (cakisan != null)
            throw new InvalidOperationException(
                $"Aynı saatte başka bir randevunuz var: {cakisan.DoktorAdSoyad} ({cakisan.Tarih:dd.MM.yyyy} {cakisan.Saat})");

        r.Id = RandevuRepo.Ekle(r);
        Randevular.Add(r);
        _randevuIndeksi[r.Id] = r;
        if (r.Durum == RandevuDurumu.Bekliyor)
            KuyrugaEkle(r);
    }

    public static Randevu? RandevuBul(int id) =>
        _randevuIndeksi.TryGetValue(id, out var r) ? r : null;

    public static void RandevuGuncelle(Randevu r)
    {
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

            var ayniSaat = Randevular.FirstOrDefault(x =>
                x.Id != r.Id &&
                x.DoktorId == r.DoktorId &&
                x.Tarih.Date == r.Tarih.Date &&
                x.Saat == r.Saat &&
                x.Durum != RandevuDurumu.IptalEdildi);
            if (ayniSaat != null)
                throw new InvalidOperationException("Bu doktorun bu saati zaten dolu.");

            var cakisan = TakvimYardimcisi.HastaninCakisanRandevusu(r.HastaTC, r.Tarih, r.Saat, r.Id);
            if (cakisan != null)
                throw new InvalidOperationException(
                    $"Bu hastanın aynı saatte başka randevusu var: {cakisan.DoktorAdSoyad}");
        }

        RandevuRepo.Guncelle(r);

        if (r.Durum == RandevuDurumu.Bekliyor)
            KuyrugaEkle(r);
    }

    public static void RandevuSil(int id)
    {
        var r = RandevuBul(id);
        if (r == null) return;
        RandevuRepo.Sil(id);
        Randevular.Remove(r);
        _randevuIndeksi.Remove(id);
        SilinenRandevular.Push(r);
    }

    public static Randevu? SonSilinenRandevuyuGeriAl()
    {
        if (SilinenRandevular.Count == 0) return null;
        var r = SilinenRandevular.Peek();

        if (HastaBul(r.HastaTC) == null)
            throw new InvalidOperationException(
                $"Randevunun hastası ({r.HastaAdSoyad}) artık kayıtlı değil. Önce hastayı geri alın.");
        if (DoktorBul(r.DoktorId) == null)
            throw new InvalidOperationException(
                $"Randevunun doktoru ({r.DoktorAdSoyad}) artık kayıtlı değil.");

        RandevuyuListeyeGeriYukle(r);
        SilinenRandevular.Pop();
        return r;
    }

    private static void RandevuyuListeyeGeriYukle(Randevu r)
    {
        if (r.Durum != RandevuDurumu.IptalEdildi &&
            TakvimYardimcisi.RandevuBul(r.DoktorId, r.Tarih, r.Saat) != null)
            throw new InvalidOperationException(
                $"{r.Tarih:dd.MM.yyyy} {r.Saat} saati bu arada başka bir randevuya verilmiş.");

        r.Id = RandevuRepo.Ekle(r);
        Randevular.Add(r);
        _randevuIndeksi[r.Id] = r;
        if (r.Durum == RandevuDurumu.Bekliyor)
            KuyrugaEkle(r);
    }

    private static (DateTime Tarih, TimeSpan Saat, int Id) KuyrukAnahtari(Randevu r) =>
        (r.Tarih.Date, TimeSpan.TryParse(r.Saat, out var ts) ? ts : TimeSpan.Zero, r.Id);

    private static void KuyrugaEkle(Randevu r) => _bekleyenKuyruk.Enqueue(r, KuyrukAnahtari(r));

    private static bool KuyrukKaydiGecerliMi(Randevu r, (DateTime Tarih, TimeSpan Saat, int Id) anahtar) =>
        r.Durum == RandevuDurumu.Bekliyor &&
        _randevuIndeksi.TryGetValue(r.Id, out var guncel) && ReferenceEquals(guncel, r) &&
        anahtar == KuyrukAnahtari(r);

    public static List<Randevu> BekleyenRandevular() =>
        _bekleyenKuyruk.UnorderedItems
            .Where(x => KuyrukKaydiGecerliMi(x.Element, x.Priority))
            .OrderBy(x => x.Priority)
            .Select(x => x.Element)
            .Distinct()
            .ToList();

    public static int BekleyenRandevuSayisi =>
        _bekleyenKuyruk.UnorderedItems
            .Where(x => KuyrukKaydiGecerliMi(x.Element, x.Priority))
            .Select(x => x.Element)
            .Distinct()
            .Count();

    public static Randevu? KuyrukdanSiradakiCagir()
    {
        while (_bekleyenKuyruk.TryDequeue(out var r, out var anahtar))
        {
            if (!KuyrukKaydiGecerliMi(r, anahtar)) continue;

            r.Durum = RandevuDurumu.Onaylandi;
            RandevuRepo.Guncelle(r);
            return r;
        }
        return null;
    }

    public static void TedaviEkle(Tedavi t)
    {
        t.Id = TedaviRepo.Ekle(t);
        Tedaviler.Add(t);

        TedaviIcinRandevuSenkronla(t);
    }

    private static void TedaviIcinRandevuSenkronla(Tedavi t)
    {
        var doktor = Doktorlar.FirstOrDefault(d => d.AdSoyad == t.DoktorAdSoyad);
        if (doktor == null) return;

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
            _randevuIndeksi[yeni.Id] = yeni;
        }
        catch
        {
        }
    }

    private static string BosSaatBul(int doktorId, DateTime tarih)
    {
        var saatler = TakvimYardimcisi.DoktorunSaatleri(doktorId, tarih);
        if (saatler.Count == 0) saatler = TakvimYardimcisi.TumSaatDilimleri();

        var kullanilan = Randevular
            .Where(r => r.DoktorId == doktorId && r.Tarih.Date == tarih.Date)
            .Select(r => r.Saat)
            .ToHashSet();

        foreach (var s in saatler)
            if (!kullanilan.Contains(s)) return s;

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
