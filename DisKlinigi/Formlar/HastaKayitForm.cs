using DisKlinigi.Modeller;
using DisKlinigi.Servisler;

namespace DisKlinigi.Formlar;

public partial class HastaKayitForm : Form
{
    private string? seciliTC = null;

    public HastaKayitForm()
    {
        InitializeComponent();
        cmbCinsiyet.Items.AddRange(new[] { "Erkek", "Kadın", "Belirtilmedi" });
        cmbCinsiyet.SelectedIndex = 0;
        dtpDogumTarihi.MaxDate = DateTime.Today;
        dtpDogumTarihi.Value = new DateTime(1995, 1, 1);
        HastalariListele();
    }

    private void HastalariListele(IEnumerable<Hasta>? liste = null)
    {
        liste ??= VeriYonetici.Hastalar;

        dgvHastalar.Rows.Clear();
        foreach (var h in liste.OrderBy(x => x.Ad))
        {
            dgvHastalar.Rows.Add(h.TC, h.Ad, h.Soyad, h.Telefon,
                h.DogumTarihi.ToString("dd.MM.yyyy"), h.Yas, h.Cinsiyet, h.Adres);
        }
        lblToplam.Text = $"Listelenen: {dgvHastalar.Rows.Count}   |   Toplam Hasta: {VeriYonetici.Hastalar.Count}";
    }

    private void FormuTemizle()
    {
        txtTC.Clear();
        txtAd.Clear();
        txtSoyad.Clear();
        txtTelefon.Clear();
        txtAdres.Clear();
        dtpDogumTarihi.Value = new DateTime(1995, 1, 1);
        cmbCinsiyet.SelectedIndex = 0;
        txtTC.ReadOnly = false;
        seciliTC = null;
        btnEkle.Text = "+ Ekle";
        btnGuncelle.Enabled = false;
        btnSil.Enabled = false;
        txtAra.Clear();
    }

    private bool GirdileriDogrula()
    {
        if (string.IsNullOrWhiteSpace(txtTC.Text) || txtTC.Text.Length != 11 || !txtTC.Text.All(char.IsDigit))
        {
            MessageBox.Show("TC Kimlik No 11 haneli rakamlardan oluşmalıdır.",
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
        {
            MessageBox.Show("Ad ve Soyad alanları zorunludur.",
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        return true;
    }

    private void btnEkle_Click(object? sender, EventArgs e)
    {
        if (!GirdileriDogrula()) return;

        if (VeriYonetici.HastaBul(txtTC.Text) != null)
        {
            MessageBox.Show("Bu TC numarası ile kayıtlı hasta mevcut.",
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var yeniHasta = new Hasta
        {
            TC = txtTC.Text.Trim(),
            Ad = txtAd.Text.Trim(),
            Soyad = txtSoyad.Text.Trim(),
            Telefon = txtTelefon.Text.Trim(),
            DogumTarihi = dtpDogumTarihi.Value,
            Cinsiyet = cmbCinsiyet.SelectedItem?.ToString() ?? "Belirtilmedi",
            Adres = txtAdres.Text.Trim()
        };

        try
        {
            VeriYonetici.HastaEkle(yeniHasta);
            MessageBox.Show($"{yeniHasta.AdSoyad} başarıyla kaydedildi.",
                "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FormuTemizle();
            HastalariListele();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnGuncelle_Click(object? sender, EventArgs e)
    {
        if (seciliTC == null) return;
        if (!GirdileriDogrula()) return;

        var hasta = VeriYonetici.HastaBul(seciliTC);
        if (hasta == null) return;

        hasta.Ad = txtAd.Text.Trim();
        hasta.Soyad = txtSoyad.Text.Trim();
        hasta.Telefon = txtTelefon.Text.Trim();
        hasta.DogumTarihi = dtpDogumTarihi.Value;
        hasta.Cinsiyet = cmbCinsiyet.SelectedItem?.ToString() ?? "Belirtilmedi";
        hasta.Adres = txtAdres.Text.Trim();

        try
        {
            VeriYonetici.HastaGuncelle(hasta);
            MessageBox.Show("Hasta bilgileri güncellendi.", "Başarılı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            FormuTemizle();
            HastalariListele();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        if (seciliTC == null) return;

        var onay = MessageBox.Show(
            "Seçili hasta silinecek. Devam etmek istiyor musunuz?\n(Silme işlemi geri alınabilir.)",
            "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (onay == DialogResult.Yes)
        {
            try
            {
                if (VeriYonetici.HastaSil(seciliTC))
                {
                    MessageBox.Show("Hasta silindi. 'Geri Al' butonu ile geri yükleyebilirsiniz.",
                        "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    FormuTemizle();
                    HastalariListele();
                    btnGeriAl.Enabled = VeriYonetici.SilinenHastalar.Count > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void btnGeriAl_Click(object? sender, EventArgs e)
    {
        try
        {
            var sonuc = VeriYonetici.SonSilinenHastayiGeriAl();
            if (sonuc != null)
            {
                var mesaj = $"{sonuc.Hasta.AdSoyad} geri yüklendi.\n\n" +
                            $"Geri yüklenen randevu: {sonuc.GeriYuklenenRandevu}\n" +
                            $"Geri yüklenen tedavi kaydı: {sonuc.GeriYuklenenTedavi}";
                if (sonuc.AtlananRandevu > 0)
                    mesaj += $"\n\n{sonuc.AtlananRandevu} randevu, saati bu arada başka bir hastaya verildiği için geri yüklenemedi.";
                MessageBox.Show(mesaj, "Geri Alındı", MessageBoxButtons.OK,
                    sonuc.AtlananRandevu > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
                HastalariListele();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        btnGeriAl.Enabled = VeriYonetici.SilinenHastalar.Count > 0;
    }

    private void btnTemizle_Click(object? sender, EventArgs e) => FormuTemizle();

    private void txtTC_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            e.Handled = true;
    }

    private void txtAra_TextChanged(object? sender, EventArgs e)
    {
        var anahtar = txtAra.Text.Trim().ToLower();
        if (string.IsNullOrEmpty(anahtar))
        {
            HastalariListele();
            return;
        }

        var sonuclar = VeriYonetici.Hastalar.Where(h =>
            h.Ad.ToLower().Contains(anahtar) ||
            h.Soyad.ToLower().Contains(anahtar) ||
            h.TC.Contains(anahtar) ||
            h.Telefon.Contains(anahtar));

        HastalariListele(sonuclar);
    }

    private void cmbFiltreCinsiyet_SelectedIndexChanged(object? sender, EventArgs e)
    {
        var secim = cmbFiltreCinsiyet.SelectedItem?.ToString() ?? "Tümü";
        if (secim == "Tümü")
        {
            HastalariListele();
        }
        else
        {
            HastalariListele(VeriYonetici.Hastalar.Where(h => h.Cinsiyet == secim));
        }
    }

    private void dgvHastalar_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var satir = dgvHastalar.Rows[e.RowIndex];
        var tc = satir.Cells[0].Value?.ToString();
        if (tc == null) return;

        var hasta = VeriYonetici.HastaBul(tc);
        if (hasta == null) return;

        seciliTC = hasta.TC;
        txtTC.Text = hasta.TC;
        txtTC.ReadOnly = true;
        txtAd.Text = hasta.Ad;
        txtSoyad.Text = hasta.Soyad;
        txtTelefon.Text = hasta.Telefon;
        txtAdres.Text = hasta.Adres;
        dtpDogumTarihi.Value = hasta.DogumTarihi;
        cmbCinsiyet.SelectedItem = hasta.Cinsiyet;

        btnGuncelle.Enabled = true;
        btnSil.Enabled = true;
        btnEkle.Enabled = false;
    }

    private void dgvHastalar_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var tc = dgvHastalar.Rows[e.RowIndex].Cells[0].Value?.ToString();
        if (tc == null) return;
        var hasta = VeriYonetici.HastaBul(tc);
        if (hasta == null) return;

        MessageBox.Show(
            $"TC: {hasta.TC}\nAd Soyad: {hasta.AdSoyad}\nTelefon: {hasta.Telefon}\n" +
            $"Doğum: {hasta.DogumTarihi:dd.MM.yyyy} ({hasta.Yas} yaş)\n" +
            $"Cinsiyet: {hasta.Cinsiyet}\nAdres: {hasta.Adres}\n" +
            $"Kayıt: {hasta.KayitTarihi:dd.MM.yyyy HH:mm}",
            "Hasta Detayı", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
