using System.ComponentModel;
using CargoPulse.Core.Domain.Enums;
using CargoPulse.Core.Services;
using DevExpress.XtraEditors;
using DevExpress.XtraTab;

namespace CargoPulse.App.Forms;

/// <summary>Seçili kargonun özeti, işlem düğmeleri, hareketleri ve AI analizleri.</summary>
[DesignerCategory("Code")]
public class DetayPaneli : Panel
{
    private readonly KargoOzeti _ozet = new() { Dock = DockStyle.Top, Height = 186 };
    private readonly ZamanCizelgesi _hareketler = new("Bu kargonun hareketi yok.");
    private readonly ZamanCizelgesi _analizler = new("Henüz analiz yapılmadı.\n\"Risk analizi\" düğmesine basın.");
    private readonly XtraTabControl _sekmeler = new() { Dock = DockStyle.Fill };
    private readonly SimpleButton _risk;

    public DetayPaneli(Action durum, Action risk, Action not, Action duzenle, Action etiket, Action sil)
    {
        BackColor = Tema.Kart;
        Padding = new Padding(16, 12, 10, 8);
        SetStyle(ControlStyles.ResizeRedraw, true);

        var ana = Satir(2, 44);
        ana.Controls.Add(Bagla(Tema.Dugme("Durum güncelle", "durum", anaEylem: true), durum));
        ana.Controls.Add(_risk = Bagla(Tema.Dugme("Risk analizi", "risk"), risk));

        var diger = Satir(4, 40);
        diger.Controls.Add(Bagla(Tema.Dugme("Not"), not, "Durumu değiştirmeden not ekle"));
        diger.Controls.Add(Bagla(Tema.Dugme("Düzenle"), duzenle, "Kargo bilgilerini düzenle"));
        diger.Controls.Add(Bagla(Tema.Dugme("Etiket"), etiket, "Barkodlu koli etiketini aç"));
        diger.Controls.Add(Bagla(Tema.Dugme("Sil"), sil, "Kargoyu sil"));

        SekmeEkle("Hareketler", _hareketler);
        SekmeEkle("Yapay zeka analizleri", _analizler);

        Controls.Add(_sekmeler);
        Controls.Add(diger);
        Controls.Add(ana);
        Controls.Add(_ozet);
    }

    public void Goster(KargoSatiri? satir)
    {
        _ozet.Goster(satir);
        _hareketler.Goster(satir is null ? [] : satir.Kargo.Hareketler.OrderByDescending(h => h.Tarih)
            .Select((h, sira) => new CizelgeOgesi(h.Tarih, h.Sube?.Ad ?? "", h.Aciklama,
                sira == 0 ? satir.Kargo.Durum.Renk() : Tema.Soluk)));
        _analizler.Goster(satir is null ? [] : satir.Kargo.AiAnalizleri.OrderByDescending(a => a.Tarih)
            .Select(a => new CizelgeOgesi(a.Tarih, $"{a.RiskSeviyesi.Ad()} risk",
                $"{a.OzetMetin}\n\nÖneri: {a.OnerilenAksiyon}", a.RiskSeviyesi.Renk())));
    }

    /// <summary>Analiz sürerken düğmeyi kilitler, bitince analiz sekmesini öne getirir.</summary>
    public void AnalizDurumu(bool suruyor, bool analizleriAc = false)
    {
        _risk.Enabled = !suruyor;
        _risk.Text = suruyor ? "Analiz ediliyor" : "Risk analizi";
        if (analizleriAc) _sekmeler.SelectedTabPageIndex = 1;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var kalem = new Pen(Tema.Cizgi);
        e.Graphics.DrawRectangle(kalem, 0, 0, Width - 1, Height - 1);
    }

    private static TableLayoutPanel Satir(int sutun, int yukseklik)
    {
        var satir = new TableLayoutPanel { Dock = DockStyle.Top, Height = yukseklik, ColumnCount = sutun, RowCount = 1 };
        satir.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        for (int i = 0; i < sutun; i++) satir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / sutun));
        return satir;
    }

    private static SimpleButton Bagla(SimpleButton dugme, Action tikla, string? ipucu = null)
    {
        dugme.Dock = DockStyle.Fill;
        dugme.Margin = new Padding(0, 2, 6, 4);
        dugme.ToolTip = ipucu;
        dugme.Click += (_, _) => Hata.Yakala(tikla);
        return dugme;
    }

    private void SekmeEkle(string baslik, Control icerik)
    {
        var sayfa = new XtraTabPage { Text = baslik };
        sayfa.Controls.Add(icerik);
        _sekmeler.TabPages.Add(sayfa);
    }

    /// <summary>Takip kodu, rota ve temel bilgilerin çizildiği üst bölüm.</summary>
    private class KargoOzeti : Control
    {
        private KargoSatiri? _satir;

        public KargoOzeti() => SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);

        public void Goster(KargoSatiri? satir)
        {
            _satir = satir;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int genislik = Width - 6;
            if (_satir is not { } s)
            {
                TextRenderer.DrawText(g, "Ayrıntıları görmek için listeden bir kargo seçin.", Tema.Normal,
                    new Rectangle(0, 8, genislik, 60), Tema.Soluk, Tema.CokSatir);
                return;
            }

            int rozet = Tema.RozetGenisligi(s.Durum);
            TextRenderer.DrawText(g, s.TakipKodu, Tema.Baslik, new Rectangle(0, 0, genislik - rozet - 8, 28), Tema.Yazi, Tema.TekSatir);
            Tema.RozetCiz(g, s.Durum, s.Kargo.Durum.Renk(), new Rectangle(genislik - rozet, 0, rozet, 28));
            TextRenderer.DrawText(g, $"{s.Rota}, {s.MesafeKm:N0} km, {s.Tur}", Tema.Normal,
                new Rectangle(0, 30, genislik, 20), Tema.Soluk, Tema.TekSatir);

            (string Etiket, string Deger, Color Renk)[] bilgiler =
            [
                ("Müşteri", s.Musteri, Tema.Yazi),
                ("Kurye", s.Kurye.Length > 0 ? s.Kurye : "Atanmadı", Tema.Yazi),
                ("Ağırlık", $"{s.AgirlikKg:N2} kg", Tema.Yazi),
                ("Ücret", $"{s.Ucret:N2} TL", Tema.Yazi),
                ("Oluşturma", $"{s.OlusturmaTarihi:dd.MM.yyyy HH:mm}", Tema.Yazi),
                (s.Gecikti ? "Son teslim (gecikti)" : "Son teslim", $"{s.SonTeslim:dd.MM.yyyy HH:mm}", s.Gecikti ? Tema.Kirmizi : Tema.Yazi)
            ];
            for (int i = 0; i < bilgiler.Length; i++)
            {
                int x = i % 2 * (genislik / 2), y = 60 + i / 2 * 40;
                TextRenderer.DrawText(g, bilgiler[i].Etiket, Tema.Kucuk, new Rectangle(x, y, genislik / 2 - 8, 16), Tema.Soluk, Tema.TekSatir);
                TextRenderer.DrawText(g, bilgiler[i].Deger, Tema.Kalin, new Rectangle(x, y + 16, genislik / 2 - 8, 20), bilgiler[i].Renk, Tema.TekSatir);
            }
        }
    }
}
