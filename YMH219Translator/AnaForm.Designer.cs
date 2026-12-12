namespace YMH219Translator
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer? components = null;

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
            cmbKaynakDil = new ComboBox();
            btnDilDegistir = new Button();
            lblHedefDil = new Label();
            cmbHedefDil = new ComboBox();
            lblMetin = new Label();
            txtKaynak = new TextBox();
            lblKarakter = new Label();
            btnCevir = new Button();
            btnTemizle = new Button();
            lblSonuc = new Label();
            txtSonuc = new TextBox();
            btnKopyala = new Button();
            btnSeslendir = new Button();
            lblEslesme = new Label();
            grpGecmis = new GroupBox();
            lstGecmis = new ListBox();
            btnGecmisKaydet = new Button();
            btnGecmisTemizle = new Button();
            durumCubugu = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            prgYukleniyor = new ToolStripProgressBar();
            grpGecmis.SuspendLayout();
            durumCubugu.SuspendLayout();
            SuspendLayout();
            //
            // lblKaynakDil
            //
            lblKaynakDil.AutoSize = true;
            lblKaynakDil.Location = new Point(12, 12);
            lblKaynakDil.Name = "lblKaynakDil";
            lblKaynakDil.Text = "Kaynak dil:";
            //
            // cmbKaynakDil
            //
            cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynakDil.Location = new Point(12, 32);
            cmbKaynakDil.Name = "cmbKaynakDil";
            cmbKaynakDil.Size = new Size(230, 23);
            cmbKaynakDil.TabIndex = 0;
            //
            // btnDilDegistir
            //
            btnDilDegistir.Location = new Point(250, 31);
            btnDilDegistir.Name = "btnDilDegistir";
            btnDilDegistir.Size = new Size(48, 25);
            btnDilDegistir.TabIndex = 1;
            btnDilDegistir.Text = "⇄";
            btnDilDegistir.UseVisualStyleBackColor = true;
            //
            // lblHedefDil
            //
            lblHedefDil.AutoSize = true;
            lblHedefDil.Location = new Point(310, 12);
            lblHedefDil.Name = "lblHedefDil";
            lblHedefDil.Text = "Hedef dil:";
            //
            // cmbHedefDil
            //
            cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedefDil.Location = new Point(310, 32);
            cmbHedefDil.Name = "cmbHedefDil";
            cmbHedefDil.Size = new Size(230, 23);
            cmbHedefDil.TabIndex = 2;
            //
            // lblMetin
            //
            lblMetin.AutoSize = true;
            lblMetin.Location = new Point(12, 68);
            lblMetin.Name = "lblMetin";
            lblMetin.Text = "Çevrilecek metin (Ctrl+Enter ile çevir):";
            //
            // txtKaynak
            //
            txtKaynak.Font = new Font("Segoe UI", 11F);
            txtKaynak.Location = new Point(12, 88);
            txtKaynak.Multiline = true;
            txtKaynak.Name = "txtKaynak";
            txtKaynak.ScrollBars = ScrollBars.Vertical;
            txtKaynak.Size = new Size(528, 150);
            txtKaynak.TabIndex = 3;
            //
            // lblKarakter
            //
            lblKarakter.AutoSize = true;
            lblKarakter.ForeColor = Color.DimGray;
            lblKarakter.Location = new Point(12, 248);
            lblKarakter.Name = "lblKarakter";
            lblKarakter.Text = "0 / 500 bayt";
            //
            // btnCevir
            //
            btnCevir.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnCevir.Location = new Point(335, 244);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(105, 30);
            btnCevir.TabIndex = 4;
            btnCevir.Text = "Çevir";
            btnCevir.UseVisualStyleBackColor = true;
            //
            // btnTemizle
            //
            btnTemizle.Location = new Point(445, 244);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(95, 30);
            btnTemizle.TabIndex = 5;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            //
            // lblSonuc
            //
            lblSonuc.AutoSize = true;
            lblSonuc.Location = new Point(12, 284);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Text = "Çeviri:";
            //
            // txtSonuc
            //
            txtSonuc.BackColor = SystemColors.Window;
            txtSonuc.Font = new Font("Segoe UI", 11F);
            txtSonuc.Location = new Point(12, 304);
            txtSonuc.Multiline = true;
            txtSonuc.Name = "txtSonuc";
            txtSonuc.ReadOnly = true;
            txtSonuc.ScrollBars = ScrollBars.Vertical;
            txtSonuc.Size = new Size(528, 150);
            txtSonuc.TabIndex = 6;
            //
            // btnKopyala
            //
            btnKopyala.Location = new Point(12, 462);
            btnKopyala.Name = "btnKopyala";
            btnKopyala.Size = new Size(120, 28);
            btnKopyala.TabIndex = 7;
            btnKopyala.Text = "Kopyala";
            btnKopyala.UseVisualStyleBackColor = true;
            //
            // btnSeslendir
            //
            btnSeslendir.Location = new Point(138, 462);
            btnSeslendir.Name = "btnSeslendir";
            btnSeslendir.Size = new Size(120, 28);
            btnSeslendir.TabIndex = 8;
            btnSeslendir.Text = "Sesli Oku";
            btnSeslendir.UseVisualStyleBackColor = true;
            //
            // lblEslesme
            //
            lblEslesme.AutoSize = true;
            lblEslesme.ForeColor = Color.DimGray;
            lblEslesme.Location = new Point(270, 468);
            lblEslesme.Name = "lblEslesme";
            lblEslesme.Text = "";
            //
            // grpGecmis
            //
            grpGecmis.Controls.Add(lstGecmis);
            grpGecmis.Controls.Add(btnGecmisKaydet);
            grpGecmis.Controls.Add(btnGecmisTemizle);
            grpGecmis.Location = new Point(555, 12);
            grpGecmis.Name = "grpGecmis";
            grpGecmis.Size = new Size(317, 478);
            grpGecmis.TabIndex = 9;
            grpGecmis.TabStop = false;
            grpGecmis.Text = "Çeviri Geçmişi (çift tıkla: geri yükle)";
            //
            // lstGecmis
            //
            lstGecmis.HorizontalScrollbar = true;
            lstGecmis.IntegralHeight = false;
            lstGecmis.Location = new Point(10, 24);
            lstGecmis.Name = "lstGecmis";
            lstGecmis.Size = new Size(297, 404);
            lstGecmis.TabIndex = 0;
            //
            // btnGecmisKaydet
            //
            btnGecmisKaydet.Location = new Point(10, 436);
            btnGecmisKaydet.Name = "btnGecmisKaydet";
            btnGecmisKaydet.Size = new Size(145, 30);
            btnGecmisKaydet.TabIndex = 1;
            btnGecmisKaydet.Text = "Dosyaya Kaydet";
            btnGecmisKaydet.UseVisualStyleBackColor = true;
            //
            // btnGecmisTemizle
            //
            btnGecmisTemizle.Location = new Point(162, 436);
            btnGecmisTemizle.Name = "btnGecmisTemizle";
            btnGecmisTemizle.Size = new Size(145, 30);
            btnGecmisTemizle.TabIndex = 2;
            btnGecmisTemizle.Text = "Geçmişi Temizle";
            btnGecmisTemizle.UseVisualStyleBackColor = true;
            //
            // durumCubugu
            //
            durumCubugu.Items.AddRange(new ToolStripItem[] { lblDurum, prgYukleniyor });
            durumCubugu.Location = new Point(0, 503);
            durumCubugu.Name = "durumCubugu";
            durumCubugu.Size = new Size(884, 22);
            //
            // lblDurum
            //
            lblDurum.Name = "lblDurum";
            lblDurum.Spring = true;
            lblDurum.Text = "Hazır.";
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            //
            // prgYukleniyor
            //
            prgYukleniyor.Name = "prgYukleniyor";
            prgYukleniyor.Size = new Size(120, 16);
            prgYukleniyor.Style = ProgressBarStyle.Marquee;
            prgYukleniyor.Visible = false;
            //
            // AnaForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 525);
            Controls.Add(lblKaynakDil);
            Controls.Add(cmbKaynakDil);
            Controls.Add(btnDilDegistir);
            Controls.Add(lblHedefDil);
            Controls.Add(cmbHedefDil);
            Controls.Add(lblMetin);
            Controls.Add(txtKaynak);
            Controls.Add(lblKarakter);
            Controls.Add(btnCevir);
            Controls.Add(btnTemizle);
            Controls.Add(lblSonuc);
            Controls.Add(txtSonuc);
            Controls.Add(btnKopyala);
            Controls.Add(btnSeslendir);
            Controls.Add(lblEslesme);
            Controls.Add(grpGecmis);
            Controls.Add(durumCubugu);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 Translator — Çok Dilli Sözlük & Çeviri";
            grpGecmis.ResumeLayout(false);
            durumCubugu.ResumeLayout(false);
            durumCubugu.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKaynakDil;
        private ComboBox cmbKaynakDil;
        private Button btnDilDegistir;
        private Label lblHedefDil;
        private ComboBox cmbHedefDil;
        private Label lblMetin;
        private TextBox txtKaynak;
        private Label lblKarakter;
        private Button btnCevir;
        private Button btnTemizle;
        private Label lblSonuc;
        private TextBox txtSonuc;
        private Button btnKopyala;
        private Button btnSeslendir;
        private Label lblEslesme;
        private GroupBox grpGecmis;
        private ListBox lstGecmis;
        private Button btnGecmisKaydet;
        private Button btnGecmisTemizle;
        private StatusStrip durumCubugu;
        private ToolStripStatusLabel lblDurum;
        private ToolStripProgressBar prgYukleniyor;
    }
}
