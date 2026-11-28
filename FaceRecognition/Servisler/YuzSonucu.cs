namespace FaceRecognition.Servisler
{
    /// <summary>Bir karede bulunan tek bir yüzün konumu ve (varsa) tanıma sonucu.</summary>
    public class YuzSonucu
    {
        public OpenCvSharp.Rect Bolge { get; }
        public string Etiket { get; }
        public double Uzaklik { get; }        // LBPH uzaklığı: küçük = daha benzer
        public bool Tanindi { get; }

        /// <summary>Uzaklığı 0-100 arası kabaca bir güven yüzdesine çevirir.</summary>
        public double GuvenYuzdesi => Tanindi ? Math.Max(0, 100 - Uzaklik) : 0;

        public YuzSonucu(OpenCvSharp.Rect bolge, string etiket, double uzaklik, bool tanindi)
        {
            Bolge = bolge;
            Etiket = etiket;
            Uzaklik = uzaklik;
            Tanindi = tanindi;
        }
    }
}
