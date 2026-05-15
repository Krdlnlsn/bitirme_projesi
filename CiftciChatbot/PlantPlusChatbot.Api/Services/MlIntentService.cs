using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.Extensions.Options;
using PlantPlusChatbot.Api.Models;
using PlantPlusChatbot.Api.Settings;

namespace PlantPlusChatbot.Api.Services;

/// <summary>
/// ML.NET tabanlı intent sınıflandırma servisi.
/// Uygulama başlangıcında modeli eğitir (veya diskten yükler),
/// ardından PredictionEngine aracılığıyla tahmin yapar.
///
/// Pipeline: FeaturizeText → SdcaMaximumEntropy (Multiclass) → MapKeyToValue
/// </summary>
public class MlIntentService
{
    // ── İnt ent etiketi sabitleri (CSV'deki etiket adları) ─────────────────
    public const string NedenAnalizi       = "NEDEN_ANALIZI";
    public const string Cozum              = "COZUM";
    public const string DurumDegerlendirme = "DURUM_DEGERLENDIRME";
    public const string MudahaleIlac       = "MUDAHALE_ILAC";
    public const string Onlem              = "ONLEM";

    /// <summary>CSV etiketi → API'de kullanılan Türkçe gösterim adı</summary>
    public static readonly IReadOnlyDictionary<string, string> DisplayNames =
        new Dictionary<string, string>
        {
            [NedenAnalizi]       = "NEDEN ANALİZİ",
            [Cozum]              = "ÇÖZÜM",
            [DurumDegerlendirme] = "DURUM DEĞERLENDİRME",
            [MudahaleIlac]       = "MÜDAHALE / İLAÇ",
            [Onlem]              = "ÖNLEM"
        };

    /// <summary>Intent kodu → insan dostu açıklama (reasoning metni)</summary>
    private static readonly IReadOnlyDictionary<string, string> ReasoningTexts =
        new Dictionary<string, string>
        {
            [NedenAnalizi]       = "Cümlede geçmişe dönük kaynak/sebep sorgulayan ifadeler tespit edildi.",
            [Cozum]              = "Cümlede eylem beklentisi veya 'nasıl/ne yapılır' tipi yönlendirici ifade var.",
            [DurumDegerlendirme] = "Cümlede mevcut durumu sorgulayan, normallik veya ciddiyet sorusu var.",
            [MudahaleIlac]       = "Cümlede ilaç, gübre veya kimyasal müdahale odaklı kelimeler bulundu.",
            [Onlem]              = "Cümlede yayılmayı durdurma, korunma veya geleceğe yönelik kültürel tedbir beklentisi var."
        };

    // ── Bağımlılıklar ───────────────────────────────────────────────────────
    private readonly MLContext        _mlContext;
    private readonly ChatbotSettings  _settings;
    private readonly ILogger<MlIntentService> _logger;

    // ── Model & tahmin motoru (uygulama ömrü boyunca tek örnek) ────────────
    private ITransformer?                          _model;
    private PredictionEngine<IntentInputData, IntentPrediction>? _predictionEngine;
    private readonly object                        _lock = new();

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
    /// Model varsa diskten yükler; yoksa eğitim verisinden eğitip kaydeder.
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
        _logger.LogInformation("ML.NET intent servisi hazır.");
    }

    // ── Eğitim ─────────────────────────────────────────────────────────────

    /// <summary>Eğitim pipeline'ını döner. CV ve Fit işlemlerinde ortak kullanılır.</summary>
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
                        NgramLength = 3,
                        UseAllLengths = true 
                    },
                    StopWordsRemoverOptions = new Microsoft.ML.Transforms.Text.CustomStopWordsRemovingEstimator.Options
                    {
                        StopWords = new[] { "ve", "veya", "için", "bu", "şu", "o", "mı", "mi", "mısın", "misin", "bir", "ile", "ise", "da", "de" }
                    },
                    KeepNumbers = false,
                    KeepPunctuations = false
                },
                inputColumnNames: "Text"))
            .AppendCacheCheckpoint(_mlContext)
            .Append(_mlContext.MulticlassClassification.Trainers.OneVersusAll(
                _mlContext.BinaryClassification.Trainers.AveragedPerceptron(
                    labelColumnName: "Label", 
                    featureColumnName: "Features",
                    numberOfIterations: 10))) // Perceptron için 10 iterasyon genellikle yeterlidir
            .Append(_mlContext.Transforms.Conversion
                .MapKeyToValue("PredictedLabel"));
    }

    private void TrainAndSave()
    {
        if (!File.Exists(_settings.TrainingDataPath))
            throw new FileNotFoundException($"Eğitim verisi bulunamadı: {_settings.TrainingDataPath}");

        var dataView = _mlContext.Data.LoadFromTextFile<IntentInputData>(
            _settings.TrainingDataPath,
            hasHeader: true,
            separatorChar: ',');

        var pipeline = GetPipeline();

        _logger.LogInformation("Model eğitiliyor (N-Gram + Regularization)...");
        _model = pipeline.Fit(dataView);

        // Modeli kaydet
        var modelDir = Path.GetDirectoryName(_settings.ModelPath)!;
        if (!Directory.Exists(modelDir)) Directory.CreateDirectory(modelDir);

        _mlContext.Model.Save(_model, dataView.Schema, _settings.ModelPath);
        _logger.LogInformation("Optimize edilmiş model kaydedildi: {Path}", _settings.ModelPath);
    }




    private void LoadModel()
    {
        _model = _mlContext.Model.Load(_settings.ModelPath, out _);
    }

    private void CreatePredictionEngine()
    {
        _predictionEngine = _mlContext.Model.CreatePredictionEngine<IntentInputData, IntentPrediction>(_model!);
    }

    // ── Tahmin ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Kullanıcı metninden intent ve confidence döner.
    /// Kural 1: Tek kelime → DURUM_DEGERLENDIRME (model bypass)
    /// Kural 2: Model tahmini + confidence
    /// </summary>
    public (string Intent, float Confidence, string Reasoning) DetectIntent(string text)
    {
        var trimmed   = text.Trim();
        var wordCount = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;

        // Kural 1: Tek kelime girişi — model doğal olarak zayıf kalır, kural uygula
        if (wordCount <= 1)
        {
            return (
                DurumDegerlendirme,
                0.65f,
                "Girdi tek kelime veya çok kısa. Genel durum bilgisi talebi olarak yorumlandı."
            );
        }

        // ML.NET tahmini
        IntentPrediction prediction;
        lock (_lock)
        {
            prediction = _predictionEngine!.Predict(new IntentInputData { Text = trimmed });
        }

        // Averaged Perceptron ham skorlar döndürür (raw distance). 
        // Bunları olasılığa (0-1) dönüştürmek için Softmax uyguluyoruz.
        var expScores = prediction.Score.Select(s => MathF.Exp(s)).ToArray();
        var sumExp    = expScores.Sum();
        var probs     = expScores.Select(s => s / sumExp).ToArray();

        var rawLabel   = prediction.PredictedLabel;
        var maxProb    = probs.Max();
        var confidence = MathF.Round(Math.Clamp(maxProb, 0f, 0.99f) * 100f) / 100f;

        // Reasoning
        var reasoning = ReasoningTexts.GetValueOrDefault(rawLabel,
            "ML.NET modeli analiz sonucu bu niyeti belirledi.");

        // Belirsizlik notu: en yüksek ile ikinci en yüksek arası dar ise
        if (probs.Length > 1)
        {
            var sorted = probs.OrderByDescending(s => s).ToArray();
            if (sorted[0] - sorted[1] < 0.10f) // Olasılık farkı %10'dan azsa
                reasoning += " (Tahminler birbirine çok yakın; belirsizlik mevcut.)";
        }

        return (rawLabel, confidence, reasoning);
    }

    /// <summary>Güven skoru eşiğin altında mı?</summary>
    public bool IsLowConfidence(float confidence)
        => confidence < _settings.LowConfidenceThreshold;

    /// <summary>
    /// CSV etiketini API yanıtındaki Türkçe gösterim adına çevirir.
    /// Örn: "COZUM" → "ÇÖZÜM"
    /// </summary>
    public static string ToDisplayName(string rawLabel)
        => DisplayNames.GetValueOrDefault(rawLabel, rawLabel);
}
