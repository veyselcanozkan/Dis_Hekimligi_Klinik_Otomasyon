using DisKlinigi.Modeller;
using DisKlinigi.Servisler;

namespace DisKlinigi.Formlar;

public partial class TedaviGecmisiForm : Form
{
    private int? seciliTedaviId = null;

    public TedaviGecmisiForm()
    {
        InitializeComponent();

        cmbHasta.Items.Add("(Tüm hastalar)");
        foreach (var h in VeriYonetici.Hastalar)
        {
            cmbHasta.Items.Add(h);
        }
        cmbHasta.SelectedIndex = 0;

        cmbDoktor.DataSource = VeriYonetici.Doktorlar.ToList();
        cmbDoktor.DisplayMember = "AdSoyad";

        foreach (var kvp in VeriYonetici.TedaviKodlari)
        {
            cmbTedaviKodu.Items.Add(kvp.Key);
        }
        if (cmbTedaviKodu.Items.Count > 0) cmbTedaviKodu.SelectedIndex = 0;

        cmbEklemeHasta.DataSource = VeriYonetici.Hastalar.ToList();
        cmbEklemeHasta.DisplayMember = "AdSoyad";

        dtpTarih.Value = DateTime.Today;
        TedavileriListele();
    }

    private void TedavileriListele(IEnumerable<Tedavi>? liste = null)
    {
        liste ??= VeriYonetici.Tedaviler;
        dgvTedaviler.Rows.Clear();
        decimal toplam = 0;
        foreach (var t in liste.OrderByDescending(x => x.Tarih))
        {
            dgvTedaviler.Rows.Add(t.Id, t.Tarih.ToString("dd.MM.yyyy"),
                t.HastaAdSoyad, t.DoktorAdSoyad, t.TedaviKodu, t.TedaviAdi,
                t.Ucret.ToString("C0"), t.Notlar);
            toplam += t.Ucret;
        }
        lblToplam.Text = $"Listelenen: {dgvTedaviler.Rows.Count} kayıt   |   Toplam Ücret: {toplam:C0}";
    }

    private void cmbHasta_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbHasta.SelectedIndex <= 0)
        {
            TedavileriListele();
        }
        else if (cmbHasta.SelectedItem is Hasta h)
        {
            TedavileriListele(VeriYonetici.Tedaviler.Where(t => t.HastaTC == h.TC));
        }
    }

    private void cmbTedaviKodu_SelectedIndexChanged(object? sender, EventArgs e)
    {
        var kod = cmbTedaviKodu.SelectedItem?.ToString();
        if (kod == null) return;

        if (VeriYonetici.TedaviFiyatlari.TryGetValue(kod, out var fiyat))
        {
            nudUcret.Value = fiyat;
        }

        lblTedaviAdi.Text = "Tedavi: " + KodaGoreTedaviAdi(kod);
    }

    private static string KodaGoreTedaviAdi(string kod) => kod switch
    {
        "MUA" => "Muayene",
        "DLG" => "Dolgu",
        "KNL" => "Kanal Tedavisi",
        "CKM" => "Diş Çekimi",
        "IMP" => "İmplant",
        "DTS" => "Diş Taşı / Beyazlatma",
        "TMZ" => "Diş Taşı Temizliği",
        "ORT" => "Ortodontik Tedavi",
        _ => "Bilinmeyen"
    };

    private void btnEkle_Click(object? sender, EventArgs e)
    {
        if (cmbEklemeHasta.SelectedItem is not Hasta hasta)
        {
            MessageBox.Show("Hasta seçiniz.", "Hata");
            return;
        }
        if (cmbDoktor.SelectedItem is not Doktor doktor)
        {
            MessageBox.Show("Doktor seçiniz.", "Hata");
            return;
        }

        var kod = cmbTedaviKodu.SelectedItem?.ToString() ?? "";
        var yeni = new Tedavi
        {
            HastaTC = hasta.TC,
            HastaAdSoyad = hasta.AdSoyad,
            DoktorAdSoyad = doktor.AdSoyad,
            Tarih = dtpTarih.Value.Date,
            TedaviKodu = kod,
            TedaviAdi = KodaGoreTedaviAdi(kod),
            Ucret = nudUcret.Value,
            Notlar = txtNotlar.Text.Trim()
        };

        try
        {
            VeriYonetici.TedaviEkle(yeni);
            MessageBox.Show("Tedavi kaydı eklendi.", "Başarılı");
            TedavileriListele();
            FormuTemizle();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnGuncelle_Click(object? sender, EventArgs e)
    {
        if (seciliTedaviId == null) return;
        var t = VeriYonetici.Tedaviler.FirstOrDefault(x => x.Id == seciliTedaviId);
        if (t == null) return;

        if (cmbEklemeHasta.SelectedItem is Hasta h)
        {
            t.HastaTC = h.TC; t.HastaAdSoyad = h.AdSoyad;
        }
        if (cmbDoktor.SelectedItem is Doktor d) t.DoktorAdSoyad = d.AdSoyad;

        var kod = cmbTedaviKodu.SelectedItem?.ToString() ?? t.TedaviKodu;
        t.TedaviKodu = kod;
        t.TedaviAdi = KodaGoreTedaviAdi(kod);
        t.Tarih = dtpTarih.Value.Date;
        t.Ucret = nudUcret.Value;
        t.Notlar = txtNotlar.Text.Trim();

        try
        {
            VeriYonetici.TedaviGuncelle(t);
            MessageBox.Show("Tedavi güncellendi.", "Başarılı");
            FormuTemizle();
            TedavileriListele();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        if (seciliTedaviId == null) return;
        if (MessageBox.Show("Tedavi kaydı silinecek. Onaylıyor musunuz?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        try
        {
            VeriYonetici.TedaviSil(seciliTedaviId.Value);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        FormuTemizle();
        TedavileriListele();
    }

    private void FormuTemizle()
    {
        seciliTedaviId = null;
        if (cmbEklemeHasta.Items.Count > 0) cmbEklemeHasta.SelectedIndex = 0;
        if (cmbDoktor.Items.Count > 0) cmbDoktor.SelectedIndex = 0;
        if (cmbTedaviKodu.Items.Count > 0) cmbTedaviKodu.SelectedIndex = 0;
        dtpTarih.Value = DateTime.Today;
        txtNotlar.Clear();
        btnEkle.Enabled = true;
        btnGuncelle.Enabled = false;
        btnSil.Enabled = false;
    }

    private void btnYeni_Click(object? sender, EventArgs e) => FormuTemizle();

    private void txtAra_TextChanged(object? sender, EventArgs e)
    {
        var k = txtAra.Text.Trim().ToLower();
        if (string.IsNullOrEmpty(k))
        {
            cmbHasta_SelectedIndexChanged(this, EventArgs.Empty);
            return;
        }

        var bas = VeriYonetici.Tedaviler.AsEnumerable();
        if (cmbHasta.SelectedItem is Hasta h2)
            bas = bas.Where(x => x.HastaTC == h2.TC);

        var sonuc = bas.Where(t =>
            t.TedaviAdi.ToLower().Contains(k) ||
            t.TedaviKodu.ToLower().Contains(k) ||
            t.DoktorAdSoyad.ToLower().Contains(k) ||
            t.Notlar.ToLower().Contains(k));
        TedavileriListele(sonuc);
    }

    private void dgvTedaviler_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (!int.TryParse(dgvTedaviler.Rows[e.RowIndex].Cells[0].Value?.ToString(), out int id)) return;

        var t = VeriYonetici.Tedaviler.FirstOrDefault(x => x.Id == id);
        if (t == null) return;

        seciliTedaviId = t.Id;
        var hasta = VeriYonetici.HastaBul(t.HastaTC);
        if (hasta != null) cmbEklemeHasta.SelectedItem = hasta;

        var doktor = VeriYonetici.Doktorlar.FirstOrDefault(d => d.AdSoyad == t.DoktorAdSoyad);
        if (doktor != null) cmbDoktor.SelectedItem = doktor;

        cmbTedaviKodu.SelectedItem = t.TedaviKodu;
        dtpTarih.Value = t.Tarih;
        nudUcret.Value = t.Ucret;
        txtNotlar.Text = t.Notlar;

        btnEkle.Enabled = false;
        btnGuncelle.Enabled = true;
        btnSil.Enabled = true;
    }
}
