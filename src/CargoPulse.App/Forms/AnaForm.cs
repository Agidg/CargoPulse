using System.ComponentModel;
using System.Diagnostics;
using CargoPulse.App.Reports;
using CargoPulse.Core.Domain.Entities;
using CargoPulse.Core.Domain.Enums;
using CargoPulse.Core.Services;
using DevExpress.Utils;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraReports.UI;

namespace CargoPulse.App.Forms;

/// <summary>Ana ekran: solda menü, üstte özet kartları, ortada kargo tablosu, sağda seçili kargonun ayrıntıları.</summary>
[DesignerCategory("Code")]
public class AnaForm : XtraForm
{
    /// <summary>Üstteki kartla seçilen liste süzgeci.</summary>
    private record Suzgec(OzetKarti Kart, Func<KargoSatiri, bool> Uygun);

    private readonly UygulamaServisleri _servisler;
    private readonly YanMenu _menu = new();
    private readonly DetayPaneli _detay;
    private readonly LabelControl _durumYazisi = new();
    private readonly SearchControl _arama = new();
    private readonly OzetKarti _toplamUcret = new("Toplam ücret", Tema.Yazi);
    private readonly List<Suzgec> _suzgecler;
    private AccordionControlElement _anaSayfa = null!;
    private Suzgec _secilenSuzgec;

    private readonly GridControl _kargoGrid;
    private readonly GridView _kargoView;
    private List<KargoSatiri> _satirlar = [];

    public AnaForm(UygulamaServisleri servisler)
    {
        _servisler = servisler;
        Text = "CargoPulse";
        IconOptions.SvgImage = Ikonlar.Getir("logo", Tema.Vurgu);
        BackColor = Tema.Zemin;
        ClientSize = new Size(1280, 760);
        MinimumSize = new Size(1080, 640);
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;

        _suzgecler =
        [
            SuzgecOlustur("Tüm kargolar", Tema.Yazi, _ => true),
            SuzgecOlustur("Taşınan", Tema.Turuncu, s => s.Kargo.Durum is KargoDurumu.Yolda or KargoDurumu.Dagitimda),
            SuzgecOlustur("Geciken", Tema.Kirmizi, s => s.Gecikti),
            SuzgecOlustur("Teslim edilen", Tema.Yesil, s => s.Kargo.Durum == KargoDurumu.TeslimEdildi)
        ];
        _secilenSuzgec = _suzgecler[0];

        (_kargoGrid, _kargoView) = Kontroller.Tablo();
        KolonlariKur();

        _detay = new DetayPaneli(
            durum: () => HareketAc(durumDegisecek: true), risk: () => _ = RiskAnaliziAsync(),
            not: () => HareketAc(durumDegisecek: false), duzenle: Duzenle, etiket: EtiketYazdir, sil: Sil)
        { Dock = DockStyle.Right, Width = 372 };

        // Ekleme sırası önemli: önce Fill, sonra kenarlara yaslananlar.
        var govde = new Panel { Dock = DockStyle.Fill };
        govde.Controls.Add(_kargoGrid);
        govde.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 14 });
        govde.Controls.Add(_detay);

        var icerik = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 14, 20, 16) };
        icerik.Controls.Add(govde);
        icerik.Controls.Add(KartlariKur());
        icerik.Controls.Add(UstBolumuKur());
        Controls.Add(icerik);
        MenuyuKur();
        Controls.Add(_menu);

        _kargoView.FocusedRowObjectChanged += (_, _) => _detay.Goster(Secili);
        _kargoView.ColumnFilterChanged += (_, _) => DurumYazisiniYenile();
        _kargoView.DoubleClick += (_, e) =>
        {
            // Başlığa çift tıklama düzenleme açmasın.
            if (e is DXMouseEventArgs fare && _kargoView.CalcHitInfo(fare.Location).InDataRow) Hata.Yakala(Duzenle);
        };
        Load += (_, _) => Hata.Yakala(() => Yenile());
    }

    private KargoSatiri? Secili => _kargoView.GetFocusedRow() as KargoSatiri;

    // ------------------------------------------------------------------ Ekran kurulumu

    private void MenuyuKur()
    {
        AccordionControlElement islemler = _menu.BolumEkle("İşlemler");
        _anaSayfa = Oge(islemler, "Kargolar", "kargo", ListeyiSifirla);
        Oge(islemler, "Sorgu asistanı", "asistan", () => PencereAc(new AsistanForm(_servisler.Ai)));
        Oge(islemler, "SLA ve maliyet", "simulator", () => PencereAc(new SimulatorForm(_servisler.Simulator)));

        AccordionControlElement raporlar = _menu.BolumEkle("Raporlar");
        Oge(raporlar, "Günlük manifesto", "rapor", ManifestRaporla);
        Oge(raporlar, "Manifesto PDF", "pdf", ManifestPdfKaydet);

        AccordionControlElement tanimlar = _menu.BolumEkle("Tanımlar");
        Oge(tanimlar, "Şubeler", "sube", SubeleriAc);
        Oge(tanimlar, "Kuryeler", "durum", KuryeleriAc);
        Oge(tanimlar, "Müşteriler", "kisi", MusterileriAc);
        _menu.Sec(_anaSayfa);
    }

    // Diğer öğeler pencere açar; pencere kapanınca seçim ana sayfaya döner.
    private AccordionControlElement Oge(AccordionControlElement bolum, string yazi, string ikon, Action tikla) =>
        _menu.OgeEkle(bolum, yazi, ikon, () =>
        {
            try { tikla(); }
            finally { _menu.Sec(_anaSayfa); }
        });

    private Control UstBolumuKur()
    {
        var baslik = new LabelControl { Text = "Kargolar", Location = new Point(0, 0) };
        baslik.Appearance.Font = Tema.Buyuk;
        baslik.Appearance.ForeColor = Tema.Yazi;
        _durumYazisi.Location = new Point(2, 36);
        _durumYazisi.Appearance.Font = Tema.Normal;
        _durumYazisi.Appearance.ForeColor = Tema.Soluk;

        _arama.Client = _kargoGrid;
        _arama.Properties.NullValuePrompt = "Takip kodu, müşteri veya şehir ara";
        _arama.Properties.AutoHeight = false;
        _arama.Size = new Size(300, 36);
        _arama.Margin = new Padding(0, 0, 10, 0);

        var sag = new FlowLayoutPanel
        {
            Dock = DockStyle.Right, Width = 760, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Padding = new Padding(0, 8, 0, 0)
        };
        sag.Controls.Add(UstDugme("Yeni kargo", "ekle", YeniKargo, anaEylem: true));
        sag.Controls.Add(UstDugme("Excel'e aktar", "excel", ExceleAktar));
        sag.Controls.Add(UstDugme("Yenile", "yenile", () => Yenile()));
        sag.Controls.Add(_arama);

        var ust = new Panel { Dock = DockStyle.Top, Height = 68 };
        ust.Controls.Add(baslik);
        ust.Controls.Add(_durumYazisi);
        ust.Controls.Add(sag);
        return ust;
    }

    private static SimpleButton UstDugme(string yazi, string ikon, Action tikla, bool anaEylem = false)
    {
        SimpleButton dugme = Tema.Dugme(yazi, ikon, anaEylem);
        dugme.Width = 134;
        dugme.Margin = new Padding(0, 0, anaEylem ? 0 : 10, 0);
        dugme.Click += (_, _) => Hata.Yakala(tikla);
        return dugme;
    }

    private Control KartlariKur()
    {
        var satir = new TableLayoutPanel
        {
            Dock = DockStyle.Top, Height = 98, ColumnCount = _suzgecler.Count + 1, RowCount = 1, Padding = new Padding(0, 0, 0, 14)
        };
        satir.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        foreach (OzetKarti kart in _suzgecler.Select(s => s.Kart).Append(_toplamUcret))
        {
            satir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / satir.ColumnCount));
            satir.Controls.Add(kart);
        }
        _toplamUcret.Margin = Padding.Empty;
        return satir;
    }

    private Suzgec SuzgecOlustur(string baslik, Color renk, Func<KargoSatiri, bool> uygun)
    {
        Suzgec suzgec = null!;
        suzgec = new Suzgec(new OzetKarti(baslik, renk, () => Hata.Yakala(() => SuzgecSec(suzgec))), uygun);
        return suzgec;
    }

    private void KolonlariKur()
    {
        _kargoView.Kolon("TakipKodu", "Takip kodu").Width = 130;
        _kargoView.Kolon("Musteri", "Müşteri").Width = 145;
        _kargoView.Kolon("Rota", "Rota").Width = 135;
        _kargoView.Kolon("Tur", "Tür").Width = 75;
        _kargoView.Kolon("Durum", "Durum").Width = 105;
        _kargoView.Kolon("SonTeslim", "Son teslim", "dd.MM.yyyy HH:mm").Width = 120;
        _kargoView.Kolon("Ucret", "Ücret (TL)", "n2").Width = 80;
        _kargoView.Kolon("Risk", "AI riski").Width = 80;

        // Ekranda sağ panelde görünen alanlar: tabloda gizli, aramada ve Excel dosyasında var.
        _kargoView.Kolon("Kurye", "Kurye").Visible = false;
        _kargoView.Kolon("AgirlikKg", "Ağırlık (kg)", "n2").Visible = false;
        _kargoView.Kolon("OlusturmaTarihi", "Oluşturma", "dd.MM.yyyy HH:mm").Visible = false;
        _kargoView.Kolon("Gecikti", "Gecikti").Visible = false;

        _kargoView.OptionsFind.AlwaysVisible = false;
        _kargoView.OptionsFind.FindFilterColumns = "TakipKodu;Musteri;Rota;Tur;Durum;Kurye";
        _kargoView.OptionsBehavior.AutoExpandAllGroups = true;
        // Grup alanı yalnızca gruplama varken görünür; gruplama oradan kaldırılabilir.
        _kargoView.EndGrouping += (_, _) =>
        {
            if (_kargoGrid.IsHandleCreated)
                _kargoGrid.BeginInvoke(() => { _kargoView.OptionsView.ShowGroupPanel = _kargoView.GroupCount > 0; });
        };
        _kargoView.CustomDrawEmptyForeground += (_, e) => TextRenderer.DrawText(e.Graphics, "Bu koşula uyan kargo yok.",
            Tema.Normal, e.Bounds, Tema.Soluk, Tema.TekSatir | TextFormatFlags.HorizontalCenter);
        _kargoView.RowCellStyle += (_, e) =>
        {
            if (_kargoView.GetRow(e.RowHandle) is not KargoSatiri s) return;
            if (e.Column.FieldName == "TakipKodu") e.Appearance.Font = Tema.Kalin;
            if (s.Gecikti && e.Column.FieldName is ("TakipKodu" or "SonTeslim")) e.Appearance.ForeColor = Tema.Kirmizi;
        };
        _kargoView.CustomDrawCell += RozetHucresiCiz;
    }

    // Durum ve risk hücreleri düz yazı yerine renkli etiket olarak çizilir.
    private void RozetHucresiCiz(object sender, RowCellCustomDrawEventArgs e)
    {
        if (e.Column.FieldName is not ("Durum" or "Risk") || _kargoView.GetRow(e.RowHandle) is not KargoSatiri s) return;
        Color? renk = e.Column.FieldName == "Durum" ? s.Kargo.Durum.Renk() : s.SonRisk?.Renk();
        if (renk is null) return;

        // Metin satırdan okunur: DisplayText boşaltıldığı için sonraki çizimlerde kullanılamaz.
        string yazi = e.Column.FieldName == "Durum" ? s.Durum : s.Risk;
        e.DisplayText = "";
        e.DefaultDraw(); // Seçili satır zemini DevExpress'ten gelsin.
        Tema.RozetCiz(e.Graphics, yazi, renk.Value, Rectangle.Inflate(e.Bounds, -6, 0));
        e.Handled = true;
    }

    // ------------------------------------------------------------------ Liste

    /// <summary>Arama, gruplama ve kart süzgecini kaldırır.</summary>
    private void ListeyiSifirla()
    {
        _arama.EditValue = null;
        _kargoView.ClearGrouping();
        SuzgecSec(_suzgecler[0]);
    }

    private void SuzgecSec(Suzgec suzgec)
    {
        _secilenSuzgec = suzgec;
        ListeyiGoster(Secili?.TakipKodu);
    }

    private void Yenile(string? secilecekKod = null)
    {
        secilecekKod ??= Secili?.TakipKodu;
        _satirlar = _servisler.Kargolar.Listele(null);
        foreach (Suzgec s in _suzgecler) s.Kart.Goster(_satirlar.Count(s.Uygun).ToString());
        _toplamUcret.Goster($"{_satirlar.Sum(s => s.Ucret):N2} TL");
        ListeyiGoster(secilecekKod);
    }

    private void ListeyiGoster(string? secilecekKod)
    {
        foreach (Suzgec s in _suzgecler) s.Kart.SeciliYap(s == _secilenSuzgec);
        _kargoGrid.DataSource = _satirlar.Where(_secilenSuzgec.Uygun).ToList();
        if (secilecekKod is not null)
        {
            int satir = _kargoView.LocateByValue("TakipKodu", secilecekKod);
            if (_kargoView.IsValidRowHandle(satir)) _kargoView.FocusedRowHandle = satir;
        }
        _detay.Goster(Secili);
        DurumYazisiniYenile();
    }

    private void DurumYazisiniYenile() => _durumYazisi.Text = $"{_kargoView.DataRowCount} kargo listeleniyor";

    /// <summary>Seçim yoksa kullanıcıyı uyarır.</summary>
    private bool SeciliVar(out KargoSatiri satir)
    {
        satir = Secili!;
        if (satir is not null) return true;
        XtraMessageBox.Show("Önce listeden bir kargo seçin.", "CargoPulse");
        return false;
    }

    // ------------------------------------------------------------------ Kargo işlemleri

    private void YeniKargo()
    {
        using var form = new KargoForm(_servisler);
        if (form.ShowDialog(this) != DialogResult.OK) return;
        _arama.EditValue = null;
        _secilenSuzgec = _suzgecler[0]; // Yeni kargo her durumda listede görünsün.
        Yenile(form.OlusanTakipKodu);
    }

    private void Duzenle()
    {
        if (SeciliVar(out KargoSatiri s)) KaydetVeYenile(new KargoForm(_servisler, s));
    }

    private void HareketAc(bool durumDegisecek)
    {
        if (!SeciliVar(out KargoSatiri s)) return;
        if (durumDegisecek && !s.Kargo.AktifMi)
        {
            XtraMessageBox.Show($"Bu kargo '{s.Durum}' durumunda, artık değiştirilemez.", "CargoPulse");
            return;
        }
        KaydetVeYenile(new HareketForm(_servisler, s, durumDegisecek));
    }

    private void Sil()
    {
        if (!SeciliVar(out KargoSatiri s)) return;
        if (XtraMessageBox.Show($"{s.TakipKodu} kodlu kargo ve tüm hareketleri silinsin mi?", "Kargo sil",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        _servisler.Kargolar.Sil(s.KargoId);
        Yenile();
    }

    private void KaydetVeYenile(XtraForm form)
    {
        using (form)
            if (form.ShowDialog(this) == DialogResult.OK) Yenile();
    }

    private void PencereAc(XtraForm form)
    {
        using (form) form.ShowDialog(this);
    }

    // ------------------------------------------------------------------ Yapay zeka

    private async Task RiskAnaliziAsync()
    {
        if (!SeciliVar(out KargoSatiri s)) return;

        bool basarili = false;
        _detay.AnalizDurumu(suruyor: true);
        try
        {
            await _servisler.Ai.RiskAnaliziYapAsync(s.KargoId);
            Yenile(s.TakipKodu);
            basarili = true;
        }
        catch (Exception ex)
        {
            Hata.Goster(ex);
        }
        finally
        {
            _detay.AnalizDurumu(suruyor: false, analizleriAc: basarili);
        }
    }

    // ------------------------------------------------------------------ Rapor ve dışa aktarım

    private void ManifestRaporla()
    {
        if (RaporSecimForm.Sor(this, _servisler) is not ManifestVerisi veri) return;
        using var rapor = new ManifestRaporu(veri);
        OnizlemeAc(rapor);
    }

    private void ManifestPdfKaydet()
    {
        if (RaporSecimForm.Sor(this, _servisler) is not ManifestVerisi veri) return;
        using var rapor = new ManifestRaporu(veri);
        DosyaKaydet("PDF dosyası (*.pdf)|*.pdf", $"{rapor.DisplayName}.pdf", yol => rapor.ExportToPdf(yol));
    }

    private void EtiketYazdir()
    {
        if (!SeciliVar(out KargoSatiri s)) return;
        using var etiket = new KargoEtiketi(s);
        OnizlemeAc(etiket);
    }

    /// <summary>Raporu tam ekran önizler. Önizlemeden PDF, Excel ve yazıcıya gönderilebilir.</summary>
    private static void OnizlemeAc(XtraReport rapor)
    {
        using var arac = new ReportPrintTool(rapor);
        // Açılırken ayarlanmalı: önizleme penceresi yüklenirken son konumunu geri getirir.
        arac.PreviewRibbonForm.Shown += (_, _) => arac.PreviewRibbonForm.WindowState = FormWindowState.Maximized;
        arac.ShowRibbonPreviewDialog();
    }

    // Ekrandaki filtre ve sıralama Excel dosyasında da korunur; gizli sütunlar dosyaya eklenir.
    private void ExceleAktar() => DosyaKaydet(
        "Excel dosyası (*.xlsx)|*.xlsx", $"kargolar-{DateTime.Now:yyyyMMdd}.xlsx", yol =>
        {
            List<GridColumn> gizliler = _kargoView.Columns.Where(k => !k.Visible).ToList();
            _kargoView.BeginUpdate();
            try
            {
                gizliler.ForEach(k => k.Visible = true);
                _kargoView.ExportToXlsx(yol);
            }
            finally
            {
                gizliler.ForEach(k => k.Visible = false);
                _kargoView.EndUpdate();
            }
        });

    /// <summary>Kayıt yerini sorar, dosyayı yazar ve istenirse klasörde gösterir.</summary>
    private void DosyaKaydet(string filtre, string onerilenAd, Action<string> yaz)
    {
        using var pencere = new SaveFileDialog { Filter = filtre, FileName = onerilenAd };
        if (pencere.ShowDialog(this) != DialogResult.OK) return;

        yaz(pencere.FileName);
        if (XtraMessageBox.Show($"Dosya kaydedildi:\n{pencere.FileName}\n\nKlasörde gösterilsin mi?", "CargoPulse",
                MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            Process.Start("explorer.exe", $"/select,\"{pencere.FileName}\"");
    }

    // ------------------------------------------------------------------ Tanımlar

    private void SubeleriAc() => TanimAc(new TanimForm<Sube>("Şubeler", _servisler.Subeler, (grid, view) =>
    {
        view.Kolon("Ad", "Şube adı");
        view.Kolon("Sehir", "Şehir").ColumnEdit = AcilirListe(grid, MesafeServisi.Sehirler);
        view.Kolon("AktifMi", "Aktif");
    }));

    private void MusterileriAc() => TanimAc(new TanimForm<Musteri>("Müşteriler", _servisler.Musteriler, (_, view) =>
    {
        view.Kolon("AdSoyad", "Ad soyad / unvan");
        view.Kolon("Telefon", "Telefon");
        view.Kolon("Adres", "Adres");
    }));

    private void KuryeleriAc() => TanimAc(new TanimForm<Kurye>("Kuryeler", _servisler.Kuryeler, (grid, view) =>
    {
        view.Kolon("AdSoyad", "Ad soyad");
        view.Kolon("AracTipi", "Araç tipi").ColumnEdit =
            AcilirListe(grid, ["Motosiklet", "Kamyonet", "Kamyon", "Bisiklet"]);

        var subeSecimi = new RepositoryItemLookUpEdit
        {
            DataSource = _servisler.Subeler.Listele(), DisplayMember = "Ad", ValueMember = "SubeId",
            NullText = "Seçiniz", ShowHeader = false, ShowFooter = false
        };
        subeSecimi.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad"));
        grid.RepositoryItems.Add(subeSecimi);
        view.Kolon("SubeId", "Şube").ColumnEdit = subeSecimi;
    }));

    private void TanimAc(XtraForm form)
    {
        PencereAc(form);
        Yenile(); // Değişen adlar kargo listesine yansısın.
    }

    private static RepositoryItemComboBox AcilirListe(GridControl grid, IEnumerable<string> degerler)
    {
        var liste = new RepositoryItemComboBox
        {
            TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor
        };
        liste.Items.AddRange(degerler.ToArray());
        grid.RepositoryItems.Add(liste);
        return liste;
    }
}
