using System.ComponentModel.DataAnnotations;

namespace PlantPlusChatbot.Api.Models;

/// <summary>
/// Çiftçinin soru + kamera etiketi isteği.
/// Python'daki UserQuery Pydantic modeli ile birebir eşdeğer.
/// </summary>
public class UserQuery
{
    [Required]
    [MinLength(2)]
    [MaxLength(500)]
    public string Text { get; set; } = string.Empty;

    [Required]
    public string DiseaseTag { get; set; } = string.Empty;
}
