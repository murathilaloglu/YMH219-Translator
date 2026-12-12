using System.Net;
using System.Text;
using System.Text.Json;
using YMH219Translator.Models;

namespace YMH219Translator.Services;

/// <summary>
/// MyMemory çeviri API'sine (ücretsiz, anahtarsız) bağlanan servis sınıfı.
/// Formun HTTP, URL veya JSON ile ilgili hiçbir şey bilmemesi için tüm bu iş burada kapsüllenir.
/// Örnek istek: https://api.mymemory.translated.net/get?q=Hello&amp;langpair=en|tr
/// </summary>
public sealed class CeviriServisi : IDisposable
{
    private const string TemelAdres = "https://api.mymemory.translated.net/get";

    /// <summary>MyMemory tek istekte en fazla 500 bayt metin kabul eder.</summary>
    public const int MaksimumBayt = 500;

    private readonly HttpClient _http;

    public CeviriServisi()
    {
        // HttpClient bir kez oluşturulup tekrar kullanılır (her istekte yeni nesne açmak soket tüketir).
        _http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("YMH219-Translator/1.0");
    }

    /// <summary>
    /// Metni asenkron olarak çevirir. await edildiği sürece arayüz donmaz.
    /// </summary>
    /// <exception cref="ArgumentException">Girdi geçersizse (boş, çok uzun, aynı dil).</exception>
    /// <exception cref="CeviriHatasi">Ağ, servis veya cevap hatasında.</exception>
    /// <exception cref="OperationCanceledException">Kullanıcı iptal ederse.</exception>
    public async Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef,
        CancellationToken iptal = default)
    {
        // 1) Girdi kontrolü: hatalı isteği sunucuya hiç göndermeyelim.
        if (string.IsNullOrWhiteSpace(metin))
            throw new ArgumentException("Çevrilecek metin boş olamaz.", nameof(metin));
        if (kaynak.Kod == hedef.Kod)
            throw new ArgumentException("Kaynak ve hedef dil aynı olamaz.");
        if (Encoding.UTF8.GetByteCount(metin) > MaksimumBayt)
            throw new ArgumentException(
                $"Metin çok uzun. Servis tek seferde en fazla {MaksimumBayt} bayt kabul ediyor.", nameof(metin));

        // 2) URL oluştur. EscapeDataString: boşluk, &, ? ve Türkçe karakterleri URL'ye uygun hale getirir.
        string url = $"{TemelAdres}?q={Uri.EscapeDataString(metin)}" +
                     $"&langpair={Uri.EscapeDataString($"{kaynak.Kod}|{hedef.Kod}")}";

        // 3) İsteği gönder. Ağ hatalarını anlaşılır mesajlı CeviriHatasi'na çeviriyoruz.
        HttpResponseMessage yanit;
        try
        {
            yanit = await _http.GetAsync(url, iptal);
        }
        catch (HttpRequestException ex)
        {
            throw new CeviriHatasi(
                "Çeviri servisine ulaşılamadı. İnternet bağlantınızı kontrol edip tekrar deneyin.", ex);
        }
        catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            // İptal tokenı tetiklenmediyse bu, HttpClient zaman aşımıdır.
            throw new CeviriHatasi("Servis zamanında yanıt vermedi (zaman aşımı). Daha sonra tekrar deneyin.", ex);
        }

        // 4) HTTP durum kodunu kontrol et, gövdeyi oku ve çözümle.
        using (yanit)
        {
            if (!yanit.IsSuccessStatusCode)
                throw new CeviriHatasi(
                    $"Çeviri servisi hata döndürdü: {(int)yanit.StatusCode} {yanit.ReasonPhrase}");

            string json = await yanit.Content.ReadAsStringAsync(iptal);
            return CevabiCozumle(json, metin, kaynak, hedef);
        }
    }

    /// <summary>
    /// Servisten dönen JSON'u çözümler. Beklenen yapı (kısaltılmış):
    /// { "responseData": { "translatedText": "Merhaba", "match": 1 }, "responseStatus": 200, "responseDetails": "" }
    /// </summary>
    private static CeviriSonucu CevabiCozumle(string json, string metin, Dil kaynak, Dil hedef)
    {
        try
        {
            using JsonDocument belge = JsonDocument.Parse(json);
            JsonElement kok = belge.RootElement;

            // responseStatus bazen sayı (200), bazen metin ("403") olarak gelebiliyor; ikisini de destekle.
            int durum = DurumKodunuOku(kok);
            if (durum != 200)
            {
                string detay = kok.TryGetProperty("responseDetails", out JsonElement d) ? d.ToString() : "";
                throw new CeviriHatasi($"Servis çeviri yapamadı (kod {durum}). {detay}".Trim());
            }

            if (!kok.TryGetProperty("responseData", out JsonElement veri) ||
                !veri.TryGetProperty("translatedText", out JsonElement ceviriAlani))
                throw new CeviriHatasi("Servis cevabında çeviri bulunamadı.");

            // Servis bazen ' gibi karakterleri &#39; şeklinde HTML kodlu gönderir; çözüyoruz.
            string ceviri = WebUtility.HtmlDecode(ceviriAlani.GetString() ?? "").Trim();

            if (ceviri.Length == 0)
                throw new CeviriHatasi("Servisten boş çeviri döndü.");

            // Günlük kota dolunca servis hatayı çeviri metninin içinde uyarı olarak gönderiyor.
            if (ceviri.StartsWith("MYMEMORY WARNING", StringComparison.OrdinalIgnoreCase) ||
                ceviri.Contains("LIMIT EXCEEDED", StringComparison.OrdinalIgnoreCase))
                throw new CeviriHatasi("Ücretsiz çeviri kotası doldu. Lütfen daha sonra tekrar deneyin.");

            double? eslesme = veri.TryGetProperty("match", out JsonElement m) && m.ValueKind == JsonValueKind.Number
                ? m.GetDouble()
                : null;

            return new CeviriSonucu(metin, ceviri, kaynak, hedef, eslesme, DateTime.Now);
        }
        catch (JsonException ex)
        {
            throw new CeviriHatasi("Servisten gelen cevap çözümlenemedi (geçersiz JSON).", ex);
        }
        catch (InvalidOperationException ex)
        {
            // JSON geçerli ama beklediğimiz tipte değilse (ör. translatedText sayı geldiyse).
            throw new CeviriHatasi("Servisten beklenmeyen formatta cevap geldi.", ex);
        }
    }

    private static int DurumKodunuOku(JsonElement kok)
    {
        if (!kok.TryGetProperty("responseStatus", out JsonElement s)) return 200;
        if (s.ValueKind == JsonValueKind.Number && s.TryGetInt32(out int sayi)) return sayi;
        if (s.ValueKind == JsonValueKind.String && int.TryParse(s.GetString(), out int metinSayi)) return metinSayi;
        return -1;
    }

    public void Dispose() => _http.Dispose();
}
