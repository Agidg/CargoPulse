using CargoPulse.Core.AI;
using CargoPulse.Core.Data;
using CargoPulse.Core.Data.Repositories;
using CargoPulse.Core.Domain.Entities;
using CargoPulse.Core.Services;

namespace CargoPulse.App;

/// <summary>Bütün servislerin kurulduğu tek yer. Formlar ihtiyaç duyduklarını buradan alır.</summary>
public class UygulamaServisleri
{
    // HttpClient uygulama boyunca tek örnek olmalı; her istekte yenisini açmak bağlantıları tüketir.
    private static readonly HttpClient Http = AgIstemcisi.Olustur();

    public UygulamaServisleri()
    {
        string yol = VeritabaniKurulumu.VarsayilanYol();
        VeritabaniKurulumu.Hazirla(yol);

        Func<IVeriBirimi> veriAc = () => new EfVeriBirimi(yol);
        var mesafe = new MesafeServisi();

        Subeler = new KayitServisi<Sube>(veriAc);
        Kuryeler = new KayitServisi<Kurye>(veriAc);
        Musteriler = new KayitServisi<Musteri>(veriAc);
        Kargolar = new KargoServisi(veriAc, mesafe, new TakipKoduUretici());
        Simulator = new MaliyetSimulatoru(mesafe);
        Raporlar = new RaporServisi(Kargolar, Subeler);
        Ai = new KargoAiServisi(new GeminiIstemcisi(Http, AiAyarlari.OrtamdanOku), Kargolar);
    }

    public KayitServisi<Sube> Subeler { get; }
    public KayitServisi<Kurye> Kuryeler { get; }
    public KayitServisi<Musteri> Musteriler { get; }
    public KargoServisi Kargolar { get; }
    public MaliyetSimulatoru Simulator { get; }
    public RaporServisi Raporlar { get; }
    public IAiKargoAnalizServisi Ai { get; }
}
