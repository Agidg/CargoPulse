using System.ComponentModel;
using CargoPulse.Core.Services;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.BarCode;
using DevExpress.XtraReports.UI;

namespace CargoPulse.App.Reports;

/// <summary>Kolinin üzerine yapıştırılacak, Code 128 barkodlu A6 etiket.</summary>
[DesignerCategory("Code")]
public class KargoEtiketi : XtraReport
{
    private const float Genislik = 370; // A6 (413) - kenar boşlukları

    public KargoEtiketi(KargoSatiri kargo)
    {
        Name = "KargoEtiketi";
        DisplayName = $"Etiket {kargo.TakipKodu}";
        PaperKind = DXPaperKind.A6;
        Margins = new DXMargins(20, 20, 20, 20);

        var govde = new DetailBand { HeightF = 360 };
        govde.Controls.Add(Yazi($"CargoPulse {kargo.Tur}", 0, 34, 16f, kalin: true));
        govde.Controls.Add(new XRBarCode
        {
            BoundsF = new RectangleF(0, 42, Genislik, 100), Text = kargo.TakipKodu,
            Symbology = new Code128Generator { CharacterSet = Code128Charset.CharsetAuto },
            AutoModule = true, ShowText = true, TextAlignment = TextAlignment.BottomCenter
        });
        govde.Controls.Add(Yazi($"Çıkış: {kargo.CikisSube} ({kargo.CikisSehir})", 156, 26, 10f));
        govde.Controls.Add(Yazi($"Varış: {kargo.VarisSube} ({kargo.VarisSehir})", 184, 30, 12f, kalin: true));
        govde.Controls.Add(Yazi($"Müşteri: {kargo.Musteri}", 222, 24, 10f));
        govde.Controls.Add(Yazi($"Telefon: {kargo.Kargo.Musteri?.Telefon}", 248, 24, 10f));
        govde.Controls.Add(Yazi($"Ağırlık: {kargo.AgirlikKg:N2} kg", 274, 24, 10f));
        govde.Controls.Add(Yazi($"En geç teslim: {kargo.SonTeslim:dd.MM.yyyy HH:mm}", 300, 24, 10f));
        Bands.Add(govde);
    }

    private static XRLabel Yazi(string metin, float y, float yukseklik, float punto, bool kalin = false) => new()
    {
        Text = metin,
        BoundsF = new RectangleF(0, y, Genislik, yukseklik),
        Font = new DXFont("Segoe UI", punto, kalin ? DXFontStyle.Bold : DXFontStyle.Regular)
    };
}
