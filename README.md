# YMH219-Translator — Çok Dilli Sözlük ve Çeviri Uygulaması

Kullanıcının girdiği metni bir çeviri web servisine (API) göndererek seçilen dile çeviren
**C# / .NET 8 Windows Forms** uygulaması. Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi
kapsamında geliştirilmiştir.

Uygulama, `HttpClient` ile **MyMemory Translation API**'ye **asenkron** (`async/await`) istek atar,
istek sürerken arayüz donmaz; servisten dönen **JSON** cevabı `System.Text.Json` ile çözümlenir.

**Öğrenci:** Mustafa Murat Hilaloğlu — **Öğrenci No:** 240541025

---

## Ekran Görüntüleri

| Çeviri ekranı | Çevrimdışı / hata durumu |
|---|---|
| ![Ana ekran](screenshots/ana-ekran.png) | ![Hata mesajı](screenshots/hata-mesaji.png) |

---

## Kullanılan Teknolojiler

| Teknoloji | Kullanım amacı |
|---|---|
| C# 12 / .NET 8 (`net8.0-windows`) | Uygulama dili ve çalışma ortamı |
| Windows Forms | Masaüstü arayüz (TextBox, ComboBox, Button, ListBox, StatusStrip) |
| `System.Net.Http.HttpClient` | Web API çağrısı |
| `async` / `await`, `CancellationToken` | Arayüzü bloklamadan istek atma ve iptal |
| `System.Text.Json` | JSON cevabını çözümleme, geçmişi JSON olarak kaydetme |
| **NuGet:** `System.Speech` 8.0.0 | Çevrilen metni sesli okutma |

### Kullanılan API
**MyMemory Translation API** — ücretsiz ve **API anahtarı gerektirmez**.
Bu yüzden repoda gizli anahtar bulunmaz. (Anahtarlı bir servise geçilirse anahtar
`appsettings.local.json` dosyasında tutulmalıdır; bu dosya `.gitignore` ile repodan hariç tutulmuştur.)

```
GET https://api.mymemory.translated.net/get?q=Hello&langpair=en|tr
→ { "responseData": { "translatedText": "Merhaba", "match": 1 }, "responseStatus": 200, ... }
```

---

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, Visual Studio 2022+ (".NET masaüstü geliştirme" iş yükü) veya .NET 8 ya da daha yeni bir SDK, internet bağlantısı. (`RollForward=LatestMajor` sayesinde .NET 8 kurulu değilse yeni sürümlerle de çalışır.)

**Visual Studio ile:**
1. Depoyu klonlayın: `git clone https://github.com/murathilaloglu/YMH219-Translator.git`
2. `YMH219-Translator.sln` dosyasını Visual Studio ile açın.
3. NuGet paketleri otomatik geri yüklenir (gerekirse: *Çözüm → NuGet Paketlerini Geri Yükle*).
4. **F5** ile çalıştırın.

**Komut satırı ile:**
```bash
git clone https://github.com/murathilaloglu/YMH219-Translator.git
cd YMH219-Translator
dotnet run --project YMH219Translator
```

---

## Temel Özellikler

- 13 dil arasında **hazır dil menüsü** (ComboBox) ile kaynak/hedef seçimi
- **⇄** butonu ile dilleri (ve metinleri) yer değiştirme
- **Asenkron çeviri:** istek sürerken arayüz donmaz, durum çubuğunda ilerleme göstergesi çıkar
- İstek sürerken **Çevir** butonu **İptal** butonuna dönüşür
- **Ctrl+Enter** kısayolu ile çeviri
- Anlık **bayt sayacı** (servis sınırı 500 bayt; aşılınca kırmızı olur)
- Servisin verdiği **eşleşme oranının** gösterilmesi
- **Kopyala** ve **Sesli Oku** (Windows konuşma motoru) butonları
- **Çeviri geçmişi:** listeleme, çift tıklayarak geri yükleme, temizleme
- **Geçmişi dosyaya kaydetme** (`.txt` veya `.json`)
- **Hata yönetimi:** internet yokken, zaman aşımında, servis hatasında, kota dolduğunda ve
  geçersiz JSON geldiğinde anlaşılır mesaj gösterilir; uygulama kapanmaz

---

## Proje Yapısı ve Nesne Tabanlı Tasarım

```
YMH219-Translator/
├── YMH219-Translator.sln
├── YMH219Translator/
│   ├── Program.cs                 # Giriş noktası + global hata yakalayıcı
│   ├── AnaForm.cs                 # Sadece arayüz mantığı
│   ├── AnaForm.Designer.cs        # Form kontrolleri
│   ├── Models/
│   │   ├── Dil.cs                 # record: dil kodu + adı, hazır dil listesi
│   │   └── CeviriSonucu.cs        # record: tek bir çevirinin sonucu
│   └── Services/
│       ├── CeviriServisi.cs       # HttpClient + URL + JSON çözümleme (kapsüllenmiş)
│       ├── CeviriHatasi.cs        # Özel exception sınıfı
│       ├── GecmisYoneticisi.cs    # Geçmiş listesi + dosyaya kaydetme + Degisti olayı
│       └── SesliOkuyucu.cs        # System.Speech ile seslendirme
└── screenshots/
```

- **Kapsülleme:** Form; URL, HTTP veya JSON bilmez. Yalnızca `CeviriServisi.CevirAsync(...)` çağırır.
  Geçmiş listesi dışarıya `IReadOnlyList` olarak açılır, değişiklik sadece `Ekle`/`Temizle` ile yapılır.
- **Özel exception:** Ağ/servis/JSON hataları `CeviriHatasi` türüne dönüştürülür; form tek bir türü yakalar.
- **Olay (event):** `GecmisYoneticisi.Degisti` olayı ile arayüz geçmiş listesini otomatik yeniler.
- **IDisposable:** `HttpClient` ve `SpeechSynthesizer` form kapanırken serbest bırakılır.
- **Record & ToString override:** `Dil` ve `CeviriSonucu` nesneleri doğrudan ComboBox/ListBox'a eklenir.

---

## Bilinen Sınırlamalar / Geliştirme Notları

- Uygulama **internet bağlantısı gerektirir**; çevrimdışıyken anlaşılır hata mesajı gösterir.
- MyMemory tek istekte **en fazla 500 bayt** metin kabul eder (Türkçe karakterler 2 bayt sayılır).
- Ücretsiz kullanımda **günlük karakter kotası** vardır; dolduğunda kullanıcı bilgilendirilir.
- Çeviri kalitesi servis tarafına bağlıdır; uzun/serbest cümlelerde makine çevirisi hataları olabilir.
- Sesli okuma, sistemde hedef dile ait ses paketi yoksa varsayılan Windows sesiyle yapılır.
- Geçmiş yalnızca oturum boyunca bellekte tutulur; kalıcı olması için dosyaya kaydedilmelidir.
- **Geliştirme fikirleri:** otomatik dil algılama, geçmişi açılışta yükleme, anahtarlı ikinci bir
  servis (ör. DeepL) için ortak `ICeviriServisi` arayüzü.

---

**Hazırlayan:** Mustafa Murat Hilaloğlu — 240541025
Fırat Üniversitesi · Nesne Tabanlı Programlama (YMH 219)
