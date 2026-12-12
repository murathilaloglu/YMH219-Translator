namespace YMH219Translator.Services;

/// <summary>
/// Çeviri sırasında oluşan ağ/servis/cevap hatalarını tek bir türde toplar.
/// Böylece form, HttpRequestException, JsonException gibi teknik ayrıntıları bilmek zorunda kalmaz;
/// sadece "CeviriHatasi" yakalayıp Message'ı kullanıcıya gösterir.
/// </summary>
public class CeviriHatasi : Exception
{
    public CeviriHatasi(string mesaj) : base(mesaj) { }
    public CeviriHatasi(string mesaj, Exception icHata) : base(mesaj, icHata) { }
}
