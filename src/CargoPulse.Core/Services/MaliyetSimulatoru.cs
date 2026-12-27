using CargoPulse.Core.Domain.Entities;
using CargoPulse.Core.Domain.Enums;

namespace CargoPulse.Core.Services;

public record SimulasyonSonucu(
    double MesafeKm, decimal Ucret, decimal Maliyet, TimeSpan Sla, DateTime TahminiTeslim, string Uyari)
{
    public decimal KarZarar => Ucret - Maliyet;
    public decimal MarjYuzde => Ucret == 0 ? 0 : Math.Round(KarZarar / Ucret * 100, 1);
}

/// <summary>Kargo kaydı açmadan ücret, maliyet ve teslim süresini tahmin eder. Maliyet katsayıları varsayımdır.</summary>
public class MaliyetSimulatoru(MesafeServisi mesafe)
{
    private const decimal SabitMaliyet = 50m;
    private const decimal KgMaliyeti = 5m;
    private const decimal KmMaliyeti = 0.12m;
    private const decimal DusukMarjYuzde = 15m;

    private static readonly Dictionary<KargoTuru, decimal> TurCarpani = new()
    {
        [KargoTuru.Standart] = 1.0m,
        [KargoTuru.Ekspres] = 1.5m, // Doğrudan sefer daha pahalıdır.
        [KargoTuru.Iade] = 1.0m
    };

    public SimulasyonSonucu Hesapla(KargoTuru tur, decimal agirlikKg, string cikisSehir, string varisSehir)
    {
        double km = mesafe.Hesapla(cikisSehir, varisSehir);

        // Geçici nesne: ücret ve SLA kuralları tek yerde (kargo sınıflarında) kalsın diye. Veritabanına yazılmaz.
        KargoBase kargo = KargoFabrikasi.Olustur(tur, "SIMULASYON", agirlikKg, 1, 1, 2);

        decimal ucret = kargo.UcretHesapla(km);
        decimal maliyet = Math.Round(
            (SabitMaliyet + agirlikKg * KgMaliyeti + (decimal)km * KmMaliyeti) * TurCarpani[tur], 2);

        var sonuc = new SimulasyonSonucu(
            km, ucret, maliyet, kargo.SlaSuresiHesapla(km), kargo.SonTeslimTarihi(km), string.Empty);

        string uyari = sonuc.KarZarar < 0 ? $"ZARAR: Bu gönderi {-sonuc.KarZarar:N2} TL zarar ettiriyor."
            : sonuc.MarjYuzde < DusukMarjYuzde ? $"DÜŞÜK MARJ: Kâr oranı yalnızca %{sonuc.MarjYuzde:N1}."
            : $"KÂRLI: Kâr oranı %{sonuc.MarjYuzde:N1}.";
        return sonuc with { Uyari = uyari };
    }
}
