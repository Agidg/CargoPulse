using CargoPulse.Core.Domain.Entities;
using CargoPulse.Core.Domain.Enums;
using CargoPulse.Core.Domain.Exceptions;

namespace CargoPulse.Core.Services;

/// <summary>Factory: seçilen türe göre doğru sınıfı üretir. Formların türleri tek tek bilmesi gerekmez.</summary>
public static class KargoFabrikasi
{
    public static KargoBase Olustur(
        KargoTuru tur, string takipKodu, decimal agirlikKg, int musteriId, int cikisSubeId, int varisSubeId) =>
        tur switch
        {
            KargoTuru.Standart => new StandartKargo(takipKodu, agirlikKg, musteriId, cikisSubeId, varisSubeId),
            KargoTuru.Ekspres => new EkspresKargo(takipKodu, agirlikKg, musteriId, cikisSubeId, varisSubeId),
            KargoTuru.Iade => new IadeKargosu(takipKodu, agirlikKg, musteriId, cikisSubeId, varisSubeId),
            _ => throw new KargoKuralException("Kargo türü seçilmelidir.")
        };
}
