using System.ComponentModel;
using CargoPulse.Core.Domain.Entities;
using CargoPulse.Core.Domain.Enums;
using CargoPulse.Core.Domain.Exceptions;
using CargoPulse.Core.Services;
using DevExpress.XtraEditors;

namespace CargoPulse.App.Forms;

/// <summary>Yeni kargo ekleme ve mevcut kargoyu düzenleme penceresi.</summary>
[DesignerCategory("Code")]
public class KargoForm : DiyalogForm
{
    private readonly UygulamaServisleri _servisler;
    private readonly KargoSatiri? _mevcut;
    private readonly List<Sube> _subeler;
    private readonly List<Kurye> _kuryeler;

    private string? _olusanTakipKodu;

    private readonly LookUpEdit _tur = Kontroller.SecimKutusu();
    private readonly LookUpEdit _musteri = Kontroller.SecimKutusu();
    private readonly LookUpEdit _cikis = Kontroller.SecimKutusu();
    private readonly LookUpEdit _varis = Kontroller.SecimKutusu();
    private readonly LookUpEdit _kurye = Kontroller.SecimKutusu();
    private readonly SpinEdit _agirlik = Kontroller.AgirlikKutusu();
    private readonly LabelControl _onizleme = new() { AutoSizeMode = LabelAutoSizeMode.None };

    public KargoForm(UygulamaServisleri servisler, KargoSatiri? mevcut = null)
        : base(mevcut is null ? "Yeni kargo" : $"Kargo düzenle: {mevcut.TakipKodu}")
    {
        _servisler = servisler;
        _mevcut = mevcut;
        _kuryeler = servisler.Kuryeler.Listele();

        // Pasif şubeye yeni kargo açılamaz; ama düzenlenen kargonun eski şubesi listede kalır.
        _subeler = servisler.Subeler.Listele()
            .Where(s => s.AktifMi || s.SubeId == mevcut?.Kargo.CikisSubeId || s.SubeId == mevcut?.Kargo.VarisSubeId)
            .ToList();

        _tur.Doldur(Kontroller.Turler());
        _musteri.Doldur(servisler.Musteriler.Listele().Select(m => new Secenek<int>(m.MusteriId, m.AdSoyad)));
        var subeSecenekleri = _subeler.Select(s => new Secenek<int>(s.SubeId, $"{s.Ad} ({s.Sehir})")).ToList();
        _cikis.Doldur(subeSecenekleri);
        _varis.Doldur(subeSecenekleri);

        AlanEkle("Kargo türü", _tur);
        AlanEkle("Müşteri", _musteri);
        AlanEkle("Çıkış şubesi", _cikis);
        AlanEkle("Varış şubesi", _varis);
        AlanEkle("Kurye", _kurye);
        AlanEkle("Ağırlık (kg)", _agirlik);
        AlanEkle("Tahmini ücret", _onizleme);
        _onizleme.Appearance.Font = Tema.Kalin;
        _onizleme.Appearance.ForeColor = Tema.Vurgu;

        if (mevcut is null)
        {
            _tur.EditValue = KargoTuru.Standart;
        }
        else
        {
            KargoBase k = mevcut.Kargo;
            _tur.EditValue = k.Tur;
            _musteri.EditValue = k.MusteriId;
            _cikis.EditValue = k.CikisSubeId;
            _varis.EditValue = k.VarisSubeId;
            _agirlik.EditValue = k.AgirlikKg;
            _tur.Enabled = false; // Tür nesnenin sınıfıdır, sonradan değişmez.
            _musteri.Enabled = _cikis.Enabled = _varis.Enabled = _agirlik.Enabled = k.Durum == KargoDurumu.Olusturuldu;
        }

        KuryeleriYenile();
        _kurye.EditValue = mevcut?.Kargo.KuryeId ?? 0;
        OnizlemeyiYenile();

        _cikis.EditValueChanged += (_, _) => { KuryeleriYenile(); OnizlemeyiYenile(); };
        _varis.EditValueChanged += (_, _) => { KuryeleriYenile(); OnizlemeyiYenile(); };
        _tur.EditValueChanged += (_, _) => OnizlemeyiYenile();
        _agirlik.EditValueChanged += (_, _) => OnizlemeyiYenile();
    }

    /// <summary>Yeni kayıt eklendiyse takip kodu; ana ekran bu kargoyu seçili getirir.</summary>
    public string? OlusanTakipKodu => _olusanTakipKodu;

    protected override void Kaydet()
    {
        int kuryeId = _kurye.EditValue is int id ? id : 0;
        var girdi = new KargoGirdisi(
            _tur.Deger<KargoTuru>("Kargo türü"), _agirlik.Value, _musteri.Deger<int>("Müşteri"),
            _cikis.Deger<int>("Çıkış şubesi"), _varis.Deger<int>("Varış şubesi"), kuryeId == 0 ? null : kuryeId);

        if (_mevcut is null)
        {
            _olusanTakipKodu = _servisler.Kargolar.Ekle(girdi);
            XtraMessageBox.Show($"Kargo oluşturuldu.\nTakip kodu: {_olusanTakipKodu}", "CargoPulse");
        }
        else
        {
            _servisler.Kargolar.Guncelle(_mevcut.KargoId, girdi);
        }
    }

    // Yalnızca çıkış veya varış şubesinin kuryeleri listelenir.
    private void KuryeleriYenile()
    {
        var uygun = _kuryeler
            .Where(k => k.SubeId == _cikis.EditValue as int? || k.SubeId == _varis.EditValue as int?)
            .Select(k => new Secenek<int>(k.KuryeId, $"{k.AdSoyad} ({k.AracTipi})"))
            .ToList();
        if (_mevcut?.Kargo.KuryeId is null) uygun.Insert(0, new Secenek<int>(0, "Henüz atanmadı"));
        _kurye.Doldur(uygun);

        if (!uygun.Any(k => k.Deger == _kurye.EditValue as int?))
            _kurye.EditValue = uygun.Count > 0 ? uygun[0].Deger : null;
    }

    private void OnizlemeyiYenile()
    {
        Sube? cikis = _subeler.Find(s => s.SubeId == _cikis.EditValue as int?);
        Sube? varis = _subeler.Find(s => s.SubeId == _varis.EditValue as int?);
        if (cikis is null || varis is null || _tur.EditValue is not KargoTuru tur)
        {
            _onizleme.Text = "Şubeleri seçince hesaplanır";
            return;
        }

        try
        {
            SimulasyonSonucu s = _servisler.Simulator.Hesapla(tur, _agirlik.Value, cikis.Sehir, varis.Sehir);
            _onizleme.Text = $"{s.Ucret:N2} TL, {s.MesafeKm:N0} km, en geç {s.Sla.TotalHours:N0} saat";
        }
        catch (KargoKuralException ex)
        {
            _onizleme.Text = ex.Message;
        }
    }
}
