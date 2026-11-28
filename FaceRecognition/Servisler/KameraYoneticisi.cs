using OpenCvSharp;

namespace FaceRecognition.Servisler
{
    /// <summary>
    /// Kameradan arka planda sürekli kare okur ve her kareyi olay ile bildirir.
    /// </summary>
    public sealed class KameraYoneticisi : IDisposable
    {
        private VideoCapture? kamera;
        private CancellationTokenSource? iptal;
        private Task? okumaGorevi;

        public bool Calisiyor => okumaGorevi != null && !okumaGorevi.IsCompleted;

        /// <summary>Yeni kare alındığında (arka plan iş parçacığında) tetiklenir. Kareyi alan dispose eder.</summary>
        public event Action<Mat>? KareAlindi;

        /// <summary>Kamera beklenmedik şekilde durursa tetiklenir.</summary>
        public event Action<string>? Hata;

        /// <summary>Kamerayı açar. Kamera yoksa veya kullanılamıyorsa InvalidOperationException fırlatır.</summary>
        public void Baslat(int kameraNo = 0)
        {
            if (Calisiyor)
                return;

            kamera = new VideoCapture(kameraNo, VideoCaptureAPIs.DSHOW);
            if (!kamera.IsOpened())
            {
                kamera.Dispose();
                kamera = null;
                throw new InvalidOperationException(
                    "Kamera açılamadı. Bir kameranın bağlı olduğundan, başka bir uygulamanın kullanmadığından ve " +
                    "Windows gizlilik ayarlarında kamera erişimine izin verildiğinden emin olun.");
            }

            iptal = new CancellationTokenSource();
            CancellationToken token = iptal.Token;
            VideoCapture acikKamera = kamera;
            okumaGorevi = Task.Run(() => OkumaDongusu(acikKamera, token));
        }

        private void OkumaDongusu(VideoCapture kaynak, CancellationToken token)
        {
            int bosKareSayisi = 0;
            while (!token.IsCancellationRequested)
            {
                Mat kare = new Mat();
                if (!kaynak.Read(kare) || kare.Empty())
                {
                    kare.Dispose();
                    if (++bosKareSayisi > 50)
                    {
                        Hata?.Invoke("Kameradan görüntü alınamıyor; kamera bağlantısı kesilmiş olabilir.");
                        return;
                    }
                    Thread.Sleep(20);
                    continue;
                }

                bosKareSayisi = 0;
                KareAlindi?.Invoke(kare);
                Thread.Sleep(30);   // yaklaşık 25-30 FPS
            }
        }

        public void Durdur()
        {
            iptal?.Cancel();
            try
            {
                okumaGorevi?.Wait(1000);
            }
            catch (AggregateException) { }

            kamera?.Release();
            kamera?.Dispose();
            kamera = null;
            okumaGorevi = null;
        }

        public void Dispose()
        {
            Durdur();
        }
    }
}
