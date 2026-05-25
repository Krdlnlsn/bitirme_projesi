using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AgricultureChatbot.Domain.Models
{
    /// <summary>
    /// Görüntü işleme modelinde tanımlanan hastalık/durum bilgisi.
    /// </summary>
    public class DiseaseInfo
    {
        public int Index { get; set; }
        public string ClassName { get; set; }
        public string Plant { get; set; }
        public string TurkishName { get; set; }
        public string Treatment { get; set; }
        public List<string> ActiveIngredients { get; set; } = new List<string>();
        public string DangerLevel { get; set; } // Düşük, Orta, Yüksek, Çok Yüksek
    }

    /// <summary>
    /// Görüntü işleme pipeline'ından gelen zenginleştirilmiş teşhis bağlamı.
    /// </summary>
    public class DiagnosisContext
    {
        public string PlantType { get; set; }
        public string DetectedDisease { get; set; }
        public double ConfidenceScore { get; set; }
        public DiseaseInfo DiseaseDetails { get; set; }
    }

    /// <summary>
    /// Teknik Şartname V2 – Bölüm 3 (Ziraat Mühendisi API):
    /// POST /api/chat giriş parametreleri: Label (string), Question (string), Confidence (double)
    /// </summary>
    public class ChatRequest
    {
        /// <summary>Görüntü modeli tarafından üretilen sınıf etiketi (örn: "domates_erken_yaniklik")</summary>
        [Required]
        public string Label { get; set; }

        /// <summary>Kullanıcının sormak istediği soru ("Hangi ilacı kullanmalıyım?")</summary>
        [Required]
        public string Question { get; set; }

        /// <summary>Görüntü modelinin güven oranı (0.0 – 1.0). Düşükse uyarı üretilir.</summary>
        [Range(0.0, 1.0)]
        public double Confidence { get; set; }

        /// <summary>Kullanıcı modası: "engineer" (Ziraat Mühendisi) veya "farmer" (Çiftçi). Varsayılan: engineer.</summary>
        public string Mode { get; set; } = "engineer";
    }

    /// <summary>
    /// Teknik Şartname V2 – Bölüm 3: Çıkış formatı { "answer": "string", "redirectToFarmer": bool }
    /// </summary>
    public class ChatAnswer
    {
        public string Answer { get; set; }

        /// <summary>
        /// true ise Flutter tarafı soruyu Çiftçi Moduna yönlendirmeli.
        /// Geleneksel / gündelik tarım soruları için Ziraat Mühendisi bu bayrağı döner.
        /// </summary>
        public bool RedirectToFarmer { get; set; } = false;
    }

    // ── İç kullanım (servis katmanı) ──────────────────────────────────────────

    public class DiagnosisEnrichedInput
    {
        public string Question { get; set; }
        public DiagnosisContext Diagnosis { get; set; }
    }

    public class ChatResponse
    {
        public string Content { get; set; }
        public bool IsSuccess { get; set; }
        public string RefusalMessage { get; set; }
        public bool IsLowConfidence { get; set; }
        public string ConfidenceWarning { get; set; }
        public DateTime ResponseDate { get; set; } = DateTime.Now;
    }

    /// <summary>Confidence eşik sabitleri (Teknik Şartname V2 – Bölüm 4.1)</summary>
    public static class ConfidenceThresholds
    {
        /// <summary>Bu değerin altında kullanıcı uyarılır, cevap verilmez.</summary>
        public const double VeryLow = 0.50;

        /// <summary>Bu değerin altında uyarı mesajı eklenir ama cevap yine de üretilir.</summary>
        public const double Low = 0.70;

        /// <summary>Bu değerin üzerinde tam güven ile cevap verilir.</summary>
        public const double High = 0.85;
    }
}
