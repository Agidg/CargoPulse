using CargoPulse.Core.Domain.Exceptions;
using CargoPulse.Core.Domain.Interfaces;

namespace CargoPulse.Core.Domain.Entities;

public class Sube : IVarlik
{
    public int SubeId { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Sehir { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;

    int IVarlik.Id => SubeId;

    public void Dogrula()
    {
        if (string.IsNullOrWhiteSpace(Ad)) throw new KargoKuralException("Şube adı boş olamaz.");
        if (string.IsNullOrWhiteSpace(Sehir)) throw new KargoKuralException("Şube şehri seçilmelidir.");
    }
}
