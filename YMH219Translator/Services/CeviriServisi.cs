using System.Net;
using System.Text.Json;
using YMH219Translator.Models;

namespace YMH219Translator.Services;

/// <summary>
/// MyMemory (https://mymemory.translated.net) çeviri API'sini kullanan servis.
/// Ücretsizdir ve API anahtarı gerektirmez.
/// Örnek istek: GET https://api.mymemory.translated.net/get?q=Hello&amp;langpair=en|tr
/// </summary>
public sealed class CeviriServisi : ICeviriServisi, IDisposable
{
    private const string TemelAdres = "https://api.mymemory.translated.net/get";

    private readonly HttpClient _http;
    private readonly bool _httpBizim; // HttpClient'ı bu sınıf mı oluşturdu?

    public int AzamiKarakter => 500;

    /// <param name="http">İsteğe bağlı dışarıdan HttpClient (test için). Verilmezse yenisi oluşturulur.</param>
    public CeviriServisi(HttpClient? http = null)
    {
        if (http is null)
        {
            _http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
            _httpBizim = true;
        }
        else
        {
            _http = http;
        }

        _http.DefaultRequestHeaders.UserAgent.ParseAdd("YMH219-Translator/1.0");
    }

    public async Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef,
        CancellationToken iptal = default)
    {
        // 1) Girdi kontrolleri
        ArgumentNullException.ThrowIfNull(kaynak);
        ArgumentNullException.ThrowIfNull(hedef);

        if (string.IsNullOrWhiteSpace(metin))
            throw new ArgumentException("Çevrilecek metin boş olamaz.", nameof(metin));

        metin = metin.Trim();

        if (metin.Length > AzamiKarakter)
            throw new ArgumentException($"Metin en fazla {AzamiKarakter} karakter olabilir.", nameof(metin));

        if (kaynak.Kod == hedef.Kod)
            throw new ArgumentException("Kaynak ve hedef dil aynı olamaz.");

        // 2) İstek adresi (metin URL için kodlanır)
        string url = $"{TemelAdres}?q={Uri.EscapeDataString(metin)}" +
                     $"&langpair={Uri.EscapeDataString(kaynak.Kod + "|" + hedef.Kod)}";

        // 3) Asenkron HTTP isteği — await sırasında arayüz donmaz
        HttpResponseMessage yanit;
        try
        {
            yanit = await _http.GetAsync(url, iptal).ConfigureAwait(false);
        }
        catch (HttpRequestException ex)
        {
            throw new CeviriHatasi(
                "Çeviri servisine ulaşılamadı. İnternet bağlantınızı kontrol edip tekrar deneyin.", ex);
        }
        catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            throw new CeviriHatasi("Çeviri servisi zamanında yanıt vermedi (zaman aşımı).", ex);
        }

        // 4) Cevabı oku ve çözümle
        using (yanit)
        {
            if (!yanit.IsSuccessStatusCode)
                throw new CeviriHatasi(
                    $"Servis hata döndürdü: {(int)yanit.StatusCode} {yanit.ReasonPhrase}");

            string json = await yanit.Content.ReadAsStringAsync(iptal).ConfigureAwait(false);
            return JsonCozumle(json, metin, kaynak, hedef);
        }
    }

    /// <summary>
    /// MyMemory JSON cevabını çözümler. Beklenen yapı:
    /// { "responseData": { "translatedText": "...", "match": 1 }, "responseStatus": 200, "responseDetails": "" }
    /// </summary>
    internal static CeviriSonucu JsonCozumle(string json, string metin, Dil kaynak, Dil hedef)
    {
        try
        {
            using JsonDocument belge = JsonDocument.Parse(json);
            JsonElement kok = belge.RootElement;

            int durum = TamsayiOku(kok, "responseStatus");
            if (durum != 200)
            {
                string detay = kok.TryGetProperty("responseDetails", out JsonElement d) &&
                               d.ValueKind == JsonValueKind.String
                    ? d.GetString() ?? ""
                    : "";
                throw new CeviriHatasi(
                    "Servis çeviriyi gerçekleştiremedi" + (detay.Length > 0 ? ": " + detay : "."));
            }

            JsonElement veri = kok.GetProperty("responseData");
            string? ceviri = veri.GetProperty("translatedText").GetString();

            if (string.IsNullOrWhiteSpace(ceviri))
                throw new CeviriHatasi("Servisten boş bir çeviri döndü.");

            double eslesme = veri.TryGetProperty("match", out JsonElement m) &&
                             m.ValueKind == JsonValueKind.Number
                ? m.GetDouble()
                : 0;

            // Servis bazen &#39; gibi HTML karakter kodları döndürür.
            return new CeviriSonucu(metin, WebUtility.HtmlDecode(ceviri), kaynak, hedef,
                eslesme, DateTime.Now);
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new CeviriHatasi("Servisten beklenmeyen formatta bir cevap alındı.", ex);
        }
    }

    // responseStatus bazen sayı (200), bazen metin ("403") olarak gelebiliyor.
    private static int TamsayiOku(JsonElement nesne, string ad)
    {
        if (!nesne.TryGetProperty(ad, out JsonElement e))
            return 0;

        return e.ValueKind switch
        {
            JsonValueKind.Number when e.TryGetInt32(out int sayi) => sayi,
            JsonValueKind.String when int.TryParse(e.GetString(), out int sayi) => sayi,
            _ => 0
        };
    }

    public void Dispose()
    {
        if (_httpBizim)
            _http.Dispose();
    }
}
