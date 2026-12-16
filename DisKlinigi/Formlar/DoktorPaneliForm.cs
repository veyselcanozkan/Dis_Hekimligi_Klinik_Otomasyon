using DisKlinigi.Modeller;
using DisKlinigi.Servisler;
using DisKlinigi.Veritabani;

namespace DisKlinigi.Formlar;

public partial class DoktorPaneliForm : Form
{
    private DateTime haftaBasi;

    public DoktorPaneliForm()
    {
        InitializeComponent();

        if (Oturum.AktifDoktor != null)
        {
            lblHosgeldin.Text = $"Hoş geldin, {Oturum.AktifDoktor.AdSoyad}";
            lblBilgi.Text = $"Uzmanlık: {Oturum.AktifDoktor.Uzmanlik}   |   Kullanıcı: {Oturum.AktifDoktor.KullaniciAdi}";
        }

        haftaBasi = HaftaBasiBul(DateTime.Today);
        BugunuYukle();
        TakvimiYukle();
        IstatistikleriYukle();
    }

    private static DateTime HaftaBasiBul(DateTime tarih)
    {
        int gun = (int)tarih.DayOfWeek;
        if (gun == 0) gun = 7;
        return tarih.AddDays(1 - gun);
    }

    private void IstatistikleriYukle()
    {
        if (Oturum.AktifDoktor == null) return;
        var id = Oturum.AktifDoktor.Id;

        var bugun = VeriYonetici.Randevular.Count(r => r.DoktorId == id && r.Tarih.Date == DateTime.Today);
        var buHafta = VeriYonetici.Randevular.Count(r => r.DoktorId == id
            && r.Tarih.Date >= haftaBasi && r.Tarih.Date < haftaBasi.AddDays(7));
        var bekleyen = VeriYonetici.Randevular.Count(r => r.DoktorId == id && r.Durum == RandevuDurumu.Bekliyor);
        var tamamlanan = VeriYonetici.Randevular.Count(r => r.DoktorId == id && r.Durum == RandevuDurumu.Tamamlandi);

        lblIstBugun.Text = bugun.ToString();
        lblIstHafta.Text = buHafta.ToString();
        lblIstBekleyen.Text = bekleyen.ToString();
        lblIstTamamlanan.Text = tamamlanan.ToString();
    }

    private void BugunuYukle()
    {
        if (Oturum.AktifDoktor == null) return;
        var id = Oturum.AktifDoktor.Id;
        var bugun = DateTime.Today;

        dgvBugun.Rows.Clear();
        var liste = VeriYonetici.Randevular
            .Where(r => r.DoktorId == id && r.Tarih.Date == bugun)
            .OrderBy(r => r.Saat);

        foreach (var r in liste)
        {
            int i = dgvBugun.Rows.Add(r.Id, r.Saat, r.HastaAdSoyad, r.Sikayet, r.Durum);
            dgvBugun.Rows[i].DefaultCellStyle.BackColor = r.Durum switch
            {
                RandevuDurumu.Onaylandi => Color.FromArgb(217, 237, 247),
                RandevuDurumu.Tamamlandi => Color.FromArgb(220, 245, 220),
                RandevuDurumu.IptalEdildi => Color.FromArgb(248, 215, 218),
                _ => Color.White
            };
        }

        lblBugunSayi.Text = $"Bugün {liste.Count()} randevu — {bugun:dd MMMM yyyy dddd}";
    }

    private void TakvimiYukle()
    {
        if (Oturum.AktifDoktor == null) return;
        var id = Oturum.AktifDoktor.Id;

        lblHaftaBilgi.Text = $"{haftaBasi:dd MMM} – {haftaBasi.AddDays(6):dd MMM yyyy}";

        dgvTakvim.Rows.Clear();
        dgvTakvim.Columns.Clear();
        dgvTakvim.Columns.Add("Saat", "Saat");
        dgvTakvim.Columns["Saat"]!.Width = 70;
        dgvTakvim.Columns["Saat"]!.DefaultCellStyle.BackColor = Color.FromArgb(202, 240, 248);
        dgvTakvim.Columns["Saat"]!.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

        string[] gunAdlari = { "Pzt", "Sal", "Çar", "Per", "Cum", "Cmt", "Paz" };
        for (int i = 0; i < 7; i++)
        {
            var gun = haftaBasi.AddDays(i);
            var ad = $"{gunAdlari[i]}\n{gun:dd.MM}";
            dgvTakvim.Columns.Add("g" + i, ad);
            var col = dgvTakvim.Columns["g" + i]!;
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            if (gun.Date == DateTime.Today)
                col.HeaderCell.Style.BackColor = Color.FromArgb(255, 230, 100);
        }

        var gunCalisiyor = new bool[7];
        var gunIzinli = new bool[7];
        var gunSaatleri = new HashSet<string>[7];
        var tumSaatler = new SortedSet<string>(StringComparer.Ordinal);

        for (int i = 0; i < 7; i++)
        {
            var gun = haftaBasi.AddDays(i);
            gunCalisiyor[i] = TakvimYardimcisi.DoktorCalisiyorMu(id, gun, out _);
            try { gunIzinli[i] = !gunCalisiyor[i] && DoktorProgramRepo.DoktorIzinliMi(id, gun); }
            catch { gunIzinli[i] = false; }
            gunSaatleri[i] = gunCalisiyor[i]
                ? TakvimYardimcisi.DoktorunSaatleri(id, gun).ToHashSet()
                : new HashSet<string>();
            tumSaatler.UnionWith(gunSaatleri[i]);
        }

        var haftaSonu = haftaBasi.AddDays(7);
        var haftaRandevulari = VeriYonetici.Randevular
            .Where(x => x.DoktorId == id && x.Tarih.Date >= haftaBasi.Date && x.Tarih.Date < haftaSonu.Date
                        && x.Durum != RandevuDurumu.IptalEdildi)
            .GroupBy(x => (Gun: (x.Tarih.Date - haftaBasi.Date).Days, x.Saat))
            .ToDictionary(g => g.Key, g => g.First());
        tumSaatler.UnionWith(haftaRandevulari.Keys.Select(k => k.Saat));

        if (tumSaatler.Count == 0)
            tumSaatler.UnionWith(TakvimYardimcisi.TumSaatDilimleri());

        foreach (var saat in tumSaatler)
        {
            int r = dgvTakvim.Rows.Add();
            dgvTakvim.Rows[r].Cells[0].Value = saat;

            for (int i = 0; i < 7; i++)
            {
                var hucre = dgvTakvim.Rows[r].Cells[i + 1];
                haftaRandevulari.TryGetValue((i, saat), out var randevu);

                if (randevu == null && !gunSaatleri[i].Contains(saat))
                {
                    hucre.Style.BackColor = gunIzinli[i] ? Color.FromArgb(255, 236, 210) : Color.FromArgb(233, 236, 239);
                    hucre.Style.ForeColor = Color.Gray;
                    hucre.Value = gunIzinli[i] ? "İzinli" : "—";
                    continue;
                }

                if (randevu != null)
                {
                    hucre.Value = randevu.HastaAdSoyad;
                    hucre.Tag = randevu.Id;
                    hucre.Style.BackColor = randevu.Durum switch
                    {
                        RandevuDurumu.Tamamlandi => Color.FromArgb(220, 245, 220),
                        RandevuDurumu.IptalEdildi => Color.FromArgb(248, 215, 218),
                        RandevuDurumu.Onaylandi => Color.FromArgb(217, 237, 247),
                        _ => Color.FromArgb(255, 243, 205)
                    };
                    hucre.Style.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                }
                else
                {
                    hucre.Value = "";
                    hucre.Style.BackColor = Color.White;
                }
            }
        }
    }

    private void btnOncekiHafta_Click(object? sender, EventArgs e)
    {
        haftaBasi = haftaBasi.AddDays(-7);
        TakvimiYukle();
    }

    private void btnSonrakiHafta_Click(object? sender, EventArgs e)
    {
        haftaBasi = haftaBasi.AddDays(7);
        TakvimiYukle();
    }

    private void btnBuHafta_Click(object? sender, EventArgs e)
    {
        haftaBasi = HaftaBasiBul(DateTime.Today);
        TakvimiYukle();
    }

    private void btnTamamla_Click(object? sender, EventArgs e)
    {
        if (dgvBugun.SelectedRows.Count == 0)
        {
            MessageBox.Show("Tamamlanacak randevuyu seçin.", "Bilgi");
            return;
        }
        if (!int.TryParse(dgvBugun.SelectedRows[0].Cells[0].Value?.ToString(), out int id)) return;
        var r = VeriYonetici.RandevuBul(id);
        if (r == null) return;

        if (r.Durum == RandevuDurumu.Tamamlandi)
        {
            MessageBox.Show("Bu randevu zaten tamamlanmış.", "Bilgi");
            return;
        }
        if (r.Durum == RandevuDurumu.IptalEdildi)
        {
            MessageBox.Show("İptal edilmiş bir randevu tamamlanamaz.", "Uyarı");
            return;
        }

        // Tedavi kodu + ücret ekranını aç
        using var form = new RandevuTamamlaForm(r);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            BugunuYukle();
            TakvimiYukle();
            IstatistikleriYukle();
        }
    }

    private void btnOnayla_Click(object? sender, EventArgs e)
    {
        if (dgvBugun.SelectedRows.Count == 0) return;
        if (!int.TryParse(dgvBugun.SelectedRows[0].Cells[0].Value?.ToString(), out int id)) return;
        var r = VeriYonetici.RandevuBul(id);
        if (r == null) return;

        if (r.Durum != RandevuDurumu.Bekliyor)
        {
            MessageBox.Show(r.Durum switch
            {
                RandevuDurumu.Onaylandi => "Bu randevu zaten onaylanmış.",
                RandevuDurumu.Tamamlandi => "Tamamlanmış bir randevu onaylanamaz.",
                _ => "İptal edilmiş bir randevu onaylanamaz."
            }, "Uyarı");
            return;
        }

        r.Durum = RandevuDurumu.Onaylandi;
        try
        {
            VeriYonetici.RandevuGuncelle(r);
            BugunuYukle();
            TakvimiYukle();
            IstatistikleriYukle();
        }
        catch (Exception ex)
        {
            r.Durum = RandevuDurumu.Bekliyor;
            MessageBox.Show("Hata: " + ex.Message);
        }
    }

    private void btnYenile_Click(object? sender, EventArgs e)
    {
        VeriYonetici.TumVeriyiYukle();
        BugunuYukle();
        TakvimiYukle();
        IstatistikleriYukle();
    }

    private void dgvTakvim_CellMouseDoubleClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex <= 0) return;
        var hucre = dgvTakvim.Rows[e.RowIndex].Cells[e.ColumnIndex];
        if (hucre.Tag is not int id) return;

        var r = VeriYonetici.RandevuBul(id);
        if (r == null) return;

        MessageBox.Show(
            $"Hasta: {r.HastaAdSoyad}\n" +
            $"TC: {r.HastaTC}\n" +
            $"Tarih: {r.Tarih:dd.MM.yyyy} {r.Saat}\n" +
            $"Şikayet: {r.Sikayet}\n" +
            $"Durum: {r.Durum}",
            "Randevu Detayı", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnCikis_Click(object? sender, EventArgs e)
    {
        if (MessageBox.Show("Çıkış yapmak istediğinize emin misiniz?", "Onay",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            Close();
        }
    }
}
