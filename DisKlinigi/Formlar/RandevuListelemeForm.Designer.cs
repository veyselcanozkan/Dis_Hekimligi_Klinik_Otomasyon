namespace DisKlinigi.Formlar;

partial class RandevuListelemeForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlBaslik = null!;
    private Label lblBaslik = null!;
    private GroupBox grpForm = null!;
    private Label lblHasta = null!;
    private ComboBox cmbHasta = null!;
    private Label lblDoktor = null!;
    private ComboBox cmbDoktor = null!;
    private Label lblTarih = null!;
    private DateTimePicker dtpTarih = null!;
    private Label lblSaat = null!;
    private ComboBox cmbSaat = null!;
    private Label lblSaatBilgi = null!;
    private Label lblDurum = null!;
    private ComboBox cmbDurum = null!;
    private Label lblSikayet = null!;
    private TextBox txtSikayet = null!;
    private Button btnEkle = null!;
    private Button btnGuncelle = null!;
    private Button btnSil = null!;
    private Button btnYeni = null!;
    private Button btnGeriAl = null!;
    private GroupBox grpKuyruk = null!;
    private ListBox lstKuyruk = null!;
    private Button btnSiradakiCagir = null!;
    private Label lblKuyrukSayi = null!;
    private GroupBox grpListe = null!;
    private DataGridView dgvRandevular = null!;
    private Label lblFiltreTarih = null!;
    private DateTimePicker dtpFiltreBaslangic = null!;
    private Label lblTire = null!;
    private DateTimePicker dtpFiltreBitis = null!;
    private Label lblFiltreDurum = null!;
    private ComboBox cmbFiltreDurum = null!;
    private Label lblAra = null!;
    private TextBox txtAra = null!;
    private Button btnFiltrele = null!;
    private Button btnTumunuGoster = null!;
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
        lblHasta = new Label();
        cmbHasta = new ComboBox();
        lblDoktor = new Label();
        cmbDoktor = new ComboBox();
        lblTarih = new Label();
        dtpTarih = new DateTimePicker();
        lblSaat = new Label();
        cmbSaat = new ComboBox();
        lblSaatBilgi = new Label();
        lblDurum = new Label();
        cmbDurum = new ComboBox();
        lblSikayet = new Label();
        txtSikayet = new TextBox();
        btnEkle = new Button();
        btnGuncelle = new Button();
        btnSil = new Button();
        btnYeni = new Button();
        btnGeriAl = new Button();
        grpKuyruk = new GroupBox();
        lstKuyruk = new ListBox();
        btnSiradakiCagir = new Button();
        lblKuyrukSayi = new Label();
        grpListe = new GroupBox();
        dgvRandevular = new DataGridView();
        lblFiltreTarih = new Label();
        dtpFiltreBaslangic = new DateTimePicker();
        lblTire = new Label();
        dtpFiltreBitis = new DateTimePicker();
        lblFiltreDurum = new Label();
        cmbFiltreDurum = new ComboBox();
        lblAra = new Label();
        txtAra = new TextBox();
        btnFiltrele = new Button();
        btnTumunuGoster = new Button();
        lblToplam = new Label();

        SuspendLayout();

        // pnlBaslik
        pnlBaslik.BackColor = Color.FromArgb(0, 119, 182);
        pnlBaslik.Dock = DockStyle.Top;
        pnlBaslik.Height = 55;
        pnlBaslik.Controls.Add(lblBaslik);

        lblBaslik.Text = "RANDEVU LİSTELEME";
        lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblBaslik.ForeColor = Color.White;
        lblBaslik.Dock = DockStyle.Fill;
        lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

        // grpForm
        grpForm.Text = "Randevu Bilgileri";
        grpForm.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpForm.Location = new Point(15, 70);
        grpForm.Size = new Size(360, 450);

        lblHasta.Text = "Hasta:"; lblHasta.Location = new Point(15, 30); lblHasta.Size = new Size(80, 22);
        cmbHasta.Location = new Point(15, 55); cmbHasta.Size = new Size(325, 25);
        cmbHasta.DropDownStyle = ComboBoxStyle.DropDownList; cmbHasta.Font = new Font("Segoe UI", 10F);

        lblDoktor.Text = "Doktor:"; lblDoktor.Location = new Point(15, 90); lblDoktor.Size = new Size(80, 22);
        cmbDoktor.Location = new Point(15, 115); cmbDoktor.Size = new Size(325, 25);
        cmbDoktor.DropDownStyle = ComboBoxStyle.DropDownList; cmbDoktor.Font = new Font("Segoe UI", 10F);

        lblTarih.Text = "Tarih:"; lblTarih.Location = new Point(15, 150); lblTarih.Size = new Size(80, 22);
        dtpTarih.Location = new Point(15, 175); dtpTarih.Size = new Size(160, 25);
        dtpTarih.Format = DateTimePickerFormat.Short;

        lblSaat.Text = "Saat (boş slot):"; lblSaat.Location = new Point(190, 150); lblSaat.Size = new Size(150, 22);
        cmbSaat.Location = new Point(190, 175); cmbSaat.Size = new Size(150, 25);
        cmbSaat.DropDownStyle = ComboBoxStyle.DropDownList; cmbSaat.Font = new Font("Segoe UI", 10F);

        lblSaatBilgi.Location = new Point(15, 202); lblSaatBilgi.Size = new Size(325, 18);
        lblSaatBilgi.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
        lblSaatBilgi.ForeColor = Color.FromArgb(3, 4, 94);

        lblDurum.Text = "Durum:"; lblDurum.Location = new Point(15, 210); lblDurum.Size = new Size(80, 22);
        cmbDurum.Location = new Point(15, 235); cmbDurum.Size = new Size(325, 25);
        cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList; cmbDurum.Font = new Font("Segoe UI", 10F);

        lblSikayet.Text = "Şikayet / Açıklama:"; lblSikayet.Location = new Point(15, 270); lblSikayet.Size = new Size(200, 22);
        txtSikayet.Location = new Point(15, 295); txtSikayet.Size = new Size(325, 55); txtSikayet.Multiline = true;
        txtSikayet.Font = new Font("Segoe UI", 10F);

        btnEkle.Text = "+ Ekle"; btnEkle.Location = new Point(15, 360); btnEkle.Size = new Size(75, 35);
        btnEkle.BackColor = Color.FromArgb(0, 150, 199); btnEkle.ForeColor = Color.White;
        btnEkle.FlatStyle = FlatStyle.Flat; btnEkle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnEkle.Cursor = Cursors.Hand; btnEkle.Click += btnEkle_Click;

        btnGuncelle.Text = "✎ Güncelle"; btnGuncelle.Location = new Point(95, 360); btnGuncelle.Size = new Size(85, 35);
        btnGuncelle.BackColor = Color.FromArgb(255, 183, 3); btnGuncelle.ForeColor = Color.White;
        btnGuncelle.FlatStyle = FlatStyle.Flat; btnGuncelle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnGuncelle.Enabled = false; btnGuncelle.Cursor = Cursors.Hand; btnGuncelle.Click += btnGuncelle_Click;

        btnSil.Text = "🗑 Sil"; btnSil.Location = new Point(185, 360); btnSil.Size = new Size(75, 35);
        btnSil.BackColor = Color.FromArgb(220, 76, 100); btnSil.ForeColor = Color.White;
        btnSil.FlatStyle = FlatStyle.Flat; btnSil.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnSil.Enabled = false; btnSil.Cursor = Cursors.Hand; btnSil.Click += btnSil_Click;

        btnYeni.Text = "⟲ Yeni"; btnYeni.Location = new Point(265, 360); btnYeni.Size = new Size(75, 35);
        btnYeni.BackColor = Color.Gainsboro; btnYeni.FlatStyle = FlatStyle.Flat;
        btnYeni.Font = new Font("Segoe UI", 9F); btnYeni.Cursor = Cursors.Hand; btnYeni.Click += btnYeni_Click;

        btnGeriAl.Text = "↶ Silinen Randevuyu Geri Al (Stack)"; btnGeriAl.Location = new Point(15, 402); btnGeriAl.Size = new Size(325, 32);
        btnGeriAl.BackColor = Color.FromArgb(108, 117, 125); btnGeriAl.ForeColor = Color.White;
        btnGeriAl.FlatStyle = FlatStyle.Flat; btnGeriAl.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnGeriAl.Enabled = false; btnGeriAl.Cursor = Cursors.Hand; btnGeriAl.Click += btnGeriAl_Click;

        // Doktor veya tarih değişince saat seçeneklerini yeniden yükle
        cmbDoktor.SelectedIndexChanged += (s, e) => SaatleriYukle();
        dtpTarih.ValueChanged += (s, e) => SaatleriYukle();

        grpForm.Controls.AddRange(new Control[]
        {
            lblHasta, cmbHasta, lblDoktor, cmbDoktor, lblTarih, dtpTarih,
            lblSaat, cmbSaat, lblSaatBilgi, lblDurum, cmbDurum, lblSikayet, txtSikayet,
            btnEkle, btnGuncelle, btnSil, btnYeni, btnGeriAl
        });

        // grpKuyruk
        grpKuyruk.Text = "Bekleyen Sıra (PriorityQueue)";
        grpKuyruk.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpKuyruk.Location = new Point(15, 528);
        grpKuyruk.Size = new Size(360, 157);

        lstKuyruk.Location = new Point(15, 30);
        lstKuyruk.Size = new Size(325, 72);
        lstKuyruk.Font = new Font("Segoe UI", 9F);

        btnSiradakiCagir.Text = "▶ Sıradakini Çağır";
        btnSiradakiCagir.Location = new Point(15, 110);
        btnSiradakiCagir.Size = new Size(220, 35);
        btnSiradakiCagir.BackColor = Color.FromArgb(0, 119, 182);
        btnSiradakiCagir.ForeColor = Color.White;
        btnSiradakiCagir.FlatStyle = FlatStyle.Flat;
        btnSiradakiCagir.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSiradakiCagir.Cursor = Cursors.Hand;
        btnSiradakiCagir.Click += btnSiradakiCagir_Click;

        lblKuyrukSayi.Location = new Point(240, 117);
        lblKuyrukSayi.Size = new Size(100, 22);
        lblKuyrukSayi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblKuyrukSayi.ForeColor = Color.FromArgb(3, 4, 94);

        grpKuyruk.Controls.AddRange(new Control[] { lstKuyruk, btnSiradakiCagir, lblKuyrukSayi });

        // grpListe
        grpListe.Text = "Tüm Randevular";
        grpListe.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpListe.Location = new Point(385, 70);
        grpListe.Size = new Size(720, 615);

        lblFiltreTarih.Text = "Tarih aralığı:"; lblFiltreTarih.Location = new Point(15, 30); lblFiltreTarih.Size = new Size(90, 22);
        dtpFiltreBaslangic.Location = new Point(110, 27); dtpFiltreBaslangic.Size = new Size(110, 25);
        dtpFiltreBaslangic.Format = DateTimePickerFormat.Short;
        lblTire.Text = "—"; lblTire.Location = new Point(225, 30); lblTire.Size = new Size(15, 22);
        dtpFiltreBitis.Location = new Point(245, 27); dtpFiltreBitis.Size = new Size(110, 25);
        dtpFiltreBitis.Format = DateTimePickerFormat.Short;

        lblFiltreDurum.Text = "Durum:"; lblFiltreDurum.Location = new Point(370, 30); lblFiltreDurum.Size = new Size(50, 22);
        cmbFiltreDurum.Location = new Point(420, 27); cmbFiltreDurum.Size = new Size(120, 25);
        cmbFiltreDurum.DropDownStyle = ComboBoxStyle.DropDownList;

        lblAra.Text = "Ara:"; lblAra.Location = new Point(15, 60); lblAra.Size = new Size(40, 22);
        txtAra.Location = new Point(60, 57); txtAra.Size = new Size(295, 25);
        txtAra.PlaceholderText = "Hasta, doktor veya şikayet";

        btnFiltrele.Text = "🔍 Filtrele/Ara"; btnFiltrele.Location = new Point(370, 57); btnFiltrele.Size = new Size(170, 28);
        btnFiltrele.BackColor = Color.FromArgb(0, 119, 182); btnFiltrele.ForeColor = Color.White;
        btnFiltrele.FlatStyle = FlatStyle.Flat; btnFiltrele.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnFiltrele.Cursor = Cursors.Hand; btnFiltrele.Click += btnFiltrele_Click;

        btnTumunuGoster.Text = "Tümünü Göster"; btnTumunuGoster.Location = new Point(550, 57); btnTumunuGoster.Size = new Size(155, 28);
        btnTumunuGoster.BackColor = Color.Gainsboro; btnTumunuGoster.FlatStyle = FlatStyle.Flat;
        btnTumunuGoster.Font = new Font("Segoe UI", 9F); btnTumunuGoster.Cursor = Cursors.Hand;
        btnTumunuGoster.Click += btnTumunuGoster_Click;

        dgvRandevular.Location = new Point(15, 95);
        dgvRandevular.Size = new Size(690, 490);
        dgvRandevular.AllowUserToAddRows = false;
        dgvRandevular.AllowUserToDeleteRows = false;
        dgvRandevular.ReadOnly = true;
        dgvRandevular.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvRandevular.MultiSelect = false;
        dgvRandevular.RowHeadersVisible = false;
        dgvRandevular.BackgroundColor = Color.White;
        dgvRandevular.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvRandevular.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 119, 182);
        dgvRandevular.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvRandevular.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dgvRandevular.EnableHeadersVisualStyles = false;
        dgvRandevular.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
        dgvRandevular.Columns.Add("Id", "Id");
        dgvRandevular.Columns.Add("Tarih", "Tarih");
        dgvRandevular.Columns.Add("Saat", "Saat");
        dgvRandevular.Columns.Add("Hasta", "Hasta");
        dgvRandevular.Columns.Add("Doktor", "Doktor");
        dgvRandevular.Columns.Add("Sikayet", "Şikayet");
        dgvRandevular.Columns.Add("Durum", "Durum");
        dgvRandevular.Columns["Id"]!.Visible = false;
        dgvRandevular.CellClick += dgvRandevular_CellClick;

        lblToplam.Location = new Point(15, 590);
        lblToplam.Size = new Size(690, 22);
        lblToplam.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        lblToplam.TextAlign = ContentAlignment.MiddleRight;

        grpListe.Controls.AddRange(new Control[]
        {
            lblFiltreTarih, dtpFiltreBaslangic, lblTire, dtpFiltreBitis,
            lblFiltreDurum, cmbFiltreDurum, lblAra, txtAra,
            btnFiltrele, btnTumunuGoster, dgvRandevular, lblToplam
        });

        // RandevuListelemeForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1120, 700);
        BackColor = Color.FromArgb(202, 240, 248);
        Controls.Add(grpListe);
        Controls.Add(grpKuyruk);
        Controls.Add(grpForm);
        Controls.Add(pnlBaslik);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Text = "Randevu Listeleme";
        ResumeLayout(false);
    }
}
