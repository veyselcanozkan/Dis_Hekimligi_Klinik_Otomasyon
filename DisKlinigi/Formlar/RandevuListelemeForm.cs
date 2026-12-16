using DisKlinigi.Modeller;
using DisKlinigi.Servisler;

namespace DisKlinigi.Formlar;

public partial class RandevuListelemeForm : Form
{
    private int? seciliId = null;

    public RandevuListelemeForm()
    {
        InitializeComponent();

        // Yöneticinin başka ekranda yaptığı program/izin değişiklikleri yansısın
        try { VeriYonetici.TumVeriyiYukle(); } catch { }

        cmbHasta.DataSource = VeriYonetici.Hastalar.ToList();
        cmbHasta.DisplayMember = "AdSoyad";
        cmbHasta.ValueMember = "TC";

        cmbDoktor.DataSource = VeriYonetici.Doktorlar.ToList();
        cmbDoktor.DisplayMember = "AdSoyad";
        cmbDoktor.ValueMember = "Id";

        cmbDurum.Items.AddRange(Enum.GetNames(typeof(RandevuDurumu)));
        cmbDurum.SelectedIndex = 0;

        cmbFiltreDurum.Items.Add("Tümü");
        cmbFiltreDurum.Items.AddRange(Enum.GetNames(typeof(RandevuDurumu)));
        cmbFiltreDurum.SelectedIndex = 0;

        dtpTarih.Value = DateTime.Today.AddDays(1);
        dtpFiltreBaslangic.Value = DateTime.Today.AddMonths(-1);
        dtpFiltreBitis.Value = DateTime.Today.AddMonths(1);

        SaatleriYukle();
        RandevulariListele();
        KuyrugaYazdir();
        btnGeriAl.Enabled = VeriYonetici.SilinenRandevular.Count > 0;
    }

    /// <summary>Doktor + tarih'e göre boş saat seçeneklerini ComboBox'a yükler.</summary>
    private void SaatleriYukle()
    {
        cmbSaat.Items.Clear();
        if (cmbDoktor.SelectedItem is not Doktor doktor)
        {
            lblSaatBilgi.Text = "Önce doktor seçin.";
            lblSaatBilgi.ForeColor = Color.Gray;
            return;
        }
        var tarih = dtpTarih.Value.Date;

        if (!TakvimYardimcisi.DoktorCalisiyorMu(doktor.Id, tarih, out var sebep))
        {
            lblSaatBilgi.Text = "⛔  " + sebep;
            lblSaatBilgi.ForeColor = Color.FromArgb(200, 50, 50);
            return;
        }

        var bos = TakvimYardimcisi.BosSaatler(doktor.Id, tarih);
        if (bos.Count == 0)
        {
            lblSaatBilgi.Text = "Bu gün için boş saat yok.";
            lblSaatBilgi.ForeColor = Color.FromArgb(200, 50, 50);
            return;
        }

        foreach (var s in bos) cmbSaat.Items.Add(s);
        cmbSaat.SelectedIndex = 0;

        var prog = VeriYonetici.DoktorCalismaSaatleri.FirstOrDefault(
            s => s.DoktorId == doktor.Id && s.GunNo == TakvimYardimcisi.GunNoBul(tarih));
        if (prog != null)
        {
            lblSaatBilgi.Text = $"📌 {prog.GunAdi} çalışma: {prog.BaslangicSaat}–{prog.BitisSaat}   ({bos.Count} boş slot)";
            lblSaatBilgi.ForeColor = Color.FromArgb(3, 4, 94);
        }
    }

    private void RandevulariListele(IEnumerable<Randevu>? liste = null)
    {
        liste ??= VeriYonetici.Randevular;
        dgvRandevular.Rows.Clear();
        foreach (var r in liste.OrderBy(x => x.Tarih).ThenBy(x => x.Saat))
        {
            int i = dgvRandevular.Rows.Add(
                r.Id, r.Tarih.ToString("dd.MM.yyyy"), r.Saat,
                r.HastaAdSoyad, r.DoktorAdSoyad, r.Sikayet, r.Durum);

            dgvRandevular.Rows[i].DefaultCellStyle.BackColor = r.Durum switch
            {
                RandevuDurumu.Onaylandi => Color.FromArgb(217, 237, 247),
                RandevuDurumu.Tamamlandi => Color.FromArgb(220, 245, 220),
                RandevuDurumu.IptalEdildi => Color.FromArgb(248, 215, 218),
                _ => Color.White
            };
        }
        lblToplam.Text = $"Toplam: {dgvRandevular.Rows.Count} randevu";
    }

    private void KuyrugaYazdir()
    {
        lstKuyruk.Items.Clear();
        int sira = 1;
        var bekleyenler = VeriYonetici.BekleyenRandevular();
        foreach (var r in bekleyenler)
        {
            lstKuyruk.Items.Add($"{sira++}. {r.Tarih:dd.MM} {r.Saat} - {r.HastaAdSoyad}");
        }
        lblKuyrukSayi.Text = $"Bekleyen: {bekleyenler.Count}";
    }

    private void FormuTemizle()
    {
        seciliId = null;
        if (VeriYonetici.Hastalar.Count > 0) cmbHasta.SelectedIndex = 0;
        if (VeriYonetici.Doktorlar.Count > 0) cmbDoktor.SelectedIndex = 0;
        cmbDurum.SelectedIndex = 0;
        dtpTarih.Value = DateTime.Today.AddDays(1);
        SaatleriYukle();
        txtSikayet.Clear();
        btnEkle.Enabled = true;
        btnGuncelle.Enabled = false;
        btnSil.Enabled = false;
    }

    private void btnEkle_Click(object? sender, EventArgs e)
    {
        if (cmbHasta.SelectedItem is not Hasta hasta || cmbDoktor.SelectedItem is not Doktor doktor)
        {
            MessageBox.Show("Hasta ve doktor seçimi zorunludur.", "Hata");
            return;
        }
        if (cmbSaat.SelectedItem == null)
        {
            MessageBox.Show("Doktorun çalışmadığı gün veya tüm saatler dolu. Lütfen başka bir tarih seçin.",
                "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var yeni = new Randevu
        {
            HastaTC = hasta.TC,
            HastaAdSoyad = hasta.AdSoyad,
            DoktorId = doktor.Id,
            DoktorAdSoyad = doktor.AdSoyad,
            Tarih = dtpTarih.Value.Date,
            Saat = cmbSaat.SelectedItem.ToString()!,
            Sikayet = txtSikayet.Text.Trim(),
            Durum = Enum.Parse<RandevuDurumu>(cmbDurum.SelectedItem!.ToString()!)
        };

        try
        {
            VeriYonetici.RandevuEkle(yeni);
            MessageBox.Show("Randevu eklendi.", "Başarılı");
            FormuTemizle();
            RandevulariListele();
            KuyrugaYazdir();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnGuncelle_Click(object? sender, EventArgs e)
    {
        if (seciliId == null) return;
        var randevu = VeriYonetici.RandevuBul(seciliId.Value);
        if (randevu == null) return;

        if (cmbSaat.SelectedItem == null)
        {
            MessageBox.Show("Geçerli bir saat seçin.", "Uyarı");
            return;
        }

        var eski = (randevu.HastaTC, randevu.HastaAdSoyad, randevu.DoktorId, randevu.DoktorAdSoyad,
                    randevu.Tarih, randevu.Saat, randevu.Sikayet, randevu.Durum);

        if (cmbHasta.SelectedItem is Hasta hasta)
        {
            randevu.HastaTC = hasta.TC;
            randevu.HastaAdSoyad = hasta.AdSoyad;
        }
        if (cmbDoktor.SelectedItem is Doktor doktor)
        {
            randevu.DoktorId = doktor.Id;
            randevu.DoktorAdSoyad = doktor.AdSoyad;
        }
        randevu.Tarih = dtpTarih.Value.Date;
        randevu.Saat = cmbSaat.SelectedItem.ToString()!;
        randevu.Sikayet = txtSikayet.Text.Trim();
        randevu.Durum = Enum.Parse<RandevuDurumu>(cmbDurum.SelectedItem!.ToString()!);

        try
        {
            VeriYonetici.RandevuGuncelle(randevu);
            MessageBox.Show("Randevu güncellendi.", "Başarılı");
            FormuTemizle();
            RandevulariListele();
            KuyrugaYazdir();
        }
        catch (Exception ex)
        {
            (randevu.HastaTC, randevu.HastaAdSoyad, randevu.DoktorId, randevu.DoktorAdSoyad,
             randevu.Tarih, randevu.Saat, randevu.Sikayet, randevu.Durum) = eski;
            MessageBox.Show("Randevu güncellenemedi: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        if (seciliId == null) return;
        if (MessageBox.Show("Randevu silinecek. Onaylıyor musunuz?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        try
        {
            VeriYonetici.RandevuSil(seciliId.Value);
            btnGeriAl.Enabled = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        FormuTemizle();
        RandevulariListele();
        KuyrugaYazdir();
    }

    private void btnGeriAl_Click(object? sender, EventArgs e)
    {
        try
        {
            var r = VeriYonetici.SonSilinenRandevuyuGeriAl();
            if (r != null)
            {
                MessageBox.Show(
                    $"Randevu geri yüklendi:\n\n{r.HastaAdSoyad} / {r.DoktorAdSoyad}\n" +
                    $"{r.Tarih:dd.MM.yyyy} {r.Saat}  ({r.Durum})",
                    "Geri Alındı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RandevulariListele();
                KuyrugaYazdir();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Randevu geri alınamadı: " + ex.Message, "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        btnGeriAl.Enabled = VeriYonetici.SilinenRandevular.Count > 0;
    }

    private void btnSiradakiCagir_Click(object? sender, EventArgs e)
    {
        var siradaki = VeriYonetici.KuyrukdanSiradakiCagir();
        if (siradaki == null)
        {
            MessageBox.Show("Sırada bekleyen randevu yok.", "Bilgi");
            return;
        }

        MessageBox.Show(
            $"Sıradaki hasta çağrıldı:\n\n{siradaki.HastaAdSoyad}\n" +
            $"Doktor: {siradaki.DoktorAdSoyad}\n" +
            $"Saat: {siradaki.Tarih:dd.MM.yyyy} {siradaki.Saat}",
            "Sıradaki Hasta", MessageBoxButtons.OK, MessageBoxIcon.Information);

        RandevulariListele();
        KuyrugaYazdir();
    }

    private void btnFiltrele_Click(object? sender, EventArgs e)
    {
        var sonuclar = VeriYonetici.Randevular.AsEnumerable();

        var bas = dtpFiltreBaslangic.Value.Date;
        var bit = dtpFiltreBitis.Value.Date;
        sonuclar = sonuclar.Where(r => r.Tarih >= bas && r.Tarih <= bit);

        var durumStr = cmbFiltreDurum.SelectedItem?.ToString() ?? "Tümü";
        if (durumStr != "Tümü")
        {
            var durum = Enum.Parse<RandevuDurumu>(durumStr);
            sonuclar = sonuclar.Where(r => r.Durum == durum);
        }

        if (!string.IsNullOrWhiteSpace(txtAra.Text))
        {
            var k = txtAra.Text.ToLower();
            sonuclar = sonuclar.Where(r =>
                r.HastaAdSoyad.ToLower().Contains(k) ||
                r.DoktorAdSoyad.ToLower().Contains(k) ||
                r.Sikayet.ToLower().Contains(k));
        }

        RandevulariListele(sonuclar);
    }

    private void btnTumunuGoster_Click(object? sender, EventArgs e)
    {
        txtAra.Clear();
        cmbFiltreDurum.SelectedIndex = 0;
        RandevulariListele();
    }

    private void dgvRandevular_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var idStr = dgvRandevular.Rows[e.RowIndex].Cells[0].Value?.ToString();
        if (!int.TryParse(idStr, out int id)) return;

        var r = VeriYonetici.RandevuBul(id);
        if (r == null) return;

        seciliId = r.Id;
        cmbHasta.SelectedValue = r.HastaTC;
        cmbDoktor.SelectedValue = r.DoktorId;
        dtpTarih.Value = r.Tarih;
        SaatleriYukle();
        // Mevcut saati seçeneklere zorla ekle (boş listede yoksa da gözüksün)
        if (!cmbSaat.Items.Contains(r.Saat))
            cmbSaat.Items.Insert(0, r.Saat);
        cmbSaat.SelectedItem = r.Saat;
        txtSikayet.Text = r.Sikayet;
        cmbDurum.SelectedItem = r.Durum.ToString();

        btnEkle.Enabled = false;
        btnGuncelle.Enabled = true;
        btnSil.Enabled = true;
    }

    private void btnYeni_Click(object? sender, EventArgs e) => FormuTemizle();
}
