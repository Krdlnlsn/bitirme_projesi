namespace PlantPlusChatbot.Api.Settings;

/// <summary>
/// appsettings.json → "ChatbotSettings" bölümüne bağlanan yapılandırma POCO'su.
/// URL konfigürasyonu ASP.NET Core'un yerleşik "Urls" anahtarı ile yapılır,
/// bu sınıf yalnızca uygulama düzeyi ayarları içerir.
/// </summary>
public class ChatbotSettings
{
    public const string SectionName = "ChatbotSettings";

    /// <summary>Eğitilmiş ML.NET modelinin kayıt/yükleme yolu (.zip)</summary>
    public string ModelPath { get; set; } = "ml_model/intent_model.zip";

    /// <summary>Intent eğitim verisi CSV dosyasının yolu</summary>
    public string TrainingDataPath { get; set; } = "Data/training_data.csv";

    /// <summary>Bu değerin altındaki confidence "belirsiz" olarak işaretlenir</summary>
    public float LowConfidenceThreshold { get; set; } = 0.50f;

    /// <summary>Hiç sinyal bulunamadığında dönen varsayılan intent</summary>
    public string DefaultFallbackIntent { get; set; } = "ÇÖZÜM";

    /// <summary>Varsayılan intent için atanan confidence skoru</summary>
    public float DefaultFallbackConfidence { get; set; } = 0.40f;

    /// <summary>Model dosyası yoksa otomatik eğitim başlatılsın mı?</summary>
    public bool RetrainOnMissingModel { get; set; } = true;
}
