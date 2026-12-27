using CargoPulse.Core.Domain.Entities;
using CargoPulse.Core.Domain.Enums;

namespace CargoPulse.Core.Services;

/// <summary>GridControl'de ve raporda gösterilen, hesaplanmış alanları hazır satır.</summary>
public class KargoSatiri
{
    public KargoSatiri(KargoBase kargo, double mesafeKm, DateTime simdi)
    {
        Kargo = kargo;
        MesafeKm = mesafeKm;
        SonTeslim = kargo.SonTeslimTarihi(mesafeKm);
        Gecikti = kargo.GeciktiMi(mesafeKm, simdi);
        SonRisk = kargo.AiAnalizleri.MaxBy(a => a.Tarih)?.RiskSeviyesi;
    }

    public KargoBase Kargo { get; }
    public int KargoId => Kargo.KargoId;
    public string TakipKodu => Kargo.TakipKodu;
    public string Tur => Kargo.Tur.Ad();
    public string Durum => Kargo.Durum.Ad();
    public string Musteri => Kargo.Musteri?.AdSoyad ?? "";
    public string CikisSehir => Kargo.CikisSube?.Sehir ?? "";
    public string VarisSehir => Kargo.VarisSube?.Sehir ?? "";
    public string Rota => $"{CikisSehir} → {VarisSehir}";
    public string CikisSube => Kargo.CikisSube?.Ad ?? "";
    public string VarisSube => Kargo.VarisSube?.Ad ?? "";
    public string Kurye => Kargo.Kurye?.AdSoyad ?? "";
    public decimal AgirlikKg => Kargo.AgirlikKg;
    public decimal Ucret => Kargo.Ucret;
    public DateTime OlusturmaTarihi => Kargo.OlusturmaTarihi;
    public double MesafeKm { get; }
    public DateTime SonTeslim { get; }
    public bool Gecikti { get; }
    public RiskSeviyesi? SonRisk { get; }
    public string Risk => SonRisk?.Ad() ?? "";
}
