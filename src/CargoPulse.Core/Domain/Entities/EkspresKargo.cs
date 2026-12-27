using CargoPulse.Core.Domain.Enums;

namespace CargoPulse.Core.Domain.Entities;

/// <summary>Öncelikli gönderi: 800 km'ye kadar 24 saat, üzeri 48 saat. Ağır pakette ek ücret alınır.</summary>
public class EkspresKargo : KargoBase
{
    private const decimal AgirPaketSiniriKg = 20m;
    private const decimal AgirPaketCarpani = 1.15m;

    private EkspresKargo() { } // EF Core için

    public EkspresKargo(string takipKodu, decimal agirlikKg, int musteriId, int cikisSubeId, int varisSubeId,
        DateTime? olusturmaTarihi = null)
        : base(KargoTuru.Ekspres, takipKodu, agirlikKg, musteriId, cikisSubeId, varisSubeId, olusturmaTarihi) { }

    protected override decimal TabanUcret => 110m;
    protected override decimal KgBasinaUcret => 12m;
    protected override decimal KmBasinaUcret => 0.18m;

    protected override decimal UcretiAyarla(decimal hamUcret) =>
        AgirlikKg > AgirPaketSiniriKg ? hamUcret * AgirPaketCarpani : hamUcret;

    protected override TimeSpan SlaHesapla(double mesafeKm) =>
        TimeSpan.FromHours(mesafeKm <= 800 ? 24 : 48);

    public override string RaporOzeti() => "[ÖNCELİKLİ] " + base.RaporOzeti();
}
