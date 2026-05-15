namespace PlantPlusChatbot.Api.Models;

/// <summary>
/// API yanıt modeli.
/// Python'daki IntentResponse Pydantic modeli ile birebir uyumlu JSON üretir.
/// JSON property isimleri snake_case — Python API ile geriye dönük uyumlu.
/// </summary>
public class IntentResponse
{
    public string OriginalText { get; set; } = string.Empty;
    public string Intent      { get; set; } = string.Empty;
    public float  Confidence  { get; set; }
    public string Reasoning   { get; set; } = string.Empty;
    public string DiseaseTitle{ get; set; } = string.Empty;
    public string Answer      { get; set; } = string.Empty;
}
