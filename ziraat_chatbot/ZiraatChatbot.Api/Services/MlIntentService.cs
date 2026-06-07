using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.Extensions.Options;
using ZiraatChatbot.Api.Models;
using ZiraatChatbot.Api.Settings;

namespace ZiraatChatbot.Api.Services;

/// <summary>
/// ML.NET tabanlı intent sınıflandırma servisi — Ziraat Mühendisi Chatbotu.
/// Çiftçi chatbotuyla aynı pipeline (FeaturizeText → OvA → MapKeyToValue).
/// Ziraat mühendisi intents: teknik/bilimsel sorular, ilaç/dozaj, etiyoloji,
/// kimyasal/biyolojik mücadele, profilaksi. Kültürel sorularda Çiftçi chatbotuna yönlendirir.
/// </summary>
public class MlIntentService
{
    // ── Intent etiketi sabitleri ────────────────────────────────────────────
    public const string TeshisVeBelirtiler    = "TESHIS_VE_BELIRTILER";
    public const string Etiyoloji             = "ETIYOLOJI";
    public const string KimyasalMucadele      = "KIMYASAL_MUCADELE";
    public const string BiyolojikMucadele     = "BIYOLOJIK_MUCADELE";
    public const string ProfilaksiVeOnlem     = "PROFILAKSI_VE_ONLEM";
    public const string KulturelYonlendirme   = "KULTUREL_YONLENDIRME";

    /// <summary>CSV etiketi → Türkçe gösterim adı</summary>
    public static readonly IReadOnlyDictionary<string, string> DisplayNames =
        new Dictionary<string, string>
        {
            [TeshisVeBelirtiler]  = "TEŞHİS VE BELİRTİLER",
            [Etiyoloji]           = "ETİYOLOJİ / HASTALIK KAYNAĞI",
            [KimyasalMucadele]    = "KİMYASAL MÜCADELE",
            [BiyolojikMucadele]   = "BİYOLOJİK MÜCADELE",
            [ProfilaksiVeOnlem]   = "PROFİLAKSİ VE ÖNLEM",
            [KulturelYonlendirme] = "KÜLTÜREL YÖNLENDIRME",
        };

    /// <summary>Intent kodu → reasoning metni</summary>
    private static readonly IReadOnlyDictionary<string, string> ReasoningTexts =
        new Dictionary<string, string>
        {
            [TeshisVeBelirtiler]  = "Sorguda hastalık belirtileri, semptomlar veya klinik tanımlama odaklı ifadeler tespit edildi.",
            [Etiyoloji]           = "Sorguda hastalığın kaynağı, patojen türü veya yayılım mekanizması sorgulanıyor.",
            [KimyasalMucadele]    = "Sorguda ilaç, fungisit, bakterisit, akarisit veya kimyasal etken madde odaklı teknik soru var.",
            [BiyolojikMucadele]   = "Sorguda biyolojik ajan, doğal düşman veya organik mücadele yöntemi odaklı ifadeler var.",
            [ProfilaksiVeOnlem]   = "Sorguda hastalığı önleme, profilaksi veya gelecekteki riski azaltma hedefi var.",
            [KulturelYonlendirme] = "Sorguda kültürel uygulama (ekim, sulama, toprak işleme) odaklı ifadeler tespit edildi; Çiftçi Chatbotuna yönlendirilecek.",
        };

    // ── Bağımlılıklar ───────────────────────────────────────────────────────
    private readonly MLContext         _mlContext;
    private readonly ChatbotSettings   _settings;
    private readonly ILogger<MlIntentService> _logger;

    private ITransformer? _model;
    private PredictionEngine<IntentInputData, IntentPrediction>? _predictionEngine;
    private readonly object _lock = new();

    public MlIntentService(
        IOptions<ChatbotSettings> settings,
        ILogger<MlIntentService> logger)
    {
        _settings  = settings.Value;
        _logger    = logger;
        _mlContext = new MLContext(seed: 42);
    }

    // ── Model Başlatma ──────────────────────────────────────────────────────

    /// <summary>
    /// Uygulama başlangıcında çağrılır.
    /// Model diskten yüklenir; yoksa eğitim verisinden eğitilip kaydedilir.
    /// </summary>
    public void Initialize()
    {
        if (File.Exists(_settings.ModelPath))
        {
            _logger.LogInformation("ML.NET modeli diskten yükleniyor: {Path}", _settings.ModelPath);
            LoadModel();
        }
        else if (_settings.RetrainOnMissingModel)
        {
            _logger.LogInformation("Model bulunamadı. Eğitim başlatılıyor: {DataPath}", _settings.TrainingDataPath);
            TrainAndSave();
        }
        else
        {
            throw new FileNotFoundException(
                $"ML modeli bulunamadı ve otomatik eğitim kapalı. Beklenen yol: {_settings.ModelPath}");
        }

        CreatePredictionEngine();
        _logger.LogInformation("ML.NET Ziraat Mühendisi intent servisi hazır.");
    }

    // ── Pipeline ────────────────────────────────────────────────────────────

    private IEstimator<ITransformer> GetPipeline()
    {
        return _mlContext.Transforms.Conversion
                .MapValueToKey("Label", "Label")
            .Append(_mlContext.Transforms.Text.FeaturizeText(
                outputColumnName: "Features",
                options: new Microsoft.ML.Transforms.Text.TextFeaturizingEstimator.Options
                {
                    WordFeatureExtractor = new Microsoft.ML.Transforms.Text.WordBagEstimator.Options
                    {
                        NgramLength   = 3,
                        UseAllLengths = true
                    },
                    StopWordsRemoverOptions = new Microsoft.ML.Transforms.Text.CustomStopWordsRemovingEstimator.Options
                    {
                        StopWords = new[]
                        {
                            "ve", "veya", "için", "bu", "şu", "o", "mı", "mi",
                            "mısın", "misin", "bir", "ile", "ise", "da", "de",
                            "hocam", "usta", "lütfen", "acil", "bekliyorum",
                            "söyler", "misiniz", "bakabilir"
                        }
                    },
                    KeepNumbers      = false,
                    KeepPunctuations = false
                },
                inputColumnNames: "Text"))
            .AppendCacheCheckpoint(_mlContext)
            .Append(_mlContext.MulticlassClassification.Trainers.OneVersusAll(
                _mlContext.BinaryClassification.Trainers.AveragedPerceptron(
                    labelColumnName:    "Label",
                    featureColumnName:  "Features",
                    numberOfIterations: 10)))
            .Append(_mlContext.Transforms.Conversion
                .MapKeyToValue("PredictedLabel"));
    }

    private void TrainAndSave()
    {
        if (!File.Exists(_settings.TrainingDataPath))
            throw new FileNotFoundException($"Eğitim verisi bulunamadı: {_settings.TrainingDataPath}");

        var dataView = _mlContext.Data.LoadFromTextFile<IntentInputData>(
            _settings.TrainingDataPath,
            hasHeader:     true,
            separatorChar: ',');

        var pipeline = GetPipeline();
        _logger.LogInformation("Ziraat Mühendisi modeli eğitiliyor (N-Gram + OvA)...");
        _model = pipeline.Fit(dataView);

        var modelDir = Path.GetDirectoryName(_settings.ModelPath)!;
        if (!Directory.Exists(modelDir)) Directory.CreateDirectory(modelDir);

        _mlContext.Model.Save(_model, dataView.Schema, _settings.ModelPath);
        _logger.LogInformation("Model kaydedildi: {Path}", _settings.ModelPath);
    }

    private void LoadModel()
    {
        _model = _mlContext.Model.Load(_settings.ModelPath, out _);
    }

    private void CreatePredictionEngine()
    {
        _predictionEngine = _mlContext.Model
            .CreatePredictionEngine<IntentInputData, IntentPrediction>(_model!);
    }

    // ── Tahmin ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Kullanıcı metninden intent ve confidence döner.
    /// </summary>
    public (string Intent, float Confidence, string Reasoning) DetectIntent(string text)
    {
        var trimmed   = text.Trim();
        var wordCount = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;

        // Kural: Çok kısa girdi → TEŞHİS/BELİRTİLER olarak yorum
        if (wordCount <= 1)
        {
            return (
                TeshisVeBelirtiler,
                0.65f,
                "Girdi tek kelime veya çok kısa. Genel teşhis/belirti talebi olarak yorumlandı."
            );
        }

        IntentPrediction prediction;
        lock (_lock)
        {
            prediction = _predictionEngine!.Predict(new IntentInputData { Text = trimmed });
        }

        // Softmax dönüşümü
        var expScores  = prediction.Score.Select(s => MathF.Exp(s)).ToArray();
        var sumExp     = expScores.Sum();
        var probs      = expScores.Select(s => s / sumExp).ToArray();

        var rawLabel   = prediction.PredictedLabel;
        var maxProb    = probs.Max();
        var confidence = MathF.Round(Math.Clamp(maxProb, 0f, 0.99f) * 100f) / 100f;

        var reasoning = ReasoningTexts.GetValueOrDefault(rawLabel,
            "ML.NET modeli bu niyeti belirledi.");

        // Yakın tahminlerde belirsizlik notu
        if (probs.Length > 1)
        {
            var sorted = probs.OrderByDescending(s => s).ToArray();
            if (sorted[0] - sorted[1] < 0.10f)
                reasoning += " (Tahminler birbirine yakın; belirsizlik mevcut.)";
        }

        return (rawLabel, confidence, reasoning);
    }

    public bool IsLowConfidence(float confidence)
        => confidence < _settings.LowConfidenceThreshold;

    public static string ToDisplayName(string rawLabel)
        => DisplayNames.GetValueOrDefault(rawLabel, rawLabel);
}
