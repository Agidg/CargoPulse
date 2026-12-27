using System.Drawing.Drawing2D;
using CargoPulse.Core.Domain.Enums;
using DevExpress.XtraEditors;

namespace CargoPulse.App.Forms;

/// <summary>Uygulamanın renkleri, yazı tipleri ve ortak çizim yardımcıları. Görünüm tek yerden değişir.</summary>
internal static class Tema
{
    public static readonly Color Zemin = Color.FromArgb(243, 245, 250);
    public static readonly Color Kart = Color.White;
    public static readonly Color Cizgi = Color.FromArgb(225, 230, 239);
    public static readonly Color Yazi = Color.FromArgb(17, 26, 46);
    public static readonly Color Soluk = Color.FromArgb(96, 109, 132);
    public static readonly Color Vurgu = Color.FromArgb(37, 99, 235);
    public static readonly Color Menu = Color.FromArgb(16, 27, 51);
    public static readonly Color MenuSecili = Color.FromArgb(38, 56, 97);
    public static readonly Color MenuYazi = Color.FromArgb(203, 213, 232);
    public static readonly Color MenuBaslik = Color.FromArgb(139, 153, 184);

    public static readonly Color Kirmizi = Color.FromArgb(200, 30, 45);
    public static readonly Color Yesil = Color.FromArgb(18, 122, 72);
    public static readonly Color Turuncu = Color.FromArgb(173, 87, 0);
    public static readonly Color Mor = Color.FromArgb(109, 63, 199);

    public static readonly Font Normal = new("Segoe UI", 9.5f);
    public static readonly Font Kucuk = new("Segoe UI", 8.5f);
    public static readonly Font Kalin = new("Segoe UI Semibold", 9.5f);
    public static readonly Font Baslik = new("Segoe UI Semibold", 13f);
    public static readonly Font Buyuk = new("Segoe UI Semibold", 18f);

    public const TextFormatFlags TekSatir =
        TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter;
    public const TextFormatFlags CokSatir =
        TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl;

    public static Color Renk(this KargoDurumu durum) => durum switch
    {
        KargoDurumu.Subede => Vurgu,
        KargoDurumu.Yolda => Turuncu,
        KargoDurumu.Dagitimda => Mor,
        KargoDurumu.TeslimEdildi => Yesil,
        _ => Soluk
    };

    public static Color Renk(this RiskSeviyesi seviye) => seviye switch
    {
        RiskSeviyesi.Yuksek => Kirmizi,
        RiskSeviyesi.Orta => Turuncu,
        _ => Yesil
    };

    /// <summary>Rengin beyaza yakın tonu; rozet ve baloncuk zeminlerinde kullanılır.</summary>
    public static Color Acik(this Color renk) => Color.FromArgb(
        255 - (255 - renk.R) / 9, 255 - (255 - renk.G) / 9, 255 - (255 - renk.B) / 9);

    public static void KutuCiz(Graphics g, Rectangle alan, int yaricap, Color dolgu, Color? kenar = null, float kalinlik = 1f)
    {
        if (alan.Width <= 0 || alan.Height <= 0) return;
        SmoothingMode eski = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var yol = new GraphicsPath())
        {
            int cap = Math.Min(yaricap * 2, Math.Min(alan.Width, alan.Height));
            yol.AddArc(alan.X, alan.Y, cap, cap, 180, 90);
            yol.AddArc(alan.Right - cap, alan.Y, cap, cap, 270, 90);
            yol.AddArc(alan.Right - cap, alan.Bottom - cap, cap, cap, 0, 90);
            yol.AddArc(alan.X, alan.Bottom - cap, cap, cap, 90, 90);
            yol.CloseFigure();
            using var firca = new SolidBrush(dolgu);
            g.FillPath(firca, yol);
            if (kenar is Color renk)
            {
                using var kalem = new Pen(renk, kalinlik);
                g.DrawPath(kalem, yol);
            }
        }
        g.SmoothingMode = eski;
    }

    public static int RozetGenisligi(string yazi) => TextRenderer.MeasureText(yazi, Kucuk).Width + 14;

    /// <summary>Renkli zeminli küçük durum etiketi.</summary>
    public static void RozetCiz(Graphics g, string yazi, Color renk, Rectangle hucre)
    {
        int genislik = Math.Min(RozetGenisligi(yazi), hucre.Width);
        var alan = new Rectangle(hucre.X, hucre.Y + (hucre.Height - 24) / 2, genislik, 24);
        KutuCiz(g, alan, 12, renk.Acik());
        TextRenderer.DrawText(g, yazi, Kucuk, alan, renk, TekSatir | TextFormatFlags.HorizontalCenter);
    }

    /// <summary>Düğmeyi temaya uydurur; ana eylem dolu mavi, diğerleri sade görünür.</summary>
    public static SimpleButton Dugme(string yazi, string? ikon = null, bool anaEylem = false)
    {
        var dugme = new SimpleButton { Text = yazi, Size = new Size(120, 36) };
        dugme.Appearance.Font = Kalin;
        dugme.Appearance.Options.UseFont = true;
        if (anaEylem)
        {
            dugme.Appearance.BackColor = Vurgu;
            dugme.Appearance.ForeColor = Color.White;
            dugme.Appearance.Options.UseBackColor = dugme.Appearance.Options.UseForeColor = true;
        }
        if (ikon is not null)
        {
            dugme.ImageOptions.SvgImage = Ikonlar.Getir(ikon, anaEylem ? Color.White : Yazi);
            dugme.ImageOptions.SvgImageSize = new Size(18, 18);
            dugme.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter; // Simge yazının hemen solunda dursun.
            dugme.ImageOptions.ImageToTextIndent = 6;
        }
        return dugme;
    }
}
