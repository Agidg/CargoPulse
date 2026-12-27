using CargoPulse.Core.Domain.Entities;
using CargoPulse.Core.Domain.Exceptions;

namespace CargoPulse.Core.Services;

public record ManifestVerisi(string SubeAdi, DateTime Gun, List<KargoSatiri> Satirlar, Dictionary<string, int> TurSayilari)
{
    public decimal ToplamAgirlik => Satirlar.Sum(s => s.AgirlikKg);
    public decimal ToplamUcret => Satirlar.Sum(s => s.Ucret);
    public int GecikenSayisi => Satirlar.Count(s => s.Gecikti);
}

public class RaporServisi(KargoServisi kargolar, KayitServisi<Sube> subeler)
{
    /// <summary>Seçilen günde o şubeden çıkış kaydı yapılan kargolar.</summary>
    public ManifestVerisi GunlukManifest(int subeId, DateTime gun)
    {
        Sube sube = subeler.Listele().FirstOrDefault(s => s.SubeId == subeId)
            ?? throw new KargoKuralException("Rapor için şube seçilmelidir.");

        List<KargoSatiri> satirlar = kargolar.Listele()
            .Where(s => s.Kargo.CikisSubeId == subeId && s.OlusturmaTarihi.Date == gun.Date)
            .OrderBy(s => s.OlusturmaTarihi)
            .ToList();
        if (satirlar.Count == 0)
            throw new KargoKuralException($"{sube.Ad} için {gun:dd.MM.yyyy} tarihinde kargo kaydı yok.");

        Dictionary<string, int> turSayilari = satirlar.GroupBy(s => s.Tur).ToDictionary(g => g.Key, g => g.Count());
        return new ManifestVerisi(sube.Ad, gun.Date, satirlar, turSayilari);
    }
}
