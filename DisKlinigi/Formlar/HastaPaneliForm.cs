using DisKlinigi.Modeller;
using DisKlinigi.Servisler;

namespace DisKlinigi.Formlar;

public partial class HastaPaneliForm : Form
{
    public HastaPaneliForm()
    {
        InitializeComponent();
        if (Oturum.AktifHasta != null)
        {
            lblHosgeldin.Text = $"Hoş geldin, {Oturum.AktifHasta.AdSoyad}";
            lblBilgi.Text = $"TC: {Oturum.AktifHasta.TC}   |   Tel: {Oturum.AktifHasta.Telefon}";
        }
        RandevulariYukle();
        TedavileriYukle();
    }

    private void RandevulariYukle()
    {
        if (Oturum.AktifHasta == null) return;
        var tc = Oturum.AktifHasta.TC;

        dgvRandevular.Rows.Clear();
        var randevular = VeriYonetici.Randevular
            .Where(r => r.HastaTC == tc)
            .OrderByDescending(r => r.Tarih)
            .ThenByDescending(r => r.Saat);

        foreach (var r in randevular)
        {
            int i = dgvRandevular.Rows.Add(
                r.Id, r.Tarih.ToString("dd.MM.yyyy"), r.Saat,
                r.DoktorAdSoyad, r.Sikayet, r.Durum);

            dgvRandevular.Rows[i].DefaultCellStyle.BackColor = r.Durum switch
            {
                RandevuDurumu.Onaylandi => Color.FromArgb(217, 237, 247),
                RandevuDurumu.Tamamlandi => Color.FromArgb(220, 245, 220),
                RandevuDurumu.IptalEdildi => Color.FromArgb(248, 215, 218),
                _ => Color.White
            };
        }

        var aktif = randevular.Count(r => r.Durum == RandevuDurumu.Bekliyor || r.Durum == RandevuDurumu.Onaylandi);
        var gecmis = randevular.Count(r => r.Durum == RandevuDurumu.Tamamlandi);
        lblRandevuOzet.Text = $"Toplam: {randevular.Count()}   |   Aktif: {aktif}   |   Geçmiş: {gecmis}";
    }

    private void TedavileriYukle()
    {
        if (Oturum.AktifHasta == null) return;
        var tc = Oturum.AktifHasta.TC;

        dgvTedaviler.Rows.Clear();
        decimal toplam = 0;
        var tedaviler = VeriYonetici.Tedaviler
            .Where(t => t.HastaTC == tc)
            .OrderByDescending(t => t.Tarih);

        foreach (var t in tedaviler)
        {
            dgvTedaviler.Rows.Add(t.Tarih.ToString("dd.MM.yyyy"),
                t.DoktorAdSoyad, t.TedaviAdi, t.Ucret.ToString("C0"), t.Notlar);
            toplam += t.Ucret;
        }
        lblTedaviOzet.Text = $"{tedaviler.Count()} kayıt   |   Toplam ödenen: {toplam:C0}";
    }

    private void btnYeniRandevu_Click(object? sender, EventArgs e)
    {
        using var f = new RandevuAlForm();
        if (f.ShowDialog(this) == DialogResult.OK)
        {
            RandevulariYukle();
        }
    }

    private void btnIptal_Click(object? sender, EventArgs e)
    {
        if (dgvRandevular.SelectedRows.Count == 0)
        {
            MessageBox.Show("İptal etmek istediğiniz randevuyu seçin.", "Bilgi");
            return;
        }

        var satir = dgvRandevular.SelectedRows[0];
        if (!int.TryParse(satir.Cells[0].Value?.ToString(), out int id)) return;

        var r = VeriYonetici.RandevuBul(id);
        if (r == null) return;

        if (r.Durum == RandevuDurumu.Tamamlandi)
        {
            MessageBox.Show("Tamamlanmış bir randevu iptal edilemez.", "Bilgi");
            return;
        }
        if (r.Durum == RandevuDurumu.IptalEdildi)
        {
            MessageBox.Show("Bu randevu zaten iptal edilmiş.", "Bilgi");
            return;
        }

        if (MessageBox.Show("Randevu iptal edilsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        var eskiDurum = r.Durum;
        r.Durum = RandevuDurumu.IptalEdildi;
        try
        {
            VeriYonetici.RandevuGuncelle(r);
            MessageBox.Show("Randevu iptal edildi.", "Başarılı");
            RandevulariYukle();
        }
        catch (Exception ex)
        {
            r.Durum = eskiDurum;
            MessageBox.Show("Hata: " + ex.Message, "Hata");
        }
    }

    private void btnYenile_Click(object? sender, EventArgs e)
    {
        VeriYonetici.TumVeriyiYukle();
        RandevulariYukle();
        TedavileriYukle();
    }

    private void btnSifreDegistir_Click(object? sender, EventArgs e)
    {
        using var f = new SifreDegistirForm();
        f.ShowDialog(this);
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
