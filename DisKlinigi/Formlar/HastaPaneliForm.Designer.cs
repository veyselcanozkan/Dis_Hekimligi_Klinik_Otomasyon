namespace DisKlinigi.Formlar;

partial class HastaPaneliForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlUst = null!;
    private Label lblHosgeldin = null!;
    private Label lblBilgi = null!;
    private Button btnCikis = null!;
    private Button btnYeniRandevu = null!;
    private Button btnIptal = null!;
    private Button btnYenile = null!;
    private Button btnSifreDegistir = null!;
    private TabControl tabKontrol = null!;
    private TabPage tabRandevular = null!;
    private TabPage tabTedaviler = null!;
    private DataGridView dgvRandevular = null!;
    private DataGridView dgvTedaviler = null!;
    private Label lblRandevuOzet = null!;
    private Label lblTedaviOzet = null!;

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
        btnYeniRandevu = new Button();
        btnIptal = new Button();
        btnYenile = new Button();
        btnSifreDegistir = new Button();
        tabKontrol = new TabControl();
        tabRandevular = new TabPage();
        tabTedaviler = new TabPage();
        dgvRandevular = new DataGridView();
        dgvTedaviler = new DataGridView();
        lblRandevuOzet = new Label();
        lblTedaviOzet = new Label();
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
        btnCikis.Location = new Point(1010, 25);
        btnCikis.Size = new Size(110, 45);
        btnCikis.BackColor = Color.FromArgb(220, 76, 100);
        btnCikis.ForeColor = Color.White;
        btnCikis.FlatStyle = FlatStyle.Flat;
        btnCikis.FlatAppearance.BorderSize = 0;
        btnCikis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnCikis.Cursor = Cursors.Hand;
        btnCikis.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCikis.Click += btnCikis_Click;

        // Eylem butonları
        btnYeniRandevu.Text = "+  Yeni Randevu Al";
        btnYeniRandevu.Location = new Point(20, 110);
        btnYeniRandevu.Size = new Size(200, 45);
        btnYeniRandevu.BackColor = Color.FromArgb(40, 167, 69);
        btnYeniRandevu.ForeColor = Color.White;
        btnYeniRandevu.FlatStyle = FlatStyle.Flat;
        btnYeniRandevu.FlatAppearance.BorderSize = 0;
        btnYeniRandevu.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnYeniRandevu.Cursor = Cursors.Hand;
        btnYeniRandevu.Click += btnYeniRandevu_Click;

        btnIptal.Text = "✕  Randevuyu İptal Et";
        btnIptal.Location = new Point(230, 110);
        btnIptal.Size = new Size(195, 45);
        btnIptal.BackColor = Color.FromArgb(220, 76, 100);
        btnIptal.ForeColor = Color.White;
        btnIptal.FlatStyle = FlatStyle.Flat;
        btnIptal.FlatAppearance.BorderSize = 0;
        btnIptal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnIptal.Cursor = Cursors.Hand;
        btnIptal.Click += btnIptal_Click;

        btnYenile.Text = "🔄  Yenile";
        btnYenile.Location = new Point(435, 110);
        btnYenile.Size = new Size(120, 45);
        btnYenile.BackColor = Color.Gainsboro;
        btnYenile.FlatStyle = FlatStyle.Flat;
        btnYenile.FlatAppearance.BorderSize = 0;
        btnYenile.Font = new Font("Segoe UI", 10F);
        btnYenile.Cursor = Cursors.Hand;
        btnYenile.Click += btnYenile_Click;

        btnSifreDegistir.Text = "🔑  Şifre Değiştir";
        btnSifreDegistir.Location = new Point(565, 110);
        btnSifreDegistir.Size = new Size(180, 45);
        btnSifreDegistir.BackColor = Color.FromArgb(255, 183, 3);
        btnSifreDegistir.ForeColor = Color.White;
        btnSifreDegistir.FlatStyle = FlatStyle.Flat;
        btnSifreDegistir.FlatAppearance.BorderSize = 0;
        btnSifreDegistir.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSifreDegistir.Cursor = Cursors.Hand;
        btnSifreDegistir.Click += btnSifreDegistir_Click;

        // TabControl
        tabKontrol.Location = new Point(15, 170);
        tabKontrol.Size = new Size(1105, 510);
        tabKontrol.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        // tabRandevular
        tabRandevular.Text = "📅 Randevularım";
        tabRandevular.BackColor = Color.White;
        tabRandevular.Padding = new Padding(10);

        dgvRandevular.Location = new Point(15, 15);
        dgvRandevular.Size = new Size(1065, 415);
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
        dgvRandevular.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dgvRandevular.EnableHeadersVisualStyles = false;
        dgvRandevular.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        dgvRandevular.RowTemplate.Height = 28;
        dgvRandevular.Columns.Add("Id", "Id");
        dgvRandevular.Columns.Add("Tarih", "Tarih");
        dgvRandevular.Columns.Add("Saat", "Saat");
        dgvRandevular.Columns.Add("Doktor", "Doktor");
        dgvRandevular.Columns.Add("Sikayet", "Şikayet");
        dgvRandevular.Columns.Add("Durum", "Durum");
        dgvRandevular.Columns["Id"]!.Visible = false;

        lblRandevuOzet.Location = new Point(15, 440);
        lblRandevuOzet.Size = new Size(1065, 25);
        lblRandevuOzet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblRandevuOzet.ForeColor = Color.FromArgb(3, 4, 94);
        lblRandevuOzet.TextAlign = ContentAlignment.MiddleRight;

        tabRandevular.Controls.Add(lblRandevuOzet);
        tabRandevular.Controls.Add(dgvRandevular);

        // tabTedaviler
        tabTedaviler.Text = "📋 Tedavi Geçmişim";
        tabTedaviler.BackColor = Color.White;
        tabTedaviler.Padding = new Padding(10);

        dgvTedaviler.Location = new Point(15, 15);
        dgvTedaviler.Size = new Size(1065, 415);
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
        dgvTedaviler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dgvTedaviler.EnableHeadersVisualStyles = false;
        dgvTedaviler.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        dgvTedaviler.RowTemplate.Height = 28;
        dgvTedaviler.Columns.Add("Tarih", "Tarih");
        dgvTedaviler.Columns.Add("Doktor", "Doktor");
        dgvTedaviler.Columns.Add("Tedavi", "Tedavi");
        dgvTedaviler.Columns.Add("Ucret", "Ücret");
        dgvTedaviler.Columns.Add("Notlar", "Notlar");

        lblTedaviOzet.Location = new Point(15, 440);
        lblTedaviOzet.Size = new Size(1065, 25);
        lblTedaviOzet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTedaviOzet.ForeColor = Color.FromArgb(3, 4, 94);
        lblTedaviOzet.TextAlign = ContentAlignment.MiddleRight;

        tabTedaviler.Controls.Add(lblTedaviOzet);
        tabTedaviler.Controls.Add(dgvTedaviler);

        tabKontrol.Controls.Add(tabRandevular);
        tabKontrol.Controls.Add(tabTedaviler);

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1135, 695);
        BackColor = Color.FromArgb(202, 240, 248);
        Controls.Add(tabKontrol);
        Controls.Add(btnSifreDegistir);
        Controls.Add(btnYenile);
        Controls.Add(btnIptal);
        Controls.Add(btnYeniRandevu);
        Controls.Add(pnlUst);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Hasta Paneli";
        ResumeLayout(false);
    }
}
