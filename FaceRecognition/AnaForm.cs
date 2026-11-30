using FaceRecognition.Servisler;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace FaceRecognition
{
    public partial class AnaForm : Form
    {
        private YuzTanimaServisi? servis;
        private readonly KameraYoneticisi kamera = new KameraYoneticisi();
        private readonly OrnekDeposu depo = new OrnekDeposu();

        // Örnek eklerken kullanılacak son ham (işaretlenmemiş) görüntü
        private Mat? sonKare;
        private readonly object kareKilidi = new object();

        // Önceki kare hâlâ işleniyorsa yeni kareyi atla (arayüz kilitlenmesin)
        private int kareIsleniyor;
        private DateTime sonYuzKaydi = DateTime.MinValue;

        private readonly string algilananYuzKlasoru = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "YMH219-FaceRecognition", "AlgilananYuzler");

        public AnaForm()
        {
            InitializeComponent();
            kamera.KareAlindi += Kamera_KareAlindi;
            chkYuzleriKaydet.CheckedChanged += (s, e) => chkYuzleriKaydetIsaretli = chkYuzleriKaydet.Checked;
            kamera.Hata += mesaj => ArayuzdeCalistir(() =>
            {
                KameraArayuzu(false);
                MessageBox.Show(mesaj, "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            });
        }

        // ================= Açılış / kapanış =================

        private void AnaForm_Load(object sender, EventArgs e)
        {
            string modelYolu = Path.Combine(AppContext.BaseDirectory, "Modeller", "haarcascade_frontalface_default.xml");
            try
            {
                servis = new YuzTanimaServisi(modelYolu);
                DurumYaz("Yüz algılama modeli yüklendi. Kamerayı başlatın veya bir görüntü seçin.");
            }
            catch (FileNotFoundException ex)
            {
                MessageBox.Show($"{ex.Message}\n\nBeklenen konum:\n{modelYolu}", "Model Dosyası Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnKameraBaslat.Enabled = false;
                btnGorselSec.Enabled = false;
                grpEgitim.Enabled = false;
                DurumYaz("Model dosyası bulunamadı; yüz algılama kullanılamıyor.");
                return;
            }

            EtiketleriListele();

            // Daha önce örnek toplandıysa model açılışta otomatik eğitilir
            if (depo.EtiketOzeti().Count(x => x.Value > 0) >= 2)
                ModeliEgit(sessiz: true);
        }

        private void AnaForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            kamera.Dispose();
            servis?.Dispose();
            lock (kareKilidi) sonKare?.Dispose();
        }

        // ================= Kamera =================

        private void btnKameraBaslat_Click(object sender, EventArgs e)
        {
            try
            {
                kamera.Baslat(0);
                KameraArayuzu(true);
                DurumYaz("Kamera çalışıyor.");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DurumYaz("Kamera açılamadı.");
            }
        }

        private void btnKameraDurdur_Click(object sender, EventArgs e)
        {
            kamera.Durdur();
            KameraArayuzu(false);
            DurumYaz("Kamera durduruldu.");
        }

        /// <summary>Arka plan iş parçacığında her kamera karesi için çalışır.</summary>
        private void Kamera_KareAlindi(Mat kare)
        {
            if (Interlocked.Exchange(ref kareIsleniyor, 1) == 1)
            {
                kare.Dispose();   // önceki kare bitmeden yenisi geldi, atla
                return;
            }

            try
            {
                KareyiIsleVeGoster(kare);
            }
            catch (Exception ex)
            {
                kare.Dispose();
                Interlocked.Exchange(ref kareIsleniyor, 0);
                ArayuzdeCalistir(() => DurumYaz("Kare işlenemedi: " + ex.Message));
            }
        }

        // ================= Görüntü dosyası =================

        private void btnGorselSec_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Yüz içeren bir görüntü seçin",
                Filter = "Görüntü dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            if (kamera.Calisiyor)
            {
                kamera.Durdur();
                KameraArayuzu(false);
            }

            try
            {
                // ImRead Türkçe karakterli yollarda sorun çıkarabildiği için dosyayı byte olarak okuyoruz
                Mat resim = Cv2.ImDecode(File.ReadAllBytes(dialog.FileName), ImreadModes.Color);
                if (resim.Empty())
                    throw new InvalidDataException("Dosya bir görüntü olarak okunamadı.");

                Interlocked.Exchange(ref kareIsleniyor, 1);
                KareyiIsleVeGoster(resim);
                DurumYaz("Görüntü yüklendi: " + Path.GetFileName(dialog.FileName));
            }
            catch (Exception ex) when (ex is IOException || ex is InvalidDataException || ex is OpenCVException || ex is UnauthorizedAccessException)
            {
                Interlocked.Exchange(ref kareIsleniyor, 0);
                MessageBox.Show("Görüntü açılamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= Ortak görüntü işleme =================

        /// <summary>
        /// Kareyi işler (yüz bul + tanı), işaretler ve PictureBox'ta gösterir.
        /// Kareyi sahiplenir ve sonunda dispose eder.
        /// </summary>
        private void KareyiIsleVeGoster(Mat kare)
        {
            if (servis == null)
            {
                kare.Dispose();
                Interlocked.Exchange(ref kareIsleniyor, 0);
                return;
            }

            // Ham kareyi örnek eklemek için sakla
            lock (kareKilidi)
            {
                sonKare?.Dispose();
                sonKare = kare.Clone();
            }

            List<YuzSonucu> sonuclar = servis.Isle(kare);

            if (chkYuzleriKaydetIsaretli && sonuclar.Count > 0)
                AlgilananYuzleriKaydet(kare, sonuclar);

            YuzTanimaServisi.SonuclariCiz(kare, sonuclar);
            Bitmap resim = kare.ToBitmap();
            kare.Dispose();

            ArayuzdeCalistir(() =>
            {
                Image? eski = picGoruntu.Image;
                picGoruntu.Image = resim;
                eski?.Dispose();
                SonucuGoster(sonuclar);
                Interlocked.Exchange(ref kareIsleniyor, 0);
            });
        }

        // CheckBox'ı arka plan iş parçacığından güvenle okumak için
        private volatile bool chkYuzleriKaydetIsaretli;

        private void AlgilananYuzleriKaydet(Mat kare, List<YuzSonucu> sonuclar)
        {
            if ((DateTime.Now - sonYuzKaydi).TotalSeconds < 1)
                return;   // saniyede en fazla bir kayıt
            sonYuzKaydi = DateTime.Now;

            try
            {
                Directory.CreateDirectory(algilananYuzKlasoru);
                int sira = 0;
                foreach (YuzSonucu s in sonuclar)
                {
                    using Mat yuz = new Mat(kare, s.Bolge);
                    Cv2.ImEncode(".png", yuz, out byte[] veri);
                    string ad = $"{DateTime.Now:yyyyMMdd_HHmmss}_{sira++}_{OrnekDeposu.GecerliEtiket(s.Etiket)}.png";
                    File.WriteAllBytes(Path.Combine(algilananYuzKlasoru, ad), veri);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                ArayuzdeCalistir(() => DurumYaz("Yüz kaydedilemedi: " + ex.Message));
            }
        }

        // Kamera hızını (saniyedeki kare sayısı) ölçmek için
        private int kareSayaci;
        private int sonFps;
        private DateTime fpsBaslangic = DateTime.Now;

        private void FpsGuncelle()
        {
            kareSayaci++;
            double gecen = (DateTime.Now - fpsBaslangic).TotalSeconds;
            if (gecen >= 1)
            {
                sonFps = (int)Math.Round(kareSayaci / gecen);
                kareSayaci = 0;
                fpsBaslangic = DateTime.Now;
            }
        }

        private void SonucuGoster(List<YuzSonucu> sonuclar)
        {
            FpsGuncelle();
            lblYuzSayisi.Text = kamera.Calisiyor
                ? $"Karedeki yüz sayısı: {sonuclar.Count}    |    Kamera: {sonFps} FPS"
                : $"Karedeki yüz sayısı: {sonuclar.Count}";

            if (sonuclar.Count == 0)
            {
                lblSonuc.Text = "Yüz bulunamadı";
                lblSonuc.ForeColor = Color.DimGray;
                lblGuven.Text = "Güven: -";
                return;
            }

            // Birden fazla yüz varsa en büyüğünü (kameraya en yakın) özetle göster
            YuzSonucu ana = sonuclar.OrderByDescending(s => s.Bolge.Width * s.Bolge.Height).First();

            if (servis?.EgitildiMi != true)
            {
                lblSonuc.Text = "Yüz algılandı";
                lblSonuc.ForeColor = Color.SteelBlue;
                lblGuven.Text = "Tanıma için önce modeli eğitin";
            }
            else if (ana.Tanindi)
            {
                lblSonuc.Text = ana.Etiket;
                lblSonuc.ForeColor = Color.ForestGreen;
                lblGuven.Text = $"Güven: %{ana.GuvenYuzdesi:0}   (LBPH uzaklık: {ana.Uzaklik:0.0})";
            }
            else
            {
                lblSonuc.Text = "Bilinmiyor";
                lblSonuc.ForeColor = Color.DarkOrange;
                lblGuven.Text = $"En yakın eşleşme uzaklığı: {ana.Uzaklik:0.0} (eşik {servis.TanimaEsigi:0})";
            }
        }

        // ================= Eğitim =================

        private void btnOrnekEkle_Click(object sender, EventArgs e)
        {
            if (OrnekKaydet(sessiz: false))
                EtiketleriListele();
        }

        private async void btnHizliOrnek_Click(object sender, EventArgs e)
        {
            if (!EtiketGecerliMi())
                return;

            btnHizliOrnek.Enabled = false;
            int basarili = 0;
            for (int i = 0; i < 10; i++)
            {
                if (OrnekKaydet(sessiz: true))
                    basarili++;
                DurumYaz($"Örnek toplanıyor... {i + 1}/10 (başınızı hafifçe çevirin)");
                await Task.Delay(250);
            }
            btnHizliOrnek.Enabled = true;

            EtiketleriListele();
            DurumYaz($"{basarili} örnek eklendi.");
            if (basarili == 0)
                MessageBox.Show("Görüntüde yüz bulunamadığı için örnek eklenemedi.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private bool OrnekKaydet(bool sessiz)
        {
            if (servis == null || !EtiketGecerliMi(sessiz))
                return false;

            Mat? kopya;
            lock (kareKilidi)
                kopya = sonKare?.Clone();

            if (kopya == null)
            {
                if (!sessiz)
                    MessageBox.Show("Önce kamerayı başlatın veya bir görüntü seçin.", "Görüntü yok",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            using (kopya)
            {
                Rect[] yuzler = servis.YuzleriBul(kopya, out Mat gri);
                using (gri)
                {
                    if (yuzler.Length == 0)
                    {
                        if (!sessiz)
                            MessageBox.Show("Görüntüde yüz bulunamadı.", "Yüz yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    Rect enBuyuk = yuzler.OrderByDescending(r => r.Width * r.Height).First();
                    using Mat yuz = YuzTanimaServisi.YuzuHazirla(gri, enBuyuk);
                    depo.OrnekEkle(txtEtiket.Text, yuz);
                }
            }

            if (!sessiz)
                DurumYaz($"\"{txtEtiket.Text.Trim()}\" için örnek eklendi.");
            return true;
        }

        private bool EtiketGecerliMi(bool sessiz = false)
        {
            if (OrnekDeposu.GecerliEtiket(txtEtiket.Text).Length > 0)
                return true;

            if (!sessiz)
            {
                MessageBox.Show("Önce örneğin ait olduğu kişinin etiketini yazın.", "Etiket gerekli",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtEtiket.Focus();
            }
            return false;
        }

        private void btnEtiketSil_Click(object sender, EventArgs e)
        {
            if (lstEtiketler.SelectedItem is not string satir)
                return;

            string etiket = satir.Split("  (")[0];
            if (MessageBox.Show($"\"{etiket}\" etiketinin tüm örnekleri silinsin mi?", "Etiketi Sil",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                depo.EtiketSil(etiket);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Silinemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            EtiketleriListele();
        }

        private void btnEgit_Click(object sender, EventArgs e)
        {
            ModeliEgit(sessiz: false);
        }

        private void ModeliEgit(bool sessiz)
        {
            if (servis == null)
                return;

            Cursor = Cursors.WaitCursor;
            List<(Mat Yuz, string Etiket)> ornekler = depo.TumOrnekler();
            try
            {
                servis.Egit(ornekler);
                lblModelDurumu.Text = $"Model eğitildi: {servis.EtiketSayisi} etiket, {ornekler.Count} örnek";
                lblModelDurumu.ForeColor = Color.ForestGreen;
                DurumYaz("Model eğitildi.");
            }
            catch (InvalidOperationException ex)
            {
                if (!sessiz)
                    MessageBox.Show(ex.Message + "\n\nHer etiket için en az 10 örnek önerilir.", "Eğitim yapılamadı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (OpenCVException ex)
            {
                MessageBox.Show("Eğitim sırasında OpenCV hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                foreach (var o in ornekler)
                    o.Yuz.Dispose();
                Cursor = Cursors.Default;
            }
        }

        private void nudEsik_ValueChanged(object sender, EventArgs e)
        {
            if (servis != null)
                servis.TanimaEsigi = (double)nudEsik.Value;
        }

        private void EtiketleriListele()
        {
            lstEtiketler.Items.Clear();
            foreach (var (etiket, sayi) in depo.EtiketOzeti().OrderBy(x => x.Key))
                lstEtiketler.Items.Add($"{etiket}  ({sayi} örnek)");
        }

        // ================= Yardımcılar =================

        private void KameraArayuzu(bool calisiyor)
        {
            btnKameraBaslat.Enabled = !calisiyor;
            btnKameraDurdur.Enabled = calisiyor;
        }

        private void DurumYaz(string metin)
        {
            lblDurum.Text = $"{DateTime.Now:HH:mm:ss}  {metin}";
        }

        private void ArayuzdeCalistir(Action islem)
        {
            if (IsDisposed || Disposing)
                return;
            if (InvokeRequired)
                BeginInvoke(islem);
            else
                islem();
        }
    }
}
