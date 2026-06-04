namespace DisKlinigi.Formlar;

partial class RaporForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlBaslik = null!;
    private Label lblBaslik = null!;
    private Panel pnlFiltre = null!;
    private Label lblBaslangic = null!;
    private DateTimePicker dtpBaslangic = null!;
    private Label lblBitis = null!;
    private DateTimePicker dtpBitis = null!;
    private Button btnYenile = null!;
    private Button btnBuAy = null!;
    private Button btnGecenAy = null!;
    private Button btnBuYil = null!;
    private Label lblAralik = null!;
    private Panel pnlKartlar = null!;
    private Label lblL1 = null!, lblL2 = null!, lblL3 = null!, lblL4 = null!, lblL5 = null!;
    private Label lblToplamRandevu = null!;
    private Label lblTamamlanan = null!;
    private Label lblTamamlananHasta = null!;
    private Label lblIptal = null!;
    private Label lblToplamGelir = null!;
    private TabControl tabKontrol = null!;
    private TabPage tabDoktor = null!, tabHasta = null!, tabAylik = null!, tabTedavi = null!;
    private DataGridView dgvDoktor = null!, dgvHasta = null!, dgvAylik = null!, dgvTedaviTuru = null!;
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
        pnlFiltre = new Panel();
        lblBaslangic = new Label();
        dtpBaslangic = new DateTimePicker();
        lblBitis = new Label();
        dtpBitis = new DateTimePicker();
        btnYenile = new Button();
        btnBuAy = new Button();
        btnGecenAy = new Button();
        btnBuYil = new Button();
        lblAralik = new Label();
        pnlKartlar = new Panel();
        lblL1 = new Label(); lblL2 = new Label(); lblL3 = new Label(); lblL4 = new Label(); lblL5 = new Label();
        lblToplamRandevu = new Label();
        lblTamamlanan = new Label();
        lblTamamlananHasta = new Label();
        lblIptal = new Label();
        lblToplamGelir = new Label();
        tabKontrol = new TabControl();
        tabDoktor = new TabPage();
        tabHasta = new TabPage();
        tabAylik = new TabPage();
        tabTedavi = new TabPage();
        dgvDoktor = new DataGridView();
        dgvHasta = new DataGridView();
        dgvAylik = new DataGridView();
        dgvTedaviTuru = new DataGridView();
        btnKapat = new Button();
        SuspendLayout();

        pnlBaslik.BackColor = Color.FromArgb(0, 119, 182);
        pnlBaslik.Dock = DockStyle.Top;
        pnlBaslik.Height = 55;
        pnlBaslik.Controls.Add(lblBaslik);

        lblBaslik.Text = "RAPORLAR";
        lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblBaslik.ForeColor = Color.White;
        lblBaslik.Dock = DockStyle.Fill;
        lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

        // Filtre paneli
        pnlFiltre.Location = new Point(15, 70);
        pnlFiltre.Size = new Size(1180, 60);
        pnlFiltre.BackColor = Color.White;

        lblBaslangic.Text = "Başlangıç:";
        lblBaslangic.Location = new Point(15, 20);
        lblBaslangic.Size = new Size(80, 22);
        lblBaslangic.Font = new Font("Segoe UI", 9.5F);

        dtpBaslangic.Location = new Point(100, 17);
        dtpBaslangic.Size = new Size(140, 28);
        dtpBaslangic.Format = DateTimePickerFormat.Short;

        lblBitis.Text = "Bitiş:";
        lblBitis.Location = new Point(255, 20);
        lblBitis.Size = new Size(50, 22);
        lblBitis.Font = new Font("Segoe UI", 9.5F);

        dtpBitis.Location = new Point(310, 17);
        dtpBitis.Size = new Size(140, 28);
        dtpBitis.Format = DateTimePickerFormat.Short;

        btnYenile.Text = "🔄 Filtrele";
        btnYenile.Location = new Point(465, 13);
        btnYenile.Size = new Size(105, 35);
        btnYenile.BackColor = Color.FromArgb(0, 119, 182);
        btnYenile.ForeColor = Color.White;
        btnYenile.FlatStyle = FlatStyle.Flat;
        btnYenile.FlatAppearance.BorderSize = 0;
        btnYenile.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnYenile.Cursor = Cursors.Hand;
        btnYenile.Click += btnYenile_Click;

        btnBuAy.Text = "Bu Ay";
        btnBuAy.Location = new Point(580, 13);
        btnBuAy.Size = new Size(85, 35);
        btnBuAy.BackColor = Color.FromArgb(202, 240, 248);
        btnBuAy.FlatStyle = FlatStyle.Flat;
        btnBuAy.FlatAppearance.BorderSize = 0;
        btnBuAy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnBuAy.Cursor = Cursors.Hand;
        btnBuAy.Click += btnBuAy_Click;

        btnGecenAy.Text = "Geçen Ay";
        btnGecenAy.Location = new Point(675, 13);
        btnGecenAy.Size = new Size(95, 35);
        btnGecenAy.BackColor = Color.FromArgb(202, 240, 248);
        btnGecenAy.FlatStyle = FlatStyle.Flat;
        btnGecenAy.FlatAppearance.BorderSize = 0;
        btnGecenAy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnGecenAy.Cursor = Cursors.Hand;
        btnGecenAy.Click += btnGecenAy_Click;

        btnBuYil.Text = "Bu Yıl";
        btnBuYil.Location = new Point(780, 13);
        btnBuYil.Size = new Size(85, 35);
        btnBuYil.BackColor = Color.FromArgb(202, 240, 248);
        btnBuYil.FlatStyle = FlatStyle.Flat;
        btnBuYil.FlatAppearance.BorderSize = 0;
        btnBuYil.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnBuYil.Cursor = Cursors.Hand;
        btnBuYil.Click += btnBuYil_Click;

        lblAralik.Location = new Point(880, 20);
        lblAralik.Size = new Size(290, 22);
        lblAralik.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        lblAralik.ForeColor = Color.FromArgb(3, 4, 94);
        lblAralik.TextAlign = ContentAlignment.MiddleRight;

        pnlFiltre.Controls.AddRange(new Control[]
        {
            lblBaslangic, dtpBaslangic, lblBitis, dtpBitis,
            btnYenile, btnBuAy, btnGecenAy, btnBuYil, lblAralik
        });

        // Kart paneli (4 büyük sayı)
        pnlKartlar.Location = new Point(15, 140);
        pnlKartlar.Size = new Size(1180, 90);
        pnlKartlar.BackColor = Color.White;

        // 5 kart yan yana - her biri 230px, aralar 5px
        int kartGenislik = 224;
        int aralik = 8;
        int x0 = 12;

        lblL1.Text = "TOPLAM RANDEVU"; lblL1.Location = new Point(x0, 10); lblL1.Size = new Size(kartGenislik, 22);
        lblL1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold); lblL1.ForeColor = Color.FromArgb(3, 4, 94);
        lblToplamRandevu.Text = "0"; lblToplamRandevu.Location = new Point(x0, 30); lblToplamRandevu.Size = new Size(kartGenislik, 50);
        lblToplamRandevu.Font = new Font("Segoe UI", 24F, FontStyle.Bold); lblToplamRandevu.ForeColor = Color.FromArgb(0, 119, 182);

        int x1 = x0 + kartGenislik + aralik;
        lblL2.Text = "TAMAMLANAN RANDEVU"; lblL2.Location = new Point(x1, 10); lblL2.Size = new Size(kartGenislik, 22);
        lblL2.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold); lblL2.ForeColor = Color.FromArgb(3, 4, 94);
        lblTamamlanan.Text = "0"; lblTamamlanan.Location = new Point(x1, 30); lblTamamlanan.Size = new Size(kartGenislik, 50);
        lblTamamlanan.Font = new Font("Segoe UI", 24F, FontStyle.Bold); lblTamamlanan.ForeColor = Color.FromArgb(40, 167, 69);

        int x2 = x1 + kartGenislik + aralik;
        lblL5.Text = "TAMAMLANAN HASTA"; lblL5.Location = new Point(x2, 10); lblL5.Size = new Size(kartGenislik, 22);
        lblL5.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold); lblL5.ForeColor = Color.FromArgb(3, 4, 94);
        lblTamamlananHasta.Text = "0"; lblTamamlananHasta.Location = new Point(x2, 30); lblTamamlananHasta.Size = new Size(kartGenislik, 50);
        lblTamamlananHasta.Font = new Font("Segoe UI", 24F, FontStyle.Bold); lblTamamlananHasta.ForeColor = Color.FromArgb(0, 150, 199);

        int x3 = x2 + kartGenislik + aralik;
        lblL3.Text = "İPTAL EDİLEN"; lblL3.Location = new Point(x3, 10); lblL3.Size = new Size(kartGenislik, 22);
        lblL3.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold); lblL3.ForeColor = Color.FromArgb(3, 4, 94);
        lblIptal.Text = "0"; lblIptal.Location = new Point(x3, 30); lblIptal.Size = new Size(kartGenislik, 50);
        lblIptal.Font = new Font("Segoe UI", 24F, FontStyle.Bold); lblIptal.ForeColor = Color.FromArgb(220, 76, 100);

        int x4 = x3 + kartGenislik + aralik;
        lblL4.Text = "TOPLAM GELİR"; lblL4.Location = new Point(x4, 10); lblL4.Size = new Size(kartGenislik, 22);
        lblL4.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold); lblL4.ForeColor = Color.FromArgb(3, 4, 94);
        lblToplamGelir.Text = "₺0"; lblToplamGelir.Location = new Point(x4, 30); lblToplamGelir.Size = new Size(kartGenislik, 50);
        lblToplamGelir.Font = new Font("Segoe UI", 20F, FontStyle.Bold); lblToplamGelir.ForeColor = Color.FromArgb(255, 152, 0);

        pnlKartlar.Controls.AddRange(new Control[]
        {
            lblL1, lblToplamRandevu,
            lblL2, lblTamamlanan,
            lblL5, lblTamamlananHasta,
            lblL3, lblIptal,
            lblL4, lblToplamGelir
        });

        // TabControl
        tabKontrol.Location = new Point(15, 240);
        tabKontrol.Size = new Size(1180, 415);
        tabKontrol.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        tabDoktor.Text = "🩺 Doktor Raporu"; tabDoktor.BackColor = Color.White; tabDoktor.Padding = new Padding(5);
        tabHasta.Text = "👤 Hasta Raporu"; tabHasta.BackColor = Color.White; tabHasta.Padding = new Padding(5);
        tabAylik.Text = "📅 Aylık Dağılım"; tabAylik.BackColor = Color.White; tabAylik.Padding = new Padding(5);
        tabTedavi.Text = "💊 Tedavi Türü"; tabTedavi.BackColor = Color.White; tabTedavi.Padding = new Padding(5);

        AyarlaGrid(dgvDoktor);
        dgvDoktor.Columns.Add("Doktor", "Doktor");
        dgvDoktor.Columns.Add("Uzmanlik", "Uzmanlık");
        dgvDoktor.Columns.Add("Toplam", "Toplam Randevu");
        dgvDoktor.Columns.Add("Tamamlanan", "Tamamlanan");
        dgvDoktor.Columns.Add("Iptal", "İptal");
        dgvDoktor.Columns.Add("BHasta", "Benzersiz Hasta");
        dgvDoktor.Columns.Add("Gelir", "Gelir");
        dgvDoktor.Dock = DockStyle.Fill;
        tabDoktor.Controls.Add(dgvDoktor);

        AyarlaGrid(dgvHasta);
        dgvHasta.Columns.Add("TC", "TC");
        dgvHasta.Columns.Add("Hasta", "Hasta");
        dgvHasta.Columns.Add("Toplam", "Toplam Randevu");
        dgvHasta.Columns.Add("Tamamlanan", "Tamamlanan");
        dgvHasta.Columns.Add("Iptal", "İptal");
        dgvHasta.Columns.Add("Harcama", "Toplam Harcama");
        dgvHasta.Dock = DockStyle.Fill;
        tabHasta.Controls.Add(dgvHasta);

        AyarlaGrid(dgvAylik);
        dgvAylik.Columns.Add("Ay", "Ay");
        dgvAylik.Columns.Add("Toplam", "Toplam Randevu");
        dgvAylik.Columns.Add("Tamamlanan", "Tamamlanan");
        dgvAylik.Columns.Add("Gelir", "Gelir");
        dgvAylik.Dock = DockStyle.Fill;
        tabAylik.Controls.Add(dgvAylik);

        AyarlaGrid(dgvTedaviTuru);
        dgvTedaviTuru.Columns.Add("Tedavi", "Tedavi");
        dgvTedaviTuru.Columns.Add("Adet", "Adet");
        dgvTedaviTuru.Columns.Add("Toplam", "Toplam Gelir");
        dgvTedaviTuru.Columns.Add("Ort", "Ortalama Ücret");
        dgvTedaviTuru.Dock = DockStyle.Fill;
        tabTedavi.Controls.Add(dgvTedaviTuru);

        tabKontrol.Controls.Add(tabDoktor);
        tabKontrol.Controls.Add(tabHasta);
        tabKontrol.Controls.Add(tabAylik);
        tabKontrol.Controls.Add(tabTedavi);

        btnKapat.Text = "Kapat";
        btnKapat.Location = new Point(1070, 663);
        btnKapat.Size = new Size(125, 40);
        btnKapat.BackColor = Color.Gainsboro;
        btnKapat.FlatStyle = FlatStyle.Flat;
        btnKapat.FlatAppearance.BorderSize = 0;
        btnKapat.Font = new Font("Segoe UI", 10F);
        btnKapat.Cursor = Cursors.Hand;
        btnKapat.Click += btnKapat_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1210, 715);
        BackColor = Color.FromArgb(202, 240, 248);
        Controls.Add(btnKapat);
        Controls.Add(tabKontrol);
        Controls.Add(pnlKartlar);
        Controls.Add(pnlFiltre);
        Controls.Add(pnlBaslik);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Raporlar";
        ResumeLayout(false);
    }

    private static void AyarlaGrid(DataGridView dgv)
    {
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.ReadOnly = true;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.RowHeadersVisible = false;
        dgv.BackgroundColor = Color.White;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 119, 182);
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dgv.EnableHeadersVisualStyles = false;
        dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        dgv.RowTemplate.Height = 28;
    }
}
