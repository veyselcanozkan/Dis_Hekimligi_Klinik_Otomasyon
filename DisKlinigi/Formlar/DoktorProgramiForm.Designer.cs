namespace DisKlinigi.Formlar;

partial class DoktorProgramiForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlBaslik = null!;
    private Label lblBaslik = null!;
    private TabControl tabKontrol = null!;
    private TabPage tabProgram = null!;
    private TabPage tabIzin = null!;
    private Label lblDoktor = null!;
    private ComboBox cmbDoktor = null!;
    private DataGridView dgvProgram = null!;
    private Button btnProgramiKaydet = null!;
    private GroupBox grpYeniIzin = null!;
    private Label lblIzinDoktor = null!;
    private ComboBox cmbIzinDoktor = null!;
    private Label lblIzinBaslangic = null!;
    private DateTimePicker dtpIzinBaslangic = null!;
    private Label lblIzinBitis = null!;
    private DateTimePicker dtpIzinBitis = null!;
    private Label lblIzinAciklama = null!;
    private TextBox txtIzinAciklama = null!;
    private Button btnIzinEkle = null!;
    private DataGridView dgvIzinler = null!;
    private Button btnIzinSil = null!;
    private Label lblIzinSayi = null!;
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
        tabKontrol = new TabControl();
        tabProgram = new TabPage();
        tabIzin = new TabPage();
        lblDoktor = new Label();
        cmbDoktor = new ComboBox();
        dgvProgram = new DataGridView();
        btnProgramiKaydet = new Button();
        grpYeniIzin = new GroupBox();
        lblIzinDoktor = new Label();
        cmbIzinDoktor = new ComboBox();
        lblIzinBaslangic = new Label();
        dtpIzinBaslangic = new DateTimePicker();
        lblIzinBitis = new Label();
        dtpIzinBitis = new DateTimePicker();
        lblIzinAciklama = new Label();
        txtIzinAciklama = new TextBox();
        btnIzinEkle = new Button();
        dgvIzinler = new DataGridView();
        btnIzinSil = new Button();
        lblIzinSayi = new Label();
        btnKapat = new Button();
        SuspendLayout();

        pnlBaslik.BackColor = Color.FromArgb(0, 119, 182);
        pnlBaslik.Dock = DockStyle.Top;
        pnlBaslik.Height = 55;
        pnlBaslik.Controls.Add(lblBaslik);

        lblBaslik.Text = "DOKTOR PROGRAMI YÖNETİMİ";
        lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblBaslik.ForeColor = Color.White;
        lblBaslik.Dock = DockStyle.Fill;
        lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

        tabKontrol.Location = new Point(15, 70);
        tabKontrol.Size = new Size(1010, 565);
        tabKontrol.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        // ---- Tab Program ----
        tabProgram.Text = "📅 Çalışma Saatleri";
        tabProgram.BackColor = Color.White;
        tabProgram.Padding = new Padding(15);

        lblDoktor.Text = "Doktor:";
        lblDoktor.Location = new Point(20, 20);
        lblDoktor.Size = new Size(80, 25);
        lblDoktor.Font = new Font("Segoe UI", 10F);

        cmbDoktor.Location = new Point(100, 17);
        cmbDoktor.Size = new Size(350, 28);
        cmbDoktor.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDoktor.Font = new Font("Segoe UI", 10F);
        cmbDoktor.SelectedIndexChanged += cmbDoktor_SelectedIndexChanged;

        dgvProgram.Location = new Point(20, 60);
        dgvProgram.Size = new Size(960, 380);
        dgvProgram.AllowUserToAddRows = false;
        dgvProgram.AllowUserToDeleteRows = false;
        dgvProgram.RowHeadersVisible = false;
        dgvProgram.BackgroundColor = Color.White;
        dgvProgram.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvProgram.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 119, 182);
        dgvProgram.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvProgram.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        dgvProgram.EnableHeadersVisualStyles = false;
        dgvProgram.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
        dgvProgram.RowTemplate.Height = 36;
        dgvProgram.Columns.Add("Id", "Id");
        dgvProgram.Columns.Add("Gun", "Gün");
        var chkCol = new DataGridViewCheckBoxColumn { Name = "Calisiyor", HeaderText = "Çalışıyor mu?" };
        dgvProgram.Columns.Add(chkCol);
        dgvProgram.Columns.Add("Baslangic", "Başlangıç (ss:dd)");
        dgvProgram.Columns.Add("Bitis", "Bitiş (ss:dd)");
        dgvProgram.Columns["Id"]!.Visible = false;
        dgvProgram.Columns["Gun"]!.ReadOnly = true;
        dgvProgram.Columns["Gun"]!.FillWeight = 100;
        dgvProgram.Columns[2]!.FillWeight = 60;
        dgvProgram.Columns["Baslangic"]!.FillWeight = 70;
        dgvProgram.Columns["Bitis"]!.FillWeight = 70;

        btnProgramiKaydet.Text = "💾  Programı Kaydet";
        btnProgramiKaydet.Location = new Point(20, 455);
        btnProgramiKaydet.Size = new Size(220, 45);
        btnProgramiKaydet.BackColor = Color.FromArgb(40, 167, 69);
        btnProgramiKaydet.ForeColor = Color.White;
        btnProgramiKaydet.FlatStyle = FlatStyle.Flat;
        btnProgramiKaydet.FlatAppearance.BorderSize = 0;
        btnProgramiKaydet.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnProgramiKaydet.Cursor = Cursors.Hand;
        btnProgramiKaydet.Click += btnProgramiKaydet_Click;

        tabProgram.Controls.AddRange(new Control[] { lblDoktor, cmbDoktor, dgvProgram, btnProgramiKaydet });

        // ---- Tab İzin ----
        tabIzin.Text = "🏖 İzin / Tatil";
        tabIzin.BackColor = Color.White;
        tabIzin.Padding = new Padding(15);

        grpYeniIzin.Text = "Yeni İzin Ekle";
        grpYeniIzin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpYeniIzin.Location = new Point(15, 15);
        grpYeniIzin.Size = new Size(970, 130);

        lblIzinDoktor.Text = "Doktor:";
        lblIzinDoktor.Location = new Point(15, 35);
        lblIzinDoktor.Size = new Size(60, 22);
        lblIzinDoktor.Font = new Font("Segoe UI", 9.5F);

        cmbIzinDoktor.Location = new Point(80, 32);
        cmbIzinDoktor.Size = new Size(250, 28);
        cmbIzinDoktor.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbIzinDoktor.Font = new Font("Segoe UI", 10F);

        lblIzinBaslangic.Text = "Başlangıç:";
        lblIzinBaslangic.Location = new Point(345, 35);
        lblIzinBaslangic.Size = new Size(80, 22);
        lblIzinBaslangic.Font = new Font("Segoe UI", 9.5F);

        dtpIzinBaslangic.Location = new Point(430, 32);
        dtpIzinBaslangic.Size = new Size(130, 28);
        dtpIzinBaslangic.Format = DateTimePickerFormat.Short;

        lblIzinBitis.Text = "Bitiş:";
        lblIzinBitis.Location = new Point(575, 35);
        lblIzinBitis.Size = new Size(50, 22);
        lblIzinBitis.Font = new Font("Segoe UI", 9.5F);

        dtpIzinBitis.Location = new Point(625, 32);
        dtpIzinBitis.Size = new Size(130, 28);
        dtpIzinBitis.Format = DateTimePickerFormat.Short;

        lblIzinAciklama.Text = "Açıklama:";
        lblIzinAciklama.Location = new Point(15, 75);
        lblIzinAciklama.Size = new Size(80, 22);
        lblIzinAciklama.Font = new Font("Segoe UI", 9.5F);

        txtIzinAciklama.Location = new Point(80, 72);
        txtIzinAciklama.Size = new Size(675, 28);
        txtIzinAciklama.Font = new Font("Segoe UI", 10F);
        txtIzinAciklama.PlaceholderText = "Örn: Yıllık izin, kongre, hastalık...";

        btnIzinEkle.Text = "+ Ekle";
        btnIzinEkle.Location = new Point(770, 32);
        btnIzinEkle.Size = new Size(180, 68);
        btnIzinEkle.BackColor = Color.FromArgb(0, 150, 199);
        btnIzinEkle.ForeColor = Color.White;
        btnIzinEkle.FlatStyle = FlatStyle.Flat;
        btnIzinEkle.FlatAppearance.BorderSize = 0;
        btnIzinEkle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnIzinEkle.Cursor = Cursors.Hand;
        btnIzinEkle.Click += btnIzinEkle_Click;

        grpYeniIzin.Controls.AddRange(new Control[]
        {
            lblIzinDoktor, cmbIzinDoktor, lblIzinBaslangic, dtpIzinBaslangic,
            lblIzinBitis, dtpIzinBitis, lblIzinAciklama, txtIzinAciklama, btnIzinEkle
        });

        dgvIzinler.Location = new Point(15, 160);
        dgvIzinler.Size = new Size(970, 305);
        dgvIzinler.AllowUserToAddRows = false;
        dgvIzinler.AllowUserToDeleteRows = false;
        dgvIzinler.ReadOnly = true;
        dgvIzinler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvIzinler.MultiSelect = false;
        dgvIzinler.RowHeadersVisible = false;
        dgvIzinler.BackgroundColor = Color.White;
        dgvIzinler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvIzinler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 119, 182);
        dgvIzinler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvIzinler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dgvIzinler.EnableHeadersVisualStyles = false;
        dgvIzinler.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        dgvIzinler.RowTemplate.Height = 28;
        dgvIzinler.Columns.Add("Id", "Id");
        dgvIzinler.Columns.Add("Doktor", "Doktor");
        dgvIzinler.Columns.Add("Bas", "Başlangıç");
        dgvIzinler.Columns.Add("Bit", "Bitiş");
        dgvIzinler.Columns.Add("Gun", "Gün");
        dgvIzinler.Columns.Add("Aciklama", "Açıklama");
        dgvIzinler.Columns["Id"]!.Visible = false;

        btnIzinSil.Text = "🗑 Seçili İzni Sil";
        btnIzinSil.Location = new Point(15, 475);
        btnIzinSil.Size = new Size(180, 40);
        btnIzinSil.BackColor = Color.FromArgb(220, 76, 100);
        btnIzinSil.ForeColor = Color.White;
        btnIzinSil.FlatStyle = FlatStyle.Flat;
        btnIzinSil.FlatAppearance.BorderSize = 0;
        btnIzinSil.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnIzinSil.Cursor = Cursors.Hand;
        btnIzinSil.Click += btnIzinSil_Click;

        lblIzinSayi.Location = new Point(700, 480);
        lblIzinSayi.Size = new Size(285, 25);
        lblIzinSayi.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        lblIzinSayi.TextAlign = ContentAlignment.MiddleRight;
        lblIzinSayi.ForeColor = Color.FromArgb(3, 4, 94);

        tabIzin.Controls.AddRange(new Control[] { grpYeniIzin, dgvIzinler, btnIzinSil, lblIzinSayi });

        tabKontrol.Controls.Add(tabProgram);
        tabKontrol.Controls.Add(tabIzin);

        btnKapat.Text = "Kapat";
        btnKapat.Location = new Point(900, 645);
        btnKapat.Size = new Size(125, 40);
        btnKapat.BackColor = Color.Gainsboro;
        btnKapat.FlatStyle = FlatStyle.Flat;
        btnKapat.FlatAppearance.BorderSize = 0;
        btnKapat.Font = new Font("Segoe UI", 10F);
        btnKapat.Cursor = Cursors.Hand;
        btnKapat.Click += btnKapat_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1040, 700);
        BackColor = Color.FromArgb(202, 240, 248);
        Controls.Add(btnKapat);
        Controls.Add(tabKontrol);
        Controls.Add(pnlBaslik);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Doktor Programı";
        ResumeLayout(false);
    }
}
