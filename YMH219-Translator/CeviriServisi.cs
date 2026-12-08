using System.Net.Http;
using System.Text.Json;

namespace YMH219_Translator
{
    public class CeviriServisi
    {
        private const int MaksimumKarakter = 500;

        // HttpClient tek sefer oluşturulup tekrar kullanılır
        private static readonly HttpClient _istemci = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        public async Task<string> CevirAsync(string metin, string kaynakKod, string hedefKod)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new ArgumentException("Çevrilecek metin boş olamaz.");

            if (metin.Length > MaksimumKarakter)
                throw new ArgumentException($"Metin en fazla {MaksimumKarakter} karakter olabilir.");

            if (kaynakKod == hedefKod)
                throw new ArgumentException("Kaynak ve hedef dil aynı olamaz.");

            string adres = "https://api.mymemory.translated.net/get" +
                           $"?q={Uri.EscapeDataString(metin)}" +
                           $"&langpair={kaynakKod}|{hedefKod}";

            HttpResponseMessage cevap = await _istemci.GetAsync(adres);
            cevap.EnsureSuccessStatusCode();

            string json = await cevap.Content.ReadAsStringAsync();

            // JSON cevabını çözümle
            using JsonDocument belge = JsonDocument.Parse(json);
            string ceviri = belge.RootElement
                                 .GetProperty("responseData")
                                 .GetProperty("translatedText")
                                 .GetString() ?? "";

            return ceviri;
        }
    }
}