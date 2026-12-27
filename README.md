# CargoPulse

Çok Şubeli Kargo ve AI Gecikme Analiz Sistemi. Nesne Tabanlı Programlama dersi bireysel dönem projesi.

![Ana ekran](docs/ekranlar/ana-ekran.png)

## Özellikler

- Kargo, şube, kurye ve müşteri kayıtları: ekleme, düzenleme, silme, arama, filtreleme, gruplama
- Barkoda uygun takip kodu ve Code 128 barkodlu koli etiketi
- Kurallı durum akışı: Oluşturuldu > Şubede > Yolda > Dağıtımda > Teslim edildi
- **AI risk analizi:** hareket notlarından gecikme/hasar riski (Düşük, Orta, Yüksek) ve aksiyon önerisi
- **Sorgu asistanı:** "İstanbul çıkışlı geciken ekspres kargoları özetle" gibi sorulara kayıtlardan yanıt
- **SLA ve maliyet simülatörü:** teslim süresi, ücret ve kâr/zarar uyarısı
- **Modern arayüz:** yan menü, tıklanabilir özet kartları, renkli durum etiketleri, seçili kargo için ayrıntı paneli ve zaman çizelgesi
- **Raporlama:** şube bazlı günlük manifesto (PDF ve diğer biçimler), Excel'e aktarım

## Ekranlar

| Sorgu asistanı | SLA ve maliyet simülatörü |
|---|---|
| ![Sorgu asistanı](docs/ekranlar/sorgu-asistani.png) | ![Simülatör](docs/ekranlar/simulator.png) |

## Teknolojiler

C# / .NET 9, Windows Forms, DevExpress WinForms 26.1, SQLite, Entity Framework Core 9, Google Gemini API (HttpClient), Visual Studio 2022

## Kurulum

1. Depoyu klonlayın ve `CargoPulse.sln` dosyasını Visual Studio 2022 ile açın.
2. DevExpress lisans anahtarınızı (deneme sürümü de olur) `%AppData%\DevExpress\DevExpress_License.txt` dosyasına kaydedin.
3. Gemini API anahtarınızı PowerShell'de ortam değişkeni olarak tanımlayın:

   ```powershell
   [Environment]::SetEnvironmentVariable("CARGOPULSE_AI_KEY", "anahtariniz", "User")
   ```

4. `CargoPulse.App` projesini başlangıç projesi yapıp F5'e basın. Veritabanı ve kurgusal örnek kayıtlar ilk açılışta oluşur.

Farklı bir model için isteğe bağlı `CARGOPULSE_AI_MODEL` değişkeni kullanılabilir (varsayılan: `gemini-3.8-flash`). Model yoğunsa uygulama yedek Gemini modellerini dener.
Veritabanı `%LocalAppData%\CargoPulse\cargopulse.db` dosyasındadır; silinirse örnek verilerle yeniden kurulur.

## Güvenlik ve gizlilik

API anahtarı koda ve depoya yazılmaz. Müşteri adı, telefonu ve adresi yapay zeka servisine gönderilmez; hareket notları gönderilir.

## Katmanlar

| Proje | Klasör | Görev |
|---|---|---|
| `CargoPulse.Core` | `Domain` | Varlıklar, enum'lar, arayüzler, iş kuralları |
| `CargoPulse.Core` | `Data` | DbContext, repository, unit of work, örnek veri |
| `CargoPulse.Core` | `Services` | Kargo iş akışı, simülatör, filtre, rapor verisi |
| `CargoPulse.Core` | `AI` | Gemini istemcisi, risk analizi, soru çözümleyici |
| `CargoPulse.App` | `Forms`, `Reports` | DevExpress ekranları ve XtraReport raporları |

## Veritabanı şeması

```mermaid
erDiagram
    Subeler ||--o{ Kuryeler : "çalıştırır"
    Subeler ||--o{ Kargolar : "çıkış"
    Subeler ||--o{ Kargolar : "varış"
    Musteriler ||--o{ Kargolar : "gönderir"
    Kuryeler |o--o{ Kargolar : "taşır"
    Kargolar ||--o{ KargoHareketleri : "içerir"
    Subeler ||--o{ KargoHareketleri : "kaydeder"
    Kargolar ||--o{ AiAnalizKayitlari : "analiz edilir"
    Subeler {
        int SubeId PK
        string Ad
        string Sehir
        bool AktifMi
    }
    Kuryeler {
        int KuryeId PK
        string AdSoyad
        string AracTipi
        int SubeId FK
    }
    Musteriler {
        int MusteriId PK
        string AdSoyad
        string Telefon
        string Adres
    }
    Kargolar {
        int KargoId PK
        string TakipKodu UK
        int Tur
        int Durum
        decimal AgirlikKg
        decimal Ucret
        int MusteriId FK
        int CikisSubeId FK
        int VarisSubeId FK
        int KuryeId FK
        datetime OlusturmaTarihi
    }
    KargoHareketleri {
        int HareketId PK
        int KargoId FK
        int SubeId FK
        string Aciklama
        datetime Tarih
    }
    AiAnalizKayitlari {
        int AnalizId PK
        int KargoId FK
        int RiskSeviyesi
        string OzetMetin
        string OnerilenAksiyon
        datetime Tarih
    }
```

## Sınıf yapısı

```mermaid
classDiagram
    IUcretHesaplanabilir <|.. KargoBase
    IRaporlanabilir <|.. KargoBase
    KargoBase <|-- StandartKargo
    KargoBase <|-- EkspresKargo
    KargoBase <|-- IadeKargosu
    KargoBase "1" *-- "*" KargoHareketi
    KargoBase "1" *-- "*" AiAnalizKaydi
    IAiKargoAnalizServisi <|.. KargoAiServisi
    ILlmIstemcisi <|.. GeminiIstemcisi
    KargoAiServisi --> ILlmIstemcisi
    KargoAiServisi --> KargoServisi
    KargoServisi --> IVeriBirimi
    class KargoBase {
        <<abstract>>
        +UcretHesapla(mesafeKm) decimal
        +SlaSuresiHesapla(mesafeKm) TimeSpan
        +DurumGuncelle(durum, sube, aciklama)
        #SlaHesapla(mesafeKm)* TimeSpan
        #UcretiAyarla(hamUcret) decimal
    }
```

## Varsayımlar

Ücret tarifeleri, maliyet katsayıları ve SLA süreleri proje için belirlenmiştir. Mesafeler, şehir koordinatlarından hesaplanan yaklaşık değerlerdir.
