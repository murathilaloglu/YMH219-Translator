using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using YMH219Translator.Models;

namespace YMH219Translator.Services;

/// <summary>
/// Çeviri geçmişini bellekte tutar ve dosyaya kaydeder (isteğe bağlı geliştirmeler).
/// Liste dışarıya yalnızca okunur verilir; ekleme/silme bu sınıfın metotlarıyla yapılır (kapsülleme).
/// </summary>
public sealed class GecmisYoneticisi
{
    private readonly List<CeviriSonucu> _kayitlar = new();

    /// <summary>Geçmiş değiştiğinde tetiklenir; form bu olayla listeyi yeniler.</summary>
    public event EventHandler? Degisti;

    /// <summary>En yeni kayıt en üstte.</summary>
    public IReadOnlyList<CeviriSonucu> Kayitlar => _kayitlar;

    public int Adet => _kayitlar.Count;

    public void Ekle(CeviriSonucu sonuc)
    {
        _kayitlar.Insert(0, sonuc);
        Degisti?.Invoke(this, EventArgs.Empty);
    }

    public void Temizle()
    {
        _kayitlar.Clear();
        Degisti?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Geçmişi dosyaya kaydeder. Uzantı .json ise JSON, değilse okunabilir metin olarak yazar.
    /// </summary>
    public async Task DosyayaKaydetAsync(string yol)
    {
        string icerik = Path.GetExtension(yol).Equals(".json", StringComparison.OrdinalIgnoreCase)
            ? JsonOlustur()
            : MetinOlustur();

        await File.WriteAllTextAsync(yol, icerik, Encoding.UTF8);
    }

    private string JsonOlustur()
    {
        var secenekler = new JsonSerializerOptions
        {
            WriteIndented = true,
            // Türkçe karakterler ç gibi kaçışlarla değil, olduğu gibi yazılsın.
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
        return JsonSerializer.Serialize(_kayitlar, secenekler);
    }

    private string MetinOlustur()
    {
        var sb = new StringBuilder();
        sb.AppendLine("YMH219 Translator - Çeviri Geçmişi");
        sb.AppendLine(new string('=', 40));
        foreach (CeviriSonucu k in _kayitlar)
        {
            sb.AppendLine($"{k.Tarih:dd.MM.yyyy HH:mm:ss}  {k.KaynakDil.Ad} → {k.HedefDil.Ad}");
            sb.AppendLine($"  Kaynak : {k.KaynakMetin}");
            sb.AppendLine($"  Çeviri : {k.CevrilmisMetin}");
            sb.AppendLine();
        }
        return sb.ToString();
    }
}
