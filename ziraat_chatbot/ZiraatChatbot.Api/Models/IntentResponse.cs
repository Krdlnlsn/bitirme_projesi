namespace ZiraatChatbot.Api.Models;

/// <summary>
/// API yanıt modeli — JSON snake_case formatında döner.
/// </summary>
public class IntentResponse
{
    public string OriginalText  { get; set; } = string.Empty;
    public string Intent        { get; set; } = string.Empty;
    public float  Confidence    { get; set; }
    public string Reasoning     { get; set; } = string.Empty;
    public string DiseaseTitle  { get; set; } = string.Empty;
    public string Answer        { get; set; } = string.Empty;
}
