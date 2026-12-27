using System.ComponentModel;

namespace CargoPulse.App.Forms;

/// <summary>Bir başlık ve büyük bir değer gösteren kart. Tıklama verilirse filtre düğmesi gibi çalışır.</summary>
[DesignerCategory("Code")]
public class OzetKarti : Control
{
    private readonly string _baslik;
    private readonly bool _tiklanir;
    private string _deger = "0";
    private Color _renk;
    private bool _secili, _uzerinde;

    public OzetKarti(string baslik, Color renk, Action? tikla = null)
    {
        _baslik = baslik;
        _renk = renk;
        _tiklanir = tikla is not null;
        Dock = DockStyle.Fill;
        Margin = new Padding(0, 0, 12, 0);
        BackColor = Tema.Zemin;
        AccessibleName = baslik;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        if (tikla is not null)
        {
            Cursor = Cursors.Hand;
            Click += (_, _) => tikla();
        }
    }

    public void Goster(string deger, Color? renk = null)
    {
        _deger = deger;
        _renk = renk ?? _renk;
        Invalidate();
    }

    public void SeciliYap(bool secili)
    {
        _secili = secili;
        Invalidate();
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _uzerinde = _tiklanir;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _uzerinde = false;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var alan = new Rectangle(1, 1, Width - 3, Height - 3);
        Color kenar = _secili ? Tema.Vurgu : _uzerinde ? Tema.Soluk : Tema.Cizgi;
        Tema.KutuCiz(e.Graphics, alan, 10, Tema.Kart, kenar, _secili ? 2f : 1f);

        var ic = Rectangle.Inflate(alan, -16, -10);
        TextRenderer.DrawText(e.Graphics, _baslik, Tema.Normal,
            new Rectangle(ic.X, ic.Y, ic.Width, 20), Tema.Soluk, Tema.TekSatir);
        TextRenderer.DrawText(e.Graphics, _deger, Tema.Buyuk,
            new Rectangle(ic.X, ic.Y + 22, ic.Width, 36), _renk, Tema.TekSatir);
    }
}
