using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace CargoPulse.Core.AI;

/// <summary>Google Gemini REST API istemcisi (HttpClient ile).</summary>
public class GeminiIstemcisi(HttpClient http, Func<AiAyarlari> ayarlariOku) : ILlmIstemcisi
{
    private const string TemelAdres = "https://generativelanguage.googleapis.com/v1beta/models/";
    private static readonly TimeSpan ModelBasinaSure = TimeSpan.FromSeconds(20);

    public async Task<string> UretAsync(
        string sistemTalimati, string mesaj, JsonObject? jsonSema = null, CancellationToken iptal = default)
    {
        AiAyarlari ayarlar = ayarlariOku();
        string govde = GovdeOlustur(sistemTalimati, mesaj, jsonSema).ToJsonString();

        // Yoğunluk, gecikme ve kota modele özeldir: biri yanıt vermezse sıradaki denenir.
        var denemeler = new List<string>();
        foreach (string model in ayarlar.DenenecekModeller)
        {
            (HttpStatusCode kod, string icerik) = await GonderAsync(model, ayarlar.ApiAnahtari, govde, iptal);
            if (kod == HttpStatusCode.OK) return MetniAyikla(icerik);

            denemeler.Add($"{model}: {HataMesaji(kod)}");
            if ((int)kod is 400 or 401 or 403) break; // Anahtar veya istek hatasında başka model de işe yaramaz.
        }
        throw new AiServisException("Yapay zeka yanıt veremedi.\n" + string.Join("\n", denemeler));
    }

    private async Task<(HttpStatusCode Kod, string Icerik)> GonderAsync(
        string model, string anahtar, string govde, CancellationToken iptal)
    {
        using var istek = new HttpRequestMessage(
            HttpMethod.Post, $"{TemelAdres}{Uri.EscapeDataString(model)}:generateContent");
        istek.Headers.Add("x-goog-api-key", anahtar); // URL'ye değil başlığa: adres günlüklere düşebilir.
        istek.Content = new StringContent(govde, Encoding.UTF8, "application/json");

        using var sinirli = CancellationTokenSource.CreateLinkedTokenSource(iptal);
        sinirli.CancelAfter(ModelBasinaSure);
        try
        {
            using HttpResponseMessage yanit = await http.SendAsync(istek, sinirli.Token);
            return (yanit.StatusCode, await yanit.Content.ReadAsStringAsync(sinirli.Token));
        }
        catch (HttpRequestException ex)
        {
            throw new AiServisException("Yapay zeka servisine bağlanılamadı. İnternet bağlantısını kontrol edin.", ex);
        }
        catch (OperationCanceledException) when (!iptal.IsCancellationRequested)
        {
            return (HttpStatusCode.RequestTimeout, string.Empty);
        }
    }

    private static JsonObject GovdeOlustur(string sistem, string mesaj, JsonObject? sema)
    {
        var govde = new JsonObject
        {
            ["system_instruction"] = new JsonObject { ["parts"] = new JsonArray(new JsonObject { ["text"] = sistem }) },
            ["contents"] = new JsonArray(new JsonObject
            {
                ["role"] = "user",
                ["parts"] = new JsonArray(new JsonObject { ["text"] = mesaj })
            })
        };

        // Bu görevler kısa; düşük düşünme düzeyi yanıtı belirgin biçimde hızlandırır.
        var ayar = new JsonObject { ["thinkingConfig"] = new JsonObject { ["thinkingLevel"] = "low" } };
        if (sema is not null)
        {
            ayar["responseFormat"] = new JsonObject
            {
                ["text"] = new JsonObject { ["mimeType"] = "APPLICATION_JSON", ["schema"] = sema.DeepClone() }
            };
        }
        govde["generationConfig"] = ayar;
        return govde;
    }

    private static string MetniAyikla(string json)
    {
        try
        {
            JsonArray? parcalar = JsonNode.Parse(json)?["candidates"]?[0]?["content"]?["parts"]?.AsArray();
            string metin = string.Concat((parcalar ?? [])
                .Where(p => p?["thought"]?.GetValue<bool>() != true) // Modelin iç düşünme parçaları atlanır.
                .Select(p => p?["text"]?.GetValue<string>()));
            if (!string.IsNullOrWhiteSpace(metin)) return metin.Trim();
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or ArgumentOutOfRangeException)
        {
            throw new AiServisException("Yapay zeka yanıtı okunamadı.", ex);
        }
        throw new AiServisException("Yapay zeka boş yanıt döndürdü. Soruyu değiştirip tekrar deneyin.");
    }

    private static string HataMesaji(HttpStatusCode kod) => (int)kod switch
    {
        400 => "İstek reddedildi (400). API anahtarı geçersiz veya istek hatalı olabilir.",
        401 or 403 => $"API anahtarı kabul edilmedi ({(int)kod}). Anahtarı kontrol edin.",
        404 => "Model bulunamadı (404).",
        408 => "Zamanında yanıt gelmedi.",
        429 => "Kullanım sınırına ulaşıldı (429).",
        >= 500 => $"Servis şu an yoğun ({(int)kod}).",
        _ => $"Beklenmeyen hata ({(int)kod})."
    };
}
