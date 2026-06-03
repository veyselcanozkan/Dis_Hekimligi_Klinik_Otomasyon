namespace DisKlinigi.Formlar;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlUst = null!;
    private Label lblBaslik = null!;
    private Label lblAltBaslik = null!;
    private Panel pnlAlt = null!;
    private Label lblSaat = null!;
    private Label lblOzet = null!;
    private Panel pnlOrta = null!;
    private Button btnHastaKayit = null!;
    private Button btnRandevuListeleme = null!;
    private Button btnTedaviGecmisi = null!;
    private Button btnDoktorYonetimi = null!;
    private Button btnDoktorProgrami = null!;
    private Button btnRaporlar = null!;
    private Button btnCikis = null!;
    private System.Windows.Forms.Timer ozetTimer = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlUst = new Panel();
        lblBaslik = new Label();
        lblAltBaslik = new Label();
        pnlAlt = new Panel();
        lblSaat = new Label();
        lblOzet = new Label();
        pnlOrta = new Panel();
        btnHastaKayit = new Button();
        btnRandevuListeleme = new Button();
        btnTedaviGecmisi = new Button();
        btnDoktorYonetimi = new Button();
        btnDoktorProgrami = new Button();
        btnRaporlar = new Button();
        btnCikis = new Button();
        ozetTimer = new System.Windows.Forms.Timer(components);

        SuspendLayout();

        // pnlUst
        pnlUst.BackColor = Color.FromArgb(0, 119, 182);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Height = 110;
        pnlUst.Controls.Add(lblAltBaslik);
        pnlUst.Controls.Add(lblBaslik);

        // lblBaslik
        lblBaslik.Text = "DİŞ KLİNİĞİ RANDEVU SİSTEMİ";
        lblBaslik.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblBaslik.ForeColor = Color.White;
        lblBaslik.AutoSize = false;
        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Height = 65;
        lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

        // lblAltBaslik
        lblAltBaslik.Text = "Hasta Kayıt  •  Randevu Yönetimi  •  Tedavi Geçmişi";
        lblAltBaslik.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblAltBaslik.ForeColor = Color.FromArgb(202, 240, 248);
        lblAltBaslik.Dock = DockStyle.Top;
        lblAltBaslik.Height = 35;
        lblAltBaslik.TextAlign = ContentAlignment.MiddleCenter;

        // pnlAlt
        pnlAlt.BackColor = Color.FromArgb(3, 4, 94);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Height = 60;
        pnlAlt.Controls.Add(lblSaat);
        pnlAlt.Controls.Add(lblOzet);

        // lblOzet
        lblOzet.Dock = DockStyle.Top;
        lblOzet.Height = 30;
        lblOzet.ForeColor = Color.White;
        lblOzet.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        lblOzet.TextAlign = ContentAlignment.MiddleCenter;
        lblOzet.Text = "Yükleniyor...";

        // lblSaat
        lblSaat.Dock = DockStyle.Bottom;
        lblSaat.Height = 30;
        lblSaat.ForeColor = Color.FromArgb(173, 232, 244);
        lblSaat.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblSaat.TextAlign = ContentAlignment.MiddleCenter;

        // pnlOrta
        pnlOrta.Dock = DockStyle.Fill;
        pnlOrta.BackColor = Color.FromArgb(202, 240, 248);
        pnlOrta.Padding = new Padding(40, 30, 40, 30);
        pnlOrta.Controls.Add(btnCikis);
        pnlOrta.Controls.Add(btnRaporlar);
        pnlOrta.Controls.Add(btnDoktorProgrami);
        pnlOrta.Controls.Add(btnDoktorYonetimi);
        pnlOrta.Controls.Add(btnTedaviGecmisi);
        pnlOrta.Controls.Add(btnRandevuListeleme);
        pnlOrta.Controls.Add(btnHastaKayit);

        // 3 sütun x 3 satır yerleşim (her buton 240x80)
        int col1 = 40, col2 = 295, col3 = 550;
        int row1 = 15, row2 = 110, row3 = 205;
        Size btnBoyut = new Size(240, 80);

        // SATIR 1: Hasta Kayıt | Doktor Yönetimi | Randevular
        btnHastaKayit.Text = "👤  HASTA KAYIT";
        btnHastaKayit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnHastaKayit.BackColor = Color.White;
        btnHastaKayit.ForeColor = Color.FromArgb(0, 119, 182);
        btnHastaKayit.FlatStyle = FlatStyle.Flat;
        btnHastaKayit.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
        btnHastaKayit.FlatAppearance.BorderSize = 2;
        btnHastaKayit.Size = btnBoyut;
        btnHastaKayit.Location = new Point(col1, row1);
        btnHastaKayit.Cursor = Cursors.Hand;
        btnHastaKayit.Click += btnHastaKayit_Click;
        btnHastaKayit.MouseEnter += Buton_MouseEnter;
        btnHastaKayit.MouseLeave += Buton_MouseLeave;

        btnDoktorYonetimi.Text = "🩺  DOKTOR YÖNETİMİ";
        btnDoktorYonetimi.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnDoktorYonetimi.BackColor = Color.White;
        btnDoktorYonetimi.ForeColor = Color.FromArgb(0, 119, 182);
        btnDoktorYonetimi.FlatStyle = FlatStyle.Flat;
        btnDoktorYonetimi.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
        btnDoktorYonetimi.FlatAppearance.BorderSize = 2;
        btnDoktorYonetimi.Size = btnBoyut;
        btnDoktorYonetimi.Location = new Point(col2, row1);
        btnDoktorYonetimi.Cursor = Cursors.Hand;
        btnDoktorYonetimi.Click += btnDoktorYonetimi_Click;
        btnDoktorYonetimi.MouseEnter += Buton_MouseEnter;
        btnDoktorYonetimi.MouseLeave += Buton_MouseLeave;

        btnRandevuListeleme.Text = "📅  RANDEVULAR";
        btnRandevuListeleme.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnRandevuListeleme.BackColor = Color.White;
        btnRandevuListeleme.ForeColor = Color.FromArgb(0, 119, 182);
        btnRandevuListeleme.FlatStyle = FlatStyle.Flat;
        btnRandevuListeleme.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
        btnRandevuListeleme.FlatAppearance.BorderSize = 2;
        btnRandevuListeleme.Size = btnBoyut;
        btnRandevuListeleme.Location = new Point(col3, row1);
        btnRandevuListeleme.Cursor = Cursors.Hand;
        btnRandevuListeleme.Click += btnRandevuListeleme_Click;
        btnRandevuListeleme.MouseEnter += Buton_MouseEnter;
        btnRandevuListeleme.MouseLeave += Buton_MouseLeave;

        // SATIR 2: Tedavi Geçmişi | Doktor Programı | Raporlar
        btnTedaviGecmisi.Text = "📋  TEDAVİ GEÇMİŞİ";
        btnTedaviGecmisi.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnTedaviGecmisi.BackColor = Color.White;
        btnTedaviGecmisi.ForeColor = Color.FromArgb(0, 119, 182);
        btnTedaviGecmisi.FlatStyle = FlatStyle.Flat;
        btnTedaviGecmisi.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
        btnTedaviGecmisi.FlatAppearance.BorderSize = 2;
        btnTedaviGecmisi.Size = btnBoyut;
        btnTedaviGecmisi.Location = new Point(col1, row2);
        btnTedaviGecmisi.Cursor = Cursors.Hand;
        btnTedaviGecmisi.Click += btnTedaviGecmisi_Click;
        btnTedaviGecmisi.MouseEnter += Buton_MouseEnter;
        btnTedaviGecmisi.MouseLeave += Buton_MouseLeave;

        btnDoktorProgrami.Text = "📅  DOKTOR PROGRAMI";
        btnDoktorProgrami.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnDoktorProgrami.BackColor = Color.White;
        btnDoktorProgrami.ForeColor = Color.FromArgb(0, 119, 182);
        btnDoktorProgrami.FlatStyle = FlatStyle.Flat;
        btnDoktorProgrami.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
        btnDoktorProgrami.FlatAppearance.BorderSize = 2;
        btnDoktorProgrami.Size = btnBoyut;
        btnDoktorProgrami.Location = new Point(col2, row2);
        btnDoktorProgrami.Cursor = Cursors.Hand;
        btnDoktorProgrami.Click += btnDoktorProgrami_Click;
        btnDoktorProgrami.MouseEnter += Buton_MouseEnter;
        btnDoktorProgrami.MouseLeave += Buton_MouseLeave;

        btnRaporlar.Text = "📊  RAPORLAR";
        btnRaporlar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnRaporlar.BackColor = Color.White;
        btnRaporlar.ForeColor = Color.FromArgb(0, 119, 182);
        btnRaporlar.FlatStyle = FlatStyle.Flat;
        btnRaporlar.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
        btnRaporlar.FlatAppearance.BorderSize = 2;
        btnRaporlar.Size = btnBoyut;
        btnRaporlar.Location = new Point(col3, row2);
        btnRaporlar.Cursor = Cursors.Hand;
        btnRaporlar.Click += btnRaporlar_Click;
        btnRaporlar.MouseEnter += Buton_MouseEnter;
        btnRaporlar.MouseLeave += Buton_MouseLeave;

        // SATIR 3: (boş)  |  Çıkış  |  (boş)
        btnCikis.Text = "🚪  ÇIKIŞ";
        btnCikis.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnCikis.BackColor = Color.White;
        btnCikis.ForeColor = Color.FromArgb(200, 50, 50);
        btnCikis.FlatStyle = FlatStyle.Flat;
        btnCikis.FlatAppearance.BorderColor = Color.FromArgb(200, 50, 50);
        btnCikis.FlatAppearance.BorderSize = 2;
        btnCikis.Size = btnBoyut;
        btnCikis.Location = new Point(col2, row3);
        btnCikis.Cursor = Cursors.Hand;
        btnCikis.Click += btnCikis_Click;

        // ozetTimer
        ozetTimer.Interval = 1000;
        ozetTimer.Tick += ozetTimer_Tick;

        // AnaForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(880, 510);
        Controls.Add(pnlOrta);
        Controls.Add(pnlAlt);
        Controls.Add(pnlUst);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Diş Kliniği Randevu Sistemi";
        ResumeLayout(false);
    }
}
