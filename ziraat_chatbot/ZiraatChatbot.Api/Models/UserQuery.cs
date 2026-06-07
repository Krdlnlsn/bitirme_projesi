namespace ZiraatChatbot.Api.Models;

/// <summary>
/// Kullanıcının soru metni + kamera analiz etiketi.
/// </summary>
public class UserQuery
{
    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.MinLength(2)]
    [System.ComponentModel.DataAnnotations.MaxLength(500)]
    public string Text { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    public string DiseaseTag { get; set; } = string.Empty;
}
