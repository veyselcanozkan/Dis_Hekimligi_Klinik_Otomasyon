using DisKlinigi.Servisler;
using DisKlinigi.Veritabani;

namespace DisKlinigi.Formlar;

public partial class SifreDegistirForm : Form
{
    public SifreDegistirForm()
    {
        InitializeComponent();
        if (Oturum.AktifHasta != null)
        {
            lblBilgi.Text = $"{Oturum.AktifHasta.AdSoyad}  (TC: {Oturum.AktifHasta.TC})";
        }
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (Oturum.AktifHasta == null) return;

        var eski = txtEski.Text.Trim();
        var yeni = txtYeni.Text.Trim();
        var tekrar = txtYeniTekrar.Text.Trim();

        if (string.IsNullOrEmpty(eski) || string.IsNullOrEmpty(yeni))
        {
            MessageBox.Show("Tüm alanları doldurun.", "Uyarı");
            return;
        }
        if (yeni.Length < 4)
        {
            MessageBox.Show("Yeni şifre en az 4 karakter olmalı.", "Uyarı");
            return;
        }
        if (yeni == eski)
        {
            MessageBox.Show("Yeni şifre, eski şifre ile aynı olamaz.", "Uyarı");
            return;
        }
        if (yeni != tekrar)
        {
            MessageBox.Show("Yeni şifreler eşleşmiyor.", "Uyarı");
            return;
        }

        try
        {
            var ok = HastaRepo.SifreDegistir(Oturum.AktifHasta.TC, eski, yeni);
            if (!ok)
            {
                MessageBox.Show("Eski şifre hatalı.", "Hata");
                return;
            }
            Oturum.AktifHasta.Sifre = yeni;
            var hafiza = VeriYonetici.HastaBul(Oturum.AktifHasta.TC);
            if (hafiza != null) hafiza.Sifre = yeni;

            MessageBox.Show("Şifreniz başarıyla değiştirildi.", "Başarılı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Hata: " + ex.Message, "Hata");
        }
    }

    private void btnIptal_Click(object? sender, EventArgs e) => Close();

    private void chkGoster_CheckedChanged(object? sender, EventArgs e)
    {
        bool goster = chkGoster.Checked;
        txtEski.UseSystemPasswordChar = !goster;
        txtYeni.UseSystemPasswordChar = !goster;
        txtYeniTekrar.UseSystemPasswordChar = !goster;
    }
}
