namespace DisKlinigi.Formlar;

partial class DoktorYonetimForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlBaslik = null!;
    private Label lblBaslik = null!;
    private GroupBox grpForm = null!;
    private Label lblAd = null!;
    private TextBox txtAd = null!;
    private Label lblSoyad = null!;
    private TextBox txtSoyad = null!;
    private Label lblUzmanlik = null!;
    private ComboBox cmbUzmanlik = null!;
    private Label lblKullaniciAdi = null!;
    private TextBox txtKullaniciAdi = null!;
    private Button btnKullaniciAdiUret = null!;
    private Label lblSifre = null!;
    private TextBox txtSifre = null!;
    private CheckBox chkSifreGoster = null!;
    private Label lblDurum = null!;
    private Button btnEkle = null!;
    private Button btnGuncelle = null!;
    private Button btnSil = null!;
    private Button btnTemizle = null!;
    private GroupBox grpListe = null!;
    private Label lblAra = null!;
    private TextBox txtAra = null!;
    private DataGridView dgvDoktorlar = null!;
    private Label lblToplam = null!;
    private Button btnKapat = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlBaslik = new Panel();
        lblBaslik = new Label();
        grpForm = new GroupBox();
        lblAd = new Label();
        txtAd = new TextBox();
        lblSoyad = new Label();
        txtSoyad = new TextBox();
        lblUzmanlik = new Label();
        cmbUzmanlik = new ComboBox();
        lblKullaniciAdi = new Label();
        txtKullaniciAdi = new TextBox();
        btnKullaniciAdiUret = new Button();
        lblSifre = new Label();
        txtSifre = new TextBox();
        chkSifreGoster = new CheckBox();
        lblDurum = new Label();
        btnEkle = new Button();
        btnGuncelle = new Button();
        btnSil = new Button();
        btnTemizle = new Button();
        grpListe = new GroupBox();
        lblAra = new Label();
        txtAra = new TextBox();
        dgvDoktorlar = new DataGridView();
        lblToplam = new Label();
        btnKapat = new Button();
        SuspendLayout();

        // pnlBaslik
        pnlBaslik.BackColor = Color.FromArgb(0, 119, 182);
        pnlBaslik.Dock = DockStyle.Top;
        pnlBaslik.Height = 55;
        pnlBaslik.Controls.Add(lblBaslik);

        lblBaslik.Text = "DOKTOR YÖNETİMİ";
        lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblBaslik.ForeColor = Color.White;
        lblBaslik.Dock = DockStyle.Fill;
        lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

        // grpForm
        grpForm.Text = "Doktor Bilgileri";
        grpForm.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpForm.Location = new Point(15, 70);
        grpForm.Size = new Size(420, 555);

        lblAd.Text = "Ad: *";
        lblAd.Location = new Point(15, 30);
        lblAd.Size = new Size(180, 22);
        lblAd.Font = new Font("Segoe UI", 9.5F);

        txtAd.Location = new Point(15, 55);
        txtAd.Size = new Size(180, 28);
        txtAd.Font = new Font("Segoe UI", 10.5F);
        txtAd.BorderStyle = BorderStyle.FixedSingle;

        lblSoyad.Text = "Soyad: *";
        lblSoyad.Location = new Point(210, 30);
        lblSoyad.Size = new Size(180, 22);
        lblSoyad.Font = new Font("Segoe UI", 9.5F);

        txtSoyad.Location = new Point(210, 55);
        txtSoyad.Size = new Size(190, 28);
        txtSoyad.Font = new Font("Segoe UI", 10.5F);
        txtSoyad.BorderStyle = BorderStyle.FixedSingle;

        lblUzmanlik.Text = "Uzmanlık: *";
        lblUzmanlik.Location = new Point(15, 95);
        lblUzmanlik.Size = new Size(200, 22);
        lblUzmanlik.Font = new Font("Segoe UI", 9.5F);

        cmbUzmanlik.Location = new Point(15, 120);
        cmbUzmanlik.Size = new Size(385, 28);
        cmbUzmanlik.DropDownStyle = ComboBoxStyle.DropDown;
        cmbUzmanlik.Font = new Font("Segoe UI", 10.5F);

        lblKullaniciAdi.Text = "Kullanıcı Adı: *";
        lblKullaniciAdi.Location = new Point(15, 165);
        lblKullaniciAdi.Size = new Size(200, 22);
        lblKullaniciAdi.Font = new Font("Segoe UI", 9.5F);

        txtKullaniciAdi.Location = new Point(15, 190);
        txtKullaniciAdi.Size = new Size(280, 28);
        txtKullaniciAdi.Font = new Font("Segoe UI", 10.5F);
        txtKullaniciAdi.BorderStyle = BorderStyle.FixedSingle;
        txtKullaniciAdi.PlaceholderText = "örn: ayilmaz";

        btnKullaniciAdiUret.Text = "🎲 Üret";
        btnKullaniciAdiUret.Location = new Point(300, 188);
        btnKullaniciAdiUret.Size = new Size(100, 32);
        btnKullaniciAdiUret.BackColor = Color.FromArgb(202, 240, 248);
        btnKullaniciAdiUret.FlatStyle = FlatStyle.Flat;
        btnKullaniciAdiUret.FlatAppearance.BorderSize = 0;
        btnKullaniciAdiUret.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnKullaniciAdiUret.Cursor = Cursors.Hand;
        btnKullaniciAdiUret.Click += btnKullaniciAdiUret_Click;

        lblSifre.Text = "Şifre: *  (en az 4 karakter)";
        lblSifre.Location = new Point(15, 235);
        lblSifre.Size = new Size(300, 22);
        lblSifre.Font = new Font("Segoe UI", 9.5F);

        txtSifre.Location = new Point(15, 260);
        txtSifre.Size = new Size(385, 28);
        txtSifre.Font = new Font("Segoe UI", 10.5F);
        txtSifre.Text = "1234";
        txtSifre.UseSystemPasswordChar = true;
        txtSifre.BorderStyle = BorderStyle.FixedSingle;

        chkSifreGoster.Text = "👁  Şifreyi göster";
        chkSifreGoster.Location = new Point(15, 295);
        chkSifreGoster.Size = new Size(200, 25);
        chkSifreGoster.Font = new Font("Segoe UI", 9F);
        chkSifreGoster.Cursor = Cursors.Hand;
        chkSifreGoster.CheckedChanged += chkSifreGoster_CheckedChanged;

        lblDurum.Location = new Point(15, 340);
        lblDurum.Size = new Size(390, 25);
        lblDurum.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblDurum.Text = "Yeni doktor ekleme modu";
        lblDurum.ForeColor = Color.FromArgb(40, 167, 69);
        lblDurum.TextAlign = ContentAlignment.MiddleCenter;
        lblDurum.BackColor = Color.FromArgb(248, 249, 250);

        btnEkle.Text = "+ EKLE";
        btnEkle.Location = new Point(15, 385);
        btnEkle.Size = new Size(115, 45);
        btnEkle.BackColor = Color.FromArgb(40, 167, 69);
        btnEkle.ForeColor = Color.White;
        btnEkle.FlatStyle = FlatStyle.Flat;
        btnEkle.FlatAppearance.BorderSize = 0;
        btnEkle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnEkle.Cursor = Cursors.Hand;
        btnEkle.Click += btnEkle_Click;

        btnGuncelle.Text = "✎ GÜNCELLE";
        btnGuncelle.Location = new Point(140, 385);
        btnGuncelle.Size = new Size(140, 45);
        btnGuncelle.BackColor = Color.FromArgb(255, 183, 3);
        btnGuncelle.ForeColor = Color.White;
        btnGuncelle.FlatStyle = FlatStyle.Flat;
        btnGuncelle.FlatAppearance.BorderSize = 0;
        btnGuncelle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnGuncelle.Enabled = false;
        btnGuncelle.Cursor = Cursors.Hand;
        btnGuncelle.Click += btnGuncelle_Click;

        btnSil.Text = "🗑 SİL";
        btnSil.Location = new Point(290, 385);
        btnSil.Size = new Size(110, 45);
        btnSil.BackColor = Color.FromArgb(220, 76, 100);
        btnSil.ForeColor = Color.White;
        btnSil.FlatStyle = FlatStyle.Flat;
        btnSil.FlatAppearance.BorderSize = 0;
        btnSil.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSil.Enabled = false;
        btnSil.Cursor = Cursors.Hand;
        btnSil.Click += btnSil_Click;

        btnTemizle.Text = "⟲  Formu Temizle (Yeni Ekle)";
        btnTemizle.Location = new Point(15, 440);
        btnTemizle.Size = new Size(385, 40);
        btnTemizle.BackColor = Color.Gainsboro;
        btnTemizle.FlatStyle = FlatStyle.Flat;
        btnTemizle.FlatAppearance.BorderSize = 0;
        btnTemizle.Font = new Font("Segoe UI", 9.5F);
        btnTemizle.Cursor = Cursors.Hand;
        btnTemizle.Click += btnTemizle_Click;

        grpForm.Controls.AddRange(new Control[]
        {
            lblAd, txtAd, lblSoyad, txtSoyad,
            lblUzmanlik, cmbUzmanlik,
            lblKullaniciAdi, txtKullaniciAdi, btnKullaniciAdiUret,
            lblSifre, txtSifre, chkSifreGoster,
            lblDurum, btnEkle, btnGuncelle, btnSil, btnTemizle
        });

        // grpListe
        grpListe.Text = "Kayıtlı Doktorlar";
        grpListe.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpListe.Location = new Point(445, 70);
        grpListe.Size = new Size(700, 555);

        lblAra.Text = "Ara:";
        lblAra.Location = new Point(15, 35);
        lblAra.Size = new Size(40, 22);
        lblAra.Font = new Font("Segoe UI", 9.5F);

        txtAra.Location = new Point(60, 32);
        txtAra.Size = new Size(620, 28);
        txtAra.Font = new Font("Segoe UI", 10F);
        txtAra.PlaceholderText = "Ad, soyad, uzmanlık veya kullanıcı adı...";
        txtAra.BorderStyle = BorderStyle.FixedSingle;
        txtAra.TextChanged += txtAra_TextChanged;

        dgvDoktorlar.Location = new Point(15, 70);
        dgvDoktorlar.Size = new Size(665, 445);
        dgvDoktorlar.AllowUserToAddRows = false;
        dgvDoktorlar.AllowUserToDeleteRows = false;
        dgvDoktorlar.ReadOnly = true;
        dgvDoktorlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDoktorlar.MultiSelect = false;
        dgvDoktorlar.RowHeadersVisible = false;
        dgvDoktorlar.BackgroundColor = Color.White;
        dgvDoktorlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDoktorlar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 119, 182);
        dgvDoktorlar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvDoktorlar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dgvDoktorlar.EnableHeadersVisualStyles = false;
        dgvDoktorlar.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        dgvDoktorlar.RowTemplate.Height = 30;
        dgvDoktorlar.Columns.Add("Id", "Id");
        dgvDoktorlar.Columns.Add("AdSoyad", "Ad Soyad");
        dgvDoktorlar.Columns.Add("Uzmanlik", "Uzmanlık");
        dgvDoktorlar.Columns.Add("KullaniciAdi", "Kullanıcı Adı");
        dgvDoktorlar.Columns.Add("Aktif", "Aktif Rnd.");
        dgvDoktorlar.Columns.Add("Tum", "Toplam Rnd.");
        dgvDoktorlar.Columns["Id"]!.Visible = false;
        dgvDoktorlar.Columns["AdSoyad"]!.FillWeight = 130;
        dgvDoktorlar.Columns["Uzmanlik"]!.FillWeight = 140;
        dgvDoktorlar.Columns["KullaniciAdi"]!.FillWeight = 100;
        dgvDoktorlar.Columns["Aktif"]!.FillWeight = 60;
        dgvDoktorlar.Columns["Tum"]!.FillWeight = 60;
        dgvDoktorlar.CellClick += dgvDoktorlar_CellClick;

        lblToplam.Location = new Point(15, 520);
        lblToplam.Size = new Size(665, 22);
        lblToplam.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        lblToplam.ForeColor = Color.FromArgb(3, 4, 94);
        lblToplam.TextAlign = ContentAlignment.MiddleRight;

        grpListe.Controls.AddRange(new Control[] { lblAra, txtAra, dgvDoktorlar, lblToplam });

        btnKapat.Text = "Kapat";
        btnKapat.Location = new Point(1020, 638);
        btnKapat.Size = new Size(125, 40);
        btnKapat.BackColor = Color.Gainsboro;
        btnKapat.FlatStyle = FlatStyle.Flat;
        btnKapat.FlatAppearance.BorderSize = 0;
        btnKapat.Font = new Font("Segoe UI", 10F);
        btnKapat.Cursor = Cursors.Hand;
        btnKapat.Click += btnKapat_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1160, 690);
        BackColor = Color.FromArgb(202, 240, 248);
        Controls.Add(btnKapat);
        Controls.Add(grpListe);
        Controls.Add(grpForm);
        Controls.Add(pnlBaslik);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Doktor Yönetimi";
        ResumeLayout(false);
    }
}
