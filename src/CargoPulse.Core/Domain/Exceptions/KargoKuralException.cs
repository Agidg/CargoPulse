namespace CargoPulse.Core.Domain.Exceptions;

/// <summary>
/// Bir iş kuralı çiğnendiğinde fırlatılır. Mesajı kullanıcıya doğrudan gösterilebilir;
/// formlar bunu try/catch ile yakalayıp uyarı olarak gösterecek.
/// </summary>
public class KargoKuralException : Exception
{
    public KargoKuralException(string mesaj, Exception? icHata = null) : base(mesaj, icHata) { }
}
