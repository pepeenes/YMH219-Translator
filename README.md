# YMH219-Translator — Çok Dilli Sözlük ve Çeviri Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.

Kullanıcının girdiği metni bir çeviri web servisine (API) göndererek seçilen dile çeviren bir **Windows Forms** uygulamasıdır. Proje; `HttpClient` ile dış servise istek göndermeyi, `async/await` ile arayüzü dondurmadan çalışmayı ve servisten dönen JSON cevabını `System.Text.Json` ile çözümlemeyi gösterir.

## Kullanılan Teknolojiler

| Teknoloji | Kullanım amacı |
|---|---|
| C# / .NET 10 (`net10.0-windows`) | Uygulama dili ve platformu |
| Windows Forms | Masaüstü arayüz |
| `System.Net.Http.HttpClient` | Çeviri API'sine HTTP isteği |
| `async` / `await` | Arayüzü bloklamadan asenkron istek |
| `System.Text.Json` (`JsonDocument`) | JSON cevabını çözümleme |
| **NuGet:** `System.Speech` 9.0.0 | Çevrilen metni sesli okuma |

### Kullanılan API

[MyMemory Translation API](https://mymemory.translated.net/doc/spec.php) — **ücretsizdir ve API anahtarı gerektirmez**, bu yüzden repoda saklanması gereken gizli bir anahtar yoktur.

```
GET https://api.mymemory.translated.net/get?q=Hello&langpair=en|tr
```

Örnek cevap (kısaltılmış):

```json
{
  "responseData": { "translatedText": "Merhaba", "match": 1 },
  "responseStatus": 200,
  "responseDetails": ""
}
```

> İleride anahtar isteyen bir API'ye geçilirse anahtar kaynak koda yazılmamalı; `appsettings.local.json` gibi yerel bir dosyada tutulmalıdır. Bu dosya adları `.gitignore` içinde zaten hariç tutulmuştur.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, [.NET 10 SDK](https://dotnet.microsoft.com/download) (veya .NET masaüstü iş yükü yüklü Visual Studio 2026), internet bağlantısı.

**Visual Studio ile:**
1. Depoyu klonlayın: `git clone https://github.com/pepeenes/YMH219-Translator.git`
2. `YMH219Translator.slnx` dosyasını Visual Studio ile açın.
3. `F5` ile derleyip çalıştırın (NuGet paketi ilk derlemede otomatik indirilir).

**Komut satırı ile:**
```bash
git clone https://github.com/pepeenes/YMH219-Translator.git
cd YMH219-Translator
dotnet run --project YMH219Translator
```

## Temel Özellikler

- Hazır dil listesinden (12 dil) **kaynak ve hedef dil seçimi**, tek tıkla dilleri yer değiştirme (⇄)
- API'ye **asenkron istek**: çeviri sürerken pencere donmaz, ilerleme çubuğu ve durum çubuğu ile geri bildirim verilir
- `Ctrl+Enter` kısayolu ile çeviri, anlık **karakter sayacı** (en fazla 500 karakter)
- Servisin verdiği **eşleşme oranının** gösterilmesi
- Çeviriyi panoya **kopyalama**
- **Hata yönetimi:** internet yoksa, servis zaman aşımına uğrarsa, servis hata kodu döndürürse veya cevap beklenmeyen formattaysa kullanıcıya anlaşılır bir Türkçe mesaj gösterilir; uygulama kapanmaz
- Girdi kontrolleri: boş metin, aynı kaynak/hedef dil, karakter sınırı

**İsteğe bağlı geliştirmeler (hepsi yapıldı):**
- Çeviri **geçmişi** listesi (çift tıklayınca kayıt tekrar yüklenir)
- Geçmişi **.txt dosyasına kaydetme**
- Hazır **dil listesi** ile kolay seçim
- Çevrilen metni **sesli okuma** (Windows konuşma motoru)

## Ekran Görüntüleri

**İngilizce → Türkçe çeviri ve geçmiş listesi**

![İngilizce - Türkçe çeviri](docs/ekran1.png)

**Dilleri yer değiştirip Türkçe → Almanca çeviri**

![Türkçe - Almanca çeviri](docs/ekran2.png)

## Proje Yapısı ve Nesne Tabanlı Tasarım

```
YMH219Translator/
├── Program.cs                  # Giriş noktası, genel hata yakalayıcı
├── AnaForm.cs                  # Arayüz olayları (çeviri işini servise devreder)
├── AnaForm.Designer.cs         # Form kontrolleri
├── Models/
│   ├── Dil.cs                  # Dil kodu + adı, hazır dil listesi
│   └── CeviriSonucu.cs         # Bir çevirinin sonucu (record)
└── Services/
    ├── ICeviriServisi.cs       # Çeviri servisi arayüzü (soyutlama)
    ├── CeviriServisi.cs        # MyMemory API: HttpClient + JSON çözümleme
    ├── CeviriHatasi.cs         # Ağ/servis hataları için özel exception
    ├── GecmisYoneticisi.cs     # Geçmişi tutma ve dosyaya kaydetme
    └── SesliOkuyucu.cs         # System.Speech ile sesli okuma
```

- **Kapsülleme:** Çeviri ile ilgili her şey (`HttpClient`, URL oluşturma, JSON çözümleme) `CeviriServisi` sınıfının içindedir; form yalnızca `CevirAsync` metodunu çağırır.
- **Soyutlama:** Form, somut sınıfa değil `ICeviriServisi` arayüzüne bağlıdır. Başka bir API'ye geçmek için yalnızca bu arayüzü uygulayan yeni bir sınıf yazmak yeterlidir.
- **Özel exception:** Ağ, zaman aşımı ve format hataları `CeviriHatasi` tipine dönüştürülür; form bu tek tipi yakalayıp kullanıcıya mesaj gösterir.
- **Olay (event):** `GecmisYoneticisi.Degisti` olayı ile geçmiş değiştiğinde liste otomatik yenilenir.
- **Kaynak yönetimi:** `HttpClient` ve `SpeechSynthesizer` `IDisposable` ile form kapanırken serbest bırakılır.

## Bilinen Sınırlamalar / Geliştirme Notları

- Uygulama **internet bağlantısı gerektirir**. Bağlantı yoksa "Çeviri servisine ulaşılamadı. İnternet bağlantınızı kontrol edip tekrar deneyin." mesajı gösterilir.
- MyMemory ücretsiz kullanımda istek başına **500 karakter** ve IP başına **günlük kelime kotası** uygular; kota dolarsa servisin döndürdüğü açıklama kullanıcıya gösterilir.
- MyMemory bir çeviri belleği servisidir; çeviri kalitesi cümleye göre değişebilir (eşleşme oranı bu yüzden gösterilir).
- Sesli okuma, Windows'ta yüklü konuşma seslerine bağlıdır. Hedef dile ait ses yüklü değilse varsayılan sesle okunur (Ayarlar → Zaman ve Dil → Konuşma bölümünden ses eklenebilir).
- Otomatik dil algılama yoktur; kaynak dil kullanıcı tarafından seçilir.

## Öğrenci Bilgileri

- **Ad Soyad:** Enes PEPE
- **Öğrenci No:** 250541075
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
