using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;

namespace CargoPulse.App.Forms;

/// <summary>DevExpress'in hazır İngilizce metinlerinden ekranda görünenleri Türkçeleştirir.</summary>
internal static class TurkceMetinler
{
    public static void Uygula()
    {
        Localizer.Active = new EditorMetinleri();
        GridLocalizer.Active = new TabloMetinleri();
    }

    private class EditorMetinleri : Localizer
    {
        public override string GetLocalizedString(StringId id) => id switch
        {
            StringId.XtraMessageBoxOkButtonText => "Tamam",
            StringId.XtraMessageBoxCancelButtonText => "İptal",
            StringId.XtraMessageBoxYesButtonText => "Evet",
            StringId.XtraMessageBoxNoButtonText => "Hayır",
            StringId.DateEditToday => "Bugün",
            StringId.DateEditClear => "Temizle",
            _ => base.GetLocalizedString(id)
        };
    }

    private class TabloMetinleri : GridLocalizer
    {
        public override string GetLocalizedString(GridStringId id) => id switch
        {
            GridStringId.FindControlFindButton => "Ara",
            GridStringId.FindControlClearButton => "Temizle",
            GridStringId.MenuColumnSortAscending => "Artan sırala",
            GridStringId.MenuColumnSortDescending => "Azalan sırala",
            GridStringId.MenuColumnClearSorting => "Sıralamayı kaldır",
            GridStringId.MenuColumnGroup => "Bu sütuna göre grupla",
            GridStringId.MenuColumnUnGroup => "Gruplamayı kaldır",
            GridStringId.MenuGroupPanelShow => "Gruplama alanını göster",
            GridStringId.MenuGroupPanelHide => "Gruplama alanını gizle",
            GridStringId.GridGroupPanelText => "Gruplamak için bir sütun başlığını buraya sürükleyin",
            GridStringId.MenuColumnRemoveColumn => "Bu sütunu gizle",
            GridStringId.MenuColumnColumnCustomization => "Sütun seç",
            GridStringId.MenuColumnFilterEditor => "Filtre düzenleyici",
            GridStringId.MenuColumnAutoFilterRowShow => "Filtre satırını göster",
            GridStringId.MenuColumnAutoFilterRowHide => "Filtre satırını gizle",
            GridStringId.MenuGroupPanelFullExpand => "Tümünü aç",
            GridStringId.MenuGroupPanelFullCollapse => "Tümünü kapat",
            GridStringId.MenuColumnBestFit => "Genişliği ayarla",
            GridStringId.MenuColumnBestFitAllColumns => "Tüm genişlikleri ayarla",
            _ => base.GetLocalizedString(id)
        };
    }
}
