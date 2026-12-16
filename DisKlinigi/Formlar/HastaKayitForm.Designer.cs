namespace DisKlinigi.Formlar;

partial class HastaKayitForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlBaslik = null!;
    private Label lblBaslik = null!;
    private GroupBox grpForm = null!;
    private Label lblTC = null!;
    private TextBox txtTC = null!;
    private Label lblAd = null!;
    private TextBox txtAd = null!;
    private Label lblSoyad = null!;
    private TextBox txtSoyad = null!;
    private Label lblTelefon = null!;
    private TextBox txtTelefon = null!;
    private Label lblDogum = null!;
    private DateTimePicker dtpDogumTarihi = null!;
    private Label lblCinsiyet = null!;
    private ComboBox cmbCinsiyet = null!;
    private Label lblAdres = null!;
    private TextBox txtAdres = null!;
    private Button btnEkle = null!;
    private Button btnGuncelle = null!;
    private Button btnSil = null!;
    private Button btnTemizle = null!;
    private Button btnGeriAl = null!;
    private GroupBox grpListe = null!;
    private DataGridView dgvHastalar = null!;
    private Label lblAra = null!;
    private TextBox txtAra = null!;
    private Label lblFiltre = null!;
    private ComboBox cmbFiltreCinsiyet = null!;
    private Label lblToplam = null!;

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
        lblTC = new Label();
        txtTC = new TextBox();
        lblAd = new Label();
        txtAd = new TextBox();
        lblSoyad = new Label();
        txtSoyad = new TextBox();
        lblTelefon = new Label();
        txtTelefon = new TextBox();
        lblDogum = new Label();
        dtpDogumTarihi = new DateTimePicker();
        lblCinsiyet = new Label();
        cmbCinsiyet = new ComboBox();
        lblAdres = new Label();
        txtAdres = new TextBox();
        btnEkle = new Button();
        btnGuncelle = new Button();
        btnSil = new Button();
        btnTemizle = new Button();
        btnGeriAl = new Button();
        grpListe = new GroupBox();
        dgvHastalar = new DataGridView();
        lblAra = new Label();
        txtAra = new TextBox();
        lblFiltre = new Label();
        cmbFiltreCinsiyet = new ComboBox();
        lblToplam = new Label();

        SuspendLayout();

        // pnlBaslik
        pnlBaslik.BackColor = Color.FromArgb(0, 119, 182);
        pnlBaslik.Dock = DockStyle.Top;
        pnlBaslik.Height = 55;
        pnlBaslik.Controls.Add(lblBaslik);

        lblBaslik.Text = "HASTA KAYIT";
        lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblBaslik.ForeColor = Color.White;
        lblBaslik.Dock = DockStyle.Fill;
        lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

        // grpForm
        grpForm.Text = "Hasta Bilgileri";
        grpForm.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpForm.Location = new Point(15, 70);
        grpForm.Size = new Size(370, 470);

        lblTC.Text = "TC Kimlik No:";
        lblTC.Location = new Point(15, 35);
        lblTC.Size = new Size(120, 22);
        lblTC.Font = new Font("Segoe UI", 9F);

        txtTC.Location = new Point(15, 60);
        txtTC.Size = new Size(335, 25);
        txtTC.MaxLength = 11;
        txtTC.Font = new Font("Segoe UI", 10F);
        txtTC.KeyPress += txtTC_KeyPress;

        lblAd.Text = "Ad:";
        lblAd.Location = new Point(15, 95);
        lblAd.Size = new Size(120, 22);
        lblAd.Font = new Font("Segoe UI", 9F);

        txtAd.Location = new Point(15, 120);
        txtAd.Size = new Size(160, 25);
        txtAd.Font = new Font("Segoe UI", 10F);

        lblSoyad.Text = "Soyad:";
        lblSoyad.Location = new Point(190, 95);
        lblSoyad.Size = new Size(120, 22);
        lblSoyad.Font = new Font("Segoe UI", 9F);

        txtSoyad.Location = new Point(190, 120);
        txtSoyad.Size = new Size(160, 25);
        txtSoyad.Font = new Font("Segoe UI", 10F);

        lblTelefon.Text = "Telefon:";
        lblTelefon.Location = new Point(15, 155);
        lblTelefon.Size = new Size(120, 22);
        lblTelefon.Font = new Font("Segoe UI", 9F);

        txtTelefon.Location = new Point(15, 180);
        txtTelefon.Size = new Size(335, 25);
        txtTelefon.Font = new Font("Segoe UI", 10F);

        lblDogum.Text = "Doğum Tarihi:";
        lblDogum.Location = new Point(15, 215);
        lblDogum.Size = new Size(160, 22);
        lblDogum.Font = new Font("Segoe UI", 9F);

        dtpDogumTarihi.Location = new Point(15, 240);
        dtpDogumTarihi.Size = new Size(160, 25);
        dtpDogumTarihi.Format = DateTimePickerFormat.Short;
        dtpDogumTarihi.Font = new Font("Segoe UI", 10F);

        lblCinsiyet.Text = "Cinsiyet:";
        lblCinsiyet.Location = new Point(190, 215);
        lblCinsiyet.Size = new Size(120, 22);
        lblCinsiyet.Font = new Font("Segoe UI", 9F);

        cmbCinsiyet.Location = new Point(190, 240);
        cmbCinsiyet.Size = new Size(160, 25);
        cmbCinsiyet.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCinsiyet.Font = new Font("Segoe UI", 10F);

        lblAdres.Text = "Adres:";
        lblAdres.Location = new Point(15, 275);
        lblAdres.Size = new Size(120, 22);
        lblAdres.Font = new Font("Segoe UI", 9F);

        txtAdres.Location = new Point(15, 300);
        txtAdres.Size = new Size(335, 70);
        txtAdres.Multiline = true;
        txtAdres.Font = new Font("Segoe UI", 10F);

        btnEkle.Text = "+ Ekle";
        btnEkle.Location = new Point(15, 385);
        btnEkle.Size = new Size(105, 35);
        btnEkle.BackColor = Color.FromArgb(0, 150, 199);
        btnEkle.ForeColor = Color.White;
        btnEkle.FlatStyle = FlatStyle.Flat;
        btnEkle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnEkle.Cursor = Cursors.Hand;
        btnEkle.Click += btnEkle_Click;

        btnGuncelle.Text = "✎ Güncelle";
        btnGuncelle.Location = new Point(125, 385);
        btnGuncelle.Size = new Size(105, 35);
        btnGuncelle.BackColor = Color.FromArgb(255, 183, 3);
        btnGuncelle.ForeColor = Color.White;
        btnGuncelle.FlatStyle = FlatStyle.Flat;
        btnGuncelle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnGuncelle.Enabled = false;
        btnGuncelle.Cursor = Cursors.Hand;
        btnGuncelle.Click += btnGuncelle_Click;

        btnSil.Text = "🗑 Sil";
        btnSil.Location = new Point(235, 385);
        btnSil.Size = new Size(115, 35);
        btnSil.BackColor = Color.FromArgb(220, 76, 100);
        btnSil.ForeColor = Color.White;
        btnSil.FlatStyle = FlatStyle.Flat;
        btnSil.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSil.Enabled = false;
        btnSil.Cursor = Cursors.Hand;
        btnSil.Click += btnSil_Click;

        btnTemizle.Text = "⟲ Temizle";
        btnTemizle.Location = new Point(15, 425);
        btnTemizle.Size = new Size(165, 32);
        btnTemizle.BackColor = Color.Gainsboro;
        btnTemizle.FlatStyle = FlatStyle.Flat;
        btnTemizle.Font = new Font("Segoe UI", 9.5F);
        btnTemizle.Cursor = Cursors.Hand;
        btnTemizle.Click += btnTemizle_Click;

        btnGeriAl.Text = "↶ Silmeyi Geri Al";
        btnGeriAl.Location = new Point(185, 425);
        btnGeriAl.Size = new Size(165, 32);
        btnGeriAl.BackColor = Color.FromArgb(144, 224, 239);
        btnGeriAl.FlatStyle = FlatStyle.Flat;
        btnGeriAl.Font = new Font("Segoe UI", 9.5F);
        btnGeriAl.Cursor = Cursors.Hand;
        btnGeriAl.Click += btnGeriAl_Click;

        grpForm.Controls.AddRange(new Control[]
        {
            lblTC, txtTC, lblAd, txtAd, lblSoyad, txtSoyad,
            lblTelefon, txtTelefon, lblDogum, dtpDogumTarihi,
            lblCinsiyet, cmbCinsiyet, lblAdres, txtAdres,
            btnEkle, btnGuncelle, btnSil, btnTemizle, btnGeriAl
        });

        // grpListe
        grpListe.Text = "Kayıtlı Hastalar";
        grpListe.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpListe.Location = new Point(395, 70);
        grpListe.Size = new Size(625, 470);

        lblAra.Text = "Ara:";
        lblAra.Location = new Point(15, 35);
        lblAra.Size = new Size(40, 22);
        lblAra.Font = new Font("Segoe UI", 9F);

        txtAra.Location = new Point(60, 32);
        txtAra.Size = new Size(280, 25);
        txtAra.Font = new Font("Segoe UI", 10F);
        txtAra.PlaceholderText = "Ad, soyad, TC veya telefon";
        txtAra.TextChanged += txtAra_TextChanged;

        lblFiltre.Text = "Cinsiyet:";
        lblFiltre.Location = new Point(355, 35);
        lblFiltre.Size = new Size(70, 22);
        lblFiltre.Font = new Font("Segoe UI", 9F);

        cmbFiltreCinsiyet.Location = new Point(425, 32);
        cmbFiltreCinsiyet.Size = new Size(180, 25);
        cmbFiltreCinsiyet.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFiltreCinsiyet.Items.AddRange(new[] { "Tümü", "Erkek", "Kadın", "Belirtilmedi" });
        cmbFiltreCinsiyet.SelectedIndex = 0;
        cmbFiltreCinsiyet.Font = new Font("Segoe UI", 10F);
        cmbFiltreCinsiyet.SelectedIndexChanged += cmbFiltreCinsiyet_SelectedIndexChanged;

        dgvHastalar.Location = new Point(15, 65);
        dgvHastalar.Size = new Size(590, 360);
        dgvHastalar.AllowUserToAddRows = false;
        dgvHastalar.AllowUserToDeleteRows = false;
        dgvHastalar.ReadOnly = true;
        dgvHastalar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHastalar.MultiSelect = false;
        dgvHastalar.RowHeadersVisible = false;
        dgvHastalar.BackgroundColor = Color.White;
        dgvHastalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvHastalar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 119, 182);
        dgvHastalar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvHastalar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dgvHastalar.EnableHeadersVisualStyles = false;
        dgvHastalar.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
        dgvHastalar.Columns.Add("TC", "TC");
        dgvHastalar.Columns.Add("Ad", "Ad");
        dgvHastalar.Columns.Add("Soyad", "Soyad");
        dgvHastalar.Columns.Add("Telefon", "Telefon");
        dgvHastalar.Columns.Add("Dogum", "Doğum");
        dgvHastalar.Columns.Add("Yas", "Yaş");
        dgvHastalar.Columns.Add("Cinsiyet", "Cinsiyet");
        dgvHastalar.Columns.Add("Adres", "Adres");
        dgvHastalar.CellClick += dgvHastalar_CellClick;
        dgvHastalar.CellDoubleClick += dgvHastalar_CellDoubleClick;

        lblToplam.Location = new Point(15, 435);
        lblToplam.Size = new Size(590, 22);
        lblToplam.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        lblToplam.ForeColor = Color.FromArgb(3, 4, 94);
        lblToplam.TextAlign = ContentAlignment.MiddleRight;

        grpListe.Controls.AddRange(new Control[]
        {
            lblAra, txtAra, lblFiltre, cmbFiltreCinsiyet, dgvHastalar, lblToplam
        });

        // HastaKayitForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1035, 555);
        BackColor = Color.FromArgb(202, 240, 248);
        Controls.Add(grpListe);
        Controls.Add(grpForm);
        Controls.Add(pnlBaslik);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Text = "Hasta Kayıt";
        ResumeLayout(false);
    }
}
