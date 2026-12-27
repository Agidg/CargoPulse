using System.Globalization;
using System.Text.RegularExpressions;
using CargoPulse.Core.Domain.Enums;
using CargoPulse.Core.Domain.Exceptions;
using CargoPulse.Core.Domain.Interfaces;

namespace CargoPulse.Core.Domain.Entities;

/// <summary>
/// Tüm kargo türlerinin ortak atası. abstract olduğu için "new KargoBase()" yazılamaz;
/// yalnızca StandartKargo, EkspresKargo ve IadeKargosu üretilebilir.
/// </summary>
public abstract class KargoBase : IUcretHesaplanabilir, IRaporlanabilir
{
    public const decimal AzamiAgirlikKg = 100m;

    // Hangi durumdan hangi durumlara geçilebilir?
    // Listede anahtarı olmayan durumlar (TeslimEdildi, IptalEdildi) son durumdur.
    private static readonly Dictionary<KargoDurumu, KargoDurumu[]> GecerliGecisler = new()
    {
        [KargoDurumu.Olusturuldu] = [KargoDurumu.Subede, KargoDurumu.IptalEdildi],
        [KargoDurumu.Subede] = [KargoDurumu.Yolda, KargoDurumu.Dagitimda, KargoDurumu.IptalEdildi],
        [KargoDurumu.Yolda] = [KargoDurumu.Subede],
        [KargoDurumu.Dagitimda] = [KargoDurumu.TeslimEdildi, KargoDurumu.Subede]
    };

    // Kapsülleme: listeler dışarıya salt okunur açılır, ekleme yalnızca metotlarla yapılır.
    private readonly List<KargoHareketi> _hareketler = [];
    private readonly List<AiAnalizKaydi> _aiAnalizleri = [];

    /// <summary>EF Core kaydı veritabanından okurken kullanır.</summary>
    protected KargoBase() { }

    protected KargoBase(
        KargoTuru tur, string takipKodu, decimal agirlikKg,
        int musteriId, int cikisSubeId, int varisSubeId, DateTime? olusturmaTarihi)
    {
        Tur = tur;
        Durum = KargoDurumu.Olusturuldu;
        OlusturmaTarihi = olusturmaTarihi ?? DateTime.Now;
        TakipKodu = TakipKodunuDogrula(takipKodu);
        MusteriDegistir(musteriId);
        AgirlikGuncelle(agirlikKg);
        RotaGuncelle(cikisSubeId, varisSubeId);
    }

    // ---- Özellikler: dışarıdan okunur, yalnızca sınıfın kendi metotlarıyla değişir ----
    public int KargoId { get; private set; }
    public string TakipKodu { get; private set; } = string.Empty;
    public KargoTuru Tur { get; private set; }
    public KargoDurumu Durum { get; private set; }
    public decimal AgirlikKg { get; private set; }
    public decimal Ucret { get; private set; }
    public int MusteriId { get; private set; }
    public int CikisSubeId { get; private set; }
    public int VarisSubeId { get; private set; }
    public int? KuryeId { get; private set; } // Kurye sonradan atanır, bu yüzden boş olabilir.
    public DateTime OlusturmaTarihi { get; private set; }

    // ---- İlişkili kayıtlar (EF Core doldurur) ----
    public Musteri? Musteri { get; private set; }
    public Sube? CikisSube { get; private set; }
    public Sube? VarisSube { get; private set; }
    public Kurye? Kurye { get; private set; }
    public IReadOnlyCollection<KargoHareketi> Hareketler => _hareketler;
    public IReadOnlyCollection<AiAnalizKaydi> AiAnalizleri => _aiAnalizleri;

    /// <summary>Kargo hâlâ süreçte mi? (teslim veya iptal edilmemiş)</summary>
    public bool AktifMi => Durum is not (KargoDurumu.TeslimEdildi or KargoDurumu.IptalEdildi);

    /// <summary>Şu anki durumdan geçilebilecek durumlar; bitmiş kargoda boştur.</summary>
    public IReadOnlyList<KargoDurumu> GecilebilirDurumlar => GecerliGecisler.GetValueOrDefault(Durum) ?? [];

    // ---- Türeyen sınıfların doldurmak zorunda olduğu tarife bilgileri ----
    protected abstract decimal TabanUcret { get; }
    protected abstract decimal KgBasinaUcret { get; }
    protected abstract decimal KmBasinaUcret { get; }

    /// <summary>Her tür kendi teslim süresini hesaplar (çok biçimlilik).</summary>
    protected abstract TimeSpan SlaHesapla(double mesafeKm);

    /// <summary>Türe özel ek ücret veya indirim. Varsayılan: değişiklik yok.</summary>
    protected virtual decimal UcretiAyarla(decimal hamUcret) => hamUcret;

    // ---- IUcretHesaplanabilir ----
    public decimal UcretHesapla(double mesafeKm)
    {
        MesafeDogrula(mesafeKm);

        // İskelet burada sabit, ayrıntılar türeyen sınıfta: Template Method deseni.
        decimal hamUcret = TabanUcret
                         + AgirlikKg * KgBasinaUcret
                         + (decimal)mesafeKm * KmBasinaUcret;

        return Math.Round(UcretiAyarla(hamUcret), 2, MidpointRounding.AwayFromZero);
    }

    public TimeSpan SlaSuresiHesapla(double mesafeKm)
    {
        MesafeDogrula(mesafeKm);
        return SlaHesapla(mesafeKm);
    }

    /// <summary>SLA'ya göre en geç teslim tarihi.</summary>
    public DateTime SonTeslimTarihi(double mesafeKm) => OlusturmaTarihi + SlaSuresiHesapla(mesafeKm);

    /// <summary>
    /// Aktif kargoda şu ana, teslim edilmiş kargoda teslim anına bakar. İptal edilen kargo gecikmiş sayılmaz.
    /// </summary>
    public bool GeciktiMi(double mesafeKm, DateTime simdi)
    {
        if (Durum == KargoDurumu.IptalEdildi) return false;

        DateTime bitis = Durum == KargoDurumu.TeslimEdildi && _hareketler.Count > 0
            ? _hareketler.Max(h => h.Tarih)
            : simdi;
        return bitis > SonTeslimTarihi(mesafeKm);
    }

    // ---- IRaporlanabilir ----
    public virtual string RaporOzeti() =>
        string.Create(CultureInfo.GetCultureInfo("tr-TR"),
            $"{TakipKodu} | {Tur.Ad()} | {Durum.Ad()} | {AgirlikKg:N2} kg | {Ucret:N2} TL");

    // ---- Davranışlar ----
    /// <summary>Ücreti hesaplar ve kargoya yazar.</summary>
    public void UcretiBelirle(double mesafeKm) => Ucret = UcretHesapla(mesafeKm);

    /// <summary>Ağırlık değişirse ücret eskir; ardından UcretiBelirle çağrılmalıdır.</summary>
    public void AgirlikGuncelle(decimal agirlikKg)
    {
        YeniKayitOlmali();
        if (agirlikKg <= 0 || agirlikKg > AzamiAgirlikKg)
            throw new KargoKuralException($"Ağırlık 0'dan büyük ve en fazla {AzamiAgirlikKg:0} kg olmalıdır.");
        AgirlikKg = agirlikKg;
    }

    /// <summary>Rota değişirse ücret eskir; ardından UcretiBelirle çağrılmalıdır.</summary>
    public void RotaGuncelle(int cikisSubeId, int varisSubeId)
    {
        YeniKayitOlmali();
        KimlikDogrula(cikisSubeId, "Çıkış şubesi");
        KimlikDogrula(varisSubeId, "Varış şubesi");
        if (cikisSubeId == varisSubeId)
            throw new KargoKuralException("Çıkış ve varış şubesi aynı olamaz.");

        CikisSubeId = cikisSubeId;
        VarisSubeId = varisSubeId;
    }

    public void MusteriDegistir(int musteriId)
    {
        YeniKayitOlmali();
        MusteriId = KimlikDogrula(musteriId, "Müşteri");
    }

    public void KuryeAta(int kuryeId)
    {
        if (!AktifMi)
            throw new KargoKuralException("Tamamlanmış kargoya kurye atanamaz.");
        KuryeId = KimlikDogrula(kuryeId, "Kurye");
    }

    /// <summary>Durumu değiştirmeden not düşer (ör. "Paket ıslanmış").</summary>
    public void HareketEkle(int subeId, string aciklama, DateTime? tarih = null) =>
        _hareketler.Add(new KargoHareketi(subeId, aciklama, tarih));

    /// <summary>Yapay zeka analizinin sonucunu kargoya ekler.</summary>
    public void AnalizEkle(RiskSeviyesi seviye, string ozet, string aksiyon) =>
        _aiAnalizleri.Add(new AiAnalizKaydi(seviye, ozet, aksiyon));

    /// <summary>Durumu kurallara göre değiştirir ve değişikliği hareket olarak kaydeder.</summary>
    public void DurumGuncelle(KargoDurumu yeniDurum, int subeId, string aciklama, DateTime? tarih = null)
    {
        if (!GecilebilirDurumlar.Contains(yeniDurum))
            throw new KargoKuralException($"Kargo '{Durum.Ad()}' durumundan '{yeniDurum.Ad()}' durumuna geçirilemez.");

        // Önce hareket: açıklama geçersizse durum da değişmemiş olur.
        HareketEkle(subeId, aciklama, tarih);
        Durum = yeniDurum;
    }

    // ---- Doğrulama yardımcıları ----
    private void YeniKayitOlmali()
    {
        if (Durum != KargoDurumu.Olusturuldu)
            throw new KargoKuralException("Müşteri, ağırlık ve rota yalnızca kargo yola çıkmadan önce değiştirilebilir.");
    }

    private static string TakipKodunuDogrula(string takipKodu)
    {
        // Invariant şart: Türkçe kültürde "i".ToUpper() "İ" üretir ve barkodu bozar.
        string kod = (takipKodu ?? string.Empty).Trim().ToUpperInvariant();
        if (!Regex.IsMatch(kod, @"\A[A-Z0-9]{8,20}\z"))
            throw new KargoKuralException("Takip kodu 8-20 karakter olmalı, yalnızca A-Z ve 0-9 içermelidir.");
        return kod;
    }

    private static int KimlikDogrula(int id, string alanAdi) =>
        id > 0 ? id : throw new KargoKuralException($"{alanAdi} seçilmelidir.");

    private static void MesafeDogrula(double mesafeKm)
    {
        if (!double.IsFinite(mesafeKm) || mesafeKm <= 0 || mesafeKm > 3000)
            throw new KargoKuralException("Mesafe 0'dan büyük ve en fazla 3000 km olmalıdır.");
    }
}
