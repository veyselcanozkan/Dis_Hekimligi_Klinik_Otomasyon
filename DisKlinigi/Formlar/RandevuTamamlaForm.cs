using DisKlinigi.Modeller;
using DisKlinigi.Servisler;

namespace DisKlinigi.Formlar;

public partial class RandevuTamamlaForm : Form
{
    private readonly Randevu _randevu;

    public RandevuTamamlaForm(Randevu randevu)
    {
        InitializeComponent();
        _randevu = randevu;

        // Üst bilgi bloğu - randevu özeti
        lblHasta.Text = $"👤  {randevu.HastaAdSoyad}";
        lblTC.Text = $"TC: {randevu.HastaTC}";
        lblDoktor.Text = randevu.DoktorAdSoyad;
        lblTarihSaat.Text = $"{randevu.Tarih:dd MMMM yyyy dddd}  •  {randevu.Saat}";
        txtSikayet.Text = randevu.Sikayet;

        // Tedavi kodları dropdown - Dictionary'den yükleniyor
        foreach (var kvp in VeriYonetici.TedaviKodlari)
        {
            cmbTedaviKodu.Items.Add(kvp.Key);
        }
        if (cmbTedaviKodu.Items.Count > 0) cmbTedaviKodu.SelectedIndex = 0;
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
        _ => "Tedavi"
    };

    private void cmbTedaviKodu_SelectedIndexChanged(object? sender, EventArgs e)
    {
        var kod = cmbTedaviKodu.SelectedItem?.ToString();
        if (kod == null) return;

        lblTedaviAdi.Text = "→  " + KodaGoreTedaviAdi(kod);

        if (VeriYonetici.TedaviFiyatlari.TryGetValue(kod, out var fiyat))
        {
            nudUcret.Value = fiyat;
        }
    }

    private void btnTamamla_Click(object? sender, EventArgs e)
    {
        if (cmbTedaviKodu.SelectedItem is not string kod)
        {
            MessageBox.Show("Tedavi kodu seçin.", "Uyarı"); return;
        }
        if (nudUcret.Value <= 0)
        {
            MessageBox.Show("Ücret 0'dan büyük olmalı.", "Uyarı");
            nudUcret.Focus();
            return;
        }

        var onay = MessageBox.Show(
            $"Randevu tamamlanacak ve tedavi kaydı oluşturulacak.\n\n" +
            $"Hasta: {_randevu.HastaAdSoyad}\n" +
            $"Tedavi: {KodaGoreTedaviAdi(kod)} ({kod})\n" +
            $"Ücret: {nudUcret.Value:C0}\n\n" +
            $"Devam edilsin mi?",
            "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (onay != DialogResult.Yes) return;

        try
        {
            // 1) Yeni tedavi kaydı — tedavinin gerçekleştiği gün (bugün)
            var tedavi = new Tedavi
            {
                HastaTC = _randevu.HastaTC,
                HastaAdSoyad = _randevu.HastaAdSoyad,
                DoktorAdSoyad = _randevu.DoktorAdSoyad,
                Tarih = DateTime.Today,
                TedaviKodu = kod,
                TedaviAdi = KodaGoreTedaviAdi(kod),
                Ucret = nudUcret.Value,
                Notlar = txtNotlar.Text.Trim()
            };
            VeriYonetici.TedaviEkle(tedavi);

            // 2) Randevuyu Tamamlandı yap
            _randevu.Durum = RandevuDurumu.Tamamlandi;
            VeriYonetici.RandevuGuncelle(_randevu);

            MessageBox.Show(
                $"İşlem tamamlandı.\n\n" +
                $"✓ Randevu durumu 'Tamamlandı' olarak güncellendi.\n" +
                $"✓ Tedavi geçmişine kayıt eklendi ({nudUcret.Value:C0}).",
                "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Hata: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnIptal_Click(object? sender, EventArgs e) => Close();
}
