using DisKlinigi.Servisler;

namespace DisKlinigi.Formlar;

public partial class AnaForm : Form
{
    public AnaForm()
    {
        InitializeComponent();
        SaatGuncelle();
        ozetTimer.Start();
    }

    private void SaatGuncelle()
    {
        lblSaat.Text = DateTime.Now.ToString("dd MMMM yyyy dddd  HH:mm:ss");
        lblOzet.Text =
            $"Toplam Hasta: {VeriYonetici.Hastalar.Count}   |   " +
            $"Toplam Randevu: {VeriYonetici.Randevular.Count}   |   " +
            $"Bekleyen Randevu: {VeriYonetici.BekleyenRandevuKuyrugu.Count}   |   " +
            $"Tedavi Kaydı: {VeriYonetici.Tedaviler.Count}";
    }

    private void ozetTimer_Tick(object? sender, EventArgs e) => SaatGuncelle();

    private void btnHastaKayit_Click(object? sender, EventArgs e)
    {
        using var form = new HastaKayitForm();
        form.ShowDialog(this);
        SaatGuncelle();
    }

    private void btnRandevuListeleme_Click(object? sender, EventArgs e)
    {
        using var form = new RandevuListelemeForm();
        form.ShowDialog(this);
        SaatGuncelle();
    }

    private void btnTedaviGecmisi_Click(object? sender, EventArgs e)
    {
        using var form = new TedaviGecmisiForm();
        form.ShowDialog(this);
        SaatGuncelle();
    }

    private void btnDoktorYonetimi_Click(object? sender, EventArgs e)
    {
        using var form = new DoktorYonetimForm();
        form.ShowDialog(this);
        VeriYonetici.TumVeriyiYukle();
        SaatGuncelle();
    }

    private void btnDoktorProgrami_Click(object? sender, EventArgs e)
    {
        using var form = new DoktorProgramiForm();
        form.ShowDialog(this);
        VeriYonetici.TumVeriyiYukle();
        SaatGuncelle();
    }

    private void btnRaporlar_Click(object? sender, EventArgs e)
    {
        using var form = new RaporForm();
        form.ShowDialog(this);
        SaatGuncelle();
    }

    private void btnCikis_Click(object? sender, EventArgs e)
    {
        if (MessageBox.Show("Çıkmak istediğinize emin misiniz?", "Çıkış",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            Application.Exit();
        }
    }

    private void Buton_MouseEnter(object? sender, EventArgs e)
    {
        if (sender is Button b)
        {
            b.BackColor = Color.FromArgb(0, 150, 199);
            b.ForeColor = Color.White;
        }
    }

    private void Buton_MouseLeave(object? sender, EventArgs e)
    {
        if (sender is Button b)
        {
            b.BackColor = Color.White;
            b.ForeColor = Color.FromArgb(0, 119, 182);
        }
    }
}
