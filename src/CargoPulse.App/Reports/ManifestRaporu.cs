using System.ComponentModel;
using CargoPulse.Core.Services;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace CargoPulse.App.Reports;

/// <summary>Şube bazlı günlük manifesto. Ölçü birimi: inçin yüzde biri (A4 yatay sayfa 1169 genişliğinde).</summary>
[DesignerCategory("Code")]
public class ManifestRaporu : XtraReport
{
    private const float Genislik = 1069; // 1169 - iki yandan 50 boşluk

    private static readonly (string Baslik, string Ifade, double Pay)[] Kolonlar =
    [
        ("Takip kodu", "[TakipKodu]", 1.4),
        ("Tür", "[Tur]", 0.8),
        ("Durum", "[Durum]", 1.0),
        ("Müşteri", "[Musteri]", 1.8),
        ("Varış şubesi", "[VarisSube]", 1.6),
        ("Ağırlık (kg)", "FormatString('{0:n2}', [AgirlikKg])", 0.9),
        ("Ücret (TL)", "FormatString('{0:n2}', [Ucret])", 0.9),
        ("Son teslim", "FormatString('{0:dd.MM.yyyy HH:mm}', [SonTeslim])", 1.3),
        ("Gecikti", "Iif([Gecikti], 'Evet', 'Hayır')", 0.7)
    ];

    public ManifestRaporu(ManifestVerisi veri)
    {
        Name = "GunlukManifesto";
        DisplayName = $"Manifesto {veri.SubeAdi} {veri.Gun:yyyy-MM-dd}"; // PDF dosya adı olarak önerilir.
        PaperKind = DXPaperKind.A4;
        Landscape = true;
        Margins = new DXMargins(50, 50, 50, 50);
        Font = new DXFont("Segoe UI", 9f);
        DataSource = veri.Satirlar;

        var baslik = new ReportHeaderBand { HeightF = 75 };
        baslik.Controls.Add(Yazi("CargoPulse Günlük Şube Manifestosu", 0, 32, 16f, kalin: true));
        baslik.Controls.Add(Yazi(
            $"{veri.SubeAdi}, {veri.Gun:dd.MM.yyyy}. Rapor zamanı: {DateTime.Now:dd.MM.yyyy HH:mm}", 34, 22, 10f));

        var kolonBasliklari = new PageHeaderBand { HeightF = 28 };
        kolonBasliklari.Controls.Add(Tablo(baslikMi: true));

        var satir = new DetailBand { HeightF = 24 };
        satir.Controls.Add(Tablo(baslikMi: false));

        var ozet = new ReportFooterBand { HeightF = 80 };
        ozet.Controls.Add(Yazi(
            $"Toplam: {veri.Satirlar.Count} kargo, {veri.ToplamAgirlik:N2} kg, {veri.ToplamUcret:N2} TL. "
            + $"Geciken: {veri.GecikenSayisi}", 14, 24, 11f, kalin: true));
        ozet.Controls.Add(Yazi(
            "Türlere göre: " + string.Join(", ", veri.TurSayilari.Select(t => $"{t.Key} {t.Value}")), 40, 22, 10f));

        var altBilgi = new PageFooterBand { HeightF = 24 };
        altBilgi.Controls.Add(new XRPageInfo
        {
            BoundsF = new RectangleF(0, 2, Genislik, 20), PageInfo = PageInfo.NumberOfTotal,
            TextFormatString = "Sayfa {0} / {1}", TextAlignment = TextAlignment.MiddleRight
        });

        Bands.AddRange(new Band[] { baslik, kolonBasliklari, satir, ozet, altBilgi });
    }

    private static XRLabel Yazi(string metin, float y, float yukseklik, float punto, bool kalin = false) => new()
    {
        Text = metin,
        BoundsF = new RectangleF(0, y, Genislik, yukseklik),
        Font = new DXFont("Segoe UI", punto, kalin ? DXFontStyle.Bold : DXFontStyle.Regular)
    };

    private static XRTable Tablo(bool baslikMi)
    {
        var tablo = new XRTable();
        tablo.BeginInit();
        var satir = new XRTableRow();
        tablo.Rows.Add(satir);
        foreach (var (baslik, ifade, pay) in Kolonlar)
        {
            var hucre = new XRTableCell
            {
                Weight = pay, Borders = BorderSide.Bottom, BorderColor = Color.Silver,
                Padding = new PaddingInfo(4, 4, 2, 2), TextAlignment = TextAlignment.MiddleLeft
            };
            if (baslikMi)
            {
                hucre.Text = baslik;
                hucre.Font = new DXFont("Segoe UI", 9f, DXFontStyle.Bold);
                hucre.BackColor = Color.FromArgb(226, 236, 247);
            }
            else
            {
                hucre.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", ifade));
            }
            satir.Cells.Add(hucre);
        }
        tablo.BoundsF = new RectangleF(0, 0, Genislik, baslikMi ? 28 : 24);
        tablo.EndInit();
        return tablo;
    }
}
