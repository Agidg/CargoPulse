using System.ComponentModel;
using DevExpress.XtraEditors;

namespace CargoPulse.App.Forms;

/// <summary>
/// Kayıt pencerelerinin ortak atası: alan düzeni, Kaydet/Vazgeç düğmeleri ve hata gösterimi burada.
/// Türeyen form yalnızca alanlarını ve Kaydet davranışını yazar.
/// </summary>
[DesignerCategory("Code")]
public abstract class DiyalogForm : XtraForm
{
    private readonly TableLayoutPanel _alanlar = new()
    {
        Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, Padding = new Padding(20, 20, 20, 12)
    };

    protected DiyalogForm(string baslik, string kaydetYazisi = "Kaydet", bool vazgecGoster = true)
    {
        Text = baslik;
        BackColor = Tema.Kart;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(540, 200);

        _alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
        _alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        SimpleButton kaydet = Tema.Dugme(kaydetYazisi, anaEylem: true);
        SimpleButton vazgec = Tema.Dugme("Vazgeç");
        vazgec.DialogResult = DialogResult.Cancel;
        kaydet.Click += (_, _) =>
        {
            if (Hata.Yakala(Kaydet)) DialogResult = DialogResult.OK; // Hata varsa pencere açık kalır.
        };

        var dugmeler = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom, Height = 64, FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(16, 11, 16, 8), BackColor = Tema.Zemin
        };
        if (vazgecGoster) dugmeler.Controls.Add(vazgec);
        dugmeler.Controls.Add(kaydet);

        Controls.Add(_alanlar);
        Controls.Add(dugmeler);
        AcceptButton = kaydet;
        CancelButton = vazgecGoster ? vazgec : kaydet;
    }

    protected abstract void Kaydet();

    protected void AlanEkle(string etiket, Control kontrol, int yukseklik = 34)
    {
        if (kontrol is BaseEdit kutu) kutu.Properties.AutoHeight = false; // Kutu satır yüksekliğini doldursun.
        kontrol.Dock = DockStyle.Fill;
        kontrol.Margin = new Padding(3, 5, 3, 5);
        int satir = _alanlar.RowCount++;
        _alanlar.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik + 10));
        _alanlar.Controls.Add(new LabelControl
        {
            Text = etiket, Margin = new Padding(3, 13, 3, 3)
        }, 0, satir);
        _alanlar.Controls.Add(kontrol, 1, satir);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        // Yüksek DPI'da da tüm alanlar sığsın diye yükseklik içerikten hesaplanır.
        ClientSize = new Size(ClientSize.Width, _alanlar.PreferredSize.Height + Controls[1].Height + 8);
    }
}
