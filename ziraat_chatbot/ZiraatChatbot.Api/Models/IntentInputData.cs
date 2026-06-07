using Microsoft.ML.Data;

namespace ZiraatChatbot.Api.Models;

/// <summary>
/// ML.NET eğitim ve tahmin girdisi.
/// CSV'den yüklenen her satır bu yapıya eşlenir.
/// </summary>
public class IntentInputData
{
    [LoadColumn(0)]
    public string Text { get; set; } = string.Empty;

    [LoadColumn(1)]
    public string Label { get; set; } = string.Empty;
}

/// <summary>
/// ML.NET tahmin çıktısı.
/// </summary>
public class IntentPrediction
{
    /// <summary>Modelin tahmin ettiği intent etiketi</summary>
    [ColumnName("PredictedLabel")]
    public string PredictedLabel { get; set; } = string.Empty;

    /// <summary>Her sınıf için ham skor (softmax öncesi)</summary>
    public float[] Score { get; set; } = [];
}
