using CargoPulse.Core.Domain.Enums;

namespace CargoPulse.Core.Domain.Entities;

/// <summary>Ekonomik gönderi: 1 gün hazırlık + her 500 km için 1 gün.</summary>
public class StandartKargo : KargoBase
{
    private StandartKargo() { } // EF Core için

    public StandartKargo(string takipKodu, decimal agirlikKg, int musteriId, int cikisSubeId, int varisSubeId,
        DateTime? olusturmaTarihi = null)
        : base(KargoTuru.Standart, takipKodu, agirlikKg, musteriId, cikisSubeId, varisSubeId, olusturmaTarihi) { }

    protected override decimal TabanUcret => 60m;
    protected override decimal KgBasinaUcret => 8m;
    protected override decimal KmBasinaUcret => 0.10m;

    protected override TimeSpan SlaHesapla(double mesafeKm) =>
        TimeSpan.FromDays(1 + Math.Ceiling(mesafeKm / 500));
}
