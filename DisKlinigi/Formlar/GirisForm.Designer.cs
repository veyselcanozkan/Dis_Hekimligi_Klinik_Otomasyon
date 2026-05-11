namespace DisKlinigi.Formlar;

partial class GirisForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlSol = null!;
    private Label lblLogo = null!;
    private Label lblAdi = null!;
    private Label lblAciklama = null!;
    private Panel pnlSag = null!;
    private Label lblHosgeldiniz = null!;
    private Button btnHasta = null!;
    private Button btnDoktor = null!;
    private Button btnYonetici = null!;
    private Label lblKullanici = null!;
    private TextBox txtKullanici = null!;
    private Label lblSifre = null!;
    private TextBox txtSifre = null!;
    private Button btnGiris = null!;
    private Button btnCikis = null!;
    private Label lblIpucu = null!;
    private LinkLabel lnkKayitOl = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlSol = new Panel();
        lblLogo = new Label();
        lblAdi = new Label();
        lblAciklama = new Label();
        pnlSag = new Panel();
        lblHosgeldiniz = new Label();
        btnHasta = new Button();
        btnDoktor = new Button();
        btnYonetici = new Button();
        lblKullanici = new Label();
        txtKullanici = new TextBox();
        lblSifre = new Label();
        txtSifre = new TextBox();
        btnGiris = new Button();
        btnCikis = new Button();
        lblIpucu = new Label();
        lnkKayitOl = new LinkLabel();
        SuspendLayout();

        // pnlSol
        pnlSol.BackColor = Color.FromArgb(0, 119, 182);
        pnlSol.Dock = DockStyle.Left;
        pnlSol.Width = 360;
        pnlSol.Controls.Add(lblAciklama);
        pnlSol.Controls.Add(lblAdi);
        pnlSol.Controls.Add(lblLogo);

        lblLogo.Text = "🦷";
        lblLogo.Font = new Font("Segoe UI Emoji", 80F);
        lblLogo.ForeColor = Color.White;
        lblLogo.Location = new Point(0, 80);
        lblLogo.Size = new Size(360, 140);
        lblLogo.TextAlign = ContentAlignment.MiddleCenter;

        lblAdi.Text = "DİŞ KLİNİĞİ";
        lblAdi.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        lblAdi.ForeColor = Color.White;
        lblAdi.Location = new Point(0, 230);
        lblAdi.Size = new Size(360, 50);
        lblAdi.TextAlign = ContentAlignment.MiddleCenter;

        lblAciklama.Text = "Randevu Sistemi";
        lblAciklama.Font = new Font("Segoe UI", 12F);
        lblAciklama.ForeColor = Color.FromArgb(202, 240, 248);
        lblAciklama.Location = new Point(0, 280);
        lblAciklama.Size = new Size(360, 30);
        lblAciklama.TextAlign = ContentAlignment.MiddleCenter;

        // pnlSag
        pnlSag.Dock = DockStyle.Fill;
        pnlSag.BackColor = Color.White;
        pnlSag.Padding = new Padding(30);

        lblHosgeldiniz.Text = "Hoş Geldiniz";
        lblHosgeldiniz.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblHosgeldiniz.ForeColor = Color.FromArgb(3, 4, 94);
        lblHosgeldiniz.Location = new Point(35, 30);
        lblHosgeldiniz.Size = new Size(400, 35);

        // 3 sekme butonu
        btnHasta.Text = "👤  Hasta";
        btnHasta.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnHasta.FlatStyle = FlatStyle.Flat;
        btnHasta.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
        btnHasta.FlatAppearance.BorderSize = 2;
        btnHasta.Location = new Point(35, 80);
        btnHasta.Size = new Size(135, 45);
        btnHasta.Cursor = Cursors.Hand;
        btnHasta.Click += btnHasta_Click;

        btnDoktor.Text = "🩺  Doktor";
        btnDoktor.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnDoktor.FlatStyle = FlatStyle.Flat;
        btnDoktor.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
        btnDoktor.FlatAppearance.BorderSize = 2;
        btnDoktor.Location = new Point(175, 80);
        btnDoktor.Size = new Size(135, 45);
        btnDoktor.Cursor = Cursors.Hand;
        btnDoktor.Click += btnDoktor_Click;

        btnYonetici.Text = "⚙  Yönetici";
        btnYonetici.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnYonetici.FlatStyle = FlatStyle.Flat;
        btnYonetici.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
        btnYonetici.FlatAppearance.BorderSize = 2;
        btnYonetici.Location = new Point(315, 80);
        btnYonetici.Size = new Size(135, 45);
        btnYonetici.Cursor = Cursors.Hand;
        btnYonetici.Click += btnYonetici_Click;

        lblKullanici.Text = "TC Kimlik No:";
        lblKullanici.Font = new Font("Segoe UI", 10F);
        lblKullanici.Location = new Point(35, 155);
        lblKullanici.Size = new Size(200, 22);

        txtKullanici.Location = new Point(35, 180);
        txtKullanici.Size = new Size(415, 30);
        txtKullanici.Font = new Font("Segoe UI", 11F);
        txtKullanici.BorderStyle = BorderStyle.FixedSingle;

        lblSifre.Text = "Şifre:";
        lblSifre.Font = new Font("Segoe UI", 10F);
        lblSifre.Location = new Point(35, 225);
        lblSifre.Size = new Size(200, 22);

        txtSifre.Location = new Point(35, 250);
        txtSifre.Size = new Size(415, 30);
        txtSifre.Font = new Font("Segoe UI", 11F);
        txtSifre.UseSystemPasswordChar = true;
        txtSifre.BorderStyle = BorderStyle.FixedSingle;
        txtSifre.KeyDown += txtSifre_KeyDown;

        lblIpucu.Location = new Point(35, 285);
        lblIpucu.Size = new Size(415, 22);
        lblIpucu.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
        lblIpucu.ForeColor = Color.Gray;

        btnGiris.Text = "GİRİŞ YAP";
        btnGiris.Location = new Point(35, 325);
        btnGiris.Size = new Size(290, 45);
        btnGiris.BackColor = Color.FromArgb(0, 150, 199);
        btnGiris.ForeColor = Color.White;
        btnGiris.FlatStyle = FlatStyle.Flat;
        btnGiris.FlatAppearance.BorderSize = 0;
        btnGiris.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnGiris.Cursor = Cursors.Hand;
        btnGiris.Click += btnGiris_Click;

        btnCikis.Text = "ÇIKIŞ";
        btnCikis.Location = new Point(335, 325);
        btnCikis.Size = new Size(115, 45);
        btnCikis.BackColor = Color.Gainsboro;
        btnCikis.FlatStyle = FlatStyle.Flat;
        btnCikis.FlatAppearance.BorderSize = 0;
        btnCikis.Font = new Font("Segoe UI", 10F);
        btnCikis.Cursor = Cursors.Hand;
        btnCikis.Click += btnCikis_Click;

        lnkKayitOl.Text = "Hesabınız yok mu?  Yeni Hasta Kaydı Oluşturun";
        lnkKayitOl.Location = new Point(35, 395);
        lnkKayitOl.Size = new Size(415, 25);
        lnkKayitOl.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lnkKayitOl.LinkColor = Color.FromArgb(0, 119, 182);
        lnkKayitOl.ActiveLinkColor = Color.FromArgb(0, 150, 199);
        lnkKayitOl.TextAlign = ContentAlignment.MiddleCenter;
        lnkKayitOl.Cursor = Cursors.Hand;
        lnkKayitOl.LinkClicked += lnkKayitOl_LinkClicked;

        pnlSag.Controls.AddRange(new Control[]
        {
            lblHosgeldiniz, btnHasta, btnDoktor, btnYonetici,
            lblKullanici, txtKullanici, lblSifre, txtSifre, lblIpucu,
            btnGiris, btnCikis, lnkKayitOl
        });

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(860, 540);
        Controls.Add(pnlSag);
        Controls.Add(pnlSol);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Diş Kliniği Randevu Sistemi - Giriş";
        AcceptButton = btnGiris;
        ResumeLayout(false);
    }
}
