namespace DisKlinigi.Formlar;

partial class DoktorPaneliForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlUst = null!;
    private Label lblHosgeldin = null!;
    private Label lblBilgi = null!;
    private Button btnCikis = null!;
    private Panel pnlIst = null!;
    private Label lblIstBugunBaslik = null!;
    private Label lblIstBugun = null!;
    private Label lblIstHaftaBaslik = null!;
    private Label lblIstHafta = null!;
    private Label lblIstBekleyenBaslik = null!;
    private Label lblIstBekleyen = null!;
    private Label lblIstTamamlananBaslik = null!;
    private Label lblIstTamamlanan = null!;
    private GroupBox grpBugun = null!;
    private DataGridView dgvBugun = null!;
    private Label lblBugunSayi = null!;
    private Button btnOnayla = null!;
    private Button btnTamamla = null!;
    private Button btnYenile = null!;
    private GroupBox grpTakvim = null!;
    private DataGridView dgvTakvim = null!;
    private Button btnOncekiHafta = null!;
    private Button btnBuHafta = null!;
    private Button btnSonrakiHafta = null!;
    private Label lblHaftaBilgi = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlUst = new Panel();
        lblHosgeldin = new Label();
        lblBilgi = new Label();
        btnCikis = new Button();
        pnlIst = new Panel();
        lblIstBugunBaslik = new Label();
        lblIstBugun = new Label();
        lblIstHaftaBaslik = new Label();
        lblIstHafta = new Label();
        lblIstBekleyenBaslik = new Label();
        lblIstBekleyen = new Label();
        lblIstTamamlananBaslik = new Label();
        lblIstTamamlanan = new Label();
        grpBugun = new GroupBox();
        dgvBugun = new DataGridView();
        lblBugunSayi = new Label();
        btnOnayla = new Button();
        btnTamamla = new Button();
        btnYenile = new Button();
        grpTakvim = new GroupBox();
        dgvTakvim = new DataGridView();
        btnOncekiHafta = new Button();
        btnBuHafta = new Button();
        btnSonrakiHafta = new Button();
        lblHaftaBilgi = new Label();
        SuspendLayout();

        // pnlUst
        pnlUst.BackColor = Color.FromArgb(0, 119, 182);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Height = 95;
        pnlUst.Controls.Add(btnCikis);
        pnlUst.Controls.Add(lblBilgi);
        pnlUst.Controls.Add(lblHosgeldin);

        lblHosgeldin.Location = new Point(25, 15);
        lblHosgeldin.Size = new Size(800, 35);
        lblHosgeldin.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblHosgeldin.ForeColor = Color.White;

        lblBilgi.Location = new Point(25, 55);
        lblBilgi.Size = new Size(800, 25);
        lblBilgi.Font = new Font("Segoe UI", 10F);
        lblBilgi.ForeColor = Color.FromArgb(202, 240, 248);

        btnCikis.Text = "🚪  Çıkış";
        btnCikis.Location = new Point(1190, 25);
        btnCikis.Size = new Size(110, 45);
        btnCikis.BackColor = Color.FromArgb(220, 76, 100);
        btnCikis.ForeColor = Color.White;
        btnCikis.FlatStyle = FlatStyle.Flat;
        btnCikis.FlatAppearance.BorderSize = 0;
        btnCikis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnCikis.Cursor = Cursors.Hand;
        btnCikis.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCikis.Click += btnCikis_Click;

        // pnlIst (istatistik kartları)
        pnlIst.Location = new Point(15, 110);
        pnlIst.Size = new Size(1300, 90);
        pnlIst.BackColor = Color.FromArgb(202, 240, 248);

        // Kart 1: Bugün
        lblIstBugunBaslik.Text = "BUGÜNKÜ RANDEVULAR";
        lblIstBugunBaslik.Location = new Point(15, 15);
        lblIstBugunBaslik.Size = new Size(300, 22);
        lblIstBugunBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblIstBugunBaslik.ForeColor = Color.FromArgb(3, 4, 94);

        lblIstBugun.Text = "0";
        lblIstBugun.Location = new Point(15, 35);
        lblIstBugun.Size = new Size(300, 50);
        lblIstBugun.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
        lblIstBugun.ForeColor = Color.FromArgb(0, 119, 182);

        // Kart 2: Bu hafta
        lblIstHaftaBaslik.Text = "BU HAFTA";
        lblIstHaftaBaslik.Location = new Point(335, 15);
        lblIstHaftaBaslik.Size = new Size(300, 22);
        lblIstHaftaBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblIstHaftaBaslik.ForeColor = Color.FromArgb(3, 4, 94);

        lblIstHafta.Text = "0";
        lblIstHafta.Location = new Point(335, 35);
        lblIstHafta.Size = new Size(300, 50);
        lblIstHafta.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
        lblIstHafta.ForeColor = Color.FromArgb(40, 167, 69);

        // Kart 3: Bekleyen
        lblIstBekleyenBaslik.Text = "BEKLEYEN";
        lblIstBekleyenBaslik.Location = new Point(655, 15);
        lblIstBekleyenBaslik.Size = new Size(300, 22);
        lblIstBekleyenBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblIstBekleyenBaslik.ForeColor = Color.FromArgb(3, 4, 94);

        lblIstBekleyen.Text = "0";
        lblIstBekleyen.Location = new Point(655, 35);
        lblIstBekleyen.Size = new Size(300, 50);
        lblIstBekleyen.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
        lblIstBekleyen.ForeColor = Color.FromArgb(255, 152, 0);

        // Kart 4: Tamamlanan
        lblIstTamamlananBaslik.Text = "TAMAMLANAN";
        lblIstTamamlananBaslik.Location = new Point(975, 15);
        lblIstTamamlananBaslik.Size = new Size(300, 22);
        lblIstTamamlananBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblIstTamamlananBaslik.ForeColor = Color.FromArgb(3, 4, 94);

        lblIstTamamlanan.Text = "0";
        lblIstTamamlanan.Location = new Point(975, 35);
        lblIstTamamlanan.Size = new Size(300, 50);
        lblIstTamamlanan.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
        lblIstTamamlanan.ForeColor = Color.FromArgb(150, 30, 40);

        pnlIst.Controls.AddRange(new Control[]
        {
            lblIstBugunBaslik, lblIstBugun,
            lblIstHaftaBaslik, lblIstHafta,
            lblIstBekleyenBaslik, lblIstBekleyen,
            lblIstTamamlananBaslik, lblIstTamamlanan
        });

        // grpBugun (sol)
        grpBugun.Text = "Bugünün Randevuları";
        grpBugun.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpBugun.Location = new Point(15, 210);
        grpBugun.Size = new Size(480, 540);

        dgvBugun.Location = new Point(15, 30);
        dgvBugun.Size = new Size(450, 395);
        dgvBugun.AllowUserToAddRows = false;
        dgvBugun.AllowUserToDeleteRows = false;
        dgvBugun.ReadOnly = true;
        dgvBugun.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvBugun.MultiSelect = false;
        dgvBugun.RowHeadersVisible = false;
        dgvBugun.BackgroundColor = Color.White;
        dgvBugun.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvBugun.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 119, 182);
        dgvBugun.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvBugun.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dgvBugun.EnableHeadersVisualStyles = false;
        dgvBugun.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
        dgvBugun.RowTemplate.Height = 28;
        dgvBugun.Columns.Add("Id", "Id");
        dgvBugun.Columns.Add("Saat", "Saat");
        dgvBugun.Columns.Add("Hasta", "Hasta");
        dgvBugun.Columns.Add("Sikayet", "Şikayet");
        dgvBugun.Columns.Add("Durum", "Durum");
        dgvBugun.Columns["Id"]!.Visible = false;
        dgvBugun.Columns["Saat"]!.FillWeight = 50;
        dgvBugun.Columns["Hasta"]!.FillWeight = 120;
        dgvBugun.Columns["Sikayet"]!.FillWeight = 140;
        dgvBugun.Columns["Durum"]!.FillWeight = 80;

        lblBugunSayi.Location = new Point(15, 430);
        lblBugunSayi.Size = new Size(450, 22);
        lblBugunSayi.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        lblBugunSayi.ForeColor = Color.FromArgb(3, 4, 94);
        lblBugunSayi.TextAlign = ContentAlignment.MiddleRight;

        btnOnayla.Text = "✓ Onayla";
        btnOnayla.Location = new Point(15, 460);
        btnOnayla.Size = new Size(130, 40);
        btnOnayla.BackColor = Color.FromArgb(0, 119, 182);
        btnOnayla.ForeColor = Color.White;
        btnOnayla.FlatStyle = FlatStyle.Flat;
        btnOnayla.FlatAppearance.BorderSize = 0;
        btnOnayla.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnOnayla.Cursor = Cursors.Hand;
        btnOnayla.Click += btnOnayla_Click;

        btnTamamla.Text = "✓✓ Tedavi Gir & Tamamla";
        btnTamamla.Location = new Point(155, 460);
        btnTamamla.Size = new Size(160, 40);
        btnTamamla.BackColor = Color.FromArgb(40, 167, 69);
        btnTamamla.ForeColor = Color.White;
        btnTamamla.FlatStyle = FlatStyle.Flat;
        btnTamamla.FlatAppearance.BorderSize = 0;
        btnTamamla.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnTamamla.Cursor = Cursors.Hand;
        btnTamamla.Click += btnTamamla_Click;

        btnYenile.Text = "🔄 Yenile";
        btnYenile.Location = new Point(325, 460);
        btnYenile.Size = new Size(140, 40);
        btnYenile.BackColor = Color.Gainsboro;
        btnYenile.FlatStyle = FlatStyle.Flat;
        btnYenile.FlatAppearance.BorderSize = 0;
        btnYenile.Font = new Font("Segoe UI", 9.5F);
        btnYenile.Cursor = Cursors.Hand;
        btnYenile.Click += btnYenile_Click;

        grpBugun.Controls.AddRange(new Control[]
        {
            dgvBugun, lblBugunSayi, btnOnayla, btnTamamla, btnYenile
        });

        // grpTakvim (sağ - haftalık takvim)
        grpTakvim.Text = "Haftalık Randevu Takvimi";
        grpTakvim.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpTakvim.Location = new Point(505, 210);
        grpTakvim.Size = new Size(810, 540);

        btnOncekiHafta.Text = "◀ Önceki Hafta";
        btnOncekiHafta.Location = new Point(15, 30);
        btnOncekiHafta.Size = new Size(130, 35);
        btnOncekiHafta.BackColor = Color.FromArgb(0, 119, 182);
        btnOncekiHafta.ForeColor = Color.White;
        btnOncekiHafta.FlatStyle = FlatStyle.Flat;
        btnOncekiHafta.FlatAppearance.BorderSize = 0;
        btnOncekiHafta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnOncekiHafta.Cursor = Cursors.Hand;
        btnOncekiHafta.Click += btnOncekiHafta_Click;

        btnBuHafta.Text = "Bu Hafta";
        btnBuHafta.Location = new Point(155, 30);
        btnBuHafta.Size = new Size(100, 35);
        btnBuHafta.BackColor = Color.FromArgb(255, 183, 3);
        btnBuHafta.ForeColor = Color.White;
        btnBuHafta.FlatStyle = FlatStyle.Flat;
        btnBuHafta.FlatAppearance.BorderSize = 0;
        btnBuHafta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnBuHafta.Cursor = Cursors.Hand;
        btnBuHafta.Click += btnBuHafta_Click;

        btnSonrakiHafta.Text = "Sonraki Hafta ▶";
        btnSonrakiHafta.Location = new Point(265, 30);
        btnSonrakiHafta.Size = new Size(140, 35);
        btnSonrakiHafta.BackColor = Color.FromArgb(0, 119, 182);
        btnSonrakiHafta.ForeColor = Color.White;
        btnSonrakiHafta.FlatStyle = FlatStyle.Flat;
        btnSonrakiHafta.FlatAppearance.BorderSize = 0;
        btnSonrakiHafta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnSonrakiHafta.Cursor = Cursors.Hand;
        btnSonrakiHafta.Click += btnSonrakiHafta_Click;

        lblHaftaBilgi.Location = new Point(550, 35);
        lblHaftaBilgi.Size = new Size(240, 25);
        lblHaftaBilgi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHaftaBilgi.ForeColor = Color.FromArgb(3, 4, 94);
        lblHaftaBilgi.TextAlign = ContentAlignment.MiddleRight;

        dgvTakvim.Location = new Point(15, 75);
        dgvTakvim.Size = new Size(780, 450);
        dgvTakvim.AllowUserToAddRows = false;
        dgvTakvim.AllowUserToDeleteRows = false;
        dgvTakvim.ReadOnly = true;
        dgvTakvim.SelectionMode = DataGridViewSelectionMode.CellSelect;
        dgvTakvim.MultiSelect = false;
        dgvTakvim.RowHeadersVisible = false;
        dgvTakvim.BackgroundColor = Color.White;
        dgvTakvim.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 119, 182);
        dgvTakvim.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvTakvim.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        dgvTakvim.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgvTakvim.EnableHeadersVisualStyles = false;
        dgvTakvim.DefaultCellStyle.Font = new Font("Segoe UI", 8.5F);
        dgvTakvim.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgvTakvim.RowTemplate.Height = 24;
        dgvTakvim.ColumnHeadersHeight = 45;
        dgvTakvim.CellMouseDoubleClick += dgvTakvim_CellMouseDoubleClick;

        grpTakvim.Controls.AddRange(new Control[]
        {
            btnOncekiHafta, btnBuHafta, btnSonrakiHafta,
            lblHaftaBilgi, dgvTakvim
        });

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1330, 765);
        BackColor = Color.FromArgb(202, 240, 248);
        Controls.Add(grpTakvim);
        Controls.Add(grpBugun);
        Controls.Add(pnlIst);
        Controls.Add(pnlUst);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Doktor Paneli";
        ResumeLayout(false);
    }
}
