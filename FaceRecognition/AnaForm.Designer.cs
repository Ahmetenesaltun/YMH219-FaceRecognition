namespace FaceRecognition
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null;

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
            picGoruntu = new PictureBox();
            btnKameraBaslat = new Button();
            btnKameraDurdur = new Button();
            btnGorselSec = new Button();
            chkYuzleriKaydet = new CheckBox();
            grpSonuc = new GroupBox();
            lblSonuc = new Label();
            lblGuven = new Label();
            lblYuzSayisi = new Label();
            grpEgitim = new GroupBox();
            lblEtiket = new Label();
            txtEtiket = new TextBox();
            btnOrnekEkle = new Button();
            btnHizliOrnek = new Button();
            lstEtiketler = new ListBox();
            btnEtiketSil = new Button();
            btnEgit = new Button();
            lblEsik = new Label();
            nudEsik = new NumericUpDown();
            lblModelDurumu = new Label();
            lblGizlilik = new Label();
            statusStrip1 = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)picGoruntu).BeginInit();
            grpSonuc.SuspendLayout();
            grpEgitim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudEsik).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            //
            // picGoruntu
            //
            picGoruntu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            picGoruntu.BackColor = Color.FromArgb(30, 30, 30);
            picGoruntu.BorderStyle = BorderStyle.FixedSingle;
            picGoruntu.Location = new Point(12, 12);
            picGoruntu.Size = new Size(640, 480);
            picGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
            picGoruntu.TabStop = false;
            picGoruntu.Name = "picGoruntu";
            //
            // btnKameraBaslat
            //
            btnKameraBaslat.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnKameraBaslat.Location = new Point(12, 502);
            btnKameraBaslat.Size = new Size(150, 34);
            btnKameraBaslat.TabIndex = 0;
            btnKameraBaslat.Text = "📷 Kamerayı &Başlat";
            btnKameraBaslat.UseVisualStyleBackColor = true;
            btnKameraBaslat.Click += btnKameraBaslat_Click;
            btnKameraBaslat.Name = "btnKameraBaslat";
            //
            // btnKameraDurdur
            //
            btnKameraDurdur.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnKameraDurdur.Location = new Point(168, 502);
            btnKameraDurdur.Size = new Size(150, 34);
            btnKameraDurdur.TabIndex = 1;
            btnKameraDurdur.Text = "■ Kamerayı &Durdur";
            btnKameraDurdur.UseVisualStyleBackColor = true;
            btnKameraDurdur.Click += btnKameraDurdur_Click;
            btnKameraDurdur.Enabled = false;
            btnKameraDurdur.Name = "btnKameraDurdur";
            //
            // btnGorselSec
            //
            btnGorselSec.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnGorselSec.Location = new Point(324, 502);
            btnGorselSec.Size = new Size(150, 34);
            btnGorselSec.TabIndex = 2;
            btnGorselSec.Text = "🖼 &Görüntü Seç...";
            btnGorselSec.UseVisualStyleBackColor = true;
            btnGorselSec.Click += btnGorselSec_Click;
            btnGorselSec.Name = "btnGorselSec";
            //
            // chkYuzleriKaydet
            //
            chkYuzleriKaydet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            chkYuzleriKaydet.AutoSize = true;
            chkYuzleriKaydet.Location = new Point(484, 510);
            chkYuzleriKaydet.TabIndex = 3;
            chkYuzleriKaydet.Text = "Algılanan yüzleri klasöre kaydet";
            chkYuzleriKaydet.UseVisualStyleBackColor = true;
            chkYuzleriKaydet.Name = "chkYuzleriKaydet";
            //
            // grpSonuc
            //
            grpSonuc.Controls.Add(lblSonuc);
            grpSonuc.Controls.Add(lblGuven);
            grpSonuc.Controls.Add(lblYuzSayisi);
            grpSonuc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpSonuc.Location = new Point(664, 6);
            grpSonuc.Size = new Size(300, 120);
            grpSonuc.TabStop = false;
            grpSonuc.Text = "Tanıma sonucu";
            grpSonuc.Name = "grpSonuc";
            //
            // lblSonuc
            //
            lblSonuc.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblSonuc.ForeColor = Color.DimGray;
            lblSonuc.Location = new Point(10, 22);
            lblSonuc.Size = new Size(280, 36);
            lblSonuc.Text = "—";
            lblSonuc.Name = "lblSonuc";
            //
            // lblGuven
            //
            lblGuven.AutoSize = true;
            lblGuven.Font = new Font("Segoe UI", 10F);
            lblGuven.Location = new Point(12, 62);
            lblGuven.Text = "Güven: -";
            lblGuven.Name = "lblGuven";
            //
            // lblYuzSayisi
            //
            lblYuzSayisi.AutoSize = true;
            lblYuzSayisi.Location = new Point(12, 90);
            lblYuzSayisi.Text = "Karedeki yüz sayısı: 0";
            lblYuzSayisi.Name = "lblYuzSayisi";
            //
            // grpEgitim
            //
            grpEgitim.Controls.Add(lblEtiket);
            grpEgitim.Controls.Add(txtEtiket);
            grpEgitim.Controls.Add(btnOrnekEkle);
            grpEgitim.Controls.Add(btnHizliOrnek);
            grpEgitim.Controls.Add(lstEtiketler);
            grpEgitim.Controls.Add(btnEtiketSil);
            grpEgitim.Controls.Add(btnEgit);
            grpEgitim.Controls.Add(lblEsik);
            grpEgitim.Controls.Add(nudEsik);
            grpEgitim.Controls.Add(lblModelDurumu);
            grpEgitim.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            grpEgitim.Location = new Point(664, 132);
            grpEgitim.Size = new Size(300, 360);
            grpEgitim.TabStop = false;
            grpEgitim.Text = "Eğitim verisi (gönüllü / kendi yüzünüz)";
            grpEgitim.Name = "grpEgitim";
            //
            // lblEtiket
            //
            lblEtiket.AutoSize = true;
            lblEtiket.Location = new Point(10, 28);
            lblEtiket.TabIndex = 3;
            lblEtiket.Text = "E&tiket:";
            lblEtiket.Name = "lblEtiket";
            //
            // txtEtiket
            //
            txtEtiket.Location = new Point(60, 24);
            txtEtiket.MaxLength = 30;
            txtEtiket.PlaceholderText = "ör. Ahmet";
            txtEtiket.Size = new Size(228, 23);
            txtEtiket.TabIndex = 4;
            txtEtiket.Name = "txtEtiket";
            //
            // btnOrnekEkle
            //
            btnOrnekEkle.Location = new Point(10, 56);
            btnOrnekEkle.Size = new Size(136, 32);
            btnOrnekEkle.TabIndex = 5;
            btnOrnekEkle.Text = "Örnek Ekle (&1)";
            btnOrnekEkle.UseVisualStyleBackColor = true;
            btnOrnekEkle.Click += btnOrnekEkle_Click;
            btnOrnekEkle.Name = "btnOrnekEkle";
            //
            // btnHizliOrnek
            //
            btnHizliOrnek.Location = new Point(152, 56);
            btnHizliOrnek.Size = new Size(136, 32);
            btnHizliOrnek.TabIndex = 6;
            btnHizliOrnek.Text = "&Hızlı 10 Örnek";
            btnHizliOrnek.UseVisualStyleBackColor = true;
            btnHizliOrnek.Click += btnHizliOrnek_Click;
            btnHizliOrnek.Name = "btnHizliOrnek";
            //
            // lstEtiketler
            //
            lstEtiketler.IntegralHeight = false;
            lstEtiketler.Location = new Point(10, 96);
            lstEtiketler.Size = new Size(278, 150);
            lstEtiketler.TabIndex = 7;
            lstEtiketler.Name = "lstEtiketler";
            //
            // btnEtiketSil
            //
            btnEtiketSil.Location = new Point(10, 252);
            btnEtiketSil.Size = new Size(136, 30);
            btnEtiketSil.TabIndex = 8;
            btnEtiketSil.Text = "Seçili Etiketi Sil";
            btnEtiketSil.UseVisualStyleBackColor = true;
            btnEtiketSil.Click += btnEtiketSil_Click;
            btnEtiketSil.Name = "btnEtiketSil";
            //
            // btnEgit
            //
            btnEgit.BackColor = Color.FromArgb(220, 235, 250);
            btnEgit.Location = new Point(152, 252);
            btnEgit.Size = new Size(136, 30);
            btnEgit.TabIndex = 9;
            btnEgit.Text = "Modeli &Eğit";
            btnEgit.UseVisualStyleBackColor = false;
            btnEgit.Click += btnEgit_Click;
            btnEgit.Name = "btnEgit";
            //
            // lblEsik
            //
            lblEsik.AutoSize = true;
            lblEsik.Location = new Point(10, 294);
            lblEsik.Text = "Tanıma eşiği (uzaklık):";
            lblEsik.Name = "lblEsik";
            //
            // nudEsik
            //
            nudEsik.Location = new Point(160, 290);
            nudEsik.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            nudEsik.Minimum = new decimal(new int[] { 20, 0, 0, 0 });
            nudEsik.Size = new Size(70, 23);
            nudEsik.TabIndex = 10;
            nudEsik.Value = new decimal(new int[] { 80, 0, 0, 0 });
            nudEsik.ValueChanged += nudEsik_ValueChanged;
            nudEsik.Name = "nudEsik";
            //
            // lblModelDurumu
            //
            lblModelDurumu.AutoSize = true;
            lblModelDurumu.ForeColor = Color.DarkOrange;
            lblModelDurumu.Location = new Point(10, 326);
            lblModelDurumu.Text = "Model henüz eğitilmedi";
            lblModelDurumu.Name = "lblModelDurumu";
            //
            // lblGizlilik
            //
            lblGizlilik.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblGizlilik.ForeColor = Color.DimGray;
            lblGizlilik.Location = new Point(664, 496);
            lblGizlilik.Size = new Size(300, 44);
            lblGizlilik.Text = "Yalnızca ders kapsamında, yerel ve gönüllü örneklerle kullanılmalıdır. Veriler bu bilgisayarda kalır.";
            lblGizlilik.Name = "lblGizlilik";
            //
            // statusStrip1
            //
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum });
            statusStrip1.Location = new Point(0, 546);
            statusStrip1.Size = new Size(976, 22);
            statusStrip1.Name = "statusStrip1";
            //
            // lblDurum
            //
            lblDurum.Spring = true;
            lblDurum.Text = "Hazır";
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            lblDurum.Name = "lblDurum";
            //
            // AnaForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(976, 568);
            Controls.Add(picGoruntu);
            Controls.Add(btnKameraBaslat);
            Controls.Add(btnKameraDurdur);
            Controls.Add(btnGorselSec);
            Controls.Add(chkYuzleriKaydet);
            Controls.Add(grpSonuc);
            Controls.Add(grpEgitim);
            Controls.Add(lblGizlilik);
            Controls.Add(statusStrip1);
            MinimumSize = new Size(940, 560);
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yüz Algılama ve Tanıma (OpenCV) - YMH219";
            FormClosing += AnaForm_FormClosing;
            Load += AnaForm_Load;
            ((System.ComponentModel.ISupportInitialize)picGoruntu).EndInit();
            grpSonuc.ResumeLayout(false);
            grpSonuc.PerformLayout();
            grpEgitim.ResumeLayout(false);
            grpEgitim.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudEsik).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picGoruntu;
        private Button btnKameraBaslat;
        private Button btnKameraDurdur;
        private Button btnGorselSec;
        private CheckBox chkYuzleriKaydet;
        private GroupBox grpSonuc;
        private Label lblSonuc;
        private Label lblGuven;
        private Label lblYuzSayisi;
        private GroupBox grpEgitim;
        private Label lblEtiket;
        private TextBox txtEtiket;
        private Button btnOrnekEkle;
        private Button btnHizliOrnek;
        private ListBox lstEtiketler;
        private Button btnEtiketSil;
        private Button btnEgit;
        private Label lblEsik;
        private NumericUpDown nudEsik;
        private Label lblModelDurumu;
        private Label lblGizlilik;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblDurum;
    }
}
