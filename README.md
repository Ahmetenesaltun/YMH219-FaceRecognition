# YMH219-FaceRecognition — OpenCV ile Yüz Algılama ve Tanıma

**OpenCvSharp4** kullanan bir Windows Forms uygulaması. Kameradan veya dosyadan alınan görüntüde yüzler
**Haar Cascade** ile algılanır ve dikdörtgenle işaretlenir. Kullanıcının oluşturduğu küçük, yerel ve
gönüllü örnek kümesiyle **LBPH** yüz tanıyıcı eğitilir; tahmin edilen etiket ve güven skoru gösterilir.

> Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.

## Kapsam ve güvenlik sınırı

- Uygulama **yalnızca ders kapsamında, yerel ve gönüllü örneklerle** kullanılmak içindir.
- Yüz örnekleri yalnızca bu bilgisayarda (`%LocalAppData%\YMH219-FaceRecognition\Veri`) saklanır; **hiçbir yere gönderilmez** ve depoya yüklenmez (`.gitignore`).
- Kamuya açık alanlarda izinsiz kimlik takibi, gizli görüntü toplama veya uzaktan izleme amacıyla kullanılmamalıdır.

## Kullanılan teknolojiler / NuGet paketleri

| Paket | Kullanım |
|---|---|
| **OpenCvSharp4.Windows** 4.10.0.20241108 | OpenCV C# sarmalayıcısı + Windows yerel kütüphaneleri (`face` modülü dahil) |
| **OpenCvSharp4.Extensions** 4.10.0.20241108 | `Mat` → `Bitmap` dönüşümü (PictureBox'ta göstermek için) |
| `haarcascade_frontalface_default.xml` | OpenCV'nin önceden eğitilmiş yüz algılama modeli (`Modeller/` klasöründe, derleme çıktısına kopyalanır) |

C# / .NET 10 (`net10.0-windows`), Windows Forms.

## Kurulum ve çalıştırma

1. `git clone https://github.com/Ahmetenesaltun/YMH219-FaceRecognition.git`
2. `FaceRecognition.sln` dosyasını Visual Studio 2022 (17.12+) / 2026 ile açın (.NET 10 SDK). NuGet paketleri otomatik yüklenir.
3. **F5** ile çalıştırın (64-bit Windows).

### Kullanım adımları

1. **Kamerayı Başlat** (veya **Görüntü Seç** ile bir resim açın): yüzler yeşil/turuncu dikdörtgenle işaretlenir.
2. **Etiket** kutusuna kişinin adını yazın, **Hızlı 10 Örnek** (veya **Örnek Ekle**) ile örnek toplayın.
3. İkinci kişi (veya aynı kişinin farklı görünümü) için 2. adımı başka bir etiketle tekrarlayın (**en az iki etiket**).
4. **Modeli Eğit**: artık her yüzün üstünde tahmin edilen etiket ve güven yüzdesi görünür.

## Temel özellikler

- Kamera görüntüsü veya seçilen resmin `PictureBox`'ta gösterilmesi
- Algılanan her yüzün **dikdörtgen** ile işaretlenmesi (**aynı karede birden fazla yüz** desteklenir)
- En az iki etiketle **LBPH** tabanlı tanıma; tahmin edilen **etiket** ve **güven skoru** (LBPH uzaklığı ve yüzde) arayüzde gösterilir. Eşiğin üstündeki tahminler "Bilinmiyor" olarak işaretlenir (eşik ayarlanabilir)
- **Kamera Başlat / Durdur** ve **Görüntü Seç** işlevleri
- Kamera açılamazsa, model dosyası bulunamazsa/bozuksa, görüntü okunamazsa veya eğitim için yeterli etiket yoksa **kullanıcıya hata mesajı** verilir
- **İsteğe bağlı geliştirmeler:**
  - Algılanan yüzleri ayrı klasöre kaydetme (saniyede en fazla bir kayıt)
  - Birden fazla yüzü aynı karede işaretleme
  - Kamera çalışırken saniyedeki kare sayısının (**FPS**) gösterilmesi
  - Basit eğitim/veri ekleme ekranı (etiket ekleme, hızlı örnek toplama, etiket silme, açılışta otomatik eğitim)

### Sınıf tasarımı

| Sınıf | Görevi |
|---|---|
| `Servisler/YuzTanimaServisi` | Haar Cascade ile yüz bulma, yüzü 100x100 griye hazırlama, LBPH eğitimi ve tahmini, sonuçları çizme |
| `Servisler/KameraYoneticisi` | `VideoCapture` ile arka planda kare okuma, `KareAlindi` olayı |
| `Servisler/OrnekDeposu` | Etiket klasörlerinde yüz örneklerini saklama/okuma |
| `Servisler/YuzSonucu` | Bir yüzün konumu, etiketi, uzaklığı ve güven yüzdesi |
| `AnaForm` | Arayüz; arka plandan gelen kareleri `BeginInvoke` ile güvenli biçimde gösterir |

## Ekran görüntüleri

| Yüz algılama ve tanıma | Eğitim verisi |
|---|---|
| ![Tanıma](docs/screenshots/1-tanima.png) | ![Eğitim](docs/screenshots/2-egitim.png) |

> **Ekran görüntülerindeki yüzler gerçek kişilere ait değildir.** Gizlilik ve föydeki "izinsiz kimlik takibi yapılmaz" kuralı gereği,
> <https://thispersondoesnotexist.com> sitesinden alınan, yapay zekâ (StyleGAN) ile üretilmiş iki yüz kullanılmıştır.
> Her biri **Görüntü Seç** ile açılıp **Hızlı 10 Örnek** ile "Kisi A" ve "Kisi B" etiketleriyle kaydedilmiş, ardından model eğitilmiştir.
> Test aynı görüntülerle yapıldığı için güven %100 çıkmaktadır; kamerayla farklı açı ve ışıkta alınan örneklerde değer daha düşük olur.

## Bilinen sınırlamalar / geliştirme notları

- LBPH basit ve hızlı bir yöntemdir; ışık değişimine ve yüz açısına duyarlıdır. Her etiket için farklı açılardan 10-20 örnek önerilir.
- Haar Cascade yalnızca öne bakan yüzleri iyi algılar.
- Güven yüzdesi LBPH uzaklığından türetilmiş yaklaşık bir değerdir, olasılık değildir.

## Öğrenci

**Ahmet Enes Altun** — Öğrenci No: **250542020**
