using System.Text.Json;

namespace YMH219_Translator
{
    public class GecmisServisi
    {
        private readonly string _dosyaYolu;
        private readonly List<CeviriKaydi> _kayitlar = new List<CeviriKaydi>();

        public IReadOnlyList<CeviriKaydi> Kayitlar => _kayitlar;

        public GecmisServisi()
        {
            string klasor = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "YMH219-Translator");

            Directory.CreateDirectory(klasor);
            _dosyaYolu = Path.Combine(klasor, "gecmis.json");

            Yukle();
        }

        public void Ekle(CeviriKaydi kayit)
        {
            // En yeni kayıt en üstte görünsün
            _kayitlar.Insert(0, kayit);
            Kaydet();
        }

        public void Temizle()
        {
            _kayitlar.Clear();
            Kaydet();
        }

        private void Yukle()
        {
            try
            {
                if (!File.Exists(_dosyaYolu))
                    return;

                string json = File.ReadAllText(_dosyaYolu);
                List<CeviriKaydi>? liste = JsonSerializer.Deserialize<List<CeviriKaydi>>(json);

                if (liste != null)
                    _kayitlar.AddRange(liste);
            }
            catch (JsonException)
            {
                // Bozuk dosya varsa boş geçmişle devam et
            }
            catch (IOException)
            {
                // Dosya okunamazsa uygulama çalışmaya devam eder
            }
        }

        private void Kaydet()
        {
            try
            {
                string json = JsonSerializer.Serialize(
                    _kayitlar,
                    new JsonSerializerOptions { WriteIndented = true });

                File.WriteAllText(_dosyaYolu, json);
            }
            catch (IOException)
            {
                // Yazma hatası uygulamayı kapatmamalı
            }
        }
    }
}