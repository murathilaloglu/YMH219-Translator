namespace YMH219Translator.Models;

/// <summary>
/// Tek bir çeviri işleminin sonucu. Hem arayüzde gösterilir hem de geçmişe kaydedilir.
/// </summary>
/// <param name="Eslesme">Servisin verdiği eşleşme/kalite oranı (0–1). Servis vermezse null.</param>
public sealed record CeviriSonucu(
    string KaynakMetin,
    string CevrilmisMetin,
    Dil KaynakDil,
    Dil HedefDil,
    double? Eslesme,
    DateTime Tarih)
{
    // Geçmiş listesinde (ListBox) görünecek kısa satır.
    public override string ToString()
    {
        string kisa = KaynakMetin.Length > 30 ? KaynakMetin[..30] + "…" : KaynakMetin;
        return $"[{Tarih:HH:mm}] {KaynakDil.Kod}→{HedefDil.Kod}: {kisa.Replace(Environment.NewLine, " ")}";
    }
}
