namespace YMH219Translator.Services;

/// <summary>
/// Çeviri sırasında oluşan ağ / servis / cevap hatalarını tek tipte toplar.
/// Mesajı doğrudan kullanıcıya gösterilebilecek şekilde Türkçedir.
/// </summary>
public class CeviriHatasi : Exception
{
    public CeviriHatasi(string mesaj) : base(mesaj) { }

    public CeviriHatasi(string mesaj, Exception icHata) : base(mesaj, icHata) { }
}
