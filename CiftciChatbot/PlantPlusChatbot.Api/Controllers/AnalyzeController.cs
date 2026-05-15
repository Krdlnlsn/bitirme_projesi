using Microsoft.AspNetCore.Mvc;
using PlantPlusChatbot.Api.Models;
using PlantPlusChatbot.Api.Services;

namespace PlantPlusChatbot.Api.Controllers;

/// <summary>
/// Çiftçi soru analiz endpoint'leri — ML.NET tabanlı intent tespiti.
/// </summary>
[ApiController]
public class AnalyzeController : ControllerBase
{
    private readonly MlIntentService _intentService;
    private readonly DiseaseService  _diseaseService;
    private readonly ILogger<AnalyzeController> _logger;

    public AnalyzeController(MlIntentService intentService, DiseaseService diseaseService, ILogger<AnalyzeController> logger)
    {
        _intentService  = intentService;
        _diseaseService = diseaseService;
        _logger         = logger;
    }

    // ─── GET / ───────────────────────────────────────────────────────────────
    [HttpGet("/")]
    public IActionResult Root()
        => Ok(new { message = "Çiftçi Dostu Sistem Aktif v3.0 (ML.NET) — Test için /swagger adresine gidin." });

    // ─── POST /analyze ───────────────────────────────────────────────────────
    /// <summary>
    /// Çiftçinin sorusunu ML.NET modeli ile analiz eder; hastalık bilgisini
    /// ve çiftçi dostu Türkçe yanıtı döner.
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

        // Bilinmeyen etiket → fallback
        if (diseaseInfo is null)
        {
            return Ok(new IntentResponse
            {
                OriginalText = query.Text,
                Intent       = "BİLİNMEYEN_ETİKET",
                Confidence   = 0f,
                Reasoning    = "Gelen hastalık etiketi sistemdeki kayıtlarla eşleşmedi.",
                DiseaseTitle = "Bilinmeyen Hastalık veya Sistem Kaydı Yok",
                Answer       = "Sistem bu hastalık etiketini tanıyamadı. Özel tavsiye veremiyorum."
            });
        }

        // ─── ML.NET intent tespiti ────────────────────────────────────────
        var (rawIntent, confidence, reasoning) = _intentService.DetectIntent(query.Text);
        var displayIntent = MlIntentService.ToDisplayName(rawIntent);

        // --- Daha Samimi Bir Belirsizlik Uyarısı ---
        var uncertainPrefix = _intentService.IsLowConfidence(confidence)
            ? "Anladığım kadarıyla şunu sormak istediniz — eğer yanılıyorsam tekrar sorabilirsiniz: "
            : string.Empty;

        // ─── Niyete göre samimi ve yaratıcı yanıtlar ─────────────────────────────
        bool isHealthy = query.DiseaseTag.ToLower().Contains("healthy") || query.DiseaseTag.ToLower().Contains("sağlıklı");

        var bodyMessage = rawIntent switch
{
    MlIntentService.NedenAnalizi =>
        $"🌱 Hastalığın neden çıktığını merak etmişsin, hemen açıklayayım:\n\n" +
        $"📌 Sebep: {diseaseInfo.Neden}\n\n" +
        $"📊 Şu anki durum: {diseaseInfo.Durum}\n\n" +
        "Erken teşhis etmen çok iyi oldu, doğru adımları atarsan toparlamak hiç zor değil!",

    MlIntentService.Cozum =>
        $"🔧 Hemen harekete geçelim! Tarlada yapman gerekenler:\n\n" +
        $"✅ {diseaseInfo.Cozum}\n\n" +
        "Bu adımları eksiksiz uygularsan bitkinin kendini toparlaması çok daha hızlı olur. " +
        "Sabırlı ol, doğa her zaman bir yol bulur! 💪",

    MlIntentService.Onlem =>
        $"🛡️ Hastalığın tekrar etmemesi için önlemlerini şimdiden alalım:\n\n" +
        $"📋 Yapman gerekenler: {diseaseInfo.Cozum}\n\n" +
        "💧 Sulama düzenine ve tarla temizliğine özellikle dikkat et. " +
        "Önlem almak, tedavi etmekten her zaman daha kolay ve ucuzdur!",

    MlIntentService.DurumDegerlendirme =>
        isHealthy
            ? $"🎉 Harika haber! Bitkinin durumunu değerlendirdim:\n\n" +
              $"✨ {diseaseInfo.Durum}\n\n" +
              "Maşallah, bitkiler gayet sağlıklı görünüyor! Şu ana kadar yaptığın bakım " +
              "gerçekten işe yaramış. Böyle devam et, bol bereketli hasatlar dilerim! 🌾"
            : $"🔍 Bitkinin durumunu inceledim, sana dürüstçe söyleyeyim:\n\n" +
              $"📊 Mevcut durum: {diseaseInfo.Durum}\n\n" +
              "Moral bozma! Durumu fark etmen büyük bir adım. " +
              "Doğru müdahaleyle bitkini kurtarman hâlâ mümkün. Hızlı davranmak burada çok kritik! ⏰",

    MlIntentService.MudahaleIlac =>
        "💊 İlaç ve dozaj konusuna geldik; burada çok dikkatli olmak şart!\n\n" +
        "⚠️ Yanlış ilaç veya hatalı doz, bitkine yarardan çok zarar verebilir. " +
        "Hem mahsulün hem de toprağın sağlığı için bu konuda kesinlikle bir uzmana danışmanı tavsiye ederim.\n\n" +
        "👨‍🌾 Hemen 'Ziraat Mühendisi Chatbotu'na' geç, sana en güvenli ve doğru ilaçlama " +
        "planını o hazırlasın. Sağlığın ve mahsulün için en doğrusu bu!",

    _ =>
        $"🌿 Kameranın analizine göre değerlendirmem şu:\n\n" +
        $"📊 Mevcut durum: {diseaseInfo.Durum}\n\n" +
        $"💡 Tavsiyem: {diseaseInfo.Cozum}\n\n" +
        "Aklında başka sorular varsa çekinmeden sorabilirsin, buradayım! 😊"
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
