using System.ComponentModel;

namespace CargoPulse.App.Forms;

/// <summary>
/// Kaydırılabilen, öğeleri elle çizilen liste. Kaydırma ve yerleşim burada;
/// türeyen sınıf yalnızca tek bir öğenin nasıl çizileceğini yazar (Template Method).
/// </summary>
[DesignerCategory("Code")]
public abstract class CizimListesi<T> : ScrollableControl
{
    private readonly string _bosYazi;
    private List<T> _ogeler = [];

    protected CizimListesi(string bosYazi)
    {
        _bosYazi = bosYazi;
        Dock = DockStyle.Fill;
        AutoScroll = true;
        BackColor = Tema.Kart;
        Padding = new Padding(4, 12, 8, 12);
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
    }

    /// <summary>Öğenin yüksekliğini döndürür; ciz true ise ekrana da çizer.</summary>
    protected abstract int OgeyiIsle(Graphics g, T oge, Rectangle alan, bool sonOge, bool ciz);

    public void Goster(IEnumerable<T> ogeler, bool sonaKaydir = false)
    {
        _ogeler = ogeler.ToList();
        AutoScrollPosition = Point.Empty;
        YuksekligiHesapla();
        if (sonaKaydir) AutoScrollPosition = new Point(0, AutoScrollMinSize.Height);
        Invalidate();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        YuksekligiHesapla();
    }

    protected override void OnScroll(ScrollEventArgs se)
    {
        base.OnScroll(se);
        Invalidate();
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (_ogeler.Count == 0)
        {
            TextRenderer.DrawText(e.Graphics, _bosYazi, Tema.Normal, Rectangle.Inflate(ClientRectangle, -12, -16),
                Tema.Soluk, Tema.CokSatir | TextFormatFlags.HorizontalCenter);
            return;
        }
        Isle(e.Graphics, AutoScrollPosition.Y, ciz: true);
    }

    private void YuksekligiHesapla()
    {
        if (_ogeler.Count == 0 || Width < 60)
        {
            AutoScrollMinSize = Size.Empty;
            return;
        }
        using Graphics g = CreateGraphics();
        AutoScrollMinSize = new Size(0, Isle(g, 0, ciz: false));
    }

    // Kaydırma çubuğu sonradan çıkarsa metin taşmasın diye yeri baştan ayrılır.
    private int Isle(Graphics g, int kayma, bool ciz)
    {
        int y = kayma + Padding.Top;
        int genislik = Width - SystemInformation.VerticalScrollBarWidth - Padding.Horizontal;
        for (int i = 0; i < _ogeler.Count; i++)
            y += OgeyiIsle(g, _ogeler[i], new Rectangle(Padding.Left, y, genislik, 0), i == _ogeler.Count - 1, ciz);
        return y - kayma + Padding.Bottom;
    }

    /// <summary>Metnin yüksekliğini ölçer, istenirse çizer.</summary>
    protected static int Metin(Graphics g, string metin, Font font, Color renk, int x, int y, int genislik, bool ciz)
    {
        if (string.IsNullOrEmpty(metin)) return 0;
        int yukseklik = TextRenderer.MeasureText(g, metin, font, new Size(genislik, int.MaxValue), Tema.CokSatir).Height;
        if (ciz) TextRenderer.DrawText(g, metin, font, new Rectangle(x, y, genislik, yukseklik), renk, Tema.CokSatir);
        return yukseklik;
    }
}

public record CizelgeOgesi(DateTime Tarih, string Baslik, string Metin, Color Renk);

/// <summary>Kargo hareketlerini ve AI analizlerini yeniden eskiye gösteren zaman çizelgesi.</summary>
[DesignerCategory("Code")]
public class ZamanCizelgesi(string bosYazi) : CizimListesi<CizelgeOgesi>(bosYazi)
{
    protected override int OgeyiIsle(Graphics g, CizelgeOgesi oge, Rectangle alan, bool sonOge, bool ciz)
    {
        const int girinti = 24;
        int x = alan.X + girinti, genislik = alan.Width - girinti, y = alan.Y;
        y += Metin(g, oge.Baslik, Tema.Kalin, Tema.Yazi, x, y, genislik, ciz) + 1;
        y += Metin(g, oge.Tarih.ToString("d MMMM yyyy, HH:mm"), Tema.Kucuk, Tema.Soluk, x, y, genislik, ciz) + 3;
        y += Metin(g, oge.Metin, Tema.Normal, Tema.Yazi, x, y, genislik, ciz) + 16;

        if (ciz)
        {
            using var kalem = new Pen(Tema.Cizgi, 2f);
            if (!sonOge) g.DrawLine(kalem, alan.X + 8, alan.Y + 16, alan.X + 8, y + 2);
            Tema.KutuCiz(g, new Rectangle(alan.X + 3, alan.Y + 4, 10, 10), 5, oge.Renk);
        }
        return y - alan.Y;
    }
}

public record SohbetMesaji(string Metin, bool Kullanici, string? AltNot = null);

/// <summary>Sorgu asistanının baloncuklu sohbet görünümü.</summary>
[DesignerCategory("Code")]
public class SohbetPaneli(string bosYazi) : CizimListesi<SohbetMesaji>(bosYazi)
{
    protected override int OgeyiIsle(Graphics g, SohbetMesaji oge, Rectangle alan, bool sonOge, bool ciz)
    {
        const int bosluk = 14;
        int enFazla = alan.Width * 4 / 5 - bosluk * 2;
        Size metin = TextRenderer.MeasureText(g, oge.Metin, Tema.Normal, new Size(enFazla, int.MaxValue), Tema.CokSatir);
        int icGenislik = Math.Min(enFazla, metin.Width + 4);
        var balon = new Rectangle(0, alan.Y, icGenislik + bosluk * 2, metin.Height + 20);
        balon.X = oge.Kullanici ? alan.Right - balon.Width : alan.X + 8;

        if (ciz) Tema.KutuCiz(g, balon, 12, oge.Kullanici ? Tema.Vurgu : Tema.Zemin);
        Metin(g, oge.Metin, Tema.Normal, oge.Kullanici ? Color.White : Tema.Yazi,
            balon.X + bosluk, balon.Y + 10, icGenislik, ciz);

        int y = balon.Bottom + 4;
        if (oge.AltNot is not null) y += Metin(g, oge.AltNot, Tema.Kucuk, Tema.Soluk, alan.X + 12, y, alan.Width - 12, ciz);
        return y + 12 - alan.Y;
    }
}
