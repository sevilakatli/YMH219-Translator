# YMH219-Translator — Çok Dilli Sözlük ve Çeviri Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi kapsamında geliştirilen, dış çeviri web servisine asenkron istek atarak metin çevirisi yapan C# .NET Windows Forms uygulamasıdır.

## Kullanılan Teknolojiler ve Paketler
* **Dil ve Çerçeve:** C#, .NET (Windows Forms)
* **Geliştirme Ortamı:** Visual Studio
* **HTTP ve JSON İşlemleri:** `System.Net.Http.HttpClient`, `async/await`, `System.Text.Json`
* **Çeviri Servisi:** MyMemory Translation API (ücretsiz/anahtarsız endpoint)
* **NuGet Paketleri:** Harici NuGet paketi kullanılmamıştır (.NET standart kütüphaneleri kullanılmıştır).

## Proje Dosya Yapısı
* `YMH219-Translator.csproj` — .NET Windows Forms proje dosyası
* `Program.cs` — Uygulama giriş noktası
* `Form1.cs` ve `Form1.Designer.cs` — Arayüz ve olay yönetimi
* `Form1.resx` — Form kaynak dosyası
* `CeviriServisi.cs` — Asenkron API istekleri ve yanıt çözümleme servisi
* `CeviriYaniti.cs` — API JSON yanıt modeli
* `ekranç1.png`, `ekranç2.png`, `ekranç3.png` — Uygulama ekran görüntüleri

## Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarınıza indirin veya klonlayın:
   ```bash
   git clone [https://github.com/sevilakatli/YMH219-Translator.git](https://github.com/sevilakatli/YMH219-Translator.git)
