using OpenCvSharp;
using OpenCvSharp.Face;

namespace FaceRecognition.Servisler
{
    /// <summary>
    /// Yüz algılama (Haar Cascade) ve yüz tanıma (LBPH) işlemlerini yapar.
    /// </summary>
    public sealed class YuzTanimaServisi : IDisposable
    {
        public static readonly OpenCvSharp.Size YuzBoyutu = new OpenCvSharp.Size(100, 100);

        /// <summary>Bu uzaklığın üstündeki tahminler "Bilinmiyor" sayılır.</summary>
        public double TanimaEsigi { get; set; } = 80;

        private readonly CascadeClassifier algilayici;
        private LBPHFaceRecognizer? tanici;
        private readonly Dictionary<int, string> etiketAdlari = new Dictionary<int, string>();
        private readonly object kilit = new object();

        public bool EgitildiMi => tanici != null;
        public int EtiketSayisi => etiketAdlari.Count;

        /// <summary>Model dosyası bulunamazsa veya okunamazsa FileNotFoundException fırlatır.</summary>
        public YuzTanimaServisi(string cascadeYolu)
        {
            if (!File.Exists(cascadeYolu))
                throw new FileNotFoundException("Yüz algılama model dosyası bulunamadı.", cascadeYolu);

            algilayici = new CascadeClassifier(cascadeYolu);
            if (algilayici.Empty())
                throw new FileNotFoundException("Yüz algılama model dosyası okunamadı (bozuk olabilir).", cascadeYolu);
        }

        /// <summary>Renkli kare üzerinde yüzleri bulur (birden fazla yüz desteklenir).</summary>
        public Rect[] YuzleriBul(Mat kare, out Mat gri)
        {
            gri = new Mat();
            Cv2.CvtColor(kare, gri, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(gri, gri);

            return algilayici.DetectMultiScale(gri, scaleFactor: 1.1, minNeighbors: 5,
                flags: HaarDetectionTypes.ScaleImage, minSize: new OpenCvSharp.Size(60, 60));
        }

        /// <summary>Gri görüntüden yüz bölgesini kesip eğitim/tanıma boyutuna getirir.</summary>
        public static Mat YuzuHazirla(Mat gri, Rect bolge)
        {
            using Mat kesit = new Mat(gri, bolge);
            Mat hazir = new Mat();
            Cv2.Resize(kesit, hazir, YuzBoyutu);
            return hazir;
        }

        /// <summary>
        /// Örneklerle LBPH modelini eğitir. En az iki farklı etiket gerekir.
        /// </summary>
        public void Egit(List<(Mat Yuz, string Etiket)> ornekler)
        {
            List<string> etiketler = ornekler.Select(o => o.Etiket).Distinct().OrderBy(e => e).ToList();
            if (etiketler.Count < 2)
                throw new InvalidOperationException("Eğitim için en az iki farklı etikette örnek gerekir.");

            Dictionary<string, int> numaralar = new Dictionary<string, int>();
            for (int i = 0; i < etiketler.Count; i++)
                numaralar[etiketler[i]] = i;

            LBPHFaceRecognizer yeni = LBPHFaceRecognizer.Create();
            yeni.Train(ornekler.Select(o => o.Yuz), ornekler.Select(o => numaralar[o.Etiket]));

            lock (kilit)
            {
                tanici?.Dispose();
                tanici = yeni;
                etiketAdlari.Clear();
                foreach (var cift in numaralar)
                    etiketAdlari[cift.Value] = cift.Key;
            }
        }

        /// <summary>Bir karedeki tüm yüzleri bulur, model eğitildiyse her birini tanımaya çalışır.</summary>
        public List<YuzSonucu> Isle(Mat kare)
        {
            List<YuzSonucu> sonuclar = new List<YuzSonucu>();
            Rect[] yuzler = YuzleriBul(kare, out Mat gri);

            using (gri)
            {
                foreach (Rect bolge in yuzler)
                {
                    lock (kilit)
                    {
                        if (tanici == null)
                        {
                            sonuclar.Add(new YuzSonucu(bolge, "Yüz", 0, false));
                            continue;
                        }

                        using Mat yuz = YuzuHazirla(gri, bolge);
                        tanici.Predict(yuz, out int etiketNo, out double uzaklik);

                        bool tanindi = uzaklik <= TanimaEsigi && etiketAdlari.ContainsKey(etiketNo);
                        string ad = tanindi ? etiketAdlari[etiketNo] : "Bilinmiyor";
                        sonuclar.Add(new YuzSonucu(bolge, ad, uzaklik, tanindi));
                    }
                }
            }
            return sonuclar;
        }

        /// <summary>Sonuçları kare üzerine dikdörtgen ve etiket olarak çizer.</summary>
        public static void SonuclariCiz(Mat kare, List<YuzSonucu> sonuclar)
        {
            foreach (YuzSonucu s in sonuclar)
            {
                Scalar renk = s.Tanindi ? Scalar.LimeGreen : new Scalar(0, 165, 255);   // yeşil / turuncu
                Cv2.Rectangle(kare, s.Bolge, renk, 2);

                string yazi = s.Tanindi ? $"{AsciiYap(s.Etiket)} %{s.GuvenYuzdesi:0}" : AsciiYap(s.Etiket);
                OpenCvSharp.Point konum = new OpenCvSharp.Point(s.Bolge.X, Math.Max(18, s.Bolge.Y - 8));
                Cv2.PutText(kare, yazi, konum, HersheyFonts.HersheySimplex, 0.7, renk, 2);
            }
        }

        // OpenCV'nin PutText fonksiyonu Türkçe karakterleri çizemez
        private static string AsciiYap(string metin)
        {
            return metin.Replace('ç', 'c').Replace('Ç', 'C').Replace('ğ', 'g').Replace('Ğ', 'G')
                        .Replace('ı', 'i').Replace('İ', 'I').Replace('ö', 'o').Replace('Ö', 'O')
                        .Replace('ş', 's').Replace('Ş', 'S').Replace('ü', 'u').Replace('Ü', 'U');
        }

        public void Dispose()
        {
            algilayici.Dispose();
            tanici?.Dispose();
        }
    }
}
