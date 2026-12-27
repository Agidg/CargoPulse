namespace CargoPulse.Core.Domain.Interfaces;

/// <summary>Generic servislerin tanım kayıtlarıyla (şube, kurye, müşteri) çalışabilmesi için ortak sözleşme.</summary>
public interface IVarlik
{
    /// <summary>Birincil anahtar. 0 ise kayıt henüz veritabanında yoktur.</summary>
    int Id { get; }

    /// <summary>Kayıt geçersizse KargoKuralException fırlatır.</summary>
    void Dogrula();
}
