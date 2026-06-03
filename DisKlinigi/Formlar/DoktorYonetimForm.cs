using DisKlinigi.Modeller;
using DisKlinigi.Servisler;
using DisKlinigi.Veritabani;

namespace DisKlinigi.Formlar;

public partial class DoktorYonetimForm : Form
{
    private int? seciliId;

    private static readonly string[] Uzmanliklar = {
        "Ortodonti",
        "Endodonti",
        "Cerrahi",
        "Protez",
        "Pedodonti (Çocuk Diş Hekimliği)",
        "Periodontoloji",
        "Ağız, Diş ve Çene Cerrahisi",
        "Restoratif Diş Tedavisi",
        "Genel Diş Hekimi",
        "İmplantoloji"
    };

    public DoktorYonetimForm()
    {
        InitializeComponent();
        cmbUzmanlik.Items.AddRange(Uzmanliklar);
        cmbUzmanlik.SelectedIndex = 0;
        DoktorlariListele();
    }

    private void DoktorlariListele(IEnumerable<Doktor>? liste = null)
    {
        liste ??= VeriYonetici.Doktorlar;
        dgvDoktorlar.Rows.Clear();
        foreach (var d in liste.OrderBy(x => x.Ad))
        {
            int aktif = 0, gecmis = 0;
            try
            {
                aktif = VeriYonetici.Randevular.Count(r => r.DoktorId == d.Id
                    && r.Durum != RandevuDurumu.Tamamlandi && r.Durum != RandevuDurumu.IptalEdildi);
                gecmis = VeriYonetici.Randevular.Count(r => r.DoktorId == d.Id);
            }
            catch { }

            dgvDoktorlar.Rows.Add(d.Id, d.AdSoyad, d.Uzmanlik, d.KullaniciAdi, aktif, gecmis);
        }
        lblToplam.Text = $"Toplam {dgvDoktorlar.Rows.Count} doktor";
    }

    private void FormuTemizle()
    {
        seciliId = null;
        txtAd.Clear();
        txtSoyad.Clear();
        txtKullaniciAdi.Clear();
        txtSifre.Text = "1234";
        if (cmbUzmanlik.Items.Count > 0) cmbUzmanlik.SelectedIndex = 0;
        btnEkle.Enabled = true;
        btnGuncelle.Enabled = false;
        btnSil.Enabled = false;
        lblDurum.Text = "Yeni doktor ekleme modu";
        lblDurum.ForeColor = Color.FromArgb(40, 167, 69);
    }

    private bool GirdileriDogrula()
    {
        if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
        {
            MessageBox.Show("Ad ve Soyad zorunludur.", "Uyarı"); return false;
        }
        if (cmbUzmanlik.SelectedItem == null && string.IsNullOrWhiteSpace(cmbUzmanlik.Text))
        {
            MessageBox.Show("Uzmanlık seçin veya yazın.", "Uyarı"); return false;
        }
        if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || txtKullaniciAdi.Text.Length < 3)
        {
            MessageBox.Show("Kullanıcı adı en az 3 karakter olmalı.", "Uyarı");
            txtKullaniciAdi.Focus();
            return false;
        }
        if (txtSifre.Text.Length < 4)
        {
            MessageBox.Show("Şifre en az 4 karakter olmalı.", "Uyarı");
            txtSifre.Focus();
            return false;
        }
        return true;
    }

    private void btnEkle_Click(object? sender, EventArgs e)
    {
        if (!GirdileriDogrula()) return;
        var yeni = new Doktor
        {
            Ad = txtAd.Text.Trim(),
            Soyad = txtSoyad.Text.Trim(),
            Uzmanlik = cmbUzmanlik.Text.Trim(),
            KullaniciAdi = txtKullaniciAdi.Text.Trim().ToLower(),
            Sifre = txtSifre.Text.Trim()
        };
        try
        {
            VeriYonetici.DoktorEkle(yeni);
            MessageBox.Show(
                $"{yeni.AdSoyad} eklendi.\n\n" +
                $"Kullanıcı Adı: {yeni.KullaniciAdi}\n" +
                $"Şifre: {yeni.Sifre}\n\n" +
                "Varsayılan çalışma saatleri Pzt-Cum 09:00-17:00 olarak ayarlandı. " +
                "Doktor Programı ekranından değiştirebilirsiniz.",
                "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FormuTemizle();
            DoktorlariListele();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Hata: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnGuncelle_Click(object? sender, EventArgs e)
    {
        if (seciliId == null) return;
        if (!GirdileriDogrula()) return;

        var d = VeriYonetici.DoktorBul(seciliId.Value);
        if (d == null) return;
        d.Ad = txtAd.Text.Trim();
        d.Soyad = txtSoyad.Text.Trim();
        d.Uzmanlik = cmbUzmanlik.Text.Trim();
        d.KullaniciAdi = txtKullaniciAdi.Text.Trim().ToLower();
        d.Sifre = txtSifre.Text.Trim();

        try
        {
            VeriYonetici.DoktorGuncelle(d);
            MessageBox.Show("Doktor bilgileri güncellendi.", "Başarılı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            FormuTemizle();
            DoktorlariListele();
        }
        catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        if (seciliId == null) return;
        var d = VeriYonetici.DoktorBul(seciliId.Value);
        if (d == null) return;

        int aktif = VeriYonetici.Randevular.Count(r => r.DoktorId == d.Id
            && r.Durum != RandevuDurumu.Tamamlandi && r.Durum != RandevuDurumu.IptalEdildi);
        int tum = VeriYonetici.Randevular.Count(r => r.DoktorId == d.Id);

        if (aktif > 0)
        {
            var sec = MessageBox.Show(
                $"{d.AdSoyad} doktorunun {aktif} adet aktif randevusu var.\n\n" +
                "EVET → tüm randevuları + tedavi geçmişi de silinsin\n" +
                "HAYIR → işlemi iptal et",
                "Aktif randevu uyarısı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (sec != DialogResult.Yes) return;
            try
            {
                VeriYonetici.DoktorSil(d.Id, randevulariSil: true);
                MessageBox.Show("Doktor ve tüm randevuları silindi.", "Başarılı");
                FormuTemizle();
                VeriYonetici.TumVeriyiYukle();
                DoktorlariListele();
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            return;
        }

        var onay = MessageBox.Show(
            $"{d.AdSoyad} silinecek.\n" +
            $"(Geçmiş randevu sayısı: {tum})\n\n" +
            "Devam edilsin mi?",
            "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (onay != DialogResult.Yes) return;

        try
        {
            // Tamamlanmış/iptal randevular var ama "aktif" yok — yine de FK için silmemiz gerekir
            VeriYonetici.DoktorSil(d.Id, randevulariSil: tum > 0);
            MessageBox.Show("Doktor silindi.", "Başarılı");
            FormuTemizle();
            VeriYonetici.TumVeriyiYukle();
            DoktorlariListele();
        }
        catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
    }

    private void btnTemizle_Click(object? sender, EventArgs e) => FormuTemizle();

    private void dgvDoktorlar_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (!int.TryParse(dgvDoktorlar.Rows[e.RowIndex].Cells[0].Value?.ToString(), out int id)) return;
        var d = VeriYonetici.DoktorBul(id);
        if (d == null) return;

        seciliId = d.Id;
        txtAd.Text = d.Ad;
        txtSoyad.Text = d.Soyad;
        cmbUzmanlik.Text = d.Uzmanlik;
        txtKullaniciAdi.Text = d.KullaniciAdi;
        txtSifre.Text = d.Sifre;

        btnEkle.Enabled = false;
        btnGuncelle.Enabled = true;
        btnSil.Enabled = true;
        lblDurum.Text = $"Düzenleniyor: {d.AdSoyad}";
        lblDurum.ForeColor = Color.FromArgb(255, 152, 0);
    }

    private void txtAra_TextChanged(object? sender, EventArgs e)
    {
        var k = txtAra.Text.Trim().ToLower();
        if (string.IsNullOrEmpty(k))
        {
            DoktorlariListele();
            return;
        }
        DoktorlariListele(VeriYonetici.Doktorlar.Where(d =>
            d.Ad.ToLower().Contains(k) ||
            d.Soyad.ToLower().Contains(k) ||
            d.Uzmanlik.ToLower().Contains(k) ||
            d.KullaniciAdi.ToLower().Contains(k)));
    }

    private void chkSifreGoster_CheckedChanged(object? sender, EventArgs e)
    {
        txtSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
    }

    private void btnKullaniciAdiUret_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
        {
            MessageBox.Show("Önce ad ve soyad girin.", "Uyarı"); return;
        }
        var ad = TurkceKarakterDuzeltme(txtAd.Text.Trim());
        var soyad = TurkceKarakterDuzeltme(txtSoyad.Text.Trim());
        var onerilen = (ad.Substring(0, 1) + soyad).ToLower().Replace(" ", "");
        txtKullaniciAdi.Text = onerilen;
    }

    private static string TurkceKarakterDuzeltme(string s)
    {
        return s
            .Replace('ç', 'c').Replace('Ç', 'C')
            .Replace('ğ', 'g').Replace('Ğ', 'G')
            .Replace('ı', 'i').Replace('İ', 'I')
            .Replace('ö', 'o').Replace('Ö', 'O')
            .Replace('ş', 's').Replace('Ş', 'S')
            .Replace('ü', 'u').Replace('Ü', 'U');
    }

    private void btnKapat_Click(object? sender, EventArgs e) => Close();
}
