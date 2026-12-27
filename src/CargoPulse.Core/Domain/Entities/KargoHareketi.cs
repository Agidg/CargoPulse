using CargoPulse.Core.Domain.Enums;
using CargoPulse.Core.Domain.Exceptions;

namespace CargoPulse.Core.Domain.Entities;

/// <summary>Kargonun geçtiği her adımın kaydı. AI risk analizi bu notları okuyacak.</summary>
public class KargoHareketi
{
    private KargoHareketi() { } // EF Core için

    // internal: hareket yalnızca KargoBase üzerinden oluşturulabilir.
    internal KargoHareketi(int subeId, string aciklama, DateTime? tarih)
    {
        if (subeId <= 0)
            throw new KargoKuralException("Hareket için geçerli bir şube seçilmelidir.");
        if (string.IsNullOrWhiteSpace(aciklama))
            throw new KargoKuralException("Hareket açıklaması boş olamaz.");

        SubeId = subeId;
        Aciklama = aciklama.Trim();
        Tarih = tarih ?? DateTime.Now;
    }

    public int HareketId { get; private set; }
    public int KargoId { get; private set; }
    public int SubeId { get; private set; }
    public Sube? Sube { get; private set; }
    public string Aciklama { get; private set; } = string.Empty;
    public DateTime Tarih { get; private set; }
}
