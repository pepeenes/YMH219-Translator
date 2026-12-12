using System.Text;
using YMH219Translator.Models;

namespace YMH219Translator.Services;

/// <summary>
/// Yapılan çevirilerin geçmişini bellekte tutar ve dosyaya kaydeder.
/// </summary>
public sealed class GecmisYoneticisi
{
    private readonly List<CeviriSonucu> _kayitlar = new();

    /// <summary>En yeni kayıt en başta olacak şekilde geçmiş.</summary>
    public IReadOnlyList<CeviriSonucu> Kayitlar => _kayitlar;

    public int Sayi => _kayitlar.Count;

    /// <summary>Geçmiş değiştiğinde (ekleme/temizleme) tetiklenir.</summary>
    public event EventHandler? Degisti;

    public void Ekle(CeviriSonucu sonuc)
    {
        ArgumentNullException.ThrowIfNull(sonuc);
        _kayitlar.Insert(0, sonuc);
        Degisti?.Invoke(this, EventArgs.Empty);
    }

    public void Temizle()
    {
        _kayitlar.Clear();
        Degisti?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Geçmişi okunabilir bir metin dosyası olarak (UTF-8) kaydeder.</summary>
    public async Task DosyayaKaydetAsync(string dosyaYolu)
    {
        if (string.IsNullOrWhiteSpace(dosyaYolu))
            throw new ArgumentException("Dosya yolu boş olamaz.", nameof(dosyaYolu));

        var sb = new StringBuilder();
        sb.AppendLine("YMH219 Translator — Çeviri Geçmişi");
        sb.AppendLine($"Oluşturulma: {DateTime.Now:dd.MM.yyyy HH:mm}");
        sb.AppendLine(new string('=', 50));

        // Dosyada eskiden yeniye sıralı yazalım.
        for (int i = _kayitlar.Count - 1; i >= 0; i--)
        {
            CeviriSonucu k = _kayitlar[i];
            sb.AppendLine($"[{k.Zaman:dd.MM.yyyy HH:mm:ss}] {k.KaynakDil.Ad} → {k.HedefDil.Ad}");
            sb.AppendLine($"  Metin : {k.KaynakMetin}");
            sb.AppendLine($"  Çeviri: {k.CevrilmisMetin}");
            sb.AppendLine();
        }

        await File.WriteAllTextAsync(dosyaYolu, sb.ToString(), Encoding.UTF8);
    }
}
