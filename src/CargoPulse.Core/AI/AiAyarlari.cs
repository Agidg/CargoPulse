namespace CargoPulse.Core.AI;

public record AiAyarlari(string ApiAnahtari, string Model)
{
    public const string AnahtarDegiskeni = "CARGOPULSE_AI_KEY";
    public const string ModelDegiskeni = "CARGOPULSE_AI_MODEL";
    public const string VarsayilanModel = "gemini-3.8-flash";

    // Ana model yoğunsa, geç yanıt veriyorsa veya kotası dolduysa sırayla bunlar denenir.
    private static readonly string[] YedekModeller = ["gemini-3.5-flash-lite", "gemini-3.7-flash", "gemini-3.5-flash"];

    public IReadOnlyList<string> DenenecekModeller => [Model, .. YedekModeller.Where(m => m != Model)];

    /// <summary>Anahtar koda yazılmaz, Windows ortam değişkeninden okunur.</summary>
    public static AiAyarlari OrtamdanOku()
    {
        string? anahtar = Oku(AnahtarDegiskeni);
        if (string.IsNullOrWhiteSpace(anahtar))
            throw new AiServisException(
                $"Yapay zeka anahtarı bulunamadı. {AnahtarDegiskeni} ortam değişkenini tanımlayın.");
        return new AiAyarlari(anahtar.Trim(), Oku(ModelDegiskeni)?.Trim() is { Length: > 0 } m ? m : VarsayilanModel);
    }

    // Kullanıcı düzeyi de denenir: değişken yeni eklendiyse Visual Studio'yu yeniden başlatmak gerekmez.
    private static string? Oku(string ad) =>
        Environment.GetEnvironmentVariable(ad)
        ?? Environment.GetEnvironmentVariable(ad, EnvironmentVariableTarget.User);
}
