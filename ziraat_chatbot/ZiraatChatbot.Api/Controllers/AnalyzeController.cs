using Microsoft.AspNetCore.Mvc;
using ZiraatChatbot.Api.Models;
using ZiraatChatbot.Api.Services;

namespace ZiraatChatbot.Api.Controllers;

/// <summary>
/// Ziraat Mühendisi soru analiz endpoint'leri — ML.NET tabanlı intent tespiti.
/// Bilimsel/teknik sorulara yanıt verir; kültürel sorularda Çiftçi Chatbotuna yönlendirir.
/// </summary>
[ApiController]
public class AnalyzeController : ControllerBase
{
    private readonly MlIntentService _intentService;
    private readonly DiseaseService  _diseaseService;
    private readonly ILogger<AnalyzeController> _logger;

    public AnalyzeController(
        MlIntentService intentService,
        DiseaseService  diseaseService,
        ILogger<AnalyzeController> logger)
    {
        _intentService  = intentService;
        _diseaseService = diseaseService;
        _logger         = logger;
    }

    // ─── GET / ───────────────────────────────────────────────────────────────
    [HttpGet("/")]
    public IActionResult Root()
        => Ok(new
        {
            message = "Ziraat Mühendisi Chatbot Sistemi Aktif v1.0 (ML.NET) — " +
                      "Teknik/bilimsel bitki hastalığı danışma servisi. " +
                      "Swagger arayüzü için /swagger adresini ziyaret edin."
        });

    // ─── POST /analyze ───────────────────────────────────────────────────────
    /// <summary>
    /// Kullanıcı sorusunu ML.NET intent modeliyle analiz eder;
    /// hastalık bilgisi ve ziraat mühendisi düzeyinde teknik yanıt döner.
    /// Kültürel sorularda Çiftçi Chatbotuna yönlendirme mesajı eklenir.
    /// </summary>
    [HttpPost("/analyze")]
    [ProducesResponseType(typeof(IntentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Analyze([FromBody] UserQuery query)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (string.IsNullOrWhiteSpace(query.Text))
            return BadRequest(new { detail = "Sorunuzu girmeniz gerekiyor." });

        var diseaseInfo = _diseaseService.GetDiseaseInfo(query.DiseaseTag);

        // Bilinmeyen etiket fallback
        if (diseaseInfo is null)
        {
            return Ok(new IntentResponse
            {
                OriginalText = query.Text,
                Intent       = "BİLİNMEYEN_ETİKET",
                Confidence   = 0f,
                Reasoning    = "Gelen hastalık etiketi sistemdeki kayıtlarla eşleşmedi.",
                DiseaseTitle = "Bilinmeyen Hastalık veya Sistem Kaydı Yok",
                Answer       = "⚠️ Bu hastalık etiketi için sistemimizde kayıt bulunmamaktadır. " +
                               "Lütfen analiz sonucunuzu kontrol ediniz."
            });
        }

        // ─── ML.NET intent tespiti ────────────────────────────────────────
        var (rawIntent, confidence, reasoning) = _intentService.DetectIntent(query.Text);
        var displayIntent = MlIntentService.ToDisplayName(rawIntent);

        var uncertainPrefix = _intentService.IsLowConfidence(confidence)
            ? "⚠️ Sorunuzun kapsamını tam belirleyemedim; aşağıdaki yanıt genel nitelikte olabilir. " +
              "Daha spesifik soru formüle ederseniz daha isabetli bilgi sunabilirim:\n\n"
            : string.Empty;

        // ─── Intent'e göre teknik yanıtlar ──────────────────────────────────
        bool isHealthy = query.DiseaseTag.ToLower().Contains("healthy") ||
                         query.DiseaseTag.ToLower().Contains("sağlıklı");

        var bodyMessage = rawIntent switch
        {
            MlIntentService.TeshisVeBelirtiler =>
                $"🔬 **Klinik Teşhis ve Belirtiler — {diseaseInfo.Title}**\n\n" +
                $"{diseaseInfo.Teshis}\n\n" +
                $"📋 *Etiyoloji özeti:* {diseaseInfo.Etiyoloji.Split('.')[0]}.",

            MlIntentService.Etiyoloji =>
                $"🧬 **Etiyoloji ve Epidemiyoloji — {diseaseInfo.Title}**\n\n" +
                $"{diseaseInfo.Etiyoloji}\n\n" +
                "Hastalık yönetiminde etken ajan ve yayılım biyolojisinin bilinmesi, " +
                "doğru müdahale zamanlaması açısından kritik önem taşır.",

            MlIntentService.KimyasalMucadele =>
                $"🧪 **Kimyasal Mücadele Protokolü — {diseaseInfo.Title}**\n\n" +
                $"{diseaseInfo.KimyasalMucadele}\n\n" +
                "⚠️ *Önemli:* İlaçlama uygulamalarında etiket dozları, PHI (hasat öncesi güvenli süre) ve " +
                "direnç yönetimi (FRAC/IRAC rotasyonu) prensipleri mutlaka gözetilmelidir. " +
                "Ülkemizde kayıtlı preparatlar için Tarım ve Orman Bakanlığı BÜGEM listesini referans alın.",

            MlIntentService.BiyolojikMucadele =>
                $"🌿 **Biyolojik Mücadele Alternatifleri — {diseaseInfo.Title}**\n\n" +
                $"{diseaseInfo.BiyolojikMucadele}\n\n" +
                "Biyolojik mücadele ajanlarının etkinliği, sıcaklık, nem ve uygulamanın kimyasal " +
                "ilaçlamadan bağımsız tutulması gibi çevresel faktörlere bağlıdır. " +
                "Entegre mücadele (IPM) çerçevesinde kimyasal uygulamaya destek olarak kullanılması önerilir.",

            MlIntentService.ProfilaksiVeOnlem =>
                $"🛡️ **Profilaksi ve Hastalık Önleme Stratejileri — {diseaseInfo.Title}**\n\n" +
                $"{diseaseInfo.ProfilaksiVeOnlem}\n\n" +
                "Koruyucu önlemlerin erken sezonda uygulanması, ilaç maliyetini ve verim kayıplarını " +
                "önemli ölçüde azaltmaktadır.",

            MlIntentService.KulturelYonlendirme =>
                $"🔄 **Kültürel Uygulama Sorusu — Yönlendirme**\n\n" +
                $"{diseaseInfo.CiftciYonlendirme}\n\n" +
                "📌 *Not:* Ben Ziraat Mühendisi Chatbotu olarak yalnızca; kimyasal/biyolojik mücadele, " +
                "ilaç seçimi ve bilimsel teşhis konularında teknik destek sunabilirim. " +
                "Ekim nöbeti, toprak işleme, sulama yönetimi ve diğer kültürel uygulamalar için " +
                "lütfen **Çiftçi Chatbotu**'nu kullanınız.",

            _ =>
                isHealthy
                    ? $"✅ **Sağlıklı Bitki Değerlendirmesi — {diseaseInfo.Title}**\n\n" +
                      $"{diseaseInfo.Teshis}\n\n" +
                      $"**Koruyucu İlaçlama Önerisi:**\n{diseaseInfo.KimyasalMucadele}"
                    : $"📊 **Genel Hastalık Değerlendirmesi — {diseaseInfo.Title}**\n\n" +
                      $"*Teşhis:* {diseaseInfo.Teshis}\n\n" +
                      $"*Kimyasal Mücadele:* {diseaseInfo.KimyasalMucadele}\n\n" +
                      "Daha spesifik bir soru (etiyoloji, ilaçlama protokolü, biyolojik mücadele) " +
                      "sorarsanız daha ayrıntılı yanıt sunabilirim."
        };

        return Ok(new IntentResponse
        {
            OriginalText = query.Text,
            Intent       = displayIntent,
            Confidence   = confidence,
            Reasoning    = reasoning,
            DiseaseTitle = diseaseInfo.Title,
            Answer       = uncertainPrefix + bodyMessage
        });
    }
}
