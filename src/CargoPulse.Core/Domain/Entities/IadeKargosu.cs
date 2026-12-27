using CargoPulse.Core.Domain.Enums;

namespace CargoPulse.Core.Domain.Entities;

/// <summary>Göndericiye dönen paket: standart tarifeden %25 indirimli, 2 gün hazırlık + her 500 km için 1 gün.</summary>
public class IadeKargosu : KargoBase
{
    private const decimal IndirimCarpani = 0.75m;

    private IadeKargosu() { } // EF Core için

    public IadeKargosu(string takipKodu, decimal agirlikKg, int musteriId, int cikisSubeId, int varisSubeId,
        DateTime? olusturmaTarihi = null)
        : base(KargoTuru.Iade, takipKodu, agirlikKg, musteriId, cikisSubeId, varisSubeId, olusturmaTarihi) { }

    protected override decimal TabanUcret => 60m;
    protected override decimal KgBasinaUcret => 8m;
    protected override decimal KmBasinaUcret => 0.10m;

    protected override decimal UcretiAyarla(decimal hamUcret) => hamUcret * IndirimCarpani;

    protected override TimeSpan SlaHesapla(double mesafeKm) =>
        TimeSpan.FromDays(2 + Math.Ceiling(mesafeKm / 500));
}
