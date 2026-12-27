using CargoPulse.Core.Domain.Enums;

namespace CargoPulse.Core.AI;

public record RiskAnalizSonucu(RiskSeviyesi Seviye, string Ozet, string Aksiyon);

/// <param name="FiltreOzeti">Sorudan çıkarılan ölçütler; kullanıcı neye bakıldığını görebilsin diye.</param>
public record AsistanYaniti(string Metin, string FiltreOzeti, int KayitSayisi);

public interface IAiKargoAnalizServisi
{
    /// <summary>Hareket notlarından gecikme/hasar riskini sınıflandırır ve sonucu veritabanına kaydeder.</summary>
    Task<RiskAnalizSonucu> RiskAnaliziYapAsync(int kargoId, CancellationToken iptal = default);

    /// <summary>Doğal dildeki soruyu kargo kayıtlarına dayanarak yanıtlar.</summary>
    Task<AsistanYaniti> SoruSorAsync(string soru, CancellationToken iptal = default);
}
