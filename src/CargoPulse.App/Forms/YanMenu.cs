using System.ComponentModel;
using DevExpress.Utils;
using DevExpress.XtraBars.Navigation;

namespace CargoPulse.App.Forms;

/// <summary>Soldaki koyu gezinme menüsü (DevExpress AccordionControl).</summary>
[DesignerCategory("Code")]
public class YanMenu : Panel
{
    private readonly AccordionControl _menu = new() { Dock = DockStyle.Fill };

    public YanMenu()
    {
        Dock = DockStyle.Left;
        Width = 224;
        BackColor = Tema.Menu;

        _menu.ViewType = AccordionControlViewType.Standard;
        _menu.ScrollBarMode = ScrollBarMode.Hidden;
        _menu.ExpandGroupOnHeaderClick = false; // Başlıklar yalnızca bölüm adıdır.
        _menu.ShowGroupExpandButtons = false;
        _menu.AllowItemSelection = true;
        _menu.GroupHeight = 40;
        _menu.ItemHeight = 38;
        _menu.Appearance.AccordionControl.BackColor = Tema.Menu;
        _menu.Appearance.AccordionControl.Options.UseBackColor = true;
        Boya(_menu.Appearance.Group.Normal, Tema.Menu, Tema.MenuBaslik, Tema.Kucuk);
        Boya(_menu.Appearance.Group.Hovered, Tema.Menu, Tema.MenuBaslik, Tema.Kucuk);
        Boya(_menu.Appearance.Group.Pressed, Tema.Menu, Tema.MenuBaslik, Tema.Kucuk);
        Boya(_menu.Appearance.Item.Normal, Tema.Menu, Tema.MenuYazi, Tema.Normal);
        Boya(_menu.Appearance.Item.Hovered, Tema.MenuSecili, Color.White, Tema.Normal);
        Boya(_menu.Appearance.Item.Pressed, Tema.MenuSecili, Color.White, Tema.Kalin);

        Controls.Add(_menu);
        Controls.Add(new Marka { Dock = DockStyle.Top, Height = 72 });
    }

    public AccordionControlElement BolumEkle(string baslik)
    {
        var bolum = new AccordionControlElement { Style = ElementStyle.Group, Text = baslik, Expanded = true };
        _menu.Elements.Add(bolum);
        return bolum;
    }

    public AccordionControlElement OgeEkle(AccordionControlElement bolum, string yazi, string ikon, Action tikla)
    {
        var oge = new AccordionControlElement { Style = ElementStyle.Item, Text = yazi };
        oge.ImageOptions.SvgImage = Ikonlar.Getir(ikon, Tema.MenuYazi);
        oge.ImageOptions.SvgImageSize = new Size(20, 20);
        oge.ImageOptions.SvgImageColorizationMode = SvgImageColorizationMode.None;
        // Pencere, menü kendi seçim işlemini bitirdikten sonra açılsın; yoksa iki öğe seçili görünür.
        oge.Click += (_, _) => _menu.BeginInvoke(() => { Hata.Yakala(tikla); });
        bolum.Elements.Add(oge);
        return oge;
    }

    public void Sec(AccordionControlElement oge) => _menu.SelectedElement = oge;

    private static void Boya(AppearanceObject gorunum, Color zemin, Color yazi, Font font)
    {
        gorunum.BackColor = zemin;
        gorunum.ForeColor = yazi;
        gorunum.Font = font;
        gorunum.Options.UseBackColor = gorunum.Options.UseForeColor = gorunum.Options.UseFont = true;
    }

    /// <summary>Menünün üstündeki logo ve uygulama adı.</summary>
    private class Marka : Control
    {
        private readonly Image _logo = DevExpress.Utils.Svg.SvgBitmap.Create(Ikonlar.Getir("logo", Color.White))
            .Render(new Size(30, 30), null);

        public Marka() => SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.DrawImage(_logo, 18, 21, 30, 30);
            TextRenderer.DrawText(e.Graphics, "CargoPulse", Tema.Baslik, new Rectangle(58, 14, Width - 62, 26), Color.White, Tema.TekSatir);
            TextRenderer.DrawText(e.Graphics, "Kargo ve gecikme takibi", Tema.Kucuk, new Rectangle(58, 40, Width - 62, 18), Tema.MenuBaslik, Tema.TekSatir);
        }
    }
}
