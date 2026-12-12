using YMH219Translator.Models;

namespace YMH219Translator.Services;

/// <summary>
/// Çeviri servisinin sözleşmesi. Form bu arayüze bağımlıdır; böylece
/// farklı bir API'ye geçmek için yalnızca yeni bir sınıf yazmak yeterlidir.
/// </summary>
public interface ICeviriServisi
{
    /// <summary>Tek seferde gönderilebilecek en fazla karakter sayısı.</summary>
    int AzamiKarakter { get; }

    /// <summary>Metni kaynak dilden hedef dile asenkron olarak çevirir.</summary>
    /// <exception cref="ArgumentException">Girdi geçersizse.</exception>
    /// <exception cref="CeviriHatasi">Ağ, servis veya cevap hatası olursa.</exception>
    Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef,
        CancellationToken iptal = default);
}
