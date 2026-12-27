using System.ComponentModel;
using CargoPulse.Core.Services;
using DevExpress.XtraEditors;

namespace CargoPulse.App.Forms;

[DesignerCategory("Code")]
public class RaporSecimForm : DiyalogForm
{
    private readonly UygulamaServisleri _servisler;
    private readonly LookUpEdit _sube = Kontroller.SecimKutusu();
    private readonly DateEdit _gun = new() { DateTime = DateTime.Today };
    private ManifestVerisi? _veri;

    private RaporSecimForm(UygulamaServisleri servisler) : base("Günlük şube manifestosu", "Raporla")
    {
        _servisler = servisler;
        _sube.Doldur(servisler.Subeler.Listele().Select(s => new Secenek<int>(s.SubeId, $"{s.Ad} ({s.Sehir})")));
        AlanEkle("Çıkış şubesi", _sube);
        AlanEkle("Gün", _gun);
    }

    /// <summary>Pencereyi açar; vazgeçilirse null döner.</summary>
    public static ManifestVerisi? Sor(IWin32Window sahip, UygulamaServisleri servisler)
    {
        using var form = new RaporSecimForm(servisler);
        return form.ShowDialog(sahip) == DialogResult.OK ? form._veri : null;
    }

    protected override void Kaydet() =>
        _veri = _servisler.Raporlar.GunlukManifest(_sube.Deger<int>("Çıkış şubesi"), _gun.DateTime);
}
