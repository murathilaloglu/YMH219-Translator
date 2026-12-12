using System.Speech.Synthesis;

namespace YMH219Translator.Services;

/// <summary>
/// Windows'un yerleşik konuşma motoruyla (SAPI) metni sesli okur (isteğe bağlı geliştirme).
/// Hedef dile ait bir ses yüklüyse onu seçer, yoksa varsayılan sesle okur.
/// </summary>
public sealed class SesliOkuyucu : IDisposable
{
    private readonly SpeechSynthesizer _sentezleyici = new();

    /// <summary>Metni arka planda okumaya başlar (SpeakAsync arayüzü dondurmaz).</summary>
    /// <returns>Hedef dile uygun ses bulunduysa true.</returns>
    public bool Oku(string metin, string dilKodu)
    {
        _sentezleyici.SpeakAsyncCancelAll(); // Önceki okuma sürüyorsa durdur.

        string anaKod = dilKodu.Split('-')[0]; // "zh-CN" -> "zh"
        InstalledVoice? ses = _sentezleyici.GetInstalledVoices()
            .FirstOrDefault(v => v.Enabled &&
                v.VoiceInfo.Culture.TwoLetterISOLanguageName.Equals(anaKod, StringComparison.OrdinalIgnoreCase));

        if (ses != null)
            _sentezleyici.SelectVoice(ses.VoiceInfo.Name);

        _sentezleyici.SpeakAsync(metin);
        return ses != null;
    }

    public void Durdur() => _sentezleyici.SpeakAsyncCancelAll();

    public void Dispose() => _sentezleyici.Dispose();
}
