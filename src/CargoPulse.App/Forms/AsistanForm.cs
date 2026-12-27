using System.ComponentModel;
using CargoPulse.Core.AI;
using DevExpress.XtraEditors;

namespace CargoPulse.App.Forms;

/// <summary>Doğal dille kargo sorgu asistanı.</summary>
[DesignerCategory("Code")]
public class AsistanForm : XtraForm
{
    private readonly IAiKargoAnalizServisi _ai;
    private readonly CancellationTokenSource _iptal = new();
    private readonly List<SohbetMesaji> _mesajlar = [];
    private readonly SohbetPaneli _sohbet = new("Kargolarınız hakkında bir soru yazın veya aşağıdaki örneklerden birini seçin.\n"
        + "Yanıtlar yapay zeka tarafından üretilir; önemli kararlarda kayıtlara bakın.");
    private readonly TextEdit _soru = new() { Dock = DockStyle.Fill };
    private readonly SimpleButton _sor = Tema.Dugme("Sor", "gonder", anaEylem: true);

    private static readonly string[] Ornekler =
    [
        "İstanbul çıkışlı geciken ekspres kargoları özetle",
        "Hangi kargolarda hasar belirtisi var?",
        "Yoldaki kargoları kısaca özetle",
        "Elazığ varışlı kargoların durumu nedir?"
    ];

    public AsistanForm(IAiKargoAnalizServisi ai)
    {
        _ai = ai;
        Text = "Sorgu asistanı";
        IconOptions.SvgImage = Ikonlar.Getir("logo", Tema.Vurgu);
        BackColor = Tema.Kart;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(780, 580);
        MinimumSize = new Size(560, 420);

        _soru.Properties.AutoHeight = false;
        _soru.Properties.NullValuePrompt = "Sorunuzu yazın";
        _sor.Dock = DockStyle.Right;

        var alt = new Panel { Dock = DockStyle.Bottom, Height = 60, Padding = new Padding(16, 8, 16, 14) };
        alt.Controls.Add(_soru);
        alt.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 10 });
        alt.Controls.Add(_sor);

        var ornekler = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = 92, ColumnCount = 2, RowCount = 2, Padding = new Padding(13, 6, 13, 0) };
        ornekler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        ornekler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        foreach (string ornek in Ornekler)
        {
            SimpleButton dugme = Tema.Dugme(ornek);
            dugme.Appearance.Font = Tema.Kucuk;
            dugme.Dock = DockStyle.Fill;
            dugme.Click += async (_, _) => { if (_sor.Enabled) { _soru.Text = ornek; await SorAsync(); } };
            ornekler.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            ornekler.Controls.Add(dugme);
        }

        Controls.Add(_sohbet);
        Controls.Add(ornekler);
        Controls.Add(alt);
        AcceptButton = _sor;

        _sor.Click += async (_, _) => await SorAsync();
        Shown += (_, _) => _soru.Focus();
        FormClosing += (_, _) => _iptal.Cancel(); // Pencere kapanırsa bekleyen istek iptal edilir.
    }

    private void Ekle(SohbetMesaji mesaj)
    {
        _mesajlar.Add(mesaj);
        _sohbet.Goster(_mesajlar, sonaKaydir: true);
    }

    private async Task SorAsync()
    {
        string soru = _soru.Text.Trim();
        if (soru.Length == 0) return;

        _sor.Enabled = false;
        _sor.Text = "Bekleyin";
        _soru.Text = string.Empty;
        Ekle(new SohbetMesaji(soru, Kullanici: true));
        try
        {
            AsistanYaniti yanit = await _ai.SoruSorAsync(soru, _iptal.Token);
            Ekle(new SohbetMesaji(yanit.Metin.Trim(), Kullanici: false, $"{yanit.FiltreOzeti}: {yanit.KayitSayisi} kayıt"));
        }
        catch (OperationCanceledException)
        {
            // Pencere kapatıldı, gösterilecek bir şey yok.
        }
        catch (Exception ex)
        {
            _soru.Text = soru; // Soru kaybolmasın, yeniden denenebilsin.
            Hata.Goster(ex);
        }
        finally
        {
            if (!IsDisposed)
            {
                _sor.Enabled = true;
                _sor.Text = "Sor";
            }
        }
    }
}
