namespace YMH219Translator.Models;

/// <summary>
/// Başarılı bir çeviri işleminin sonucu. Geçmiş listesinde de bu nesne tutulur.
/// </summary>
/// <param name="KaynakMetin">Kullanıcının girdiği metin.</param>
/// <param name="CevrilmisMetin">Servisten dönen çeviri.</param>
/// <param name="KaynakDil">Kaynak dil.</param>
/// <param name="HedefDil">Hedef dil.</param>
/// <param name="EslesmeOrani">Servisin verdiği eşleşme/güven oranı (0 - 1).</param>
/// <param name="Zaman">Çevirinin yapıldığı an.</param>
public sealed record CeviriSonucu(
    string KaynakMetin,
    string CevrilmisMetin,
    Dil KaynakDil,
    Dil HedefDil,
    double EslesmeOrani,
    DateTime Zaman)
{
    /// <summary>Geçmiş listesinde gösterilecek kısa özet.</summary>
    public override string ToString()
    {
        string kisa = KaynakMetin.Length > 30 ? KaynakMetin[..30] + "…" : KaynakMetin;
        return $"[{Zaman:HH:mm}] {KaynakDil.Kod} → {HedefDil.Kod}: {kisa}";
    }
}
