# \# YMH219-Translator

# 

# Çok dilli sözlük ve çeviri uygulaması. Kullanıcının girdiği metni, seçilen kaynak dilden hedef dile çevirir. Çeviri, bir web servisine (API) asenkron istek göndererek yapılır.

# 

# \## Kullanılan Teknolojiler

# \- C# / .NET, Windows Forms

# \- HttpClient (web API çağrısı)

# \- async / await (asenkron programlama)

# \- System.Text.Json (JSON çözümleme)

# \- MyMemory Translation API (anahtarsız, ücretsiz)

# 

# NuGet paketi kullanılmamıştır. Tüm kütüphaneler .NET ile birlikte gelir.

# 

# \## Kurulum ve Çalıştırma

# 1\. Depoyu klonlayın:

# &#x20;  `git clone https://github.com/amr-mohammed-dev/YMH219-Translator.git`

# 2\. `YMH219-Translator/YMH219-Translator.slnx` dosyasını Visual Studio ile açın.

# 3\. İnternet bağlantınızın olduğundan emin olun.

# 4\. `F5` tuşu ile uygulamayı çalıştırın.

# 

# API anahtarı gerekmez.

# 

# \## Temel Özellikler

# \- Kaynak ve hedef dil seçimi (hazır dil listesi)

# \- Asenkron çeviri: istek sürerken arayüz donmaz

# \- Kaynak ve hedef dili tek tuşla değiştirme

# \- Boş metin, aynı dil seçimi, internet yok ve zaman aşımı hatalarında anlaşılır mesaj

# \- Çeviri geçmişini listeleme ve dosyaya (JSON) kaydetme

# \- Çeviri işlemi ayrı `CeviriServisi` sınıfında kapsüllenmiştir

# 

# \## Proje Yapısı

# \- `Dil.cs`: dil adı ve kodunu tutar

# \- `CeviriServisi.cs`: API isteği ve JSON çözümleme

# \- `CeviriKaydi.cs`: tek bir çeviri kaydı

# \- `GecmisServisi.cs`: geçmişi dosyaya kaydetme ve okuma

# \- `Form1.cs`: arayüz ve olay işleyicileri

# 

# \## Ekran Görüntüleri

# 

# Başarılı çeviri:

# 

# !\[Çeviri](screenshots/ceviri.png)

# 

# İnternet bağlantısı yokken hata mesajı:

# 

# !\[Hata](screenshots/hata.png)

# 

# Çeviri geçmişi:

# 

# !\[Geçmiş](screenshots/gecmis.png)

# 

# \## Bilinen Sınırlamalar / Geliştirme Notları

# \- MyMemory API tek istekte en fazla 500 karakter kabul eder.

# \- Ücretsiz kullanımda günlük istek sınırı vardır.

# \- Uygulama çalışmak için internet bağlantısı gerektirir.

# \- Geçmiş dosyası kullanıcının AppData klasöründe `YMH219-Translator/gecmis.json` olarak saklanır.

# \- Gelecekte çevrilen metni sesli okutma eklenebilir.

# 

# \## Öğrenci Bilgileri

# \- Ad Soyad: Amr Mohammed

# \- Öğrenci No: 240541612

