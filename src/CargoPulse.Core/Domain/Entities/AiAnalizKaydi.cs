using CargoPulse.Core.Domain.Enums;
using CargoPulse.Core.Domain.Exceptions;

namespace CargoPulse.Core.Domain.Entities;

/// <summary>Bir yapay zeka risk analizinin saklanan sonucu.</summary>
public class AiAnalizKaydi
{
    private AiAnalizKaydi() { } // EF Core için

    internal AiAnalizKaydi(RiskSeviyesi riskSeviyesi, string ozetMetin, string onerilenAksiyon)
    {
        if (!Enum.IsDefined(riskSeviyesi)) throw new KargoKuralException("Risk seviyesi geçersiz.");
        if (string.IsNullOrWhiteSpace(ozetMetin) || string.IsNullOrWhiteSpace(onerilenAksiyon))
            throw new KargoKuralException("Analiz özeti ve önerilen aksiyon boş olamaz.");

        RiskSeviyesi = riskSeviyesi;
        OzetMetin = ozetMetin.Trim();
        OnerilenAksiyon = onerilenAksiyon.Trim();
        Tarih = DateTime.Now;
    }

    public int AnalizId { get; private set; }
    public int KargoId { get; private set; }
    public RiskSeviyesi RiskSeviyesi { get; private set; }
    public string OzetMetin { get; private set; } = string.Empty;
    public string OnerilenAksiyon { get; private set; } = string.Empty;
    public DateTime Tarih { get; private set; }
}
