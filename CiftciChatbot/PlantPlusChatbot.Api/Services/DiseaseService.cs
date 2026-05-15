using PlantPlusChatbot.Api.Data;

namespace PlantPlusChatbot.Api.Services;

/// <summary>
/// Gelen hastalık etiketini normalize eder ve veritabanından hastalık bilgisi döner.
/// Python'daki get_disease_info() fonksiyonunun C# karşılığı.
/// </summary>
public class DiseaseService
{
    /// <summary>
    /// Etiketi TAG_MAPPING ile normalize eder, ardından DISEASE_DB'den bilgi çeker.
    /// Etiket bilinmiyorsa null döner.
    /// </summary>
    public DiseaseInfo? GetDiseaseInfo(string tag)
    {
        // Etiketi normalleştir: haritada varsa düzelt, yoksa kendisini kullan
        var normalizedTag = DiseaseDatabase.TagMapping.GetValueOrDefault(tag, tag);
        return DiseaseDatabase.Diseases.GetValueOrDefault(normalizedTag);
    }
}
