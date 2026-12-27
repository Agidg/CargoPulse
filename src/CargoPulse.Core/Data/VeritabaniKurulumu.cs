using CargoPulse.Core.Data.Repositories;
using CargoPulse.Core.Domain.Entities;
using CargoPulse.Core.Domain.Enums;

namespace CargoPulse.Core.Data;

public static class VeritabaniKurulumu
{
    /// <summary>C:\Users\...\AppData\Local\CargoPulse\cargopulse.db</summary>
    public static string VarsayilanYol()
    {
        string klasor = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CargoPulse");
        Directory.CreateDirectory(klasor);
        return Path.Combine(klasor, "cargopulse.db");
    }

    /// <summary>Veritabanı yoksa oluşturur; boşsa örnek kayıtları ekler.</summary>
    public static void Hazirla(string yol)
    {
        using (var db = new CargoPulseDbContext(yol))
            db.Database.EnsureCreated();

        using var veri = new EfVeriBirimi(yol);
        if (veri.Repository<Sube>().Listele().Count == 0)
            OrnekVeriYukle(veri, DateTime.Now);
    }

    /// <summary>Demo için kurgusal kayıtlar. Tarihler "şimdi"ye göredir, böylece her gün geciken kargo bulunur.</summary>
    public static void OrnekVeriYukle(IVeriBirimi veri, DateTime simdi)
    {
        List<Sube> subeler =
        [
            new() { Ad = "Kadıköy Şubesi", Sehir = "İstanbul" },
            new() { Ad = "Çankaya Şubesi", Sehir = "Ankara" },
            new() { Ad = "Bornova Şubesi", Sehir = "İzmir" },
            new() { Ad = "Elazığ Merkez Şubesi", Sehir = "Elazığ" },
            new() { Ad = "Muratpaşa Şubesi", Sehir = "Antalya" }
        ];
        subeler.ForEach(veri.Repository<Sube>().Ekle);

        List<Musteri> musteriler =
        [
            new() { AdSoyad = "Örnek Müşteri Ayşe", Telefon = "0555 000 00 01", Adres = "Örnek Mah. 1. Sok. No: 1" },
            new() { AdSoyad = "Örnek Müşteri Mehmet", Telefon = "0555 000 00 02", Adres = "Örnek Mah. 2. Sok. No: 2" },
            new() { AdSoyad = "Deneme Ticaret Ltd.", Telefon = "0555 000 00 03", Adres = "Örnek Sanayi Sitesi No: 3" },
            new() { AdSoyad = "Örnek Müşteri Zeynep", Telefon = "0555 000 00 04", Adres = "Örnek Cad. No: 4" }
        ];
        musteriler.ForEach(veri.Repository<Musteri>().Ekle);
        veri.Kaydet(); // Kimlik numaraları bu satırdan sonra oluşur.

        int ist = subeler[0].SubeId, ank = subeler[1].SubeId, izm = subeler[2].SubeId,
            ela = subeler[3].SubeId, ant = subeler[4].SubeId;
        int m1 = musteriler[0].MusteriId, m2 = musteriler[1].MusteriId,
            m3 = musteriler[2].MusteriId, m4 = musteriler[3].MusteriId;

        List<Kurye> kuryeler =
        [
            new() { AdSoyad = "Kurye Ali", AracTipi = "Motosiklet", SubeId = ist },
            new() { AdSoyad = "Kurye Burak", AracTipi = "Kamyonet", SubeId = ank },
            new() { AdSoyad = "Kurye Ceren", AracTipi = "Motosiklet", SubeId = izm },
            new() { AdSoyad = "Kurye Deniz", AracTipi = "Kamyonet", SubeId = ela },
            new() { AdSoyad = "Kurye Emre", AracTipi = "Motosiklet", SubeId = ant }
        ];
        kuryeler.ForEach(veri.Repository<Kurye>().Ekle);
        veri.Kaydet();

        DateTime Once(double gun) => simdi.AddDays(-gun);
        var mesafe = new Services.MesafeServisi();
        string Sehir(int id) => subeler.First(s => s.SubeId == id).Sehir;

        void Ekle(KargoBase kargo, params (KargoDurumu? Durum, int Sube, string Not, double GunOnce)[] adimlar)
        {
            kargo.UcretiBelirle(mesafe.Hesapla(Sehir(kargo.CikisSubeId), Sehir(kargo.VarisSubeId)));
            kargo.HareketEkle(kargo.CikisSubeId, "Kargo kaydı oluşturuldu.", kargo.OlusturmaTarihi);
            if (adimlar.Any(a => a.Durum == KargoDurumu.Dagitimda))
                kargo.KuryeAta(kuryeler.First(k => k.SubeId == kargo.VarisSubeId).KuryeId);
            foreach (var (durum, sube, not, gunOnce) in adimlar)
            {
                if (durum is KargoDurumu yeni) kargo.DurumGuncelle(yeni, sube, not, Once(gunOnce));
                else kargo.HareketEkle(sube, not, Once(gunOnce));
            }
            veri.Kargolar.Ekle(kargo);
        }

        const KargoDurumu subede = KargoDurumu.Subede, yolda = KargoDurumu.Yolda,
            dagitimda = KargoDurumu.Dagitimda, teslim = KargoDurumu.TeslimEdildi;

        // Geciken ekspres, İstanbul çıkışlı: demo sorusunun cevabı
        Ekle(new EkspresKargo("CPDEMO0001", 3.5m, m1, ist, ela, Once(4)),
            (subede, ist, "Şubeye kabul edildi.", 3.9), (yolda, ist, "Transfer aracına yüklendi.", 3.5),
            (null, ank, "Yoğun kar nedeniyle araç Ankara aktarmada bekletiliyor.", 2.5),
            (null, ank, "Yol hâlâ kapalı, yeni çıkış saati belirsiz.", 1.2));
        Ekle(new EkspresKargo("CPDEMO0002", 12m, m3, ist, ank, Once(3)),
            (subede, ist, "Şubeye kabul edildi.", 2.9), (yolda, ist, "Ankara aracına yüklendi.", 2.6),
            (null, ank, "Koli köşesi ezik ve ıslak geldi, içerik kontrol edilecek.", 2.0));
        Ekle(new EkspresKargo("CPDEMO0003", 1.2m, m2, izm, ist, Once(0.4)),
            (subede, izm, "Şubeye kabul edildi.", 0.35), (yolda, izm, "Gece hattına yüklendi.", 0.2));
        Ekle(new StandartKargo("CPDEMO0004", 8m, m3, ank, ela, Once(6)),
            (subede, ank, "Şubeye kabul edildi.", 5.8), (yolda, ank, "Elazığ aracına yüklendi.", 5.5),
            (subede, ela, "Varış şubesine ulaştı.", 4.8), (dagitimda, ela, "Dağıtıma çıktı.", 4.5),
            (null, ela, "Adreste kimse yok, haber notu bırakıldı.", 4.3),
            (subede, ela, "Şubeye geri getirildi, müşteriye ulaşılamıyor.", 4.0));
        Ekle(new StandartKargo("CPDEMO0005", 5m, m4, ist, ank, Once(3)),
            (subede, ist, "Şubeye kabul edildi.", 2.9), (yolda, ist, "Yola çıktı.", 2.7),
            (subede, ank, "Varış şubesine ulaştı.", 2.2), (dagitimda, ank, "Dağıtıma çıktı.", 2.0),
            (teslim, ank, "Alıcıya teslim edildi.", 1.8));
        Ekle(new StandartKargo("CPDEMO0006", 22m, m1, ant, izm, Once(1)),
            (subede, ant, "Şubeye kabul edildi.", 0.9), (yolda, ant, "İzmir aracına yüklendi.", 0.6));
        Ekle(new IadeKargosu("CPDEMO0007", 4m, m2, ank, ist, Once(2)),
            (subede, ank, "İade kabul edildi. Sebep: ürün hasarlı çıkmış.", 1.9),
            (yolda, ank, "İstanbul aracına yüklendi.", 1.5));
        Ekle(new IadeKargosu("CPDEMO0008", 9m, m4, ela, izm, Once(9)),
            (subede, ela, "İade kabul edildi.", 8.8), (yolda, ela, "Yola çıktı.", 8.0),
            (null, ank, "Aktarma merkezinde etiketi okunamadı, elle ayrıldı.", 6.5));
        Ekle(new StandartKargo("CPDEMO0009", 2m, m3, izm, ant, Once(0.1)));
        Ekle(new EkspresKargo("CPDEMO0010", 25m, m3, ist, izm, Once(0.2)),
            (subede, ist, "Kırılacak eşya, dikkatli taşınmalı.", 0.1));

        veri.Kaydet();
    }
}
