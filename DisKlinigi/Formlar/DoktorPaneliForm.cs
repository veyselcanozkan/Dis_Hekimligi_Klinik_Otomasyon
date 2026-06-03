using DisKlinigi.Modeller;
using DisKlinigi.Servisler;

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

        var saatler = TakvimYardimcisi.TumSaatDilimleri();
        foreach (var saat in saatler)
        {
            int r = dgvTakvim.Rows.Add();
            dgvTakvim.Rows[r].Cells[0].Value = saat;

            for (int i = 0; i < 7; i++)
            {
                var gun = haftaBasi.AddDays(i);
                var hucre = dgvTakvim.Rows[r].Cells[i + 1];

                if (!TakvimYardimcisi.CalismaGunuMu(gun))
                {
                    hucre.Style.BackColor = Color.FromArgb(233, 236, 239);
                    hucre.Style.ForeColor = Color.Gray;
                    hucre.Value = "—";
                    continue;
                }

                var randevu = TakvimYardimcisi.RandevuBul(id, gun, saat);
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
        var r = VeriYonetici.Randevular.FirstOrDefault(x => x.Id == id);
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
        var r = VeriYonetici.Randevular.FirstOrDefault(x => x.Id == id);
        if (r == null) return;

        r.Durum = RandevuDurumu.Onaylandi;
        try
        {
            VeriYonetici.RandevuGuncelle(r);
            BugunuYukle();
            IstatistikleriYukle();
        }
        catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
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

        var r = VeriYonetici.Randevular.FirstOrDefault(x => x.Id == id);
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
