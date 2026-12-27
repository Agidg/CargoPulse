using CargoPulse.Core.Domain.Enums;
using CargoPulse.Core.Domain.Exceptions;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

namespace CargoPulse.App.Forms;

/// <summary>Açılır listelerde gösterilen değer-ad çifti.</summary>
public record Secenek<T>(T Deger, string Ad);

/// <summary>DevExpress kontrollerini tek biçimde oluşturan yardımcılar.</summary>
internal static class Kontroller
{
    public static LookUpEdit SecimKutusu()
    {
        var kutu = new LookUpEdit();
        kutu.Properties.DisplayMember = "Ad";
        kutu.Properties.ValueMember = "Deger";
        kutu.Properties.NullText = "Seçiniz";
        kutu.Properties.ShowHeader = false;
        kutu.Properties.ShowFooter = false;
        kutu.Properties.Columns.Add(new LookUpColumnInfo("Ad"));
        return kutu;
    }

    public static void Doldur<T>(this LookUpEdit kutu, IEnumerable<Secenek<T>> secenekler) =>
        kutu.Properties.DataSource = secenekler.ToList();

    public static List<Secenek<KargoTuru>> Turler() =>
        Enum.GetValues<KargoTuru>().Select(t => new Secenek<KargoTuru>(t, t.Ad())).ToList();

    public static ComboBoxEdit ListeKutusu(IEnumerable<string> degerler, bool yazilabilir = false)
    {
        var kutu = new ComboBoxEdit();
        kutu.Properties.Items.AddRange(degerler.ToArray());
        kutu.Properties.TextEditStyle = yazilabilir ? TextEditStyles.Standard : TextEditStyles.DisableTextEditor;
        return kutu;
    }

    public static SpinEdit AgirlikKutusu()
    {
        var kutu = new SpinEdit();
        kutu.Properties.MinValue = 0.1m;
        kutu.Properties.MaxValue = 100m;
        kutu.Properties.Increment = 0.5m;
        kutu.EditValue = 1m; // Sınırlardan sonra atanmalı, yoksa en küçük değere çekilir.
        return kutu;
    }

    /// <summary>Seçim yapılmamışsa kullanıcıya hangi alanın eksik olduğunu söyler.</summary>
    public static T Deger<T>(this BaseEdit kutu, string alanAdi) =>
        kutu.EditValue is T deger ? deger : throw new KargoKuralException($"{alanAdi} seçilmelidir.");

    public static (GridControl Grid, GridView View) Tablo(bool duzenlenebilir = false)
    {
        var grid = new GridControl { Dock = DockStyle.Fill };
        var view = new GridView(grid);
        grid.MainView = view;
        view.OptionsBehavior.Editable = duzenlenebilir;
        view.OptionsBehavior.AutoPopulateColumns = false;
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.ShowIndicator = false;
        view.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.False;
        view.OptionsSelection.EnableAppearanceFocusedCell = duzenlenebilir;
        if (!duzenlenebilir) view.FocusRectStyle = DrawFocusRectStyle.None;
        view.RowHeight = 40;
        view.ColumnPanelRowHeight = 40;
        view.Appearance.HeaderPanel.Font = Tema.Kucuk;
        view.Appearance.HeaderPanel.ForeColor = Tema.Soluk;
        view.Appearance.HeaderPanel.Options.UseFont = view.Appearance.HeaderPanel.Options.UseForeColor = true;
        return (grid, view);
    }

    public static GridColumn Kolon(this GridView view, string alan, string baslik, string? bicim = null)
    {
        GridColumn kolon = view.Columns.AddVisible(alan, baslik);
        if (bicim is not null)
        {
            kolon.DisplayFormat.FormatType = bicim.StartsWith('n') ? FormatType.Numeric : FormatType.DateTime;
            kolon.DisplayFormat.FormatString = bicim;
        }
        return kolon;
    }
}
