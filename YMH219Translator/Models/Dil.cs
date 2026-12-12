namespace YMH219Translator.Models;

/// <summary>
/// Çeviride kullanılabilen bir dili temsil eder (ör. "tr" - Türkçe).
/// </summary>
public sealed class Dil
{
    /// <summary>API'ye gönderilen ISO dil kodu.</summary>
    public string Kod { get; }

    /// <summary>Kullanıcıya gösterilen dil adı.</summary>
    public string Ad { get; }

    public Dil(string kod, string ad)
    {
        if (string.IsNullOrWhiteSpace(kod))
            throw new ArgumentException("Dil kodu boş olamaz.", nameof(kod));

        Kod = kod;
        Ad = ad;
    }

    /// <summary>ComboBox ve geçmiş listesinde görünen metin.</summary>
    public override string ToString() => $"{Ad} ({Kod})";

    /// <summary>Uygulamadaki hazır dil listesi.</summary>
    public static IReadOnlyList<Dil> HazirListe { get; } = new List<Dil>
    {
        new("tr", "Türkçe"),
        new("en", "İngilizce"),
        new("de", "Almanca"),
        new("fr", "Fransızca"),
        new("es", "İspanyolca"),
        new("it", "İtalyanca"),
        new("pt", "Portekizce"),
        new("nl", "Felemenkçe"),
        new("ru", "Rusça"),
        new("ar", "Arapça"),
        new("ja", "Japonca"),
        new("zh-CN", "Çince"),
    };
}
