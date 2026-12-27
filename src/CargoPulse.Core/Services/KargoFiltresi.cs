using System.Globalization;
using CargoPulse.Core.Domain.Enums;

namespace CargoPulse.Core.Services;

/// <summary>Boş bırakılan ölçüt dikkate alınmaz.</summary>
public record KargoFiltresi
{
    private static readonly CompareInfo Turkce = CultureInfo.GetCultureInfo("tr-TR").CompareInfo;

    public string? TakipKodu { get; init; }
    public KargoTuru? Tur { get; init; }
    public KargoDurumu? Durum { get; init; }
    public string? CikisSehir { get; init; }
    public string? VarisSehir { get; init; }
    public string? HerhangiSehir { get; init; }
    public bool? Gecikti { get; init; }

    // Süzme bellekte yapılır: gecikme C# tarafında hesaplanır ve SQLite Türkçe büyük/küçük harfi tanımaz.
    public bool UygunMu(KargoSatiri s) =>
        (TakipKodu is null || s.TakipKodu.Equals(TakipKodu, StringComparison.OrdinalIgnoreCase))
        && (Tur is null || s.Kargo.Tur == Tur)
        && (Durum is null || s.Kargo.Durum == Durum)
        && (CikisSehir is null || Ayni(s.CikisSehir, CikisSehir))
        && (VarisSehir is null || Ayni(s.VarisSehir, VarisSehir))
        && (HerhangiSehir is null || Ayni(s.CikisSehir, HerhangiSehir) || Ayni(s.VarisSehir, HerhangiSehir))
        && (Gecikti is null || s.Gecikti == Gecikti);

    /// <summary>Kullanıcıya hangi ölçütlerin uygulandığını gösterir.</summary>
    public string Ozet()
    {
        var parcalar = new List<string>();
        if (TakipKodu is not null) parcalar.Add($"takip kodu {TakipKodu}");
        if (Tur is KargoTuru t) parcalar.Add($"tür {t.Ad()}");
        if (Durum is KargoDurumu d) parcalar.Add($"durum {d.Ad()}");
        if (CikisSehir is not null) parcalar.Add($"çıkış {CikisSehir}");
        if (VarisSehir is not null) parcalar.Add($"varış {VarisSehir}");
        if (HerhangiSehir is not null) parcalar.Add($"şehir {HerhangiSehir}");
        if (Gecikti is bool g) parcalar.Add(g ? "geciken" : "gecikmeyen");
        return parcalar.Count == 0 ? "tüm kargolar" : string.Join(", ", parcalar);
    }

    private static bool Ayni(string a, string b) => Turkce.Compare(a, b, CompareOptions.IgnoreCase) == 0;
}
