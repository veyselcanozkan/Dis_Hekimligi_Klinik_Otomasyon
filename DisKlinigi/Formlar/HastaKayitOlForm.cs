using DisKlinigi.Modeller;
using DisKlinigi.Servisler;

namespace DisKlinigi.Formlar;

public partial class HastaKayitOlForm : Form
{
    public HastaKayitOlForm()
    {
        InitializeComponent();
        cmbCinsiyet.Items.AddRange(new[] { "Erkek", "Kadın", "Belirtilmedi" });
        cmbCinsiyet.SelectedIndex = 0;
        dtpDogumTarihi.MaxDate = DateTime.Today;
        dtpDogumTarihi.Value = new DateTime(1995, 1, 1);
    }

    private bool GirdileriDogrula()
    {
        if (string.IsNullOrWhiteSpace(txtTC.Text) || txtTC.Text.Length != 11 || !txtTC.Text.All(char.IsDigit))
        {
            MessageBox.Show("TC Kimlik No 11 haneli rakamlardan oluşmalıdır.", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTC.Focus();
            return false;
        }
        if (VeriYonetici.HastaBul(txtTC.Text) != null)
        {
            MessageBox.Show("Bu TC numarası ile zaten kayıt mevcut. Lütfen giriş yapın.", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
        {
            MessageBox.Show("Ad ve Soyad zorunludur.", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        if (string.IsNullOrWhiteSpace(txtTelefon.Text))
        {
            MessageBox.Show("Telefon zorunludur.", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTelefon.Focus();
            return false;
        }
        if (txtSifre.Text.Trim().Length < 4)
        {
            MessageBox.Show("Şifre en az 4 karakter olmalıdır.", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtSifre.Focus();
            return false;
        }
        if (txtSifre.Text.Trim() != txtSifreTekrar.Text.Trim())
        {
            MessageBox.Show("Şifreler eşleşmiyor.", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtSifreTekrar.Focus();
            return false;
        }
        if (!chkKabul.Checked)
        {
            MessageBox.Show("Devam etmek için kişisel veri politikasını kabul etmelisiniz.", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        return true;
    }

    private void btnKaydOl_Click(object? sender, EventArgs e)
    {
        if (!GirdileriDogrula()) return;

        var yeni = new Hasta
        {
            TC = txtTC.Text.Trim(),
            Ad = txtAd.Text.Trim(),
            Soyad = txtSoyad.Text.Trim(),
            Telefon = txtTelefon.Text.Trim(),
            DogumTarihi = dtpDogumTarihi.Value.Date,
            Cinsiyet = cmbCinsiyet.SelectedItem?.ToString() ?? "Belirtilmedi",
            Adres = txtAdres.Text.Trim(),
            Sifre = txtSifre.Text.Trim()
        };

        try
        {
            VeriYonetici.HastaEkle(yeni);
            MessageBox.Show(
                $"Kaydınız oluşturuldu, {yeni.AdSoyad}!\n\n" +
                $"Giriş bilgileriniz:\n" +
                $"  TC: {yeni.TC}\n" +
                $"  Şifre: (belirlediğiniz şifre)\n\n" +
                "Şimdi giriş yapabilirsiniz.",
                "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Kayıt başarısız: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnIptal_Click(object? sender, EventArgs e) => Close();

    private void chkSifreGoster_CheckedChanged(object? sender, EventArgs e)
    {
        txtSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
        txtSifreTekrar.UseSystemPasswordChar = !chkSifreGoster.Checked;
    }

    private void txtTC_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
        {
            e.Handled = true;
        }
    }
}
