namespace YMH219Translator;

partial class AnaForm
{
    /// <summary>Required designer variable.</summary>
    private System.ComponentModel.IContainer? components = null;

    /// <summary>Clean up any resources being used.</summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblKaynakDil = new Label();
        cmbKaynak = new ComboBox();
        btnDegistir = new Button();
        lblHedefDil = new Label();
        cmbHedef = new ComboBox();
        lblMetin = new Label();
        txtKaynak = new TextBox();
        lblKarakter = new Label();
        btnCevir = new Button();
        btnTemizle = new Button();
        prgYukleniyor = new ProgressBar();
        lblCeviri = new Label();
        txtSonuc = new TextBox();
        btnKopyala = new Button();
        btnSesliOku = new Button();
        lblEslesme = new Label();
        grpGecmis = new GroupBox();
        lstGecmis = new ListBox();
        btnGecmisKaydet = new Button();
        btnGecmisTemizle = new Button();
        lblGecmisIpucu = new Label();
        stsDurum = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        grpGecmis.SuspendLayout();
        stsDurum.SuspendLayout();
        SuspendLayout();
        //
        // lblKaynakDil
        //
        lblKaynakDil.AutoSize = true;
        lblKaynakDil.Location = new Point(12, 12);
        lblKaynakDil.Name = "lblKaynakDil";
        lblKaynakDil.Text = "Kaynak dil";
        //
        // cmbKaynak
        //
        cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKaynak.Location = new Point(12, 34);
        cmbKaynak.Name = "cmbKaynak";
        cmbKaynak.Size = new Size(205, 25);
        cmbKaynak.TabIndex = 0;
        //
        // btnDegistir
        //
        btnDegistir.Location = new Point(225, 32);
        btnDegistir.Name = "btnDegistir";
        btnDegistir.Size = new Size(44, 29);
        btnDegistir.TabIndex = 1;
        btnDegistir.Text = "⇄";
        btnDegistir.UseVisualStyleBackColor = true;
        btnDegistir.Click += btnDegistir_Click;
        //
        // lblHedefDil
        //
        lblHedefDil.AutoSize = true;
        lblHedefDil.Location = new Point(277, 12);
        lblHedefDil.Name = "lblHedefDil";
        lblHedefDil.Text = "Hedef dil";
        //
        // cmbHedef
        //
        cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHedef.Location = new Point(277, 34);
        cmbHedef.Name = "cmbHedef";
        cmbHedef.Size = new Size(205, 25);
        cmbHedef.TabIndex = 2;
        //
        // lblMetin
        //
        lblMetin.AutoSize = true;
        lblMetin.Location = new Point(12, 72);
        lblMetin.Name = "lblMetin";
        lblMetin.Text = "Çevrilecek metin";
        //
        // txtKaynak
        //
        txtKaynak.Location = new Point(12, 94);
        txtKaynak.Multiline = true;
        txtKaynak.Name = "txtKaynak";
        txtKaynak.ScrollBars = ScrollBars.Vertical;
        txtKaynak.Size = new Size(470, 150);
        txtKaynak.TabIndex = 3;
        txtKaynak.TextChanged += txtKaynak_TextChanged;
        //
        // lblKarakter
        //
        lblKarakter.Location = new Point(332, 247);
        lblKarakter.Name = "lblKarakter";
        lblKarakter.Size = new Size(150, 20);
        lblKarakter.Text = "0 / 500";
        lblKarakter.TextAlign = ContentAlignment.MiddleRight;
        //
        // btnCevir
        //
        btnCevir.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnCevir.Location = new Point(12, 272);
        btnCevir.Name = "btnCevir";
        btnCevir.Size = new Size(170, 36);
        btnCevir.TabIndex = 4;
        btnCevir.Text = "Çevir (Ctrl+Enter)";
        btnCevir.UseVisualStyleBackColor = true;
        btnCevir.Click += btnCevir_Click;
        //
        // btnTemizle
        //
        btnTemizle.Location = new Point(190, 272);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(90, 36);
        btnTemizle.TabIndex = 5;
        btnTemizle.Text = "Temizle";
        btnTemizle.UseVisualStyleBackColor = true;
        btnTemizle.Click += btnTemizle_Click;
        //
        // prgYukleniyor
        //
        prgYukleniyor.Location = new Point(292, 280);
        prgYukleniyor.MarqueeAnimationSpeed = 30;
        prgYukleniyor.Name = "prgYukleniyor";
        prgYukleniyor.Size = new Size(190, 20);
        prgYukleniyor.Style = ProgressBarStyle.Marquee;
        prgYukleniyor.Visible = false;
        //
        // lblCeviri
        //
        lblCeviri.AutoSize = true;
        lblCeviri.Location = new Point(12, 320);
        lblCeviri.Name = "lblCeviri";
        lblCeviri.Text = "Çeviri";
        //
        // txtSonuc
        //
        txtSonuc.BackColor = SystemColors.Window;
        txtSonuc.Location = new Point(12, 342);
        txtSonuc.Multiline = true;
        txtSonuc.Name = "txtSonuc";
        txtSonuc.ReadOnly = true;
        txtSonuc.ScrollBars = ScrollBars.Vertical;
        txtSonuc.Size = new Size(470, 150);
        txtSonuc.TabIndex = 6;
        //
        // btnKopyala
        //
        btnKopyala.Location = new Point(12, 500);
        btnKopyala.Name = "btnKopyala";
        btnKopyala.Size = new Size(100, 32);
        btnKopyala.TabIndex = 7;
        btnKopyala.Text = "Kopyala";
        btnKopyala.UseVisualStyleBackColor = true;
        btnKopyala.Click += btnKopyala_Click;
        //
        // btnSesliOku
        //
        btnSesliOku.Location = new Point(120, 500);
        btnSesliOku.Name = "btnSesliOku";
        btnSesliOku.Size = new Size(110, 32);
        btnSesliOku.TabIndex = 8;
        btnSesliOku.Text = "🔊 Sesli oku";
        btnSesliOku.UseVisualStyleBackColor = true;
        btnSesliOku.Click += btnSesliOku_Click;
        //
        // lblEslesme
        //
        lblEslesme.Location = new Point(238, 506);
        lblEslesme.Name = "lblEslesme";
        lblEslesme.Size = new Size(244, 20);
        lblEslesme.TextAlign = ContentAlignment.MiddleRight;
        //
        // grpGecmis
        //
        grpGecmis.Controls.Add(lstGecmis);
        grpGecmis.Controls.Add(lblGecmisIpucu);
        grpGecmis.Controls.Add(btnGecmisKaydet);
        grpGecmis.Controls.Add(btnGecmisTemizle);
        grpGecmis.Location = new Point(500, 12);
        grpGecmis.Name = "grpGecmis";
        grpGecmis.Size = new Size(330, 520);
        grpGecmis.TabIndex = 9;
        grpGecmis.TabStop = false;
        grpGecmis.Text = "Çeviri geçmişi";
        //
        // lstGecmis
        //
        lstGecmis.HorizontalScrollbar = true;
        lstGecmis.IntegralHeight = false;
        lstGecmis.Location = new Point(12, 26);
        lstGecmis.Name = "lstGecmis";
        lstGecmis.Size = new Size(306, 400);
        lstGecmis.TabIndex = 0;
        lstGecmis.DoubleClick += lstGecmis_DoubleClick;
        //
        // lblGecmisIpucu
        //
        lblGecmisIpucu.ForeColor = SystemColors.GrayText;
        lblGecmisIpucu.Location = new Point(12, 430);
        lblGecmisIpucu.Name = "lblGecmisIpucu";
        lblGecmisIpucu.Size = new Size(306, 36);
        lblGecmisIpucu.Text = "Bir kaydı tekrar açmak için üzerine çift tıklayın.";
        //
        // btnGecmisKaydet
        //
        btnGecmisKaydet.Location = new Point(12, 472);
        btnGecmisKaydet.Name = "btnGecmisKaydet";
        btnGecmisKaydet.Size = new Size(170, 34);
        btnGecmisKaydet.TabIndex = 1;
        btnGecmisKaydet.Text = "Dosyaya kaydet…";
        btnGecmisKaydet.UseVisualStyleBackColor = true;
        btnGecmisKaydet.Click += btnGecmisKaydet_Click;
        //
        // btnGecmisTemizle
        //
        btnGecmisTemizle.Location = new Point(190, 472);
        btnGecmisTemizle.Name = "btnGecmisTemizle";
        btnGecmisTemizle.Size = new Size(128, 34);
        btnGecmisTemizle.TabIndex = 2;
        btnGecmisTemizle.Text = "Geçmişi sil";
        btnGecmisTemizle.UseVisualStyleBackColor = true;
        btnGecmisTemizle.Click += btnGecmisTemizle_Click;
        //
        // stsDurum
        //
        stsDurum.Items.AddRange(new ToolStripItem[] { lblDurum });
        stsDurum.Location = new Point(0, 545);
        stsDurum.Name = "stsDurum";
        stsDurum.Size = new Size(844, 24);
        stsDurum.SizingGrip = false;
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Text = "Hazır";
        //
        // AnaForm
        //
        AcceptButton = null;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(844, 569);
        Controls.Add(lblKaynakDil);
        Controls.Add(cmbKaynak);
        Controls.Add(btnDegistir);
        Controls.Add(lblHedefDil);
        Controls.Add(cmbHedef);
        Controls.Add(lblMetin);
        Controls.Add(txtKaynak);
        Controls.Add(lblKarakter);
        Controls.Add(btnCevir);
        Controls.Add(btnTemizle);
        Controls.Add(prgYukleniyor);
        Controls.Add(lblCeviri);
        Controls.Add(txtSonuc);
        Controls.Add(btnKopyala);
        Controls.Add(btnSesliOku);
        Controls.Add(lblEslesme);
        Controls.Add(grpGecmis);
        Controls.Add(stsDurum);
        Font = new Font("Segoe UI", 9.75F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 Translator — Çok Dilli Sözlük ve Çeviri";
        FormClosed += AnaForm_FormClosed;
        Load += AnaForm_Load;
        grpGecmis.ResumeLayout(false);
        stsDurum.ResumeLayout(false);
        stsDurum.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblKaynakDil = null!;
    private ComboBox cmbKaynak = null!;
    private Button btnDegistir = null!;
    private Label lblHedefDil = null!;
    private ComboBox cmbHedef = null!;
    private Label lblMetin = null!;
    private TextBox txtKaynak = null!;
    private Label lblKarakter = null!;
    private Button btnCevir = null!;
    private Button btnTemizle = null!;
    private ProgressBar prgYukleniyor = null!;
    private Label lblCeviri = null!;
    private TextBox txtSonuc = null!;
    private Button btnKopyala = null!;
    private Button btnSesliOku = null!;
    private Label lblEslesme = null!;
    private GroupBox grpGecmis = null!;
    private ListBox lstGecmis = null!;
    private Label lblGecmisIpucu = null!;
    private Button btnGecmisKaydet = null!;
    private Button btnGecmisTemizle = null!;
    private StatusStrip stsDurum = null!;
    private ToolStripStatusLabel lblDurum = null!;
}
