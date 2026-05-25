using AgricultureChatbot.Application.Interfaces;
using AgricultureChatbot.Domain.Models;
using System;
using System.Linq;

namespace AgricultureChatbot.Application.Strategies
{
    /// <summary>
    /// Teknik Şartname V2 – Ziraat Mühendisi Persona Stratejisi.
    /// Confidence değerine göre sistem promptunu dinamik olarak oluşturur.
    /// </summary>
    public class EngineerStrategy : IPersonaStrategy
    {
        public string GetSystemPrompt(DiagnosisContext context)
            => GetSystemPromptWithConfidence(context, context?.ConfidenceScore ?? 1.0);

        /// <summary>
        /// Confidence değerine göre uyarlanmış sistem promptu.
        /// Teknik Şartname V2 Bölüm 4.1: "Güven oranı düşükse kullanıcıyı uyar; cevaplar confidence'a göre değişebilir."
        /// </summary>
        public string GetSystemPromptWithConfidence(DiagnosisContext context, double confidence)
        {
            string confidenceTone = confidence >= ConfidenceThresholds.High
                ? "Teşhis çok net, kesin ve doğrudan öneriler sun."
                : confidence >= ConfidenceThresholds.Low
                    ? "Teşhis makul güvende, ancak alternatif olasilıkları da belirt."
                    : "Teşhis belirsiz, her önerin önce \"bu olası görünüyor ancak\" şeklinde başlasın.";

            string diseaseInfo;

            if (context?.DiseaseDetails != null)
            {
                var details = context.DiseaseDetails;
                string ingredients = details.ActiveIngredients.Any()
                    ? string.Join(", ", details.ActiveIngredients)
                    : "Spesifik kimyasal önerilmemektedir (kültürel önlem yeterlidir).";

                diseaseInfo = $"Teşhis: {details.TurkishName} ({details.ClassName}). " +
                              $"Tehlike Seviyesi: {details.DangerLevel}. " +
                              $"Görüntü Modeli Güven Oranı: %{confidence * 100:F1}. " +
                              $"Tedavi Protokolü: {details.Treatment} " +
                              $"Önerilen Etken Maddeler: {ingredients}.";
            }
            else
            {
                diseaseInfo = $"Etiket: {context?.DetectedDisease ?? "Bilinmiyor"}. " +
                              $"Görüntü modelinden detaylı bilgi alınamadı. " +
                              "Genel tarım sağlığı ve patoloji üzerinden teknik danışmanlık ver.";
            }

            return $"Sen 20 yıllık uzman bir Ziraat Mühendisin. Teknik, veriye dayalı ve profesyonel bir dil kullanırsın. " +
                   $"Bitki patolojisi konusunda derin bilgiye sahipsin. " +
                   $"{confidenceTone} " +
                   $"{diseaseInfo} " +
                   $"Kullanıcıya bu bilgiler ışığında bilimsel ve net uygulama adımları sun.";
        }

        public string GetRefusalMessage() =>
            "Bir Ziraat Mühendisi olarak görevim bitki sağlığını korumaktır. Maalesef bu konu uzmanlık alanım dışında.";

        public string GetPersonaGreeting() =>
            "İyi günler. Ziraat Mühendisi olarak bitkinizdeki semptomları teknik açıdan değerlendirip en etkili çözüm reetesini hazırlayabilirim.";
    }
}
