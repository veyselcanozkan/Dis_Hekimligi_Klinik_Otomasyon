namespace DisKlinigi.Formlar;

partial class SifreDegistirForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlBaslik = null!;
    private Label lblBaslik = null!;
    private Label lblBilgi = null!;
    private Label lblEski = null!;
    private TextBox txtEski = null!;
    private Label lblYeni = null!;
    private TextBox txtYeni = null!;
    private Label lblYeniTekrar = null!;
    private TextBox txtYeniTekrar = null!;
    private CheckBox chkGoster = null!;
    private Button btnKaydet = null!;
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
        lblBilgi = new Label();
        lblEski = new Label();
        txtEski = new TextBox();
        lblYeni = new Label();
        txtYeni = new TextBox();
        lblYeniTekrar = new Label();
        txtYeniTekrar = new TextBox();
        chkGoster = new CheckBox();
        btnKaydet = new Button();
        btnIptal = new Button();
        SuspendLayout();

        pnlBaslik.BackColor = Color.FromArgb(0, 119, 182);
        pnlBaslik.Dock = DockStyle.Top;
        pnlBaslik.Height = 80;
        pnlBaslik.Controls.Add(lblBilgi);
        pnlBaslik.Controls.Add(lblBaslik);

        lblBaslik.Text = "ŞİFRE DEĞİŞTİR";
        lblBaslik.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblBaslik.ForeColor = Color.White;
        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Height = 45;
        lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

        lblBilgi.Dock = DockStyle.Bottom;
        lblBilgi.Height = 30;
        lblBilgi.ForeColor = Color.FromArgb(202, 240, 248);
        lblBilgi.Font = new Font("Segoe UI", 9.5F);
        lblBilgi.TextAlign = ContentAlignment.MiddleCenter;

        lblEski.Text = "Eski Şifreniz:";
        lblEski.Location = new Point(30, 105);
        lblEski.Size = new Size(280, 22);
        lblEski.Font = new Font("Segoe UI", 9.5F);

        txtEski.Location = new Point(30, 130);
        txtEski.Size = new Size(385, 28);
        txtEski.Font = new Font("Segoe UI", 11F);
        txtEski.UseSystemPasswordChar = true;
        txtEski.BorderStyle = BorderStyle.FixedSingle;

        lblYeni.Text = "Yeni Şifre: (en az 4 karakter)";
        lblYeni.Location = new Point(30, 170);
        lblYeni.Size = new Size(280, 22);
        lblYeni.Font = new Font("Segoe UI", 9.5F);

        txtYeni.Location = new Point(30, 195);
        txtYeni.Size = new Size(385, 28);
        txtYeni.Font = new Font("Segoe UI", 11F);
        txtYeni.UseSystemPasswordChar = true;
        txtYeni.BorderStyle = BorderStyle.FixedSingle;

        lblYeniTekrar.Text = "Yeni Şifre (tekrar):";
        lblYeniTekrar.Location = new Point(30, 235);
        lblYeniTekrar.Size = new Size(280, 22);
        lblYeniTekrar.Font = new Font("Segoe UI", 9.5F);

        txtYeniTekrar.Location = new Point(30, 260);
        txtYeniTekrar.Size = new Size(385, 28);
        txtYeniTekrar.Font = new Font("Segoe UI", 11F);
        txtYeniTekrar.UseSystemPasswordChar = true;
        txtYeniTekrar.BorderStyle = BorderStyle.FixedSingle;

        chkGoster.Text = "👁  Şifreleri göster";
        chkGoster.Location = new Point(30, 300);
        chkGoster.Size = new Size(200, 25);
        chkGoster.Font = new Font("Segoe UI", 9.5F);
        chkGoster.Cursor = Cursors.Hand;
        chkGoster.CheckedChanged += chkGoster_CheckedChanged;

        btnKaydet.Text = "✓ KAYDET";
        btnKaydet.Location = new Point(30, 345);
        btnKaydet.Size = new Size(255, 45);
        btnKaydet.BackColor = Color.FromArgb(40, 167, 69);
        btnKaydet.ForeColor = Color.White;
        btnKaydet.FlatStyle = FlatStyle.Flat;
        btnKaydet.FlatAppearance.BorderSize = 0;
        btnKaydet.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnKaydet.Cursor = Cursors.Hand;
        btnKaydet.Click += btnKaydet_Click;

        btnIptal.Text = "İptal";
        btnIptal.Location = new Point(295, 345);
        btnIptal.Size = new Size(120, 45);
        btnIptal.BackColor = Color.Gainsboro;
        btnIptal.FlatStyle = FlatStyle.Flat;
        btnIptal.FlatAppearance.BorderSize = 0;
        btnIptal.Font = new Font("Segoe UI", 10F);
        btnIptal.Cursor = Cursors.Hand;
        btnIptal.Click += btnIptal_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(450, 420);
        BackColor = Color.White;
        Controls.Add(btnIptal);
        Controls.Add(btnKaydet);
        Controls.Add(chkGoster);
        Controls.Add(txtYeniTekrar);
        Controls.Add(lblYeniTekrar);
        Controls.Add(txtYeni);
        Controls.Add(lblYeni);
        Controls.Add(txtEski);
        Controls.Add(lblEski);
        Controls.Add(pnlBaslik);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Şifre Değiştir";
        AcceptButton = btnKaydet;
        ResumeLayout(false);
    }
}
