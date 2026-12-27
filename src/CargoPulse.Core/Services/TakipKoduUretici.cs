using System.Security.Cryptography;

namespace CargoPulse.Core.Services;

/// <summary>Barkoda uygun takip kodu üretir: CP + yyMMdd + 6 karakter. Örnek: CP261227K7M2XR</summary>
public class TakipKoduUretici
{
    // Karışabilen 0/O ve 1/I karakterleri bilerek yok.
    private const string Alfabe = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public string Uret(DateTime tarih) =>
        "CP" + tarih.ToString("yyMMdd", System.Globalization.CultureInfo.InvariantCulture)
             + RandomNumberGenerator.GetString(Alfabe, 6);
}
