# YMH219-Translator

Bir çeviri web servisine (API) bağlanarak girilen metni seçilen dile çeviren Windows Forms uygulaması. Nesne Tabanlı Programlama (YMH 219) dersi uygulama ödevidir.

**Öğrenci:** EfeKaan Durmaz - 250541106

## Kullanılan Teknolojiler
- C#
- .NET (Windows Forms)
- `HttpClient` ile web API çağrısı
- `async` / `await` (asenkron programlama)
- `System.Text.Json` (JSON cevabını çözümleme)
- Harici NuGet paketi yok

## Kullanılan API
**MyMemory Translation API** (`api.mymemory.translated.net`) kullanılmıştır. Anahtar gerektirmeyen, ücretsiz bir servistir. Bu nedenle depoda herhangi bir API anahtarı veya gizli bilgi bulunmaz.

## Kurulum ve Çalıştırma
1. Depoyu klonlayın: `git clone https://github.com/Efekaandurmaz/YMH219-Translator.git`
2. `.slnx` dosyasını Visual Studio ile açın.
3. **F5** ile çalıştırın.

Not: Uygulama internet bağlantısı gerektirir.

## Temel Özellikler
- Kaynak ve hedef dil seçimi (hazır dil listesi, 11 dil)
- Metni API'ye asenkron gönderme; çeviri sürerken arayüz donmaz, durum göstergesi güncellenir
- Dönen JSON cevabının çözümlenip çevirinin gösterilmesi
- Dilleri değiştirme (kaynak ve hedefi yer değiştirir, çeviri kaynağa taşınır)
- Çeviri geçmişinin saat bilgisiyle listelenmesi
- Hata yönetimi: internet yok, servis zaman aşımı, servis hatası, bozuk cevap, boş veya çok uzun metin, günlük kota dolması durumlarında anlaşılır mesaj gösterilir ve uygulama kapanmaz

## Sınıf Yapısı
- `CeviriServisi`: API isteği, JSON çözümleme ve hata yönetimi (arayüzden bağımsız)
- `Language`: Dil adı ve servis kodu
- `TranslationException`: Kullanıcıya gösterilebilecek çeviri hatası
- `TranslatorForm`: Arayüz ve olay yönetimi

## Ekran Görüntüleri
Başarılı çeviri:

![Çeviri](screenshots/ceviri.png)

İnternet bağlantısı yokken hata mesajı:

![İnternet yok](screenshots/internet-yok.png)

## Bilinen Sınırlamalar
- Ücretsiz servisin günlük kotası ve tek istekte yaklaşık 500 bayt metin sınırı vardır; uzun metinler çevrilmez.
- Çeviri kalitesi servise bağlıdır, kısa ve basit cümlelerde daha iyidir.
- Çeviri geçmişi dosyaya kaydedilmez, uygulama kapanınca silinir.
- Dil algılama yoktur, kaynak dil elle seçilir.
- Yalnızca Windows'ta çalışır.
