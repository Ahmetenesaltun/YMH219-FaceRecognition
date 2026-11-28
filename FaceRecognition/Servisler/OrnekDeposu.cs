using OpenCvSharp;

namespace FaceRecognition.Servisler
{
    /// <summary>
    /// Eğitim için toplanan yüz örneklerini diskte saklar:
    /// %LocalAppData%\YMH219-FaceRecognition\Veri\&lt;Etiket&gt;\ornek_*.png
    /// Örnekler yalnızca bu bilgisayarda tutulur, hiçbir yere gönderilmez.
    /// </summary>
    public class OrnekDeposu
    {
        public string KokKlasor { get; }

        public OrnekDeposu()
        {
            KokKlasor = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "YMH219-FaceRecognition", "Veri");
            Directory.CreateDirectory(KokKlasor);
        }

        /// <summary>Etiket adı ve her etiketteki örnek sayısı.</summary>
        public Dictionary<string, int> EtiketOzeti()
        {
            return Directory.GetDirectories(KokKlasor)
                .ToDictionary(
                    klasor => Path.GetFileName(klasor),
                    klasor => Directory.GetFiles(klasor, "*.png").Length);
        }

        public void OrnekEkle(string etiket, Mat yuz)
        {
            string klasor = Path.Combine(KokKlasor, GecerliEtiket(etiket));
            Directory.CreateDirectory(klasor);

            // Cv2.ImWrite Türkçe karakterli yollarda sorun çıkarabildiği için önce belleğe kodluyoruz
            Cv2.ImEncode(".png", yuz, out byte[] veri);
            File.WriteAllBytes(Path.Combine(klasor, $"ornek_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png"), veri);
        }

        public void EtiketSil(string etiket)
        {
            string klasor = Path.Combine(KokKlasor, etiket);
            if (Directory.Exists(klasor))
                Directory.Delete(klasor, recursive: true);
        }

        /// <summary>Tüm örnekleri (gri, sabit boyutlu yüz resmi, etiket adı) olarak yükler.</summary>
        public List<(Mat Yuz, string Etiket)> TumOrnekler()
        {
            List<(Mat, string)> liste = new List<(Mat, string)>();
            foreach (string klasor in Directory.GetDirectories(KokKlasor))
            {
                string etiket = Path.GetFileName(klasor);
                foreach (string dosya in Directory.GetFiles(klasor, "*.png"))
                {
                    Mat resim = Cv2.ImDecode(File.ReadAllBytes(dosya), ImreadModes.Grayscale);
                    if (!resim.Empty())
                        liste.Add((resim, etiket));
                }
            }
            return liste;
        }

        public static string GecerliEtiket(string etiket)
        {
            etiket = etiket.Trim();
            foreach (char c in Path.GetInvalidFileNameChars())
                etiket = etiket.Replace(c, '_');
            return etiket;
        }
    }
}
