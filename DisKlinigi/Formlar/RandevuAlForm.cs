using DisKlinigi.Modeller;
using DisKlinigi.Servisler;

namespace DisKlinigi.Formlar;

public partial class RandevuAlForm : Form
{
    private string? secilenSaat;

    public RandevuAlForm()
    {
        InitializeComponent();

        // Yönetici tarafında değişiklik olduysa son hâli almak için yeniden yükle
        try { VeriYonetici.TumVeriyiYukle(); } catch { /* yine de devam */ }

        cmbDoktor.DataSource = VeriYonetici.Doktorlar.ToList();
        cmbDoktor.DisplayMember = "AdSoyad";
        cmbDoktor.ValueMember = "Id";

        dtpTarih.MinDate = DateTime.Today;
        dtpTarih.Value = DateTime.Today.AddDays(1);

        if (Oturum.AktifHasta != null)
        {
            lblHastaBilgi.Text = $"Hasta: {Oturum.AktifHasta.AdSoyad} (TC: {Oturum.AktifHasta.TC})";
        }

        SlotlariYenile();
    }

    private void SlotlariYenile()
    {
        pnlSlotlar.Controls.Clear();
        secilenSaat = null;
        lblSecim.Text = "Henüz saat seçilmedi";
        btnRandevuAl.Enabled = false;

        if (cmbDoktor.SelectedItem is not Doktor doktor) return;
        var tarih = dtpTarih.Value.Date;

        // 1) Doktor o gün çalışıyor mu? (haftalık program + izin/tatil)
        if (!TakvimYardimcisi.DoktorCalisiyorMu(doktor.Id, tarih, out string sebep))
        {
            var lbl = new Label
            {
                Text = "⛔  " + sebep + "\n\nLütfen başka bir tarih seçin.",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 50, 50),
                Size = new Size(700, 100),
                Location = new Point(10, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlSlotlar.Controls.Add(lbl);
            lblIstatistik.Text = "Toplam: 0   |   Dolu: 0   |   Boş: 0";
            return;
        }

        // 2) Doktorun o güne özel çalışma saatleri (örn 09:00-13:00)
        var tumSaatler = TakvimYardimcisi.DoktorunSaatleri(doktor.Id, tarih);
        if (tumSaatler.Count == 0)
        {
            var lbl = new Label
            {
                Text = "Bu gün için doktorun çalışma saati tanımlı değil.",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 50, 50),
                Size = new Size(700, 80),
                Location = new Point(10, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlSlotlar.Controls.Add(lbl);
            lblIstatistik.Text = "Toplam: 0   |   Dolu: 0   |   Boş: 0";
            return;
        }

        var doluSaatler = TakvimYardimcisi.DoluSaatler(doktor.Id, tarih);

        // Çalışma aralığı bilgisini panel başlığında göster
        var prog = VeriYonetici.DoktorCalismaSaatleri
            .FirstOrDefault(s => s.DoktorId == doktor.Id && s.GunNo == TakvimYardimcisi.GunNoBul(tarih));
        if (prog != null)
        {
            var bilgi = new Label
            {
                Text = $"📌  {prog.GunAdi} günü çalışma saatleri: {prog.BaslangicSaat} – {prog.BitisSaat}",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(3, 4, 94),
                Size = new Size(680, 25),
                Location = new Point(10, 5),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlSlotlar.Controls.Add(bilgi);
        }

        int x = 10, y = 40; // Çalışma saati bilgisi için yukarıda yer bırak
        const int genislik = 105, yukseklik = 45, bosluk = 8;
        int sutunSayisi = 6;

        for (int i = 0; i < tumSaatler.Count; i++)
        {
            var saat = tumSaatler[i];
            bool dolu = doluSaatler.Contains(saat);
            bool gecmis = TakvimYardimcisi.GecmisSaatMi(tarih, saat);

            var btn = new Button
            {
                Text = saat,
                Tag = saat,
                Size = new Size(genislik, yukseklik),
                Location = new Point(x, y),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = (dolu || gecmis) ? Cursors.No : Cursors.Hand
            };

            if (gecmis)
            {
                btn.BackColor = Color.FromArgb(233, 236, 239);
                btn.ForeColor = Color.Gray;
                btn.Text = saat + " ⏱";
                btn.Enabled = false;
                btn.FlatAppearance.BorderColor = Color.Silver;
            }
            else if (dolu)
            {
                btn.BackColor = Color.FromArgb(248, 215, 218);
                btn.ForeColor = Color.FromArgb(150, 30, 40);
                btn.Text = saat + "  ⛔";
                btn.Enabled = false;
                btn.FlatAppearance.BorderColor = Color.FromArgb(220, 76, 100);
            }
            else
            {
                btn.BackColor = Color.FromArgb(220, 245, 220);
                btn.ForeColor = Color.FromArgb(20, 100, 30);
                btn.FlatAppearance.BorderColor = Color.FromArgb(40, 167, 69);
                btn.FlatAppearance.BorderSize = 2;
                btn.Click += SlotBtn_Click;
            }

            pnlSlotlar.Controls.Add(btn);

            if ((i + 1) % sutunSayisi == 0)
            {
                x = 10;
                y += yukseklik + bosluk;
            }
            else
            {
                x += genislik + bosluk;
            }
        }

        var ist = TakvimYardimcisi.GunIstatistik(doktor.Id, tarih);
        lblIstatistik.Text = $"Toplam: {ist.Toplam}   |   Dolu: {ist.Dolu}   |   Boş: {ist.Bos}";
    }

    private void SlotBtn_Click(object? sender, EventArgs e)
    {
        if (sender is not Button btn) return;
        secilenSaat = btn.Tag?.ToString();

        foreach (Control c in pnlSlotlar.Controls)
        {
            if (c is Button b && b.Enabled)
            {
                b.BackColor = Color.FromArgb(220, 245, 220);
                b.FlatAppearance.BorderSize = 2;
            }
        }
        btn.BackColor = Color.FromArgb(0, 119, 182);
        btn.ForeColor = Color.White;
        btn.FlatAppearance.BorderSize = 3;

        lblSecim.Text = $"Seçilen Saat: {secilenSaat}";
        btnRandevuAl.Enabled = true;
    }

    private void cmbDoktor_SelectedIndexChanged(object? sender, EventArgs e) => SlotlariYenile();
    private void dtpTarih_ValueChanged(object? sender, EventArgs e) => SlotlariYenile();

    private void btnRandevuAl_Click(object? sender, EventArgs e)
    {
        if (secilenSaat == null || Oturum.AktifHasta == null) return;
        if (cmbDoktor.SelectedItem is not Doktor doktor) return;

        if (string.IsNullOrWhiteSpace(txtSikayet.Text))
        {
            MessageBox.Show("Lütfen şikayetinizi/ziyaret nedeninizi yazın.", "Uyarı");
            txtSikayet.Focus();
            return;
        }

        var hasta = Oturum.AktifHasta;
        var onay = MessageBox.Show(
            $"Randevu Özeti\n\n" +
            $"Hasta:  {hasta.AdSoyad}\n" +
            $"Doktor: {doktor.AdSoyad} ({doktor.Uzmanlik})\n" +
            $"Tarih:  {dtpTarih.Value:dd MMMM yyyy dddd}\n" +
            $"Saat:   {secilenSaat}\n\n" +
            $"Onaylıyor musunuz?",
            "Randevu Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (onay != DialogResult.Yes) return;

        var yeni = new Randevu
        {
            HastaTC = hasta.TC,
            HastaAdSoyad = hasta.AdSoyad,
            DoktorId = doktor.Id,
            DoktorAdSoyad = doktor.AdSoyad,
            Tarih = dtpTarih.Value.Date,
            Saat = secilenSaat,
            Sikayet = txtSikayet.Text.Trim(),
            Durum = RandevuDurumu.Bekliyor
        };

        try
        {
            VeriYonetici.RandevuEkle(yeni);
            MessageBox.Show("Randevunuz başarıyla oluşturuldu!", "Başarılı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Randevu oluşturulamadı: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnIptal_Click(object? sender, EventArgs e) => Close();
}
