using System.Globalization;
using System.Speech.Synthesis;

namespace YMH219Translator.Services;

/// <summary>
/// Windows'un yerleşik konuşma motoru (System.Speech) ile metni sesli okur.
/// Bilgisayarda hedef dile ait ses yüklü değilse varsayılan ses kullanılır.
/// </summary>
public sealed class SesliOkuyucu : IDisposable
{
    private readonly SpeechSynthesizer _sentezleyici = new();

    public SesliOkuyucu()
    {
        _sentezleyici.SetOutputToDefaultAudioDevice();
    }

    /// <summary>Metni asenkron okumaya başlar; önceki okuma varsa durdurur.</summary>
    /// <returns>Hedef dile uygun ses bulunduysa true.</returns>
    public bool Oku(string metin, string dilKodu)
    {
        if (string.IsNullOrWhiteSpace(metin))
            return false;

        _sentezleyici.SpeakAsyncCancelAll();
        bool uygunSes = SesSec(dilKodu);
        _sentezleyici.SpeakAsync(metin);
        return uygunSes;
    }

    public void Durdur() => _sentezleyici.SpeakAsyncCancelAll();

    private bool SesSec(string dilKodu)
    {
        try
        {
            var kultur = new CultureInfo(dilKodu);
            foreach (InstalledVoice ses in _sentezleyici.GetInstalledVoices())
            {
                CultureInfo sesKulturu = ses.VoiceInfo.Culture;
                if (ses.Enabled &&
                    (sesKulturu.Name == kultur.Name ||
                     sesKulturu.TwoLetterISOLanguageName == kultur.TwoLetterISOLanguageName))
                {
                    _sentezleyici.SelectVoice(ses.VoiceInfo.Name);
                    return true;
                }
            }
        }
        catch (CultureNotFoundException)
        {
            // Bilinmeyen kod: varsayılan sesle devam edilir.
        }

        return false;
    }

    public void Dispose()
    {
        _sentezleyici.SpeakAsyncCancelAll();
        _sentezleyici.Dispose();
    }
}
