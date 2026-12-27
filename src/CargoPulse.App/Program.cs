using System.Globalization;
using CargoPulse.App.Forms;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;

namespace CargoPulse.App;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        // Tarih, para ve ondalık biçimleri her bilgisayarda Türkçe olsun.
        var turkce = CultureInfo.GetCultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentCulture = turkce;
        CultureInfo.DefaultThreadCurrentUICulture = turkce;
        CultureInfo.CurrentCulture = turkce;
        CultureInfo.CurrentUICulture = turkce;

        ApplicationConfiguration.Initialize();
        Application.ThreadException += (_, e) => Hata.Goster(e.Exception);
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
        WindowsFormsSettings.DefaultFont = Tema.Normal;
        TurkceMetinler.Uygula();

        try
        {
            Application.Run(new AnaForm(new UygulamaServisleri()));
        }
        catch (Exception ex)
        {
            Hata.Goster(ex);
        }
    }
}
