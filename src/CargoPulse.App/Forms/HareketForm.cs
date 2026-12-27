using System.ComponentModel;
using CargoPulse.Core.Domain.Enums;
using CargoPulse.Core.Services;
using DevExpress.XtraEditors;

namespace CargoPulse.App.Forms;

/// <summary>Durum güncelleme veya durumu değiştirmeden not ekleme penceresi.</summary>
[DesignerCategory("Code")]
public class HareketForm : DiyalogForm
{
    private readonly UygulamaServisleri _servisler;
    private readonly KargoSatiri _satir;
    private readonly bool _durumDegisecek;

    private readonly LookUpEdit _durum = Kontroller.SecimKutusu();
    private readonly LookUpEdit _sube = Kontroller.SecimKutusu();
    private readonly MemoEdit _aciklama = new();

    public HareketForm(UygulamaServisleri servisler, KargoSatiri satir, bool durumDegisecek)
        : base($"{(durumDegisecek ? "Durum güncelle" : "Hareket notu ekle")}: {satir.TakipKodu}")
    {
        _servisler = servisler;
        _satir = satir;
        _durumDegisecek = durumDegisecek;

        if (durumDegisecek)
        {
            // Yalnızca kurallara uygun durumlar listelenir.
            _durum.Doldur(satir.Kargo.GecilebilirDurumlar.Select(d => new Secenek<KargoDurumu>(d, d.Ad())));
            AlanEkle("Yeni durum", _durum);
        }
        _sube.Doldur(servisler.Subeler.Listele().Select(s => new Secenek<int>(s.SubeId, $"{s.Ad} ({s.Sehir})")));
        _sube.EditValue = satir.Kargo.Hareketler.MaxBy(h => h.Tarih)?.SubeId ?? satir.Kargo.CikisSubeId;
        AlanEkle("Şube", _sube);
        AlanEkle("Açıklama", _aciklama, yukseklik: 90);
    }

    protected override void Kaydet()
    {
        int subeId = _sube.Deger<int>("Şube");
        if (_durumDegisecek)
            _servisler.Kargolar.DurumGuncelle(_satir.KargoId, _durum.Deger<KargoDurumu>("Yeni durum"), subeId, _aciklama.Text);
        else
            _servisler.Kargolar.NotEkle(_satir.KargoId, subeId, _aciklama.Text);
    }
}
