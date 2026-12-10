namespace YMH219_Translator
{
    public class CeviriKaydi
    {
        public DateTime Tarih { get; set; }
        public string KaynakKod { get; set; } = "";
        public string HedefKod { get; set; } = "";
        public string Metin { get; set; } = "";
        public string Ceviri { get; set; } = "";

        // ListBox içinde kaydın nasıl görüneceği
        public override string ToString()
        {
            return $"[{Tarih:dd.MM HH:mm}] {KaynakKod} > {HedefKod}: {Metin} = {Ceviri}";
        }
    }
}