namespace DisKlinigi.Formlar;

partial class RandevuTamamlaForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlBaslik = null!;
    private Label lblBaslik = null!;
    private Label lblAltBaslik = null!;
    private GroupBox grpRandevu = null!;
    private Label lblHasta = null!;
    private Label lblTC = null!;
    private Label lblDoktorEt = null!;
    private Label lblDoktor = null!;
    private Label lblTarihSaatEt = null!;
    private Label lblTarihSaat = null!;
    private Label lblSikayetEt = null!;
    private TextBox txtSikayet = null!;
    private GroupBox grpTedavi = null!;
    private Label lblTedaviKodu = null!;
    private ComboBox cmbTedaviKodu = null!;
    private Label lblTedaviAdi = null!;
    private Label lblUcret = null!;
    private NumericUpDown nudUcret = null!;
    private Label lblNotlar = null!;
    private TextBox txtNotlar = null!;
    private Button btnTamamla = null!;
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
        grpRandevu = new GroupBox();
        lblHasta = new Label();
        lblTC = new Label();
        lblDoktorEt = new Label();
        lblDoktor = new Label();
        lblTarihSaatEt = new Label();
        lblTarihSaat = new Label();
        lblSikayetEt = new Label();
        txtSikayet = new TextBox();
        grpTedavi = new GroupBox();
        lblTedaviKodu = new Label();
        cmbTedaviKodu = new ComboBox();
        lblTedaviAdi = new Label();
        lblUcret = new Label();
        nudUcret = new NumericUpDown();
        lblNotlar = new Label();
        txtNotlar = new TextBox();
        btnTamamla = new Button();
        btnIptal = new Button();
        ((System.ComponentModel.ISupportInitialize)nudUcret).BeginInit();
        SuspendLayout();

        // pnlBaslik
        pnlBaslik.BackColor = Color.FromArgb(40, 167, 69);
        pnlBaslik.Dock = DockStyle.Top;
        pnlBaslik.Height = 80;
        pnlBaslik.Controls.Add(lblAltBaslik);
        pnlBaslik.Controls.Add(lblBaslik);

        lblBaslik.Text = "✓  RANDEVUYU TAMAMLA";
        lblBaslik.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblBaslik.ForeColor = Color.White;
        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Height = 45;
        lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

        lblAltBaslik.Text = "Tedavi bilgilerini girip kaydedin — Tedavi Geçmişi'ne eklenecek";
        lblAltBaslik.Font = new Font("Segoe UI", 9.5F);
        lblAltBaslik.ForeColor = Color.FromArgb(220, 245, 220);
        lblAltBaslik.Dock = DockStyle.Bottom;
        lblAltBaslik.Height = 30;
        lblAltBaslik.TextAlign = ContentAlignment.MiddleCenter;

        // grpRandevu (sol - randevu özet)
        grpRandevu.Text = "Randevu Bilgileri";
        grpRandevu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpRandevu.Location = new Point(15, 95);
        grpRandevu.Size = new Size(380, 430);
        grpRandevu.BackColor = Color.White;

        lblHasta.Location = new Point(15, 35);
        lblHasta.Size = new Size(350, 30);
        lblHasta.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblHasta.ForeColor = Color.FromArgb(0, 119, 182);

        lblTC.Location = new Point(15, 70);
        lblTC.Size = new Size(350, 22);
        lblTC.Font = new Font("Segoe UI", 9.5F);
        lblTC.ForeColor = Color.Gray;

        lblDoktorEt.Text = "Doktor:";
        lblDoktorEt.Location = new Point(15, 110);
        lblDoktorEt.Size = new Size(80, 22);
        lblDoktorEt.Font = new Font("Segoe UI", 9F);
        lblDoktorEt.ForeColor = Color.Gray;

        lblDoktor.Location = new Point(15, 132);
        lblDoktor.Size = new Size(350, 22);
        lblDoktor.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);

        lblTarihSaatEt.Text = "Tarih ve Saat:";
        lblTarihSaatEt.Location = new Point(15, 165);
        lblTarihSaatEt.Size = new Size(120, 22);
        lblTarihSaatEt.Font = new Font("Segoe UI", 9F);
        lblTarihSaatEt.ForeColor = Color.Gray;

        lblTarihSaat.Location = new Point(15, 187);
        lblTarihSaat.Size = new Size(350, 22);
        lblTarihSaat.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);

        lblSikayetEt.Text = "Hastanın Şikayeti:";
        lblSikayetEt.Location = new Point(15, 225);
        lblSikayetEt.Size = new Size(180, 22);
        lblSikayetEt.Font = new Font("Segoe UI", 9F);
        lblSikayetEt.ForeColor = Color.Gray;

        txtSikayet.Location = new Point(15, 250);
        txtSikayet.Size = new Size(345, 155);
        txtSikayet.Multiline = true;
        txtSikayet.ReadOnly = true;
        txtSikayet.BackColor = Color.FromArgb(248, 249, 250);
        txtSikayet.Font = new Font("Segoe UI", 10F);
        txtSikayet.BorderStyle = BorderStyle.FixedSingle;

        grpRandevu.Controls.AddRange(new Control[]
        {
            lblHasta, lblTC, lblDoktorEt, lblDoktor,
            lblTarihSaatEt, lblTarihSaat,
            lblSikayetEt, txtSikayet
        });

        // grpTedavi (sağ - doktor giriş)
        grpTedavi.Text = "Yapılan Tedavi";
        grpTedavi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpTedavi.Location = new Point(405, 95);
        grpTedavi.Size = new Size(420, 430);
        grpTedavi.BackColor = Color.White;

        lblTedaviKodu.Text = "Tedavi Kodu: *";
        lblTedaviKodu.Location = new Point(15, 35);
        lblTedaviKodu.Size = new Size(200, 22);
        lblTedaviKodu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        cmbTedaviKodu.Location = new Point(15, 60);
        cmbTedaviKodu.Size = new Size(150, 30);
        cmbTedaviKodu.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTedaviKodu.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        cmbTedaviKodu.SelectedIndexChanged += cmbTedaviKodu_SelectedIndexChanged;

        lblTedaviAdi.Location = new Point(180, 64);
        lblTedaviAdi.Size = new Size(220, 22);
        lblTedaviAdi.Font = new Font("Segoe UI", 11F);
        lblTedaviAdi.ForeColor = Color.FromArgb(0, 119, 182);

        lblUcret.Text = "Ücret (₺): *";
        lblUcret.Location = new Point(15, 105);
        lblUcret.Size = new Size(200, 22);
        lblUcret.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        nudUcret.Location = new Point(15, 130);
        nudUcret.Size = new Size(385, 32);
        nudUcret.Maximum = 999999;
        nudUcret.DecimalPlaces = 2;
        nudUcret.ThousandsSeparator = true;
        nudUcret.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        nudUcret.TextAlign = HorizontalAlignment.Right;

        lblNotlar.Text = "Tedavi Notları:";
        lblNotlar.Location = new Point(15, 180);
        lblNotlar.Size = new Size(200, 22);
        lblNotlar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        txtNotlar.Location = new Point(15, 205);
        txtNotlar.Size = new Size(385, 195);
        txtNotlar.Multiline = true;
        txtNotlar.Font = new Font("Segoe UI", 10F);
        txtNotlar.BorderStyle = BorderStyle.FixedSingle;
        txtNotlar.PlaceholderText = "Tedavi sırasında alınan notlar, sonraki kontrol için açıklamalar...";

        grpTedavi.Controls.AddRange(new Control[]
        {
            lblTedaviKodu, cmbTedaviKodu, lblTedaviAdi,
            lblUcret, nudUcret,
            lblNotlar, txtNotlar
        });

        // Butonlar
        btnTamamla.Text = "✓  RANDEVUYU TAMAMLA";
        btnTamamla.Location = new Point(405, 540);
        btnTamamla.Size = new Size(285, 55);
        btnTamamla.BackColor = Color.FromArgb(40, 167, 69);
        btnTamamla.ForeColor = Color.White;
        btnTamamla.FlatStyle = FlatStyle.Flat;
        btnTamamla.FlatAppearance.BorderSize = 0;
        btnTamamla.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        btnTamamla.Cursor = Cursors.Hand;
        btnTamamla.Click += btnTamamla_Click;

        btnIptal.Text = "İptal";
        btnIptal.Location = new Point(700, 540);
        btnIptal.Size = new Size(125, 55);
        btnIptal.BackColor = Color.Gainsboro;
        btnIptal.FlatStyle = FlatStyle.Flat;
        btnIptal.FlatAppearance.BorderSize = 0;
        btnIptal.Font = new Font("Segoe UI", 10F);
        btnIptal.Cursor = Cursors.Hand;
        btnIptal.Click += btnIptal_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(840, 615);
        BackColor = Color.FromArgb(202, 240, 248);
        Controls.Add(btnIptal);
        Controls.Add(btnTamamla);
        Controls.Add(grpTedavi);
        Controls.Add(grpRandevu);
        Controls.Add(pnlBaslik);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Randevuyu Tamamla";
        ((System.ComponentModel.ISupportInitialize)nudUcret).EndInit();
        ResumeLayout(false);
    }
}
