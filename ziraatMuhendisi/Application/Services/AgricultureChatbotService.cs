using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AgricultureChatbot.Application.Interfaces;
using AgricultureChatbot.Application.Strategies;
using AgricultureChatbot.Domain.Models;

namespace AgricultureChatbot.Application.Services
{
    /// <summary>
    /// Teknik Şartname V2 – Ziraat Mühendisi Servis Katmanı.
    /// Giriş: Label, Question, Confidence | Çıkış: { "answer": "...", "redirectToFarmer": bool }
    ///
    /// Kural seti:
    ///   1. Tarım dışı soru → reddet.
    ///   2. Farklı bitki / farklı hastalık sorusu → "Bu soru analiz ettiğim hastalıkla ilgili değil" mesajı.
    ///   3. Geleneksel / günlük tarım sorusu → RedirectToFarmer = true ile çiftçi moduna yönlendir.
    ///   4. Teknik soru (ilaç, etken madde, tedavi yöntemi vb.) → Ziraat Mühendisi cevap verir.
    /// </summary>
    public class AgricultureChatbotService
    {
        private readonly IDiseaseKnowledgeBase _knowledgeBase;
        private readonly EngineerStrategy _engineerStrategy;
        private readonly FarmerStrategy _farmerStrategy;

        // ── Geleneksel / günlük tarım sorusu anahtar kelimeleri ─────────────────
        // Bu kelimeleri içeren sorular teknik değil, pratik tarım sorusudur → Çiftçi Modu
        private static readonly string[] TraditionalFarmingKeywords =
        {
            "sulama", "sulam", "ne zaman sula", "kaç günde sula",
            "budama", "buda", "ne zaman buda",
            "hasat", "ne zaman hasat", "ne zaman biç", "olgunlaş",
            "gübreleme", "gübre", "gübre ver", "hangi gübre", "ne kadar gübre",
            "ekim", "ne zaman ek", "ekim zamanı", "tohum",
            "dikim", "ne zaman dik", "fide",
            "hava", "don", "yağmur", "sıcaklık", "nem",
            "toprak", "hangi toprak", "toprak hazırlık",
            "terbiye", "çardak", "destek", "kazık",
            "meyve seyreltme", "seyreltme",
            "hangi ayda", "hangi mevsim",
            "organik", "doğal yöntem", "geleneksel",
            "yaşlı çiftçi", "dede yöntemi", "atalarımız"
        };

        // ── Teknik soru anahtar kelimeleri ──────────────────────────────────────
        // Bu kelimeleri içeren sorular teknik → Ziraat Mühendisi cevaplar
        private static readonly string[] TechnicalKeywords =
        {
            "ilaç", "ilacı", "hangi ilaç", "ne ilaç",
            "etken madde", "aktif madde", "fungisit", "bakterisit", "pestisit", "insektisit",
            "tedavi", "tedavisi", "nasıl tedavi",
            "doz", "dozaj", "ne kadar ilaç", "kaç ml",
            "uygulama", "nasıl uygula", "nasıl kullan",
            "püskürt", "sprey",
            "enfeksiyon", "bulaşma", "yayılma",
            "hastalık", "hastalığı", "teşhis",
            "semptom", "belirti", "bulgu",
            "mantar", "bakteri", "virüs", "fungal", "viral", "bakteriyel",
            "karantina", "karantinaya al",
            "ne yapmalıyım", "nasıl bir yol", "nasıl mücadele",
            "önlem", "koruma", "önleyici",
            "biyolojik mücadele",
            "neden", "neden oldu", "nasıl bulaşır",
            "teknik", "yöntem", "protokol"
        };

        public AgricultureChatbotService(IDiseaseKnowledgeBase knowledgeBase)
        {
            _knowledgeBase = knowledgeBase;
            _engineerStrategy = new EngineerStrategy();
            _farmerStrategy   = new FarmerStrategy();
        }

        /// <summary>
        /// Teknik Şartname V2 Bölüm 4.1 – Ziraat Mühendisi Servisi.
        /// </summary>
        public async Task<ChatAnswer> GetEngineerAnswerAsync(ChatRequest request)
        {
            // 0. — Normalleştirilmiş soru
            string lowerQ = Normalize(request.Question);

            // 1. — Guardrail: Tarım dışı soruları reddet
            if (!IsAgriculturalQuery(lowerQ))
            {
                return new ChatAnswer
                {
                    Answer = _engineerStrategy.GetRefusalMessage()
                };
            }

            // 2. — Analiz edilen hastalık bilgisini yükle
            var analyzedDisease = _knowledgeBase.GetDiseaseByClassName(request.Label);

            // 3. — Farklı bitki / farklı hastalık sorusu kontrolü
            //      Kullanıcı analiz edilmeyen bir bitkiden/hastalıktan bahsediyorsa reddet.
            var offTopicResult = CheckOffTopicQuestion(lowerQ, request.Label, analyzedDisease);
            if (offTopicResult != null)
                return offTopicResult;

            // 4. — Confidence çok düşük ise uyar (analiz edilen hastalıkla ilgili sorudaysa)
            string lbl = request.Label.ToLowerInvariant();
            if (request.Confidence < ConfidenceThresholds.VeryLow)
            {
                return new ChatAnswer
                {
                    Answer = $"⚠️ Güven oranı çok düşük (%{request.Confidence * 100:F0}). " +
                             "Görüntü daha net bir şekilde çekilip tekrar analiz edilmelidir. " +
                             "Tanı yapılamadığından ilaç önerisi sunmak uygun değildir."
                };
            }

            // 5. — Geleneksel / pratik tarım sorusu mu? → Çiftçi Moduna yönlendir
            if (IsTraditionalFarmingQuestion(lowerQ) && !IsTechnicalQuestion(lowerQ))
            {
                string diseaseName = analyzedDisease?.TurkishName ?? request.Label;
                return new ChatAnswer
                {
                    Answer = $"🌾 Bu soru teknik bir konu olmaktan çok geleneksel tarım pratiğiyle ilgili görünüyor. " +
                             $"Bu tür sorular için **Çiftçi Modunu** kullanmanızı öneririm — " +
                             $"Çiftçi Modumuz günlük tarım uygulamaları, sulama, hasat ve pratik öneriler konusunda daha uygun cevaplar verecektir.\n\n" +
                             $"_(Not: Sorunuz '{diseaseName}' hastalığına ilişkin teknik bir konu değilse Çiftçi Modunu seçiniz.)_",
                    RedirectToFarmer = true
                };
            }

            // 6. — Teknik soru: Ziraat Mühendisi cevap verir
            var diagnosisContext = new DiagnosisContext
            {
                DetectedDisease  = analyzedDisease?.ClassName ?? request.Label,
                PlantType        = analyzedDisease?.Plant ?? "Bilinmiyor",
                ConfidenceScore  = request.Confidence,
                DiseaseDetails   = analyzedDisease
            };

            string rawAnswer = await GenerateAnswerAsync(diagnosisContext, request.Question);

            // 7. — Confidence uyarı öneki
            if (request.Confidence < ConfidenceThresholds.Low)
            {
                rawAnswer = $"🟡 Not: Güven oranı orta düzeyde (%{request.Confidence * 100:F0}). " +
                            "Aşağıdaki bilgiler referans amaçlıdır, uzman denetimi önerilir.\n\n" + rawAnswer;
            }
            else if (request.Confidence < ConfidenceThresholds.High)
            {
                rawAnswer = $"🟢 Güven oranı: %{request.Confidence * 100:F0}\n\n" + rawAnswer;
            }

            return new ChatAnswer { Answer = rawAnswer };
        }

        // ── Yardımcı metotlar ────────────────────────────────────────────────────

        /// <summary>
        /// Türkçe karakterleri ASCII'ye indirger; küçük harfe çevirir.
        /// </summary>
        private static string Normalize(string s) =>
            s.ToLowerInvariant()
             .Replace("ı", "i").Replace("ğ", "g").Replace("ü", "u")
             .Replace("ş", "s").Replace("ö", "o").Replace("ç", "c");

        /// <summary>
        /// Tarım dışı (yasak konu) sorular için false döner.
        /// </summary>
        private bool IsAgriculturalQuery(string normalizedQuery)
        {
            if (string.IsNullOrWhiteSpace(normalizedQuery)) return false;

            string[] forbidden =
            {
                "siyaset", "politika", "futbol", "basketbol", "magazin",
                "yazilim", "kod", "film", "dizi", "muzik", "oyun", "kripto"
            };

            foreach (var w in forbidden)
                if (normalizedQuery.Contains(w)) return false;

            return true;
        }

        /// <summary>
        /// Kullanıcının analiz edilen hastalık/bitkiyle ilgisi olmayan bir bitki/hastalık
        /// sorduğunu tespit eder. Tespit edilirse reddedici bir ChatAnswer döner; aksi hâlde null.
        /// </summary>
        private ChatAnswer CheckOffTopicQuestion(string lowerQ, string label, DiseaseInfo analyzedDisease)
        {
            // Analiz edilen bitkiyi tespit et
            string lbl = label.ToLowerInvariant();
            bool labelIsDomates  = lbl.Contains("tomato")  || lbl.Contains("domates");
            bool labelIsBiber    = lbl.Contains("pepper")  || lbl.Contains("biber");
            bool labelIsPatates  = lbl.Contains("potato")  || lbl.Contains("patates");

            // Kullanıcının sorduğu bitkiyi tespit et
            bool asksDomates  = lowerQ.Contains("domates");
            bool asksBiber    = lowerQ.Contains("biber");
            bool asksPatates  = lowerQ.Contains("patates");

            // Desteklenmeyen bitki adları
            string[] unsupported = {
                "karpuz", "kavun", "elma", "armut", "kiraz", "kayisi", "seftali",
                "cilek", "uzum", "limon", "portakal", "mandalina", "erik", "ceviz",
                "findik", "zeytin", "bugday", "arpa", "misir", "aycicegi", "pamuk"
            };

            foreach (var plant in unsupported)
            {
                if (lowerQ.Contains(plant))
                {
                    return new ChatAnswer
                    {
                        Answer = $"🚫 '{plant.ToUpper()}' şu anda uzmanlık alanım dışındadır. " +
                                 $"Yalnızca analiz edilen bitki ({analyzedDisease?.TurkishName ?? label}) için " +
                                 "sorularınıza cevap verebilirim."
                    };
                }
            }

            // Kullanıcı soru içinde farklı desteklenen bir bitkiden bahsediyorsa reddet
            bool mentionsDifferentPlant =
                (asksDomates && !labelIsDomates) ||
                (asksBiber   && !labelIsBiber)   ||
                (asksPatates && !labelIsPatates);

            if (mentionsDifferentPlant)
            {
                string analyzedPlantName = analyzedDisease?.Plant ?? label;
                string askedPlant = asksDomates ? "Domates" : asksBiber ? "Biber" : "Patates";

                return new ChatAnswer
                {
                    Answer = $"🔍 Analiz edilen bitki **{analyzedPlantName}** iken siz **{askedPlant}** hakkında soru sordunuz.\n\n" +
                             $"Ziraat Mühendisi modeli yalnızca o an analiz edilen bitki ve hastalık üzerinden " +
                             $"cevap verebilir. Lütfen **{analyzedPlantName}** ile ilgili sorularınızı sorunuz.\n\n" +
                             $"_(Farklı bir bitki analiz etmek için lütfen yeni bir görüntü yükleyiniz.)_"
                };
            }

            return null; // Soru konu dışı değil
        }

        /// <summary>
        /// Sorunun geleneksel / pratik tarım sorusu olup olmadığını kontrol eder.
        /// </summary>
        private bool IsTraditionalFarmingQuestion(string normalizedQ)
        {
            foreach (var kw in TraditionalFarmingKeywords)
                if (normalizedQ.Contains(Normalize(kw))) return true;
            return false;
        }

        /// <summary>
        /// Sorunun teknik (ilaç, etken madde, tedavi yöntemi vb.) soru olup olmadığını kontrol eder.
        /// </summary>
        private bool IsTechnicalQuestion(string normalizedQ)
        {
            foreach (var kw in TechnicalKeywords)
                if (normalizedQ.Contains(Normalize(kw))) return true;
            return false;
        }

        /// <summary>
        /// Veritabanındaki gerçek verileri kullanarak profesyonel teknik yanıt oluşturur.
        /// Sadece analiz edilen hastalık bilgisi kullanılır.
        /// </summary>
        private async Task<string> GenerateAnswerAsync(DiagnosisContext context, string question)
        {
            await Task.Delay(200); // simüle edilmiş gecikme

            if (context.DiseaseDetails == null)
            {
                return "Belirlediğiniz etiket veya sorunuzla ilgili veritabanında detaylı tedavi bilgisi bulunamadı. " +
                       "Genel koruma önlemleri almanızı öneririm.";
            }

            var d = context.DiseaseDetails;
            string ingredients = d.ActiveIngredients != null && d.ActiveIngredients.Count > 0
                ? string.Join(", ", d.ActiveIngredients)
                : "Spesifik kimyasal ilaç önerilmemektedir (kültürel önlem yeterlidir).";

            string matchingRatioText = $"veritabanımızdaki bilimsel verilerle %{context.ConfidenceScore * 100:F0} oranında uyumludur.";

            return $@"--- ZİRAAT MÜHENDİSİ TEKNİK RAPORU ---
📢 TEŞHİS: {d.TurkishName}
⚠️ TEHLİKE SEVİYESİ: {d.DangerLevel}
🌱 BİTKİ TÜRÜ: {d.Plant}

✅ ÖNERİLEN TEDAVİ:
{d.Treatment}

💊 ÖNERİLEN ETKEN MADDELER:
{ingredients}

📝 MÜHENDİS NOTU: 
'{question}' sorunuza istinaden; yukarıdaki tedavi protokolü {matchingRatioText}";
        }

        /// <summary>
        /// Çiftçi Modu – Samimi, pratik, halk diliyle tarım danışmanlığı.
        /// Sadece analiz edilen hastalık üzerinden cevap verir.
        /// </summary>
        public async Task<ChatAnswer> GetFarmerAnswerAsync(ChatRequest request)
        {
            await Task.Delay(100);

            string lowerQ = Normalize(request.Question);

            // Tarım dışı soruları reddet
            if (!IsAgriculturalQuery(lowerQ))
                return new ChatAnswer { Answer = _farmerStrategy.GetRefusalMessage() };

            var analyzedDisease = _knowledgeBase.GetDiseaseByClassName(request.Label);

            // Farklı bitki / hastalık sorusu kontrolu
            var offTopic = CheckOffTopicQuestion(lowerQ, request.Label, analyzedDisease);
            if (offTopic != null)
                return offTopic;

            // Çiftçi persona sistemi
            var context = new DiagnosisContext
            {
                DetectedDisease = analyzedDisease?.ClassName ?? request.Label,
                PlantType       = analyzedDisease?.Plant ?? "Bilinmiyor",
                ConfidenceScore = request.Confidence,
                DiseaseDetails  = analyzedDisease
            };

            // Teknik soru çiftçiden gelmişse → Ziraat Mühendisine yönlendir
            if (IsTechnicalQuestion(lowerQ) && !IsTraditionalFarmingQuestion(lowerQ))
            {
                string diseaseName = analyzedDisease?.TurkishName ?? request.Label;
                return new ChatAnswer
                {
                    Answer = $"👨‍🌾 Bu iş biraz teknik konu kardeşim, " +
                             $"ilaç, etken madde veya hastalık tedavisi gibi konular için " +
                             $"**Ziraat Mühendisi Modunu** kullanman seni doğru yere götürür. " +
                             $"Ben daha çok sulama, budama, hasat, gübre gibi pratik işlerde yardımcı olurum!",
                    RedirectToFarmer = false  // Ziraat moduna yönlendir
                };
            }

            // Geleneksel çiftçi cevabı üret
            string farmerAnswer = await GenerateFarmerAnswerAsync(context, request.Question);
            return new ChatAnswer { Answer = farmerAnswer };
        }

        /// <summary>
        /// Çiftçi persona'sıyla samimi ve pratik bir cevap oluşturur.
        /// </summary>
        private async Task<string> GenerateFarmerAnswerAsync(DiagnosisContext context, string question)
        {
            await Task.Delay(100);

            if (context.DiseaseDetails == null)
            {
                return "🌿 Bak güzel kardeşim, biraz daha detay versene bana. " +
                       "Ekinindeki tam dert ne, sormak istediğini biraz açar mısın? " +
                       "Toprak işi bu, düzgün anlaşalım ki doğru rehberlik yapayim.";
            }

            var d = context.DiseaseDetails;
            string alert = (d.DangerLevel == "Çok Yüksek" || d.DangerLevel == "Yüksek")
                ? "🔴 DİKKAT! Bu dert ciddi, tarlayı yakabilir. Hemen harekete geç!"
                : "🟢 Bu dertle başa çıkabiliriz, korkma.";

            string lowerQ = Normalize(question);

            // Konuya özel pratik öneriler
            string practicalAdvice;
            if (lowerQ.Contains("sulam") || lowerQ.Contains("su"))
                practicalAdvice = "💧 Sulama için; hasta bitkileri sabah erken sula, yapraklara su değmemeye dikkat et. " +
                                  "Kök çevresine sulama daha faydalıdır, dış yaprakları islatırsan hastalık daha da yayılır.";
            else if (lowerQ.Contains("budama") || lowerQ.Contains("buda"))
                practicalAdvice = "✂️ Hasta dal ve yaprakları hemen buda; budadıktan sonra aleti dezenfekte et (bir damla çarşı suyu ile). " +
                                  "Kesin dalları tarlaya bırakma, topla ve imha et.";
            else if (lowerQ.Contains("hasat") || lowerQ.Contains("olgunlas") || lowerQ.Contains("bic"))
                practicalAdvice = "🌱 Hasta bitkilerden hasat yaparken dikkatli ol; hastalıklı meyveler ayrı bir sepete topla, " +
                                  "sağlıklı ürünlerle karıştırma. Hasat sonrası tarla temizliği çok önemli.";
            else if (lowerQ.Contains("gubre") || lowerQ.Contains("gubre"))
                practicalAdvice = "🌾 Gübre konusunda; hasta bitkilere azotlu gübre fazla verme, bu hastalik daha da alevlenebilir. " +
                                  "Organik gübre ya da kompost daha makbul olur bu dönemde.";
            else
                practicalAdvice = "🌿 Genel öneri olarak; hasta bitkilere ayrı el degdirme, " +
                                  "tarla işi yaparken sağlıklı bitkilerden başla, hasta olanlara en son bak. " +
                                  "Ve tabii ki tarla temizliği çok önemli.";

            return $"👨‍🌾 Evvelallah, bak sana kendi tecrübemden anlatıyim:\n\n" +
                   $"{alert}\n\n" +
                   $"🌱 Bu dert: {d.TurkishName}\n" +
                   $"🌾 Yapilacaklar: {d.Treatment}\n\n" +
                   $"{practicalAdvice}\n\n" +
                   $"💡 Teknik ilaç, etken madde veya hastalık hakkında daha fazla bilgi istersen " +
                   $"**Ziraat Mühendisi Modunu** kullanabilirsin kardeşim!";
        }
    }
}
