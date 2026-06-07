using ZiraatChatbot.Api.Data;

namespace ZiraatChatbot.Api.Services;

/// <summary>
/// Gelen hastalık etiketini normalize eder ve veritabanından hastalık bilgisi döner.
/// </summary>
public class DiseaseService
{
    /// <summary>
    /// Etiketi TAG_MAPPING ile normalize eder, ardından DISEASE_DB'den bilgi çeker.
    /// Etiket bilinmiyorsa null döner.
    /// </summary>
    public DiseaseInfo? GetDiseaseInfo(string tag)
    {
        var normalizedTag = DiseaseDatabase.TagMapping.GetValueOrDefault(tag, tag);
        return DiseaseDatabase.Diseases.GetValueOrDefault(normalizedTag);
    }
}
