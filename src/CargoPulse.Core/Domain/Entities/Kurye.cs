using CargoPulse.Core.Domain.Exceptions;
using CargoPulse.Core.Domain.Interfaces;

namespace CargoPulse.Core.Domain.Entities;

public class Kurye : IVarlik
{
    public int KuryeId { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string AracTipi { get; set; } = "Motosiklet";
    public int SubeId { get; set; }
    public Sube? Sube { get; private set; }

    int IVarlik.Id => KuryeId;

    public void Dogrula()
    {
        if (string.IsNullOrWhiteSpace(AdSoyad)) throw new KargoKuralException("Kurye adı boş olamaz.");
        if (string.IsNullOrWhiteSpace(AracTipi)) throw new KargoKuralException("Araç tipi seçilmelidir.");
        if (SubeId <= 0) throw new KargoKuralException("Kurye bir şubeye bağlı olmalıdır.");
    }
}
