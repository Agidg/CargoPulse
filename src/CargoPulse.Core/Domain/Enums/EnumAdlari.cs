namespace CargoPulse.Core.Domain.Enums;

/// <summary>Enum değerlerinin ekranda ve raporda görünen Türkçe adları.</summary>
public static class EnumAdlari
{
    public static string Ad(this KargoTuru tur) => tur switch
    {
        KargoTuru.Standart => "Standart",
        KargoTuru.Ekspres => "Ekspres",
        KargoTuru.Iade => "İade",
        _ => tur.ToString()
    };

    public static string Ad(this KargoDurumu durum) => durum switch
    {
        KargoDurumu.Olusturuldu => "Oluşturuldu",
        KargoDurumu.Subede => "Şubede",
        KargoDurumu.Yolda => "Yolda",
        KargoDurumu.Dagitimda => "Dağıtımda",
        KargoDurumu.TeslimEdildi => "Teslim edildi",
        KargoDurumu.IptalEdildi => "İptal edildi",
        _ => durum.ToString()
    };

    public static string Ad(this RiskSeviyesi seviye) => seviye switch
    {
        RiskSeviyesi.Dusuk => "Düşük",
        RiskSeviyesi.Orta => "Orta",
        RiskSeviyesi.Yuksek => "Yüksek",
        _ => seviye.ToString()
    };
}
