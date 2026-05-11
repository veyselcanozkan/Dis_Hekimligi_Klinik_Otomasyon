namespace DisKlinigi.Formlar;

partial class RandevuAlForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlBaslik = null!;
    private Label lblBaslik = null!;
    private Label lblHastaBilgi = null!;
    private GroupBox grpSecim = null!;
    private Label lblDoktor = null!;
    private ComboBox cmbDoktor = null!;
    private Label lblTarih = null!;
    private DateTimePicker dtpTarih = null!;
    private Label lblSikayet = null!;
    private TextBox txtSikayet = null!;
    private GroupBox grpSlotlar = null!;
    private Panel pnlSlotlar = null!;
    private Panel pnlLegend = null!;
    private Label lblBosOrnek = null!;
    private Label lblDoluOrnek = null!;
    private Label lblSecimOrnek = null!;
    private Label lblIstatistik = null!;
    private Label lblSecim = null!;
    private Button btnRandevuAl = null!;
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
        lblHastaBilgi = new Label();
        grpSecim = new GroupBox();
        lblDoktor = new Label();
        cmbDoktor = new ComboBox();
        lblTarih = new Label();
        dtpTarih = new DateTimePicker();
        lblSikayet = new Label();
        txtSikayet = new TextBox();
        grpSlotlar = new GroupBox();
        pnlSlotlar = new Panel();
        pnlLegend = new Panel();
        lblBosOrnek = new Label();
        lblDoluOrnek = new Label();
        lblSecimOrnek = new Label();
        lblIstatistik = new Label();
        lblSecim = new Label();
        btnRandevuAl = new Button();
        btnIptal = new Button();
        SuspendLayout();

        // pnlBaslik
        pnlBaslik.BackColor = Color.FromArgb(0, 119, 182);
        pnlBaslik.Dock = DockStyle.Top;
        pnlBaslik.Height = 75;
        pnlBaslik.Controls.Add(lblHastaBilgi);
        pnlBaslik.Controls.Add(lblBaslik);

        lblBaslik.Text = "YENİ RANDEVU AL";
        lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblBaslik.ForeColor = Color.White;
        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Height = 40;
        lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

        lblHastaBilgi.Dock = DockStyle.Bottom;
        lblHastaBilgi.Height = 30;
        lblHastaBilgi.ForeColor = Color.FromArgb(202, 240, 248);
        lblHastaBilgi.Font = new Font("Segoe UI", 9.5F);
        lblHastaBilgi.TextAlign = ContentAlignment.MiddleCenter;

        // grpSecim
        grpSecim.Text = "Randevu Bilgileri";
        grpSecim.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpSecim.Location = new Point(15, 90);
        grpSecim.Size = new Size(360, 470);

        lblDoktor.Text = "Doktor:";
        lblDoktor.Location = new Point(15, 30);
        lblDoktor.Size = new Size(80, 22);
        lblDoktor.Font = new Font("Segoe UI", 9.5F);

        cmbDoktor.Location = new Point(15, 55);
        cmbDoktor.Size = new Size(325, 28);
        cmbDoktor.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDoktor.Font = new Font("Segoe UI", 10F);
        cmbDoktor.SelectedIndexChanged += cmbDoktor_SelectedIndexChanged;

        lblTarih.Text = "Tarih:";
        lblTarih.Location = new Point(15, 95);
        lblTarih.Size = new Size(80, 22);
        lblTarih.Font = new Font("Segoe UI", 9.5F);

        dtpTarih.Location = new Point(15, 120);
        dtpTarih.Size = new Size(325, 28);
        dtpTarih.Format = DateTimePickerFormat.Long;
        dtpTarih.Font = new Font("Segoe UI", 10F);
        dtpTarih.ValueChanged += dtpTarih_ValueChanged;

        lblSikayet.Text = "Şikayet / Ziyaret Nedeni:";
        lblSikayet.Location = new Point(15, 160);
        lblSikayet.Size = new Size(250, 22);
        lblSikayet.Font = new Font("Segoe UI", 9.5F);

        txtSikayet.Location = new Point(15, 185);
        txtSikayet.Size = new Size(325, 140);
        txtSikayet.Multiline = true;
        txtSikayet.Font = new Font("Segoe UI", 10F);
        txtSikayet.BorderStyle = BorderStyle.FixedSingle;

        lblSecim.Location = new Point(15, 340);
        lblSecim.Size = new Size(325, 30);
        lblSecim.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblSecim.ForeColor = Color.FromArgb(0, 119, 182);
        lblSecim.TextAlign = ContentAlignment.MiddleCenter;
        lblSecim.BackColor = Color.FromArgb(202, 240, 248);

        btnRandevuAl.Text = "✓  RANDEVU AL";
        btnRandevuAl.Location = new Point(15, 385);
        btnRandevuAl.Size = new Size(220, 50);
        btnRandevuAl.BackColor = Color.FromArgb(40, 167, 69);
        btnRandevuAl.ForeColor = Color.White;
        btnRandevuAl.FlatStyle = FlatStyle.Flat;
        btnRandevuAl.FlatAppearance.BorderSize = 0;
        btnRandevuAl.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnRandevuAl.Cursor = Cursors.Hand;
        btnRandevuAl.Enabled = false;
        btnRandevuAl.Click += btnRandevuAl_Click;

        btnIptal.Text = "İptal";
        btnIptal.Location = new Point(245, 385);
        btnIptal.Size = new Size(95, 50);
        btnIptal.BackColor = Color.Gainsboro;
        btnIptal.FlatStyle = FlatStyle.Flat;
        btnIptal.FlatAppearance.BorderSize = 0;
        btnIptal.Font = new Font("Segoe UI", 10F);
        btnIptal.Cursor = Cursors.Hand;
        btnIptal.Click += btnIptal_Click;

        grpSecim.Controls.AddRange(new Control[]
        {
            lblDoktor, cmbDoktor, lblTarih, dtpTarih,
            lblSikayet, txtSikayet, lblSecim,
            btnRandevuAl, btnIptal
        });

        // grpSlotlar
        grpSlotlar.Text = "Boş Saatler (yeşil = boş, kırmızı = dolu)";
        grpSlotlar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpSlotlar.Location = new Point(385, 90);
        grpSlotlar.Size = new Size(720, 470);

        pnlLegend.Location = new Point(15, 30);
        pnlLegend.Size = new Size(690, 35);
        pnlLegend.BackColor = Color.FromArgb(248, 249, 250);

        lblBosOrnek.Text = "🟢 Boş";
        lblBosOrnek.Location = new Point(15, 8);
        lblBosOrnek.Size = new Size(100, 22);
        lblBosOrnek.Font = new Font("Segoe UI", 9.5F);
        lblBosOrnek.ForeColor = Color.FromArgb(20, 100, 30);

        lblDoluOrnek.Text = "🔴 Dolu";
        lblDoluOrnek.Location = new Point(120, 8);
        lblDoluOrnek.Size = new Size(100, 22);
        lblDoluOrnek.Font = new Font("Segoe UI", 9.5F);
        lblDoluOrnek.ForeColor = Color.FromArgb(150, 30, 40);

        lblSecimOrnek.Text = "🔵 Seçili";
        lblSecimOrnek.Location = new Point(225, 8);
        lblSecimOrnek.Size = new Size(100, 22);
        lblSecimOrnek.Font = new Font("Segoe UI", 9.5F);
        lblSecimOrnek.ForeColor = Color.FromArgb(0, 119, 182);

        lblIstatistik.Location = new Point(450, 8);
        lblIstatistik.Size = new Size(240, 22);
        lblIstatistik.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblIstatistik.ForeColor = Color.FromArgb(3, 4, 94);
        lblIstatistik.TextAlign = ContentAlignment.MiddleRight;

        pnlLegend.Controls.AddRange(new Control[] { lblBosOrnek, lblDoluOrnek, lblSecimOrnek, lblIstatistik });

        pnlSlotlar.Location = new Point(15, 75);
        pnlSlotlar.Size = new Size(690, 385);
        pnlSlotlar.BackColor = Color.White;
        pnlSlotlar.BorderStyle = BorderStyle.FixedSingle;
        pnlSlotlar.AutoScroll = true;

        grpSlotlar.Controls.Add(pnlLegend);
        grpSlotlar.Controls.Add(pnlSlotlar);

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1120, 575);
        BackColor = Color.FromArgb(202, 240, 248);
        Controls.Add(grpSlotlar);
        Controls.Add(grpSecim);
        Controls.Add(pnlBaslik);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Text = "Randevu Al";
        ResumeLayout(false);
    }
}
