using DisKlinigi.Modeller;
using DisKlinigi.Servisler;
using DisKlinigi.Veritabani;

namespace DisKlinigi.Formlar;

public partial class DoktorProgramiForm : Form
{
    private List<DoktorCalismaSaati> _saatler = new();

    public DoktorProgramiForm()
    {
        InitializeComponent();
        cmbDoktor.DataSource = VeriYonetici.Doktorlar.ToList();
        cmbDoktor.DisplayMember = "AdSoyad";
        cmbDoktor.ValueMember = "Id";

        cmbIzinDoktor.DataSource = VeriYonetici.Doktorlar.ToList();
        cmbIzinDoktor.DisplayMember = "AdSoyad";
        cmbIzinDoktor.ValueMember = "Id";

        dtpIzinBaslangic.Value = DateTime.Today;
        dtpIzinBitis.Value = DateTime.Today.AddDays(1);

        ProgramiYukle();
        IzinleriYukle();
    }

    private void ProgramiYukle()
    {
        if (cmbDoktor.SelectedItem is not Doktor d) return;
        _saatler = DoktorProgramRepo.DoktorunSaatleri(d.Id);

        // Eksik günleri tamamla
        for (int g = 1; g <= 7; g++)
        {
            if (!_saatler.Any(s => s.GunNo == g))
            {
                _saatler.Add(new DoktorCalismaSaati
                {
                    DoktorId = d.Id,
                    GunNo = g,
                    CalisiyorMu = g <= 5,
                    BaslangicSaat = "09:00",
                    BitisSaat = "17:00"
                });
            }
        }
        _saatler = _saatler.OrderBy(s => s.GunNo).ToList();

        dgvProgram.Rows.Clear();
        foreach (var s in _saatler)
        {
            int i = dgvProgram.Rows.Add(s.Id, s.GunAdi, s.CalisiyorMu, s.BaslangicSaat, s.BitisSaat);
            if (!s.CalisiyorMu)
                dgvProgram.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(248, 215, 218);
        }
    }

    private void IzinleriYukle()
    {
        var izinler = DoktorProgramRepo.TumIzinler();
        dgvIzinler.Rows.Clear();
        foreach (var iz in izinler)
        {
            dgvIzinler.Rows.Add(iz.Id, iz.DoktorAdSoyad,
                iz.BaslangicTarihi.ToString("dd.MM.yyyy"),
                iz.BitisTarihi.ToString("dd.MM.yyyy"),
                iz.GunSayisi, iz.Aciklama);
        }
        lblIzinSayi.Text = $"Toplam {izinler.Count} izin kaydı";
    }

    private void cmbDoktor_SelectedIndexChanged(object? sender, EventArgs e) => ProgramiYukle();

    private void btnProgramiKaydet_Click(object? sender, EventArgs e)
    {
        if (cmbDoktor.SelectedItem is not Doktor d) return;

        try
        {
            for (int i = 0; i < dgvProgram.Rows.Count && i < _saatler.Count; i++)
            {
                var satir = dgvProgram.Rows[i];
                var s = _saatler[i];
                s.CalisiyorMu = (bool)(satir.Cells[2].Value ?? false);
                s.BaslangicSaat = satir.Cells[3].Value?.ToString() ?? "09:00";
                s.BitisSaat = satir.Cells[4].Value?.ToString() ?? "17:00";
                DoktorProgramRepo.SaatiKaydet(s);
            }
            VeriYonetici.TumVeriyiYukle();
            MessageBox.Show("Çalışma programı kaydedildi.", "Başarılı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            ProgramiYukle();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Hata: " + ex.Message, "Hata");
        }
    }

    private void btnIzinEkle_Click(object? sender, EventArgs e)
    {
        if (cmbIzinDoktor.SelectedItem is not Doktor d)
        {
            MessageBox.Show("Doktor seçin.", "Hata"); return;
        }
        if (dtpIzinBitis.Value.Date < dtpIzinBaslangic.Value.Date)
        {
            MessageBox.Show("Bitiş tarihi başlangıçtan önce olamaz.", "Hata"); return;
        }

        var izin = new DoktorIzin
        {
            DoktorId = d.Id,
            BaslangicTarihi = dtpIzinBaslangic.Value.Date,
            BitisTarihi = dtpIzinBitis.Value.Date,
            Aciklama = txtIzinAciklama.Text.Trim()
        };

        try
        {
            DoktorProgramRepo.IzinEkle(izin);
            MessageBox.Show($"İzin kaydedildi ({izin.GunSayisi} gün).", "Başarılı");
            txtIzinAciklama.Clear();
            IzinleriYukle();
        }
        catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
    }

    private void btnIzinSil_Click(object? sender, EventArgs e)
    {
        if (dgvIzinler.SelectedRows.Count == 0)
        {
            MessageBox.Show("Silinecek izni seçin.", "Bilgi"); return;
        }
        if (!int.TryParse(dgvIzinler.SelectedRows[0].Cells[0].Value?.ToString(), out int id)) return;

        if (MessageBox.Show("İzin kaydı silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        try
        {
            DoktorProgramRepo.IzinSil(id);
            IzinleriYukle();
        }
        catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
    }

    private void btnKapat_Click(object? sender, EventArgs e) => Close();
}
