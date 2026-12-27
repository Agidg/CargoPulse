using System.Text.Json.Nodes;

namespace CargoPulse.Core.AI;

/// <summary>Bulut LLM soyutlaması. Başka bir sağlayıcıya geçmek için yalnızca bu arayüz uygulanır.</summary>
public interface ILlmIstemcisi
{
    /// <param name="jsonSema">Verilirse model yalnızca bu şemaya uyan JSON üretir.</param>
    Task<string> UretAsync(string sistemTalimati, string mesaj, JsonObject? jsonSema = null, CancellationToken iptal = default);
}
