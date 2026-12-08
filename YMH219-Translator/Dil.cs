namespace YMH219_Translator
{
    public class Dil
    {
        public string Ad { get; }
        public string Kod { get; }

        public Dil(string ad, string kod)
        {
            Ad = ad;
            Kod = kod;
        }

        // ComboBox içinde dilin adı görünsün
        public override string ToString() => Ad;
    }
}