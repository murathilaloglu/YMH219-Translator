namespace YMH219Translator.Models;

/// <summary>
/// Bir dili temsil eder. Kod: API'nin beklediği ISO kodu (ör. "tr"), Ad: kullanıcıya gösterilen isim.
/// </summary>
public sealed record Dil(string Kod, string Ad)
{
    /// <summary>Uygulamadaki hazır dil listesi (ComboBox'larda menü olarak gösterilir).</summary>
    public static IReadOnlyList<Dil> Desteklenenler { get; } = new[]
    {
        new Dil("tr", "Türkçe"),
        new Dil("en", "İngilizce"),
        new Dil("de", "Almanca"),
        new Dil("fr", "Fransızca"),
        new Dil("es", "İspanyolca"),
        new Dil("it", "İtalyanca"),
        new Dil("pt", "Portekizce"),
        new Dil("nl", "Felemenkçe"),
        new Dil("ru", "Rusça"),
        new Dil("ar", "Arapça"),
        new Dil("ja", "Japonca"),
        new Dil("ko", "Korece"),
        new Dil("zh-CN", "Çince (Basitleştirilmiş)"),
    };

    // ComboBox, nesneyi listelerken ToString() çağırır.
    public override string ToString() => $"{Ad} ({Kod})";
}
