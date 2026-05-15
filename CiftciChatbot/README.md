# 🌱 PlantPlus: Hibrit Yapay Zeka Destekli Bitki Sağlığı Analiz Sistemi (v5.0)

PlantPlus, tarımsal görüntü işleme modellerinden gelen verileri, doğal dil işleme (NLP) teknikleriyle birleştirerek çiftçilere eyleme geçirilebilir içgörüler sunan hibrit bir karar destek sistemidir. 

---

## 📌 Proje Amacı

Tarım uygulamalarında kullanılan yapay zeka modellerinden gelen ham hastalık etiketlerini, çiftçinin soru niyetiyle birleştirerek **insanca, anlaşılır ve eyleme geçirilebilir yanıtlar** üretmek.

---

## 🏗️ Teknik Mimari: Hibrit Yaklaşım

Sistem, **Semantik Anlama** ve **Deterministik Karar Verme** süreçlerini birbirinden ayırarak yüksek doğruluk ve güvenilirlik sağlar.

### 1. Semantik Katman (ML.NET Data Classification)
-   **Teknoloji:** ML.NET Multiclass Classification (`SdcaMaximumEntropy`).
-   **İşlev:** Kullanıcının serbest metin girişlerini analiz ederek niyet (Intent) tespiti yapar.
-   **Veri Odaklılık:** Binlerce farklı soru kalıbını, matematiksel vektör uzayında temsil ederek 4 ana sınıfa (`NEDEN`, `COZUM`, `DURUM`, `ILAC`) yerleştirir.

### 2. Mantıksal Katman (Deterministic Logic & Response Dispatching)
-   **İşlev:** Sınıflandırılmış niyeti, yapılandırılmış bilgi bankasındaki (`DiseaseDatabase`) ilgili veri alanlarıyla eşleştirir.
-   **Güvenilirlik:** Yanıt üretimi kurallara dayalıdır; bu sayede sistem halüsinasyon görmez ve her zaman tutarlı/doğrulanmış bilgi sunar.

---

## 🗂️ Dosya Yapısı

```
chatbot/
├── PlantPlusChatbot.Api/           # C# ASP.NET Core Web API
│   ├── Controllers/
│   │   └── AnalyzeController.cs   # POST /analyze, GET /
│   ├── Models/
│   │   ├── UserQuery.cs           # İstek modeli
│   │   └── IntentResponse.cs      # Yanıt modeli
│   ├── Services/
│   │   ├── MlIntentService.cs     # ML.NET tabanlı multiclass intent sınıflandırma
│   │   └── DiseaseService.cs      # Etiket normalizasyonu + hastalık bilgisi
│   ├── Data/
│   │   ├── training_data.csv      # ML.NET model eğitim verisi
│   │   ├── DiseaseDatabase.cs     # Hastalık veritabanı + TAG_MAPPING
│   │   └── IntentProfiles.cs      # Intent sinyal profilleri (fallback)
│   ├── Program.cs                 # Uygulama başlangıcı, DI, Swagger
│   └── PlantPlusChatbot.Api.csproj
├── PlantPlusChatbot.sln
├── dokumanlar/                    # Kurumsal Bilgi Bankası (Knowledge Base)
│   ├── 00-proje/                  # Değişim günlüğü ve genel dokümanlar
│   ├── 10-arastirma/              # Algoritma ve optimizasyon araştırmaları
│   ├── 20-veri-setleri/           # Veri envanteri ve augmentation detayları
│   ├── 30-testler/                # Sürüm bazlı test suitleri
│   └── 90-raporlar/               # Akademik ve profesyonel raporlar
├── tests/                         # Test Projeleri ve Scriptleri
│   ├── ModelTester/               # Model performans test projesi
│   └── DataAugmentor/             # Veri artırımı (augmentation) scripti
├── baslat.bat                     # Uygulamayı başlatan CMD scripti
└── README.md                      # Bu dosya
```

---

## ⚙️ Teknoloji Stack

| Bileşen | Teknoloji / Yaklaşım |
|---|---|
| **Web Framework** | ASP.NET Core Web API 9.0 (C#) |
| **Sınıflandırma Motoru** | ML.NET (Machine Learning for .NET) |
| **NLP Algoritması** | SdcaMaximumEntropy (Multiclass Classification) |
| **Data Sanitization** | Tag Normalization & Mapping Engine |
| **API Documentation** | Swagger / OpenAPI 3.0 |
| **Safety Protocol** | Redirect-to-Expert (Ziraat Mühendisi Yönlendirme Duvarı) |

---

## 🚀 Nasıl Çalıştırılır?

`baslat.bat` dosyasına çift tıklayın. Otomatik olarak:

1. .NET SDK kurulu mu kontrol eder
2. Projeyi derler (`Release` modunda)
3. Sunucuyu `http://127.0.0.1:8000` adresinde başlatır
4. Tarayıcıda Swagger arayüzünü otomatik açar

**Gereksinim:** [.NET 8 veya üstü SDK](https://dotnet.microsoft.com/download)

### Manuel Çalıştırma

```bash
dotnet build PlantPlusChatbot.Api\PlantPlusChatbot.Api.csproj
dotnet run --project PlantPlusChatbot.Api\PlantPlusChatbot.Api.csproj
```

---

## 🔗 Erişim Adresleri

| Sayfa | URL |
|---|---|
| API Ana Sayfa | http://127.0.0.1:8000 |
| Swagger UI (Test) | http://127.0.0.1:8000/swagger |

---

## 📡 API Spesifikasyonları

### `POST /analyze`

Sistemin ana endpoint'idir. Girdi olarak serbest metin ve hastalık etiketi alır.

**İstek Gövdesi:**
```json
{
  "text": "Bu bitkiye ne yapmalıyım?",
  "disease_tag": "Tomato_Early_blight"
}
```

**Örnek Yanıt (Teknik Çıktı Mimarisi):**
```json
{
  "original_text": "Bu bitkiye ne yapmalıyım?",
  "intent": "ÇÖZÜM",
  "confidence": 0.87,
  "reasoning": "Cümlede eylem beklentisi veya 'nasıl/ne yapılır' tipi yönlendirici ifade var.",
  "disease_title": "Domates - Erken Yanıklık",
  "answer": "Bunu nasıl çözeriz diye sormuşsunuz. Kültürel olarak yapmanız gereken şu: ..."
}
```

---

## 🧠 Intent (Niyet) Sistemi: Hibrit Karar Mekanizması

Sistem, "Anlama" ve "Cevaplama" süreçlerini birbirinden izole eden hibrit bir mimari kullanır. Bu yapı yazılımın test edilebilirliğini ve ölçeklenebilirliğini artırır.

### 1. Semantik Anlama (Çok Sınıflı Veri Sınıflandırma - Data Classification)
Çiftçinin sorusu, **ML.NET (`SdcaMaximumEntropy`)** kullanılarak eğitilmiş bir model tarafından analiz edilir ve matematiksel vektör uzayında 4 ana sınıftan birine yerleştirilir. "Domatesim neden sarardı?" ile "Yapraklar niye sarı?" farklı kelimeler içerse de model tarafından aynı Intent sınıfına (`NEDEN_ANALIZI`) atanır.

| Intent | Sınıflandırma Örnekleri (Eğitim Verisi) |
|---|---|
| **Neden Analizi** | "Neden oldu?", "Nereden geldi?", "Sebebi ne?" |
| **Çözüm** | "Ne yapmalıyım?", "Nasıl kurtarırım?", "Çaresi nedir?", "Yardım et" |
| **Durum Değerlendirme** | "Bu normal mi?", "Ölüyor mu?", "Ciddi mi?" |
| **İlaç / Müdahale** | "Hangi ilaç?", "Ne sıkayım?", "Fungisit lazım mı?" |
| **Önlem** | "Nasıl korurum?", "Sıçramaması için ne yapmalı?" |

> [!IMPORTANT]
> **İLAÇ / MÜDAHALE Güvenlik Duvarı (Safety Wall):** Ziraat mühendisliği uzmanlık gerektirdiği için, sistem herhangi bir kimyasal ilaç ismi vermez. Bu niyetteki tüm sorular otomatik olarak uygulamadaki **'Ziraat Mühendisi Chatbot'u'**na yönlendirilir.

### 2. Skor Katmanları (Heuristic Analysis)
Model sınıflandırmasına ek olarak, güveni artırmak için ağırlıklı skor tabanlı destekleyiciler kullanılır:

| Katman | Ağırlık | Açıklama |
|---|---|---|
| `StrongSignals` | 3.0 | Tartışmasız sinyal (örn: "ne yapmalıyım") |
| `Keywords` | 1.0 | Normal tetikleyiciler |
| `ContextHints` | 0.5 | Zayıf ama destekleyici bağlam |

### 3. Mantıksal Eşleştirme ve Akıllı Kurallar (Business Logic & Dispatching)
Veri Sınıflandırma işlemi bittikten sonra "Hangi alanın gösterileceği" kararı deterministik (belirli) bir kural setine bırakılır. Modelin tespit ettiği sınıf (örn: `ÇÖZÜM`), `DiseaseDatabase` üzerindeki ilgili veri alanına yönlendirilir (Response Dispatching).

- **Kelime Sayısı Kontrolü (Zero-Signal Protection):** Tek kelimelik girişler (örn: "Leke") model için zayıf sinyaldir. Bu durumda sistem ML'i bypass ederek otomatik olarak `DURUM DEĞERLENDİRME` moduna geçer.
- **Güven (Confidence) Eşiği:** Eğer ML modeli tahminde `%50`nin altında kalırsa, yanıt bir olasılık çerçevesine sokulur ve başına `"Anladığım kadarıyla şunu sormak istediniz..."` eklenir.
- **Belirsizlik Notu:** Rakip intent puanı birinciye çok yakınsa, `Reasoning` (gerekçe) alanına sistem tarafından belirsizlik notu düşülür.

---

## 📚 Dokümantasyon (Bilgi Bankası)

Proje bilgileri, araştırma sonuçları ve performans raporları [dokumanlar/](dokumanlar/) dizininde organize edilmiştir:

- **[00-Proje](dokumanlar/00-proje/):** Vizyon, hedefler ve [Değişim Günlüğü](dokumanlar/00-proje/degisim-gunlugu.md).
- **[10-Arastirma](dokumanlar/10-arastirma/):** [Algoritma Karşılaştırmaları](dokumanlar/10-arastirma/algoritmalar.md) ve [Optimizasyon Süreci](dokumanlar/10-arastirma/optimizasyon.md).
- **[20-Veri-Setleri](dokumanlar/20-veri-setleri/):** [Eğitim Verisi Envanteri](dokumanlar/20-veri-setleri/envanter.md).
- **[30-Testler](dokumanlar/30-testler/):** [Sürüm Bazlı Test Sonuçları](dokumanlar/30-testler/README.md).
- **[90-Raporlar](dokumanlar/90-raporlar/):** [Akademik Performans Raporu](dokumanlar/90-raporlar/akademik.md).

---

## 🔄 Tag Normalizasyonu (Veri Arındırma / Data Sanitization)

Kamera ve saha modellerinden gelen ham hastalık etiketleri her zaman temiz formatta olmayabilir. Sistem, Bulanık Eşleşme (Fuzzy Matching) ve haritalama mantığıyla gelen kirli veriyi standart forma çevirerek bilgi bankasıyla uyumlu hale getirir.

**Örnek Veri Arındırma (Data Sanitization):**
```
"Bacterial_spot_tomato_yeni"  →  "Tomato_Bacterial_spot"
"Leaf_Mold_tomato_yrni"       →  "Tomato___Leaf_Mold"   (Yazım hatası düzeltme)
```

---

## 📋 Yapılanlar (Özet)

- [x] FastAPI projesi kuruldu *(v1–v2, arşivlendi ve silindi)*
- [x] `POST /analyze` endpoint'i oluşturuldu
- [x] 4 kategorili Intent sınıflandırma sistemi yazıldı
- [x] 20+ hastalık için çiftçi dostu Türkçe yanıt veritabanı hazırlandı
- [x] Yanlış/farklı model etiketleri için tag normalizasyon haritası eklendi
- [x] Her intent için özel yanıt şablonları tanımlandı
- [x] Bilinmeyen etiket ve niyet için fallback yanıtlar eklendi
- [x] **v2.0** — Ağırlıklı skor tabanlı intent sistemi (`confidence` + `reasoning`)
- [x] **v3.0** — Python → **C# / ASP.NET Core Web API** yapısal geçişi
- [x] **v3.0** — Servis katmanlı mimari (Controllers / Services / Data)
- [x] **v3.0** — `baslat.bat` .NET SDK destekli olarak güncellendi
- [x] **v4.0** — ML.NET `MulticlassClassification` entegrasyonu tamamlandı
- [x] **v4.0** — `legacy/` klasörü tamamen sistemden kaldırıldı
- [x] **v5.0** — QA Çerçevesi (100+ test sorusu) ve Analiz Raporu oluşturuldu
- [x] **v5.0** — İLAÇ / MÜDAHALE için kurumsal güvenlik duvarı (Safety Wall) uygulandı

---

## 🗺️ Sonraki Adımlar (Planlanan)

- [ ] Eğitim verisinin (`training_data.csv`) çeşitlendirilmesi
- [ ] Kullanıcı geri bildirimleriyle modelin periyodik yeniden eğitilmesi (Feedback Loop)
- [ ] Daha fazla bitki ve hastalık türü için yanıt setinin genişletilmesi
- [ ] Mobil uygulama (CCMS) ile gerçek ortam saha testleri
- [ ] Handler Mapping (Dictionary Function) tasarım deseninin Controller'a entegrasyonu
