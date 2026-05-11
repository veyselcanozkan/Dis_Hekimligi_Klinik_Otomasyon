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
        pnlOrta.Controls.Add(btnTedaviGecmisi);
        pnlOrta.Controls.Add(btnRandevuListeleme);
        pnlOrta.Controls.Add(btnHastaKayit);

        // btnHastaKayit
        btnHastaKayit.Text = "👤  HASTA KAYIT";
        btnHastaKayit.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        btnHastaKayit.BackColor = Color.White;
        btnHastaKayit.ForeColor = Color.FromArgb(0, 119, 182);
        btnHastaKayit.FlatStyle = FlatStyle.Flat;
        btnHastaKayit.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
        btnHastaKayit.FlatAppearance.BorderSize = 2;
        btnHastaKayit.Size = new Size(320, 90);
        btnHastaKayit.Location = new Point(60, 50);
        btnHastaKayit.Cursor = Cursors.Hand;
        btnHastaKayit.Click += btnHastaKayit_Click;
        btnHastaKayit.MouseEnter += Buton_MouseEnter;
        btnHastaKayit.MouseLeave += Buton_MouseLeave;

        // btnRandevuListeleme
        btnRandevuListeleme.Text = "📅  RANDEVU LİSTELEME";
        btnRandevuListeleme.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        btnRandevuListeleme.BackColor = Color.White;
        btnRandevuListeleme.ForeColor = Color.FromArgb(0, 119, 182);
        btnRandevuListeleme.FlatStyle = FlatStyle.Flat;
        btnRandevuListeleme.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
        btnRandevuListeleme.FlatAppearance.BorderSize = 2;
        btnRandevuListeleme.Size = new Size(320, 90);
        btnRandevuListeleme.Location = new Point(400, 50);
        btnRandevuListeleme.Cursor = Cursors.Hand;
        btnRandevuListeleme.Click += btnRandevuListeleme_Click;
        btnRandevuListeleme.MouseEnter += Buton_MouseEnter;
        btnRandevuListeleme.MouseLeave += Buton_MouseLeave;

        // btnTedaviGecmisi
        btnTedaviGecmisi.Text = "📋  TEDAVİ GEÇMİŞİ";
        btnTedaviGecmisi.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        btnTedaviGecmisi.BackColor = Color.White;
        btnTedaviGecmisi.ForeColor = Color.FromArgb(0, 119, 182);
        btnTedaviGecmisi.FlatStyle = FlatStyle.Flat;
        btnTedaviGecmisi.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
        btnTedaviGecmisi.FlatAppearance.BorderSize = 2;
        btnTedaviGecmisi.Size = new Size(320, 90);
        btnTedaviGecmisi.Location = new Point(60, 170);
        btnTedaviGecmisi.Cursor = Cursors.Hand;
        btnTedaviGecmisi.Click += btnTedaviGecmisi_Click;
        btnTedaviGecmisi.MouseEnter += Buton_MouseEnter;
        btnTedaviGecmisi.MouseLeave += Buton_MouseLeave;

        // btnCikis
        btnCikis.Text = "🚪  ÇIKIŞ";
        btnCikis.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        btnCikis.BackColor = Color.White;
        btnCikis.ForeColor = Color.FromArgb(200, 50, 50);
        btnCikis.FlatStyle = FlatStyle.Flat;
        btnCikis.FlatAppearance.BorderColor = Color.FromArgb(200, 50, 50);
        btnCikis.FlatAppearance.BorderSize = 2;
        btnCikis.Size = new Size(320, 90);
        btnCikis.Location = new Point(400, 170);
        btnCikis.Cursor = Cursors.Hand;
        btnCikis.Click += btnCikis_Click;

        // ozetTimer
        ozetTimer.Interval = 1000;
        ozetTimer.Tick += ozetTimer_Tick;

        // AnaForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 500);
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
