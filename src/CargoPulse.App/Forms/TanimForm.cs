using System.ComponentModel;
using CargoPulse.Core.Domain.Interfaces;
using CargoPulse.Core.Services;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace CargoPulse.App.Forms;

/// <summary>Şube, kurye ve müşteri için tek generic düzenleme penceresi. Hücreler tablo üzerinde düzenlenir.</summary>
[DesignerCategory("Code")]
public class TanimForm<T> : XtraForm where T : class, IVarlik, new()
{
    private readonly KayitServisi<T> _servis;
    private readonly GridControl _grid;
    private readonly GridView _view;
    private readonly HashSet<T> _degisenler = [];
    private BindingList<T> _kayitlar = [];

    public TanimForm(string baslik, KayitServisi<T> servis, Action<GridControl, GridView> kolonlariKur)
    {
        _servis = servis;
        Text = baslik;
        IconOptions.SvgImage = Ikonlar.Getir("logo", Tema.Vurgu);
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(820, 500);

        (_grid, _view) = Kontroller.Tablo(duzenlenebilir: true);
        kolonlariKur(_grid, _view);
        _view.CellValueChanged += (_, e) =>
        {
            if (_view.GetRow(e.RowHandle) is T kayit) _degisenler.Add(kayit);
        };

        var dugmeler = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 60, Padding = new Padding(12, 9, 12, 8), BackColor = Tema.Zemin };
        dugmeler.Controls.Add(Dugme("Yeni", "ekle", Yeni));
        dugmeler.Controls.Add(Dugme("Kaydet", "kaydet", () => Kaydet(), anaEylem: true));
        dugmeler.Controls.Add(Dugme("Sil", "sil", Sil));
        Controls.Add(_grid);
        Controls.Add(dugmeler);

        FormClosing += (_, e) =>
        {
            DuzenlemeyiBitir();
            if (_degisenler.Count == 0) return;
            DialogResult cevap = XtraMessageBox.Show("Kaydedilmemiş değişiklikler var. Kaydedilsin mi?", Text,
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            e.Cancel = cevap == DialogResult.Cancel || (cevap == DialogResult.Yes && !Kaydet());
        };
        Yukle();
    }

    private static SimpleButton Dugme(string yazi, string ikon, Action tikla, bool anaEylem = false)
    {
        SimpleButton dugme = Tema.Dugme(yazi, ikon, anaEylem);
        dugme.Click += (_, _) => Hata.Yakala(tikla);
        return dugme;
    }

    private void Yukle()
    {
        _degisenler.Clear();
        _kayitlar = new BindingList<T>(_servis.Listele());
        _grid.DataSource = _kayitlar;
    }

    private void Yeni()
    {
        var kayit = new T();
        _kayitlar.Add(kayit);
        _degisenler.Add(kayit);
        _view.FocusedRowHandle = _view.GetRowHandle(_kayitlar.Count - 1);
        _view.Focus();
    }

    private bool Kaydet()
    {
        DuzenlemeyiBitir();
        return Hata.Yakala(() =>
        {
            foreach (T kayit in _degisenler.ToList())
            {
                _servis.Kaydet(kayit);
                _degisenler.Remove(kayit); // Sonraki kayıtta hata olursa bu kayıt ikinci kez yazılmaz.
            }
            Yukle();
        });
    }

    private void Sil()
    {
        if (_view.GetFocusedRow() is not T kayit) return;
        if (kayit.Id == 0)
        {
            _kayitlar.Remove(kayit);
            _degisenler.Remove(kayit);
            return;
        }
        if (XtraMessageBox.Show("Seçili kayıt silinsin mi?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            != DialogResult.Yes) return;

        _servis.Sil(kayit.Id);
        _kayitlar.Remove(kayit);
        _degisenler.Remove(kayit);
    }

    private void DuzenlemeyiBitir()
    {
        _view.CloseEditor();
        _view.UpdateCurrentRow();
    }
}
