namespace CargoPulse.Core.Domain.Interfaces;

public interface IUcretHesaplanabilir
{
    /// <summary>Verilen mesafe için kargo ücretini (TL) hesaplar.</summary>
    decimal UcretHesapla(double mesafeKm);

    /// <summary>Verilen mesafe için taahhüt edilen teslim süresini (SLA) hesaplar.</summary>
    TimeSpan SlaSuresiHesapla(double mesafeKm);
}
