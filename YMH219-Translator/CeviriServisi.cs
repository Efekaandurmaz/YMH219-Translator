using System.Net;
using System.Text;
using System.Text.Json;

namespace Translator;

/// <summary>Arayüzde gösterilecek bir dil (ad + servis kodu).</summary>
public record Language(string Name, string Code)
{
    public override string ToString() => Name;

    public static readonly Language[] All =
    {
        new Language("Türkçe", "tr"),
        new Language("İngilizce", "en"),
        new Language("Almanca", "de"),
        new Language("Fransızca", "fr"),
        new Language("İspanyolca", "es"),
        new Language("İtalyanca", "it"),
        new Language("Rusça", "ru"),
        new Language("Arapça", "ar"),
        new Language("Japonca", "ja"),
        new Language("Çince", "zh-CN"),
        new Language("Portekizce", "pt")
    };
}

/// <summary>Kullanıcıya gösterilebilecek anlaşılır çeviri hatası.</summary>
public class TranslationException : Exception
{
    public TranslationException(string message, Exception? inner = null) : base(message, inner) { }
}

/// <summary>MyMemory çeviri servisine (anahtarsız, ücretsiz API) bağlanır.</summary>
public class CeviriServisi : IDisposable
{
    private const string BaseUrl = "https://api.mymemory.translated.net/get";
    private const int MaxBytes = 480;   // servis tek istekte yaklaşık 500 bayt kabul eder

    private readonly HttpClient _http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };

    public async Task<string> TranslateAsync(string text, string from, string to)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new TranslationException("Lütfen çevrilecek bir metin yazın.");
        if (from == to)
            throw new TranslationException("Kaynak ve hedef dil aynı olamaz.");
        if (Encoding.UTF8.GetByteCount(text) > MaxBytes)
            throw new TranslationException("Metin çok uzun. Lütfen daha kısa bir metin girin (yaklaşık 200 karakter).");

        string url = $"{BaseUrl}?q={Uri.EscapeDataString(text)}&langpair={Uri.EscapeDataString(from + "|" + to)}";

        try
        {
            using HttpResponseMessage response = await _http.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                throw new TranslationException($"Servis hata döndürdü (HTTP {(int)response.StatusCode}).");

            string json = await response.Content.ReadAsStringAsync();
            return ParseResponse(json);
        }
        catch (TaskCanceledException)
        {
            throw new TranslationException("Servis zamanında cevap vermedi. Lütfen tekrar deneyin.");
        }
        catch (HttpRequestException ex)
        {
            throw new TranslationException("Servise ulaşılamadı. İnternet bağlantınızı kontrol edin.", ex);
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException)
        {
            throw new TranslationException("Servisten gelen cevap okunamadı.", ex);
        }
    }

    /// <summary>Servisten dönen JSON cevabını çözümler.</summary>
    private static string ParseResponse(string json)
    {
        using JsonDocument doc = JsonDocument.Parse(json);
        JsonElement root = doc.RootElement;

        // responseStatus bazen sayı, bazen yazı olarak gelir
        int status = 200;
        if (root.TryGetProperty("responseStatus", out JsonElement st))
        {
            if (st.ValueKind == JsonValueKind.Number) status = st.GetInt32();
            else if (st.ValueKind == JsonValueKind.String && int.TryParse(st.GetString(), out int parsed)) status = parsed;
        }

        if (status != 200)
        {
            string details = root.TryGetProperty("responseDetails", out JsonElement det) ? det.GetString() ?? "" : "";
            throw new TranslationException("Çeviri yapılamadı: " + (details != "" ? details : "servis kodu " + status));
        }

        if (root.TryGetProperty("quotaFinished", out JsonElement quota) && quota.ValueKind == JsonValueKind.True)
            throw new TranslationException("Servisin günlük ücretsiz çeviri kotası doldu. Daha sonra tekrar deneyin.");

        string translated = "";
        if (root.TryGetProperty("responseData", out JsonElement data) && data.ValueKind == JsonValueKind.Object
            && data.TryGetProperty("translatedText", out JsonElement text))
            translated = text.GetString() ?? "";

        if (translated == "")
            throw new TranslationException("Servis boş bir çeviri döndürdü.");

        return WebUtility.HtmlDecode(translated);
    }

    public void Dispose() => _http.Dispose();
}