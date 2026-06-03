using DisKlinigi.Servisler;
using DisKlinigi.Veritabani;

namespace DisKlinigi.Formlar;

public partial class GirisForm : Form
{
    public GirisForm()
    {
        InitializeComponent();
        SekmeyiAyarla(KullaniciTipi.Hasta);
    }

    private void SekmeyiAyarla(KullaniciTipi tip)
    {
        btnHasta.BackColor = tip == KullaniciTipi.Hasta ? Color.FromArgb(0, 119, 182) : Color.White;
        btnHasta.ForeColor = tip == KullaniciTipi.Hasta ? Color.White : Color.FromArgb(0, 119, 182);
        btnDoktor.BackColor = tip == KullaniciTipi.Doktor ? Color.FromArgb(0, 119, 182) : Color.White;
        btnDoktor.ForeColor = tip == KullaniciTipi.Doktor ? Color.White : Color.FromArgb(0, 119, 182);
        btnYonetici.BackColor = tip == KullaniciTipi.Yonetici ? Color.FromArgb(0, 119, 182) : Color.White;
        btnYonetici.ForeColor = tip == KullaniciTipi.Yonetici ? Color.White : Color.FromArgb(0, 119, 182);

        if (tip == KullaniciTipi.Hasta)
        {
            lblKullanici.Text = "TC Kimlik No:";
            txtKullanici.MaxLength = 11;
            lblIpucu.Text = "Örnek: 12345678901 / 123456";
        }
        else if (tip == KullaniciTipi.Doktor)
        {
            lblKullanici.Text = "Kullanıcı Adı:";
            txtKullanici.MaxLength = 50;
            lblIpucu.Text = "Örnek: ayilmaz / 1234";
        }
        else
        {
            lblKullanici.Text = "Kullanıcı Adı:";
            txtKullanici.MaxLength = 50;
            lblIpucu.Text = "Yönetici: admin / admin";
        }

        // "Yeni Hasta Kaydı Oluşturun" linki sadece Hasta sekmesinde görünür
        lnkKayitOl.Visible = (tip == KullaniciTipi.Hasta);

        txtKullanici.Clear();
        txtSifre.Clear();
        SecilenTip = tip;
    }

    private KullaniciTipi SecilenTip = KullaniciTipi.Hasta;

    private void btnHasta_Click(object? sender, EventArgs e) => SekmeyiAyarla(KullaniciTipi.Hasta);
    private void btnDoktor_Click(object? sender, EventArgs e) => SekmeyiAyarla(KullaniciTipi.Doktor);
    private void btnYonetici_Click(object? sender, EventArgs e) => SekmeyiAyarla(KullaniciTipi.Yonetici);

    private void btnGiris_Click(object? sender, EventArgs e)
    {
        var kullanici = txtKullanici.Text.Trim();
        var sifre = txtSifre.Text.Trim();

        if (string.IsNullOrEmpty(kullanici) || string.IsNullOrEmpty(sifre))
        {
            MessageBox.Show("Kullanıcı adı ve şifre boş olamaz.", "Hata");
            return;
        }

        try
        {
            if (SecilenTip == KullaniciTipi.Hasta)
            {
                var h = HastaRepo.GirisYap(kullanici, sifre);
                if (h == null) { MessageBox.Show("TC veya şifre hatalı.", "Hata"); return; }
                Oturum.HastaOlarakGir(h);
                Hide();
                using var f = new HastaPaneliForm();
                f.ShowDialog();
                Oturum.CikisYap();
                Show();
                txtSifre.Clear();
            }
            else if (SecilenTip == KullaniciTipi.Doktor)
            {
                var d = DoktorRepo.GirisYap(kullanici, sifre);
                if (d == null) { MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Hata"); return; }
                Oturum.DoktorOlarakGir(d);
                Hide();
                using var f = new DoktorPaneliForm();
                f.ShowDialog();
                Oturum.CikisYap();
                Show();
                txtSifre.Clear();
            }
            else
            {
                if (kullanici != "admin" || sifre != "admin")
                { MessageBox.Show("Yönetici girişi hatalı.", "Hata"); return; }
                Oturum.YoneticiOlarakGir();
                Hide();
                using var f = new AnaForm();
                f.ShowDialog();
                Oturum.CikisYap();
                Show();
                txtSifre.Clear();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Hata: " + ex.Message, "Hata");
        }
    }

    private void txtSifre_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter) btnGiris_Click(this, EventArgs.Empty);
    }

    private void btnCikis_Click(object? sender, EventArgs e) => Application.Exit();

    private void lnkKayitOl_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        using var f = new HastaKayitOlForm();
        if (f.ShowDialog(this) == DialogResult.OK)
        {
            SekmeyiAyarla(KullaniciTipi.Hasta);
            MessageBox.Show("Kaydınız başarılı. Lütfen TC ve şifrenizle giriş yapın.",
                "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtKullanici.Focus();
        }
    }
}
