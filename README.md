# YMH219-Translator — Çok Dilli Sözlük ve Çeviri Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi kapsamında geliştirilen, dış çeviri web servisine asenkron istek atarak metin çevirisi yapan C# .NET Windows Forms uygulamasıdır.

## Öğrenci Bilgileri
* **Ad Soyad:** Nesibe Sevil AKATLI
* **Öğrenci Numarası:** 260541115
* **Ders:** YMH 219 - Nesne Tabanlı Programlama

## Kullanılan Teknolojiler ve Paketler
* **Dil ve Çerçeve:** C#, .NET (Windows Forms)
* **Geliştirme Ortamı:** Visual Studio
* **HTTP ve JSON İşlemleri:** `System.Net.Http.HttpClient`, `async/await`, `System.Text.Json`
* **Çeviri Servisi:** MyMemory Translation API (ücretsiz/anahtarsız endpoint)
* **NuGet Paketleri:** Harici NuGet paketi kullanılmamıştır (.NET standart kütüphaneleri kullanılmıştır).

## Proje Dosya Yapısı
* `YMH219-Translator.csproj` – .NET Windows Forms proje dosyası
* `Program.cs` – Uygulama giriş noktası
* `Form1.cs` ve `Form1.Designer.cs` – Arayüz ve olay yönetimi
* `Form1.resx` – Form kaynak dosyası
* `CeviriServisi.cs` – Asenkron API istekleri ve yanıt çözümleme servisi
* `CeviriYaniti.cs` – API JSON yanıt modeli
* `ekrantr1.png`, `ekrantr2.png`, `ekrantr3.png` – Uygulama ekran görüntüleri

## Uygulamanın Temel Özellikleri
* Kaynak ve hedef dil seçimi ile metin girişi üzerinden çok dilli çeviri yapabilme.
* `HttpClient` ve `async/await` kullanarak ağ isteği sırasında arayüzün donmadan çalışması.
* Çeviri isteği ve JSON yanıt çözümleme (`System.Text.Json`) işlemlerinin `CeviriServisi` sınıfında kapsüllenmesi.
* İnternet bağlantısı kopukluğu, boş girdi veya servis hatalarında uygulamanın kapanmadan kullanıcıya anlaşılır geri bildirim vermesi.

## Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarınıza indirin veya klonlayın:
   ```bash
   git clone https://github.com/sevilakatli/YMH219-Translator.git
2. YMH219-Translator.csproj dosyasını Visual Studio ile açın.
3. Gerekli bağımlılıkların/derleme dosyalarının hazırlanmasını bekleyin (bin/, obj/, .vs/ klasörleri .gitignore ile repoya dahil edilmemiştir).
4. Uygulamayı Visual Studio üzerinden Start / Başlat (F5) ile çalıştırın.

## Ekran Görüntüleri

### Ekran Görüntüsü 1
![Ekran Görüntüsü 1](ekrantr1.png)

### Ekran Görüntüsü 2
![Ekran Görüntüsü 2](ekrantr2.png)

### Ekran Görüntüsü 3
![Ekran Görüntüsü 3](ekrantr3.png)

## Bilinen Sınırlamalar ve Geliştirme Notları
* Uygulamanın çalışması için aktif internet bağlantısı gereklidir.
* MyMemory çeviri servisinin ücretsiz kullanım sınırlarına (günlük/istek başı limit veya sunucu yoğunluğu) bağlı olarak gecikmeler veya sınır uyarıları görülebilir.
* İleride çeviri geçmişini listeleme/dosyaya kaydetme veya çevrilen metni sesli okutma gibi geliştirmeler eklenebilir.
