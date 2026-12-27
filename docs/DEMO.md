# Canlı demo senaryosu (yaklaşık 5 dakika)

Önceden: uygulamayı bir kez aç, internet bağlantısını ve bir risk analizini dene.

1. **Ana ekran.** Özet kartlarını göster; "Geciken" kartına tıkla, liste süzülür. Kırmızı takip kodları SLA süresi aşılmış kargolardır. "Tüm kargolar" ile geri dön.
2. **Yeni kargo.** "Yeni kargo": Ekspres, bir müşteri, Kadıköy > Çankaya, bir kurye, 5 kg.
   Tür değişince ücretin değiştiğini göster (çok biçimlilik). Kaydet, takip kodunu göster.
3. **Hareket.** Sağ panelde "Durum güncelle": Şubede, "Şubeye kabul edildi." Sonra Yolda, "Ankara aracına yüklendi."
   Listede yalnızca geçerli durumların çıktığını belirt.
4. **Not.** Sağ panelde "Not": "Koli ıslanmış ve köşesi ezilmiş, araç arızası nedeniyle bekliyor."
5. **AI risk analizi.** Sağ panelde "Risk analizi". Sonuç "Yapay zeka analizleri" sekmesinde açılır, tabloda risk etiketi belirir.
6. **Sorgu asistanı.** "İstanbul çıkışlı geciken ekspres kargoları özetle". Yanıtın altındaki filtre ve kayıt sayısını açıkla.
7. **Filtreleme.** Arama kutusuna "Ankara" yaz. Sonra "Durum" başlığına sağ tıklayıp "Bu sütuna göre grupla" seç.
8. **Simülatör.** İade, 5 kg, İstanbul > Ankara: zarar uyarısını göster.
9. **Rapor.** "Günlük manifesto": Kadıköy, bugün. "Manifesto PDF" ile dosyaya kaydet. Ardından sağ paneldeki "Etiket" ile barkodu göster.

**İnternet kesilirse:** 5. ve 6. adımda uygulama çökmez, uyarı verir. Daha önce yapılmış analizler veritabanında kayıtlıdır, onları göster.

## Sorulabilecek sorular

| Soru | Kısa cevap | Dosya |
|---|---|---|
| `KargoBase` neden abstract? | Türü belli olmayan kargo olamaz; tarife ve SLA'yı türeyen sınıf vermek zorundadır. | `KargoBase.cs` |
| Çok biçimlilik nerede? | `UcretHesapla` aynı çağrıdır; `TabanUcret`, `UcretiAyarla`, `SlaHesapla` her türde farklıdır. | `EkspresKargo.cs` |
| Şablon metot (Template Method) nerede? | `CizimListesi<T>` kaydırma ve yerleşimi yapar; zaman çizelgesi ve sohbet yalnızca kendi öğesini çizer. | `CizimListesi.cs` |
| Kapsülleme nerede? | Property'ler `private set`. Durum yalnızca `DurumGuncelle` ile, kurallara göre değişir. | `KargoBase.cs` |
| Generic nerede? | `IRepository<T>`, `KayitServisi<T>`, `TanimForm<T>`: şube, kurye ve müşteri aynı kodu kullanır. | `KayitServisi.cs` |
| Üç sınıf veritabanında nasıl tutuluyor? | TPH ile tek tabloda; sınıfı `Tur` sütunu belirler. | `CargoPulseDbContext.cs` |
| Yapay zeka yanlış yanıt verirse? | JSON şeması istenir ve yanıt doğrulanır; geçersizse kaydedilmez. Sayıları C# hesaplar. | `KargoAiServisi.cs` |
| API anahtarı nerede? | Ortam değişkeninde; kodda ve GitHub'da yok. | `AiAyarlari.cs` |
