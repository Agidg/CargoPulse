using CargoPulse.Core.Domain.Exceptions;
using CargoPulse.Core.Domain.Interfaces;

namespace CargoPulse.Core.Domain.Entities;

public class Musteri : IVarlik
{
    public int MusteriId { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;

    int IVarlik.Id => MusteriId;

    public void Dogrula()
    {
        if (string.IsNullOrWhiteSpace(AdSoyad)) throw new KargoKuralException("Müşteri adı boş olamaz.");
        if ((Telefon ?? string.Empty).Count(char.IsAsciiDigit) is < 10 or > 13)
            throw new KargoKuralException("Telefon numarası 10-13 rakam içermelidir.");
        if (string.IsNullOrWhiteSpace(Adres)) throw new KargoKuralException("Müşteri adresi boş olamaz.");
    }
}
