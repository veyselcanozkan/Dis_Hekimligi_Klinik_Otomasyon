namespace DisKlinigi.Formlar;

partial class TedaviGecmisiForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlBaslik = null!;
    private Label lblBaslik = null!;
    private GroupBox grpFiltre = null!;
    private Label lblHastaSec = null!;
    private ComboBox cmbHasta = null!;
    private Label lblAra = null!;
    private TextBox txtAra = null!;
    private GroupBox grpForm = null!;
    private Label lblEklemeHasta = null!;
    private ComboBox cmbEklemeHasta = null!;
    private Label lblDoktor = null!;
    private ComboBox cmbDoktor = null!;
    private Label lblTedaviKodu = null!;
    private ComboBox cmbTedaviKodu = null!;
    private Label lblTedaviAdi = null!;
    private Label lblTarih = null!;
    private DateTimePicker dtpTarih = null!;
    private Label lblUcret = null!;
    private NumericUpDown nudUcret = null!;
    private Label lblNotlar = null!;
    private TextBox txtNotlar = null!;
    private Button btnEkle = null!;
    private Button btnGuncelle = null!;
    private Button btnSil = null!;
    private Button btnYeni = null!;
    private GroupBox grpListe = null!;
    private DataGridView dgvTedaviler = null!;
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
        grpFiltre = new GroupBox();
        lblHastaSec = new Label();
        cmbHasta = new ComboBox();
        lblAra = new Label();
        txtAra = new TextBox();
        grpForm = new GroupBox();
        lblEklemeHasta = new Label();
        cmbEklemeHasta = new ComboBox();
        lblDoktor = new Label();
        cmbDoktor = new ComboBox();
        lblTedaviKodu = new Label();
        cmbTedaviKodu = new ComboBox();
        lblTedaviAdi = new Label();
        lblTarih = new Label();
        dtpTarih = new DateTimePicker();
        lblUcret = new Label();
        nudUcret = new NumericUpDown();
        lblNotlar = new Label();
        txtNotlar = new TextBox();
        btnEkle = new Button();
        btnGuncelle = new Button();
        btnSil = new Button();
        btnYeni = new Button();
        grpListe = new GroupBox();
        dgvTedaviler = new DataGridView();
        lblToplam = new Label();
        ((System.ComponentModel.ISupportInitialize)nudUcret).BeginInit();
        SuspendLayout();

        // pnlBaslik
        pnlBaslik.BackColor = Color.FromArgb(0, 119, 182);
        pnlBaslik.Dock = DockStyle.Top;
        pnlBaslik.Height = 55;
        pnlBaslik.Controls.Add(lblBaslik);
        lblBaslik.Text = "TEDAVİ GEÇMİŞİ";
        lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblBaslik.ForeColor = Color.White;
        lblBaslik.Dock = DockStyle.Fill;
        lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

        // grpFiltre
        grpFiltre.Text = "Filtre";
        grpFiltre.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpFiltre.Location = new Point(15, 70);
        grpFiltre.Size = new Size(1090, 80);

        lblHastaSec.Text = "Hasta:"; lblHastaSec.Location = new Point(15, 35); lblHastaSec.Size = new Size(50, 22);
        cmbHasta.Location = new Point(70, 32); cmbHasta.Size = new Size(360, 25);
        cmbHasta.DropDownStyle = ComboBoxStyle.DropDownList; cmbHasta.Font = new Font("Segoe UI", 10F);
        cmbHasta.SelectedIndexChanged += cmbHasta_SelectedIndexChanged;

        lblAra.Text = "Ara:"; lblAra.Location = new Point(450, 35); lblAra.Size = new Size(40, 22);
        txtAra.Location = new Point(495, 32); txtAra.Size = new Size(580, 25);
        txtAra.PlaceholderText = "Tedavi adı, kodu, doktor veya not"; txtAra.Font = new Font("Segoe UI", 10F);
        txtAra.TextChanged += txtAra_TextChanged;

        grpFiltre.Controls.AddRange(new Control[] { lblHastaSec, cmbHasta, lblAra, txtAra });

        // grpForm
        grpForm.Text = "Tedavi Bilgileri";
        grpForm.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpForm.Location = new Point(15, 160);
        grpForm.Size = new Size(360, 520);

        lblEklemeHasta.Text = "Hasta:"; lblEklemeHasta.Location = new Point(15, 30); lblEklemeHasta.Size = new Size(80, 22);
        cmbEklemeHasta.Location = new Point(15, 55); cmbEklemeHasta.Size = new Size(325, 25);
        cmbEklemeHasta.DropDownStyle = ComboBoxStyle.DropDownList; cmbEklemeHasta.Font = new Font("Segoe UI", 10F);

        lblDoktor.Text = "Doktor:"; lblDoktor.Location = new Point(15, 90); lblDoktor.Size = new Size(80, 22);
        cmbDoktor.Location = new Point(15, 115); cmbDoktor.Size = new Size(325, 25);
        cmbDoktor.DropDownStyle = ComboBoxStyle.DropDownList; cmbDoktor.Font = new Font("Segoe UI", 10F);

        lblTedaviKodu.Text = "Tedavi Kodu (Dictionary):"; lblTedaviKodu.Location = new Point(15, 150); lblTedaviKodu.Size = new Size(220, 22);
        cmbTedaviKodu.Location = new Point(15, 175); cmbTedaviKodu.Size = new Size(160, 25);
        cmbTedaviKodu.DropDownStyle = ComboBoxStyle.DropDownList; cmbTedaviKodu.Font = new Font("Segoe UI", 10F);
        cmbTedaviKodu.SelectedIndexChanged += cmbTedaviKodu_SelectedIndexChanged;

        lblTedaviAdi.Location = new Point(190, 178); lblTedaviAdi.Size = new Size(155, 22);
        lblTedaviAdi.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        lblTedaviAdi.ForeColor = Color.FromArgb(3, 4, 94);

        lblTarih.Text = "Tarih:"; lblTarih.Location = new Point(15, 210); lblTarih.Size = new Size(80, 22);
        dtpTarih.Location = new Point(15, 235); dtpTarih.Size = new Size(160, 25);
        dtpTarih.Format = DateTimePickerFormat.Short;

        lblUcret.Text = "Ücret (₺):"; lblUcret.Location = new Point(190, 210); lblUcret.Size = new Size(80, 22);
        nudUcret.Location = new Point(190, 235); nudUcret.Size = new Size(150, 25);
        nudUcret.Maximum = 999999; nudUcret.DecimalPlaces = 2; nudUcret.ThousandsSeparator = true;
        nudUcret.Font = new Font("Segoe UI", 10F);

        lblNotlar.Text = "Notlar:"; lblNotlar.Location = new Point(15, 270); lblNotlar.Size = new Size(80, 22);
        txtNotlar.Location = new Point(15, 295); txtNotlar.Size = new Size(325, 130);
        txtNotlar.Multiline = true; txtNotlar.Font = new Font("Segoe UI", 10F);

        btnEkle.Text = "+ Ekle"; btnEkle.Location = new Point(15, 440); btnEkle.Size = new Size(75, 35);
        btnEkle.BackColor = Color.FromArgb(0, 150, 199); btnEkle.ForeColor = Color.White;
        btnEkle.FlatStyle = FlatStyle.Flat; btnEkle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnEkle.Cursor = Cursors.Hand; btnEkle.Click += btnEkle_Click;

        btnGuncelle.Text = "✎ Güncelle"; btnGuncelle.Location = new Point(95, 440); btnGuncelle.Size = new Size(85, 35);
        btnGuncelle.BackColor = Color.FromArgb(255, 183, 3); btnGuncelle.ForeColor = Color.White;
        btnGuncelle.FlatStyle = FlatStyle.Flat; btnGuncelle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnGuncelle.Enabled = false; btnGuncelle.Cursor = Cursors.Hand; btnGuncelle.Click += btnGuncelle_Click;

        btnSil.Text = "🗑 Sil"; btnSil.Location = new Point(185, 440); btnSil.Size = new Size(75, 35);
        btnSil.BackColor = Color.FromArgb(220, 76, 100); btnSil.ForeColor = Color.White;
        btnSil.FlatStyle = FlatStyle.Flat; btnSil.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnSil.Enabled = false; btnSil.Cursor = Cursors.Hand; btnSil.Click += btnSil_Click;

        btnYeni.Text = "⟲ Yeni"; btnYeni.Location = new Point(265, 440); btnYeni.Size = new Size(75, 35);
        btnYeni.BackColor = Color.Gainsboro; btnYeni.FlatStyle = FlatStyle.Flat;
        btnYeni.Font = new Font("Segoe UI", 9F); btnYeni.Cursor = Cursors.Hand; btnYeni.Click += btnYeni_Click;

        grpForm.Controls.AddRange(new Control[]
        {
            lblEklemeHasta, cmbEklemeHasta, lblDoktor, cmbDoktor,
            lblTedaviKodu, cmbTedaviKodu, lblTedaviAdi,
            lblTarih, dtpTarih, lblUcret, nudUcret,
            lblNotlar, txtNotlar,
            btnEkle, btnGuncelle, btnSil, btnYeni
        });

        // grpListe
        grpListe.Text = "Tedavi Kayıtları";
        grpListe.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpListe.Location = new Point(385, 160);
        grpListe.Size = new Size(720, 520);

        dgvTedaviler.Location = new Point(15, 30);
        dgvTedaviler.Size = new Size(690, 450);
        dgvTedaviler.AllowUserToAddRows = false;
        dgvTedaviler.AllowUserToDeleteRows = false;
        dgvTedaviler.ReadOnly = true;
        dgvTedaviler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvTedaviler.MultiSelect = false;
        dgvTedaviler.RowHeadersVisible = false;
        dgvTedaviler.BackgroundColor = Color.White;
        dgvTedaviler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvTedaviler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 119, 182);
        dgvTedaviler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvTedaviler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dgvTedaviler.EnableHeadersVisualStyles = false;
        dgvTedaviler.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
        dgvTedaviler.Columns.Add("Id", "Id");
        dgvTedaviler.Columns.Add("Tarih", "Tarih");
        dgvTedaviler.Columns.Add("Hasta", "Hasta");
        dgvTedaviler.Columns.Add("Doktor", "Doktor");
        dgvTedaviler.Columns.Add("Kod", "Kod");
        dgvTedaviler.Columns.Add("Tedavi", "Tedavi");
        dgvTedaviler.Columns.Add("Ucret", "Ücret");
        dgvTedaviler.Columns.Add("Notlar", "Notlar");
        dgvTedaviler.Columns["Id"]!.Visible = false;
        dgvTedaviler.CellClick += dgvTedaviler_CellClick;

        lblToplam.Location = new Point(15, 485);
        lblToplam.Size = new Size(690, 22);
        lblToplam.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblToplam.ForeColor = Color.FromArgb(3, 4, 94);
        lblToplam.TextAlign = ContentAlignment.MiddleRight;

        grpListe.Controls.AddRange(new Control[] { dgvTedaviler, lblToplam });

        // TedaviGecmisiForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1120, 700);
        BackColor = Color.FromArgb(202, 240, 248);
        Controls.Add(grpListe);
        Controls.Add(grpForm);
        Controls.Add(grpFiltre);
        Controls.Add(pnlBaslik);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Text = "Tedavi Geçmişi";
        ((System.ComponentModel.ISupportInitialize)nudUcret).EndInit();
        ResumeLayout(false);
    }
}
