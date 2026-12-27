using System.Globalization;
using System.Text.RegularExpressions;
using CargoPulse.Core.Domain.Enums;
using CargoPulse.Core.Services;

namespace CargoPulse.Core.AI;

/// <summary>
/// "İstanbul çıkışlı geciken ekspres kargoları özetle" gibi bir sorudan filtre çıkarır.
/// Böylece modele tüm veritabanı değil, yalnızca ilgili kayıtlar gönderilir.
/// </summary>
public static class SoruCozumleyici
{
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    public static KargoFiltresi Cozumle(string soru)
    {
        string metin = soru.ToLower(Turkce);
        string? cikis = null, varis = null, herhangi = null;

        foreach (string sehir in MesafeServisi.Sehirler)
        {
            // Şehir adı + isteğe bağlı ek: "ankara'dan", "izmir'e", "istanbul çıkışlı"
            Match m = Regex.Match(metin,
                $@"(?<!\p{{L}}){Regex.Escape(sehir.ToLower(Turkce))}(?:['’]?(?<ek>dan|den|tan|ten|ya|ye|a|e|daki|deki|taki|teki|da|de|ta|te|nın|nin|ın|in|un|ün))?(?!\p{{L}})(?<devam>\s+\p{{L}}+)?");
            if (!m.Success) continue;

            string ek = m.Groups["ek"].Value, devam = m.Groups["devam"].Value.Trim();
            if (devam.StartsWith("çıkış") || ek is "dan" or "den" or "tan" or "ten") cikis ??= sehir;
            else if (devam.StartsWith("varış") || ek is "a" or "e" or "ya" or "ye") varis ??= sehir;
            else herhangi ??= sehir;
        }

        return new KargoFiltresi
        {
            TakipKodu = Regex.Match(soru.ToUpperInvariant(), @"\bCP[A-Z0-9]{6,18}\b") is { Success: true } k ? k.Value : null,
            Tur = metin.Contains("ekspres") ? KargoTuru.Ekspres
                : metin.Contains("standart") ? KargoTuru.Standart
                : Regex.IsMatch(metin, @"(?<!\p{L})iade") ? KargoTuru.Iade : null,
            Durum = Regex.IsMatch(metin, @"teslim edil(en|di|miş)") ? KargoDurumu.TeslimEdildi
                : Regex.IsMatch(metin, @"(?<!\p{L})iptal") ? KargoDurumu.IptalEdildi
                : metin.Contains("dağıtım") ? KargoDurumu.Dagitimda
                : Regex.IsMatch(metin, @"(?<!\p{L})yolda(?!\p{L})|yoldaki") ? KargoDurumu.Yolda : null,
            CikisSehir = cikis,
            VarisSehir = varis,
            HerhangiSehir = herhangi,
            Gecikti = Regex.IsMatch(metin, @"gecikme(yen|miş|di)") ? false
                : Regex.IsMatch(metin, @"gecik(en|miş|ti|me)|geç kalan") ? true : null
        };
    }
}
