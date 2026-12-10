using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace YMH219_Translator
{
    public class DilSecenegi
    {
        public string Ad { get; }
        public string Kod { get; }

        public DilSecenegi(string ad, string kod)
        {
            Ad = ad;
            Kod = kod;
        }
    }

    public class CeviriServisi
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(20)
        };

        public IReadOnlyList<DilSecenegi> DesteklenenDilleriGetir()
        {
            return new List<DilSecenegi>
            {
                new("Türkçe", "tr"),
                new("İngilizce", "en"),
                new("Almanca", "de"),
                new("Fransızca", "fr"),
                new("İspanyolca", "es"),
                new("İtalyanca", "it"),
                new("Portekizce", "pt"),
                new("Rusça", "ru"),
                new("Arapça", "ar"),
                new("Farsça", "fa"),
                new("Japonca", "ja"),
                new("Korece", "ko"),
                new("Çince (Basitleştirilmiş)", "zh-CN"),
                new("Çince (Geleneksel)", "zh-TW"),
                new("Felemenkçe", "nl"),
                new("Lehçe", "pl"),
                new("Ukraynaca", "uk"),
                new("Yunanca", "el"),
                new("Romence", "ro"),
                new("Macarca", "hu"),
                new("Çekçe", "cs"),
                new("Slovakça", "sk"),
                new("Bulgarca", "bg"),
                new("Hırvatça", "hr"),
                new("Sırpça", "sr"),
                new("Boşnakça", "bs"),
                new("Arnavutça", "sq"),
                new("Makedonca", "mk"),
                new("Danca", "da"),
                new("İsveççe", "sv"),
                new("Norveççe", "no"),
                new("Fince", "fi"),
                new("Estonca", "et"),
                new("Letonca", "lv"),
                new("Litvanca", "lt"),
                new("İrlandaca", "ga"),
                new("Galce", "cy"),
                new("İzlandaca", "is"),
                new("Maltaca", "mt"),
                new("Hintçe", "hi"),
                new("Bengalce", "bn"),
                new("Urduca", "ur"),
                new("Pencapça", "pa"),
                new("Tamilce", "ta"),
                new("Telugu dili", "te"),
                new("Marathi dili", "mr"),
                new("Gujarati dili", "gu"),
                new("Kannada dili", "kn"),
                new("Malayalamca", "ml"),
                new("Nepalce", "ne"),
                new("Sinhala dili", "si"),
                new("Endonezce", "id"),
                new("Malayca", "ms"),
                new("Tayca", "th"),
                new("Vietnamca", "vi"),
                new("Filipince / Tagalogca", "tl"),
                new("Khmer dili", "km"),
                new("Laoca", "lo"),
                new("Birmanca", "my"),
                new("İbranice", "he"),
                new("Amharca", "am"),
                new("Svahili dili", "sw"),
                new("Zuluca", "zu"),
                new("Afrikanca", "af"),
                new("Yorubaca", "yo"),
                new("İgboca", "ig"),
                new("Hausa dili", "ha"),
                new("Somalice", "so"),
                new("Azerbaycanca", "az"),
                new("Gürcüce", "ka"),
                new("Ermenice", "hy"),
                new("Kazakça", "kk"),
                new("Özbekçe", "uz"),
                new("Kırgızca", "ky"),
                new("Türkmençe", "tk"),
                new("Moğolca", "mn"),
                new("Kürtçe (Kurmanci)", "ku"),
                new("Baskça", "eu"),
                new("Katalanca", "ca"),
                new("Galiçyaca", "gl"),
                new("Esperanto", "eo"),
                new("Latince", "la"),
                new("Haiti Kreolü", "ht"),
                new("Javanese / Cava dili", "jw"),
                new("Sundanca", "su"),
                new("Cebuano dili", "ceb"),
                new("Hmong dili", "hmn"),
                new("Maorice", "mi"),
                new("Samoaca", "sm"),
                new("Hawaii dili", "haw"),
                new("İskoç Galcesi", "gd"),
                new("Frisyaca", "fy"),
                new("Lüksemburgca", "lb"),
                new("Yidiş", "yi"),
                new("Sindhi dili", "sd"),
                new("Peştuca", "ps"),
                new("Korsikaca", "co"),
                new("Nyanja (Chichewa)", "ny"),
                new("Şona dili", "sn"),
                new("Xhosa dili", "xh"),
                new("Sesotho dili", "st")
            };
        }

        public async Task<string> CevirAsync(string metin, string kaynakDil, string hedefDil)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new ArgumentException("Lütfen çevrilecek bir metin girin.");

            if (string.IsNullOrWhiteSpace(kaynakDil) || string.IsNullOrWhiteSpace(hedefDil))
                throw new ArgumentException("Lütfen kaynak ve hedef dili seçin.");

            if (kaynakDil == hedefDil)
                return metin;

            string encodedMetin = Uri.EscapeDataString(metin.Trim());
            string url = $"https://api.mymemory.translated.net/get?q={encodedMetin}&langpair={kaynakDil}|{hedefDil}";

            try
            {
                using HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();
                CeviriYaniti? veri = JsonSerializer.Deserialize<CeviriYaniti>(json);

                string? cevrilen = veri?.ResponseData?.TranslatedText;
                if (string.IsNullOrWhiteSpace(cevrilen))
                    throw new InvalidOperationException("Servisten geçerli bir çeviri metni alınamadı.");

                return cevrilen;
            }
            catch (HttpRequestException)
            {
                throw new Exception("İnternet bağlantısı veya çeviri servisine erişim hatası oluştu.");
            }
            catch (TaskCanceledException)
            {
                throw new Exception("Çeviri isteği zaman aşımına uğradı. Lütfen tekrar deneyin.");
            }
            catch (JsonException)
            {
                throw new Exception("Servisten dönen yanıt işlenemedi.");
            }
        }
    }
}