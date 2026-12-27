using System.Globalization;
using CargoPulse.Core.Domain.Exceptions;

namespace CargoPulse.Core.Services;

/// <summary>
/// İki şehir arasındaki yaklaşık karayolu mesafesi: koordinatlar arası kuş uçuşu mesafe x 1,25 yol payı.
/// Gerçek yol verisi değildir, tahmin için kullanılır.
/// </summary>
public class MesafeServisi
{
    private const double YolPayi = 1.25;
    private const double SehirIciKm = 20;

    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    private static readonly Dictionary<string, (double Enlem, double Boylam)> Koordinatlar =
        new(StringComparer.Create(Turkce, ignoreCase: true))
        {
            ["Adana"] = (37.00, 35.32), ["Ankara"] = (39.93, 32.86), ["Antalya"] = (36.90, 30.70),
            ["Balıkesir"] = (39.65, 27.88), ["Bursa"] = (40.19, 29.06), ["Denizli"] = (37.78, 29.09),
            ["Diyarbakır"] = (37.91, 40.24), ["Elazığ"] = (38.68, 39.22), ["Erzurum"] = (39.90, 41.27),
            ["Eskişehir"] = (39.78, 30.52), ["Gaziantep"] = (37.07, 37.38), ["Hatay"] = (36.20, 36.16),
            ["İstanbul"] = (41.01, 28.98), ["İzmir"] = (38.42, 27.14), ["Kayseri"] = (38.73, 35.49),
            ["Kocaeli"] = (40.77, 29.94), ["Konya"] = (37.87, 32.48), ["Malatya"] = (38.35, 38.31),
            ["Manisa"] = (38.61, 27.43), ["Mersin"] = (36.81, 34.64), ["Muğla"] = (37.22, 28.36),
            ["Sakarya"] = (40.77, 30.40), ["Samsun"] = (41.29, 36.33), ["Sivas"] = (39.75, 37.02),
            ["Şanlıurfa"] = (37.16, 38.79), ["Tekirdağ"] = (40.98, 27.51), ["Trabzon"] = (41.00, 39.72),
            ["Van"] = (38.49, 43.38)
        };

    public static IReadOnlyList<string> Sehirler { get; } =
        Koordinatlar.Keys.OrderBy(s => s, StringComparer.Create(Turkce, ignoreCase: true)).ToList();

    public double Hesapla(string cikisSehir, string varisSehir)
    {
        var a = KoordinatBul(cikisSehir);
        var b = KoordinatBul(varisSehir);
        if (a == b) return SehirIciKm;

        // Haversine formülü: küre üzerindeki en kısa mesafe
        const double dunyaYaricapi = 6371;
        double dEnlem = Radyan(b.Enlem - a.Enlem), dBoylam = Radyan(b.Boylam - a.Boylam);
        double h = Math.Pow(Math.Sin(dEnlem / 2), 2)
                 + Math.Cos(Radyan(a.Enlem)) * Math.Cos(Radyan(b.Enlem)) * Math.Pow(Math.Sin(dBoylam / 2), 2);
        return Math.Round(2 * dunyaYaricapi * Math.Asin(Math.Sqrt(h)) * YolPayi);
    }

    private static (double Enlem, double Boylam) KoordinatBul(string sehir) =>
        Koordinatlar.TryGetValue(sehir ?? string.Empty, out var k)
            ? k
            : throw new KargoKuralException($"'{sehir}' şehri mesafe listesinde yok.");

    private static double Radyan(double derece) => derece * Math.PI / 180;
}
