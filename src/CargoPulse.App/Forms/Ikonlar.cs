using System.Text;
using DevExpress.Utils.Svg;

namespace CargoPulse.App.Forms;

/// <summary>Tek renkli çizgi simgeler. Kod içinde SVG olarak tutulur, dış dosya gerekmez.</summary>
internal static class Ikonlar
{
    private static readonly Dictionary<string, string> Cizimler = new()
    {
        ["logo"] = "<path d='M3 8l9-5 9 5v8l-9 5-9-5z'/><path d='M6 13h3l2-4 2 7 2-3h3'/>",
        ["kargo"] = "<path d='M3 8l9-5 9 5v8l-9 5-9-5z'/><path d='M3 8l9 5 9-5'/><path d='M12 13v8'/>",
        ["ekle"] = "<path d='M12 5v14'/><path d='M5 12h14'/>",
        ["duzenle"] = "<path d='M4 20l1-5L16 4l4 4L9 19z'/><path d='M13 7l4 4'/>",
        ["sil"] = "<path d='M4 7h16'/><path d='M9 7V4h6v3'/><path d='M6 7l1 13h10l1-13'/><path d='M10 11v5'/><path d='M14 11v5'/>",
        ["durum"] = "<path d='M2 6h12v11H2z'/><path d='M14 10h4l4 4v3h-8z'/><circle cx='7' cy='18' r='2'/><circle cx='18' cy='18' r='2'/>",
        ["not"] = "<path d='M4 4h16v12h-9l-4 4v-4H4z'/><path d='M8 8h8'/><path d='M8 12h5'/>",
        ["yenile"] = "<path d='M20 5v5h-5'/><path d='M20 10L17 7L13 5L9 5L6 7L4 11L4 14L6 17L9 19L13 19L17 17L19 14'/>",
        ["risk"] = "<path d='M12 3l10 18H2z'/><path d='M12 10v5'/><path d='M12 17v1'/>",
        ["asistan"] = "<path d='M3 5h18v12h-9l-5 4v-4H3z'/><path d='M8 11h1'/><path d='M12 11h1'/><path d='M16 11h1'/>",
        ["simulator"] = "<path d='M5 3h14v18H5z'/><path d='M8 7h8'/><path d='M8 12h1'/><path d='M12 12h1'/><path d='M15 12h1'/><path d='M8 16h1'/><path d='M12 16h4'/>",
        ["sube"] = "<path d='M4 21V9l8-6 8 6v12z'/><path d='M10 21v-7h4v7'/>",
        ["kisi"] = "<circle cx='12' cy='8' r='4'/><path d='M4 21v-3l3-3h10l3 3v3'/>",
        ["rapor"] = "<path d='M6 3h9l4 4v14H6z'/><path d='M9 11h7'/><path d='M9 15h7'/>",
        ["pdf"] = "<path d='M6 3h9l4 4v14H6z'/><path d='M12 10v7'/><path d='M9 14l3 3 3-3'/>",
        ["barkod"] = "<path d='M4 5v14'/><path d='M8 5v14'/><path d='M11 5v14'/><path d='M15 5v14'/><path d='M17 5v14'/><path d='M20 5v14'/>",
        ["excel"] = "<path d='M3 4h18v16H3z'/><path d='M3 10h18'/><path d='M3 15h18'/><path d='M9 4v16'/>",
        ["kaydet"] = "<path d='M5 13l5 5L20 7'/>",
        ["gonder"] = "<path d='M4 12h15'/><path d='M13 6l6 6-6 6'/>"
    };

    public static SvgImage Getir(string ad, Color renk)
    {
        string svg = "<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24'>"
            + $"<g fill='none' stroke='#{renk.R:X2}{renk.G:X2}{renk.B:X2}' stroke-width='1.8' stroke-linecap='round' stroke-linejoin='round'>"
            + $"{Cizimler[ad]}</g></svg>";
        using var akis = new MemoryStream(Encoding.UTF8.GetBytes(svg));
        return SvgImage.FromStream(akis);
    }
}
