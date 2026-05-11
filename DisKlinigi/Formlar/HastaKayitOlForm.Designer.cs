namespace DisKlinigi.Formlar;

partial class HastaKayitOlForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlBaslik = null!;
    private Label lblBaslik = null!;
    private Label lblAltBaslik = null!;
    private GroupBox grpKisisel = null!;
    private Label lblTC = null!;
    private TextBox txtTC = null!;
    private Label lblAd = null!;
    private TextBox txtAd = null!;
    private Label lblSoyad = null!;
    private TextBox txtSoyad = null!;
    private Label lblDogum = null!;
    private DateTimePicker dtpDogumTarihi = null!;
    private Label lblCinsiyet = null!;
    private ComboBox cmbCinsiyet = null!;
    private Label lblTelefon = null!;
    private TextBox txtTelefon = null!;
    private Label lblAdres = null!;
    private TextBox txtAdres = null!;
    private GroupBox grpSifre = null!;
    private Label lblSifre = null!;
    private TextBox txtSifre = null!;
    private Label lblSifreTekrar = null!;
    private TextBox txtSifreTekrar = null!;
    private CheckBox chkSifreGoster = null!;
    private CheckBox chkKabul = null!;
    private Button btnKaydOl = null!;
    private Button btnIptal = null!;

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
        lblAltBaslik = new Label();
        grpKisisel = new GroupBox();
        lblTC = new Label();
        txtTC = new TextBox();
        lblAd = new Label();
        txtAd = new TextBox();
        lblSoyad = new Label();
        txtSoyad = new TextBox();
        lblDogum = new Label();
        dtpDogumTarihi = new DateTimePicker();
        lblCinsiyet = new Label();
        cmbCinsiyet = new ComboBox();
        lblTelefon = new Label();
        txtTelefon = new TextBox();
        lblAdres = new Label();
        txtAdres = new TextBox();
        grpSifre = new GroupBox();
        lblSifre = new Label();
        txtSifre = new TextBox();
        lblSifreTekrar = new Label();
        txtSifreTekrar = new TextBox();
        chkSifreGoster = new CheckBox();
        chkKabul = new CheckBox();
        btnKaydOl = new Button();
        btnIptal = new Button();
        SuspendLayout();

        // pnlBaslik
        pnlBaslik.BackColor = Color.FromArgb(0, 119, 182);
        pnlBaslik.Dock = DockStyle.Top;
        pnlBaslik.Height = 80;
        pnlBaslik.Controls.Add(lblAltBaslik);
        pnlBaslik.Controls.Add(lblBaslik);

        lblBaslik.Text = "YENİ HASTA KAYDI";
        lblBaslik.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblBaslik.ForeColor = Color.White;
        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Height = 45;
        lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

        lblAltBaslik.Text = "Hesap oluşturarak randevularınızı online yönetin";
        lblAltBaslik.Font = new Font("Segoe UI", 9.5F);
        lblAltBaslik.ForeColor = Color.FromArgb(202, 240, 248);
        lblAltBaslik.Dock = DockStyle.Bottom;
        lblAltBaslik.Height = 30;
        lblAltBaslik.TextAlign = ContentAlignment.MiddleCenter;

        // grpKisisel
        grpKisisel.Text = "Kişisel Bilgiler";
        grpKisisel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpKisisel.Location = new Point(20, 95);
        grpKisisel.Size = new Size(440, 450);

        lblTC.Text = "TC Kimlik No: *";
        lblTC.Location = new Point(15, 30);
        lblTC.Size = new Size(200, 22);
        lblTC.Font = new Font("Segoe UI", 9.5F);

        txtTC.Location = new Point(15, 55);
        txtTC.Size = new Size(405, 28);
        txtTC.MaxLength = 11;
        txtTC.Font = new Font("Segoe UI", 10.5F);
        txtTC.BorderStyle = BorderStyle.FixedSingle;
        txtTC.KeyPress += txtTC_KeyPress;

        lblAd.Text = "Ad: *";
        lblAd.Location = new Point(15, 90);
        lblAd.Size = new Size(200, 22);
        lblAd.Font = new Font("Segoe UI", 9.5F);

        txtAd.Location = new Point(15, 115);
        txtAd.Size = new Size(195, 28);
        txtAd.Font = new Font("Segoe UI", 10.5F);
        txtAd.BorderStyle = BorderStyle.FixedSingle;

        lblSoyad.Text = "Soyad: *";
        lblSoyad.Location = new Point(225, 90);
        lblSoyad.Size = new Size(200, 22);
        lblSoyad.Font = new Font("Segoe UI", 9.5F);

        txtSoyad.Location = new Point(225, 115);
        txtSoyad.Size = new Size(195, 28);
        txtSoyad.Font = new Font("Segoe UI", 10.5F);
        txtSoyad.BorderStyle = BorderStyle.FixedSingle;

        lblDogum.Text = "Doğum Tarihi: *";
        lblDogum.Location = new Point(15, 150);
        lblDogum.Size = new Size(200, 22);
        lblDogum.Font = new Font("Segoe UI", 9.5F);

        dtpDogumTarihi.Location = new Point(15, 175);
        dtpDogumTarihi.Size = new Size(195, 28);
        dtpDogumTarihi.Format = DateTimePickerFormat.Short;
        dtpDogumTarihi.Font = new Font("Segoe UI", 10F);

        lblCinsiyet.Text = "Cinsiyet:";
        lblCinsiyet.Location = new Point(225, 150);
        lblCinsiyet.Size = new Size(200, 22);
        lblCinsiyet.Font = new Font("Segoe UI", 9.5F);

        cmbCinsiyet.Location = new Point(225, 175);
        cmbCinsiyet.Size = new Size(195, 28);
        cmbCinsiyet.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCinsiyet.Font = new Font("Segoe UI", 10F);

        lblTelefon.Text = "Telefon: *";
        lblTelefon.Location = new Point(15, 210);
        lblTelefon.Size = new Size(200, 22);
        lblTelefon.Font = new Font("Segoe UI", 9.5F);

        txtTelefon.Location = new Point(15, 235);
        txtTelefon.Size = new Size(405, 28);
        txtTelefon.Font = new Font("Segoe UI", 10.5F);
        txtTelefon.BorderStyle = BorderStyle.FixedSingle;
        txtTelefon.PlaceholderText = "0555 123 45 67";

        lblAdres.Text = "Adres:";
        lblAdres.Location = new Point(15, 270);
        lblAdres.Size = new Size(200, 22);
        lblAdres.Font = new Font("Segoe UI", 9.5F);

        txtAdres.Location = new Point(15, 295);
        txtAdres.Size = new Size(405, 130);
        txtAdres.Multiline = true;
        txtAdres.Font = new Font("Segoe UI", 10F);
        txtAdres.BorderStyle = BorderStyle.FixedSingle;

        grpKisisel.Controls.AddRange(new Control[]
        {
            lblTC, txtTC, lblAd, txtAd, lblSoyad, txtSoyad,
            lblDogum, dtpDogumTarihi, lblCinsiyet, cmbCinsiyet,
            lblTelefon, txtTelefon, lblAdres, txtAdres
        });

        // grpSifre
        grpSifre.Text = "Hesap Şifresi";
        grpSifre.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpSifre.Location = new Point(475, 95);
        grpSifre.Size = new Size(380, 280);

        lblSifre.Text = "Şifre: *  (en az 4 karakter)";
        lblSifre.Location = new Point(15, 30);
        lblSifre.Size = new Size(300, 22);
        lblSifre.Font = new Font("Segoe UI", 9.5F);

        txtSifre.Location = new Point(15, 55);
        txtSifre.Size = new Size(345, 28);
        txtSifre.Font = new Font("Segoe UI", 10.5F);
        txtSifre.UseSystemPasswordChar = true;
        txtSifre.BorderStyle = BorderStyle.FixedSingle;

        lblSifreTekrar.Text = "Şifre Tekrar: *";
        lblSifreTekrar.Location = new Point(15, 95);
        lblSifreTekrar.Size = new Size(300, 22);
        lblSifreTekrar.Font = new Font("Segoe UI", 9.5F);

        txtSifreTekrar.Location = new Point(15, 120);
        txtSifreTekrar.Size = new Size(345, 28);
        txtSifreTekrar.Font = new Font("Segoe UI", 10.5F);
        txtSifreTekrar.UseSystemPasswordChar = true;
        txtSifreTekrar.BorderStyle = BorderStyle.FixedSingle;

        chkSifreGoster.Text = "👁  Şifreyi göster";
        chkSifreGoster.Location = new Point(15, 160);
        chkSifreGoster.Size = new Size(200, 25);
        chkSifreGoster.Font = new Font("Segoe UI", 9.5F);
        chkSifreGoster.Cursor = Cursors.Hand;
        chkSifreGoster.CheckedChanged += chkSifreGoster_CheckedChanged;

        chkKabul.Text = "Kişisel verilerimin işlenmesine onay veriyorum.";
        chkKabul.Location = new Point(15, 220);
        chkKabul.Size = new Size(345, 35);
        chkKabul.Font = new Font("Segoe UI", 9F);
        chkKabul.ForeColor = Color.FromArgb(3, 4, 94);
        chkKabul.Cursor = Cursors.Hand;

        grpSifre.Controls.AddRange(new Control[]
        {
            lblSifre, txtSifre, lblSifreTekrar, txtSifreTekrar,
            chkSifreGoster, chkKabul
        });

        // Butonlar
        btnKaydOl.Text = "✓  KAYIT OL";
        btnKaydOl.Location = new Point(475, 400);
        btnKaydOl.Size = new Size(265, 55);
        btnKaydOl.BackColor = Color.FromArgb(40, 167, 69);
        btnKaydOl.ForeColor = Color.White;
        btnKaydOl.FlatStyle = FlatStyle.Flat;
        btnKaydOl.FlatAppearance.BorderSize = 0;
        btnKaydOl.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnKaydOl.Cursor = Cursors.Hand;
        btnKaydOl.Click += btnKaydOl_Click;

        btnIptal.Text = "İptal";
        btnIptal.Location = new Point(750, 400);
        btnIptal.Size = new Size(105, 55);
        btnIptal.BackColor = Color.Gainsboro;
        btnIptal.FlatStyle = FlatStyle.Flat;
        btnIptal.FlatAppearance.BorderSize = 0;
        btnIptal.Font = new Font("Segoe UI", 10F);
        btnIptal.Cursor = Cursors.Hand;
        btnIptal.Click += btnIptal_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(880, 570);
        BackColor = Color.FromArgb(202, 240, 248);
        Controls.Add(btnIptal);
        Controls.Add(btnKaydOl);
        Controls.Add(grpSifre);
        Controls.Add(grpKisisel);
        Controls.Add(pnlBaslik);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Hasta Kayıt";
        AcceptButton = btnKaydOl;
        ResumeLayout(false);
    }
}
