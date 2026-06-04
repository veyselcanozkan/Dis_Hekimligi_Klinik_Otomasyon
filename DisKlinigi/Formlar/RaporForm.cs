using DisKlinigi.Modeller;
using DisKlinigi.Servisler;

namespace DisKlinigi.Formlar;

public partial class RaporForm : Form
{
    public RaporForm()
    {
        InitializeComponent();

        // Veritabanından en güncel veriyi al — doktor demin tamamladıysa hemen yansır
        try { VeriYonetici.TumVeriyiYukle(); } catch { }

        // Geniş varsayılan aralık (geçen ay başı → bugün) — yeni eklenen tedavileri kaçırmasın
        dtpBaslangic.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-1);
        dtpBitis.Value = DateTime.Today;
        RaporuYenile();
    }

    private (DateTime bas, DateTime bit) Aralik() =>
        (dtpBaslangic.Value.Date, dtpBitis.Value.Date);

    private void btnYenile_Click(object? sender, EventArgs e) => RaporuYenile();
    private void btnBuAy_Click(object? sender, EventArgs e)
    {
        dtpBaslangic.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        dtpBitis.Value = DateTime.Today;
        RaporuYenile();
    }
    private void btnGecenAy_Click(object? sender, EventArgs e)
    {
        var ay = DateTime.Today.AddMonths(-1);
        dtpBaslangic.Value = new DateTime(ay.Year, ay.Month, 1);
        dtpBitis.Value = new DateTime(ay.Year, ay.Month, DateTime.DaysInMonth(ay.Year, ay.Month));
        RaporuYenile();
    }
    private void btnBuYil_Click(object? sender, EventArgs e)
    {
        dtpBaslangic.Value = new DateTime(DateTime.Today.Year, 1, 1);
        dtpBitis.Value = DateTime.Today;
        RaporuYenile();
    }

    private void RaporuYenile()
    {
        // Her yenilemede DB'den son halini al
        try { VeriYonetici.TumVeriyiYukle(); } catch { }

        var (bas, bit) = Aralik();
        lblAralik.Text = $"Aralık: {bas:dd.MM.yyyy} — {bit:dd.MM.yyyy}";

        var randevular = VeriYonetici.Randevular
            .Where(r => r.Tarih.Date >= bas && r.Tarih.Date <= bit).ToList();
        var tedaviler = VeriYonetici.Tedaviler
            .Where(t => t.Tarih.Date >= bas && t.Tarih.Date <= bit).ToList();

        // Genel istatistik
        var tamamlananRandevular = randevular.Where(r => r.Durum == RandevuDurumu.Tamamlandi).ToList();
        int tamamlananHastaSayisi = tamamlananRandevular.Select(r => r.HastaTC).Distinct().Count();
        decimal toplamGelir = tedaviler.Sum(t => t.Ucret);

        lblToplamRandevu.Text = randevular.Count.ToString();
        lblTamamlanan.Text = tamamlananRandevular.Count.ToString();
        lblIptal.Text = randevular.Count(r => r.Durum == RandevuDurumu.IptalEdildi).ToString();
        lblToplamGelir.Text = toplamGelir.ToString("C0");
        lblTamamlananHasta.Text = tamamlananHastaSayisi.ToString();

        // Doktor raporu
        DoktorRaporunuYukle(randevular, tedaviler);

        // Hasta raporu
        HastaRaporunuYukle(randevular, tedaviler);

        // Aylık dağılım
        AylikDagilimiYukle(randevular, tedaviler);

        // Tedavi türü
        TedaviTuruRaporunuYukle(tedaviler);
    }

    private void DoktorRaporunuYukle(List<Randevu> randevular, List<Tedavi> tedaviler)
    {
        dgvDoktor.Rows.Clear();
        foreach (var d in VeriYonetici.Doktorlar)
        {
            var rs = randevular.Where(r => r.DoktorId == d.Id).ToList();
            var ts = tedaviler.Where(t => t.DoktorAdSoyad == d.AdSoyad).ToList();

            int toplam = rs.Count;
            int tamamlanan = rs.Count(r => r.Durum == RandevuDurumu.Tamamlandi);
            int iptal = rs.Count(r => r.Durum == RandevuDurumu.IptalEdildi);
            decimal gelir = ts.Sum(t => t.Ucret);
            int benzersizHasta = rs.Select(r => r.HastaTC).Distinct().Count();

            dgvDoktor.Rows.Add(d.AdSoyad, d.Uzmanlik, toplam, tamamlanan, iptal,
                benzersizHasta, gelir.ToString("C0"));
        }

        // Toplam satırı
        if (VeriYonetici.Doktorlar.Count > 0)
        {
            int idx = dgvDoktor.Rows.Add("TOPLAM", "",
                randevular.Count,
                randevular.Count(r => r.Durum == RandevuDurumu.Tamamlandi),
                randevular.Count(r => r.Durum == RandevuDurumu.IptalEdildi),
                randevular.Select(r => r.HastaTC).Distinct().Count(),
                tedaviler.Sum(t => t.Ucret).ToString("C0"));
            dgvDoktor.Rows[idx].DefaultCellStyle.BackColor = Color.FromArgb(202, 240, 248);
            dgvDoktor.Rows[idx].DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }
    }

    private void HastaRaporunuYukle(List<Randevu> randevular, List<Tedavi> tedaviler)
    {
        dgvHasta.Rows.Clear();
        var gruplar = randevular.GroupBy(r => r.HastaTC)
            .Select(g => new
            {
                TC = g.Key,
                AdSoyad = g.First().HastaAdSoyad,
                Toplam = g.Count(),
                Tamamlanan = g.Count(r => r.Durum == RandevuDurumu.Tamamlandi),
                Iptal = g.Count(r => r.Durum == RandevuDurumu.IptalEdildi),
                Harcama = tedaviler.Where(t => t.HastaTC == g.Key).Sum(t => t.Ucret)
            })
            .OrderByDescending(x => x.Harcama)
            .ToList();

        foreach (var h in gruplar)
        {
            dgvHasta.Rows.Add(h.TC, h.AdSoyad, h.Toplam, h.Tamamlanan, h.Iptal, h.Harcama.ToString("C0"));
        }
    }

    private void AylikDagilimiYukle(List<Randevu> randevular, List<Tedavi> tedaviler)
    {
        dgvAylik.Rows.Clear();
        var gruplar = randevular.GroupBy(r => new { r.Tarih.Year, r.Tarih.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month).ToList();

        foreach (var g in gruplar)
        {
            var ayAdi = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMMM yyyy");
            int top = g.Count();
            int tam = g.Count(r => r.Durum == RandevuDurumu.Tamamlandi);
            decimal gelir = tedaviler
                .Where(t => t.Tarih.Year == g.Key.Year && t.Tarih.Month == g.Key.Month)
                .Sum(t => t.Ucret);
            dgvAylik.Rows.Add(ayAdi, top, tam, gelir.ToString("C0"));
        }
    }

    private void TedaviTuruRaporunuYukle(List<Tedavi> tedaviler)
    {
        dgvTedaviTuru.Rows.Clear();
        var gruplar = tedaviler.GroupBy(t => t.TedaviAdi)
            .Select(g => new
            {
                Tedavi = g.Key,
                Adet = g.Count(),
                Toplam = g.Sum(t => t.Ucret),
                Ortalama = g.Average(t => t.Ucret)
            })
            .OrderByDescending(x => x.Toplam)
            .ToList();

        foreach (var t in gruplar)
        {
            dgvTedaviTuru.Rows.Add(t.Tedavi, t.Adet, t.Toplam.ToString("C0"), t.Ortalama.ToString("C0"));
        }
    }

    private void btnKapat_Click(object? sender, EventArgs e) => Close();
}
