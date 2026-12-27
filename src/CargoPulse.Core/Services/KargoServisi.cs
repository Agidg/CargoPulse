using CargoPulse.Core.Data.Repositories;
using CargoPulse.Core.Domain.Entities;
using CargoPulse.Core.Domain.Enums;
using CargoPulse.Core.Domain.Exceptions;

namespace CargoPulse.Core.Services;

/// <summary>Kargo iş akışı. Formlar veritabanına yalnızca servisler üzerinden erişir.</summary>
public class KargoServisi(Func<IVeriBirimi> veriAc, MesafeServisi mesafe, TakipKoduUretici kodUretici)
{
    public List<KargoSatiri> Listele(KargoFiltresi? filtre = null)
    {
        using IVeriBirimi veri = veriAc();
        DateTime simdi = DateTime.Now;
        return veri.Kargolar.Listele()
            .Select(k => new KargoSatiri(k, MesafeBul(k), simdi))
            .Where(s => filtre is null || filtre.UygunMu(s))
            .ToList();
    }

    public KargoSatiri Getir(int kargoId)
    {
        using IVeriBirimi veri = veriAc();
        KargoBase kargo = Bul(veri, kargoId);
        return new KargoSatiri(kargo, MesafeBul(kargo), DateTime.Now);
    }

    /// <summary>Yeni kargoyu kaydeder ve takip kodunu döndürür.</summary>
    public string Ekle(KargoGirdisi girdi)
    {
        using IVeriBirimi veri = veriAc();
        KargoBase kargo = KargoFabrikasi.Olustur(
            girdi.Tur, kodUretici.Uret(DateTime.Now), girdi.AgirlikKg,
            girdi.MusteriId, girdi.CikisSubeId, girdi.VarisSubeId);

        kargo.UcretiBelirle(MesafeBul(veri, girdi.CikisSubeId, girdi.VarisSubeId));
        KuryeAta(veri, kargo, girdi.KuryeId);
        kargo.HareketEkle(girdi.CikisSubeId, "Kargo kaydı oluşturuldu.");

        veri.Kargolar.Ekle(kargo);
        veri.Kaydet();
        return kargo.TakipKodu;
    }

    /// <summary>Kargo türü değiştirilemez, çünkü tür nesnenin sınıfını belirler.</summary>
    public void Guncelle(int kargoId, KargoGirdisi girdi)
    {
        using IVeriBirimi veri = veriAc();
        KargoBase kargo = Bul(veri, kargoId);
        if (girdi.Tur != kargo.Tur)
            throw new KargoKuralException("Kargo türü sonradan değiştirilemez. Kaydı silip yeniden oluşturun.");

        // Yola çıkmış kargoda yalnızca kurye değişebilir; diğer alanlar aynıysa dokunulmaz.
        if (girdi.MusteriId != kargo.MusteriId) kargo.MusteriDegistir(girdi.MusteriId);
        if (girdi.AgirlikKg != kargo.AgirlikKg || girdi.CikisSubeId != kargo.CikisSubeId
            || girdi.VarisSubeId != kargo.VarisSubeId)
        {
            kargo.AgirlikGuncelle(girdi.AgirlikKg);
            kargo.RotaGuncelle(girdi.CikisSubeId, girdi.VarisSubeId);
            kargo.UcretiBelirle(MesafeBul(veri, girdi.CikisSubeId, girdi.VarisSubeId));
        }
        if (girdi.KuryeId != kargo.KuryeId) KuryeAta(veri, kargo, girdi.KuryeId);
        veri.Kaydet();
    }

    public void DurumGuncelle(int kargoId, KargoDurumu yeniDurum, int subeId, string aciklama)
    {
        using IVeriBirimi veri = veriAc();
        KargoBase kargo = Bul(veri, kargoId);
        if (yeniDurum == KargoDurumu.Dagitimda && kargo.KuryeId is null)
            throw new KargoKuralException("Dağıtıma çıkmadan önce kargoya kurye atanmalıdır.");
        kargo.DurumGuncelle(yeniDurum, subeId, aciklama);
        veri.Kaydet();
    }

    public void NotEkle(int kargoId, int subeId, string aciklama)
    {
        using IVeriBirimi veri = veriAc();
        Bul(veri, kargoId).HareketEkle(subeId, aciklama);
        veri.Kaydet();
    }

    public void Sil(int kargoId)
    {
        using IVeriBirimi veri = veriAc();
        KargoBase kargo = Bul(veri, kargoId);
        if (kargo.Durum is not (KargoDurumu.Olusturuldu or KargoDurumu.IptalEdildi))
            throw new KargoKuralException("Yalnızca yeni oluşturulmuş veya iptal edilmiş kargo silinebilir.");
        veri.Kargolar.Sil(kargo);
        veri.Kaydet();
    }

    public void AnalizKaydet(int kargoId, RiskSeviyesi seviye, string ozet, string aksiyon)
    {
        using IVeriBirimi veri = veriAc();
        Bul(veri, kargoId).AnalizEkle(seviye, ozet, aksiyon);
        veri.Kaydet();
    }

    private static KargoBase Bul(IVeriBirimi veri, int kargoId) =>
        veri.Kargolar.Bul(kargoId) ?? throw new KargoKuralException("Kargo bulunamadı. Listeyi yenileyin.");

    private static void KuryeAta(IVeriBirimi veri, KargoBase kargo, int? kuryeId)
    {
        if (kuryeId is not int id) return;
        Kurye kurye = veri.Repository<Kurye>().Bul(id) ?? throw new KargoKuralException("Kurye bulunamadı.");
        if (kurye.SubeId != kargo.CikisSubeId && kurye.SubeId != kargo.VarisSubeId)
            throw new KargoKuralException("Kurye, çıkış veya varış şubesine bağlı olmalıdır.");
        kargo.KuryeAta(id);
    }

    private double MesafeBul(KargoBase k) => mesafe.Hesapla(k.CikisSube!.Sehir, k.VarisSube!.Sehir);

    private double MesafeBul(IVeriBirimi veri, int cikisId, int varisId)
    {
        Sube SubeBul(int id) => veri.Repository<Sube>().Bul(id) ?? throw new KargoKuralException("Şube bulunamadı.");
        return mesafe.Hesapla(SubeBul(cikisId).Sehir, SubeBul(varisId).Sehir);
    }
}
