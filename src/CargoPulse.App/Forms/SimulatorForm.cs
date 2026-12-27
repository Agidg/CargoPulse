using System.ComponentModel;
using CargoPulse.Core.Domain.Enums;
using CargoPulse.Core.Domain.Exceptions;
using CargoPulse.Core.Services;
using DevExpress.XtraEditors;

namespace CargoPulse.App.Forms;

/// <summary>Kayıt açmadan teslim süresi, ücret ve kâr/zarar tahmini.</summary>
[DesignerCategory("Code")]
public class SimulatorForm : DiyalogForm
{
    private readonly MaliyetSimulatoru _simulator;
    private readonly LookUpEdit _tur = Kontroller.SecimKutusu();
    private readonly SpinEdit _agirlik = Kontroller.AgirlikKutusu();
    private readonly ComboBoxEdit _cikis = Kontroller.ListeKutusu(MesafeServisi.Sehirler);
    private readonly ComboBoxEdit _varis = Kontroller.ListeKutusu(MesafeServisi.Sehirler);
    private readonly OzetKarti _ucret = new("Ücret", Tema.Yazi) { BackColor = Tema.Kart };
    private readonly OzetKarti _maliyet = new("Maliyet", Tema.Yazi) { BackColor = Tema.Kart };
    private readonly OzetKarti _kar = new("Kâr / zarar", Tema.Yesil) { BackColor = Tema.Kart, Margin = Padding.Empty };
    private readonly LabelControl _teslim = new() { AutoSizeMode = LabelAutoSizeMode.None };
    private readonly LabelControl _uyari = new() { AutoSizeMode = LabelAutoSizeMode.None };

    public SimulatorForm(MaliyetSimulatoru simulator) : base("SLA ve maliyet simülatörü", "Kapat", vazgecGoster: false)
    {
        _simulator = simulator;
        _tur.Doldur(Kontroller.Turler());
        _tur.EditValue = KargoTuru.Standart;
        _agirlik.EditValue = 5m;
        _cikis.EditValue = "İstanbul";
        _varis.EditValue = "Ankara";

        AlanEkle("Kargo türü", _tur);
        AlanEkle("Ağırlık (kg)", _agirlik);
        AlanEkle("Çıkış şehri", _cikis);
        AlanEkle("Varış şehri", _varis);
        AlanEkle("Teslim süresi", _teslim);
        ClientSize = new Size(640, 200);
        var kartlar = new TableLayoutPanel { ColumnCount = 3, RowCount = 1 };
        kartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        foreach (OzetKarti kart in new[] { _ucret, _maliyet, _kar })
        {
            kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));
            kartlar.Controls.Add(kart);
        }
        AlanEkle("Sonuç", kartlar, yukseklik: 84);
        AlanEkle("Değerlendirme", _uyari, yukseklik: 40);

        foreach (BaseEdit kutu in new BaseEdit[] { _tur, _agirlik, _cikis, _varis })
            kutu.EditValueChanged += (_, _) => Hesapla();
        Hesapla();
    }

    protected override void Kaydet() { } // Kaydedilecek bir şey yok, pencere kapanır.

    private void Hesapla()
    {
        if (_tur.EditValue is not KargoTuru tur) return;

        SimulasyonSonucu s;
        try
        {
            s = _simulator.Hesapla(tur, _agirlik.Value, _cikis.Text, _varis.Text);
        }
        catch (KargoKuralException ex)
        {
            // Kullanıcı ağırlığı yazarken geçici olarak geçersiz olabilir.
            _teslim.Text = string.Empty;
            foreach (OzetKarti kart in new[] { _ucret, _maliyet, _kar }) kart.Goster("-");
            _uyari.Text = ex.Message;
            return;
        }

        Color renk = s.KarZarar < 0 ? Tema.Kirmizi : Tema.Yesil;
        _teslim.Text = $"{s.Sla.TotalHours:N0} saat, en geç {s.TahminiTeslim:dd.MM.yyyy HH:mm} (yaklaşık {s.MesafeKm:N0} km)";
        _ucret.Goster($"{s.Ucret:N2} TL");
        _maliyet.Goster($"{s.Maliyet:N2} TL");
        _kar.Goster($"{s.KarZarar:N2} TL", renk);
        _uyari.Text = s.Uyari;
        _uyari.Appearance.ForeColor = s.KarZarar < 0 ? renk : Tema.Yazi;
    }
}
