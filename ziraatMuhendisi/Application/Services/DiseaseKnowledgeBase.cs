using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using AgricultureChatbot.Application.Interfaces;
using AgricultureChatbot.Domain.Models;

namespace AgricultureChatbot.Application.Services
{
    public class DiseaseKnowledgeBase : IDiseaseKnowledgeBase
    {
        private readonly List<DiseaseInfo> _diseases;

        public DiseaseKnowledgeBase(string jsonPath)
        {
            var jsonContent = File.ReadAllText(jsonPath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
            };
            _diseases = JsonSerializer.Deserialize<List<DiseaseInfo>>(jsonContent, options) ?? new List<DiseaseInfo>();
        }

        public IEnumerable<DiseaseInfo> GetAllDiseases() => _diseases;

        public DiseaseInfo GetDiseaseByClassName(string className)
        {
            if (string.IsNullOrWhiteSpace(className)) return null;

            // 1. Doğrudan eşleşme dene
            var directMatch = _diseases.FirstOrDefault(d => d.ClassName.Equals(className, System.StringComparison.OrdinalIgnoreCase));
            if (directMatch != null) return directMatch;

            // 2. Karakterleri normalize ederek karşılaştır (örn. "domates_erken_yaniklik" -> "Tomato___Early_blight" veya türkçe eşleşme)
            string normalizedInput = className.ToLowerInvariant()
                .Replace("ı", "i").Replace("ğ", "g").Replace("ü", "u").Replace("ş", "s").Replace("ö", "o").Replace("ç", "c")
                .Replace("_", "").Replace(" ", "").Replace(",", "").Replace("-", "");

            foreach (var d in _diseases)
            {
                // ClassName normalizasyonu
                string normClass = d.ClassName.ToLowerInvariant()
                    .Replace("_", "").Replace(" ", "").Replace(",", "").Replace("-", "");
                if (normClass == normalizedInput) return d;

                // TurkishName normalizasyonu
                string normTr = d.TurkishName.ToLowerInvariant()
                    .Replace("ı", "i").Replace("ğ", "g").Replace("ü", "u").Replace("ş", "s").Replace("ö", "o").Replace("ç", "c")
                    .Replace("_", "").Replace(" ", "").Replace(",", "").Replace("-", "");
                if (normTr == normalizedInput) return d;
            }

            // 3. Kısmi eşleşme dene
            if (className.Contains("domates", System.StringComparison.OrdinalIgnoreCase))
            {
                if (className.Contains("erken", System.StringComparison.OrdinalIgnoreCase) || className.Contains("early", System.StringComparison.OrdinalIgnoreCase))
                    return _diseases.FirstOrDefault(d => d.ClassName == "Tomato___Early_blight" || d.ClassName == "Tomato_Early_blight");
                if (className.Contains("gec", System.StringComparison.OrdinalIgnoreCase) || className.Contains("late", System.StringComparison.OrdinalIgnoreCase) || className.Contains("mildiyö", System.StringComparison.OrdinalIgnoreCase) || className.Contains("mildiyo", System.StringComparison.OrdinalIgnoreCase))
                    return _diseases.FirstOrDefault(d => d.ClassName == "Tomato___Late_blight" || d.ClassName == "Tomato_Late_blight");
                if (className.Contains("bakteriyel", System.StringComparison.OrdinalIgnoreCase) || className.Contains("bacterial", System.StringComparison.OrdinalIgnoreCase))
                    return _diseases.FirstOrDefault(d => d.ClassName == "Tomato___Bacterial_spot" || d.ClassName == "Tomato_Bacterial_spot");
                if (className.Contains("septorya", System.StringComparison.OrdinalIgnoreCase) || className.Contains("septoria", System.StringComparison.OrdinalIgnoreCase))
                    return _diseases.FirstOrDefault(d => d.ClassName == "Tomato___Septoria_leaf_spot" || d.ClassName == "Tomato_Septoria_leaf_spot");
                if (className.Contains("küf", System.StringComparison.OrdinalIgnoreCase) || className.Contains("kuf", System.StringComparison.OrdinalIgnoreCase) || className.Contains("mold", System.StringComparison.OrdinalIgnoreCase))
                    return _diseases.FirstOrDefault(d => d.ClassName == "Tomato___Leaf_Mold" || d.ClassName == "Leaf_Mold_tomato_yrni");
                if (className.Contains("örümcek", System.StringComparison.OrdinalIgnoreCase) || className.Contains("orumcek", System.StringComparison.OrdinalIgnoreCase) || className.Contains("spider", System.StringComparison.OrdinalIgnoreCase))
                    return _diseases.FirstOrDefault(d => d.ClassName == "Tomato___Spider_mites_Two-spotted_spider_mite");
                if (className.Contains("hedef", System.StringComparison.OrdinalIgnoreCase) || className.Contains("target", System.StringComparison.OrdinalIgnoreCase))
                    return _diseases.FirstOrDefault(d => d.ClassName == "Tomato___Target_Spot" || d.ClassName == "Target_Spot_tomato_yeni");
                if (className.Contains("sarı yaprak", System.StringComparison.OrdinalIgnoreCase) || className.Contains("sari yaprak", System.StringComparison.OrdinalIgnoreCase) || className.Contains("curl", System.StringComparison.OrdinalIgnoreCase))
                    return _diseases.FirstOrDefault(d => d.ClassName == "Tomato___Tomato_Yellow_Leaf_Curl_Virus" || d.ClassName == "Tomato_Yellow_Leaf_Curl_Virus_yeni");
                if (className.Contains("mozaik", System.StringComparison.OrdinalIgnoreCase) || className.Contains("mosaic", System.StringComparison.OrdinalIgnoreCase))
                    return _diseases.FirstOrDefault(d => d.ClassName == "Tomato___Tomato_mosaic_virus" || d.ClassName == "Tomato_mosaic_virus_yeni");
                if (className.Contains("külleme", System.StringComparison.OrdinalIgnoreCase) || className.Contains("kulleme", System.StringComparison.OrdinalIgnoreCase) || className.Contains("powdery", System.StringComparison.OrdinalIgnoreCase))
                    return _diseases.FirstOrDefault(d => d.ClassName == "powdery_mildew_tomato_yeni");
                if (className.Contains("saglikli", System.StringComparison.OrdinalIgnoreCase) || className.Contains("sağlıklı", System.StringComparison.OrdinalIgnoreCase) || className.Contains("healthy", System.StringComparison.OrdinalIgnoreCase))
                    return _diseases.FirstOrDefault(d => d.ClassName == "Tomato___healthy" || d.ClassName == "Tomato_healthy_yeni");
            }
            else if (className.Contains("biber", System.StringComparison.OrdinalIgnoreCase))
            {
                if (className.Contains("bakteriyel", System.StringComparison.OrdinalIgnoreCase) || className.Contains("bacterial", System.StringComparison.OrdinalIgnoreCase))
                    return _diseases.FirstOrDefault(d => d.ClassName == "Pepper,_bell___Bacterial_spot");
                if (className.Contains("saglikli", System.StringComparison.OrdinalIgnoreCase) || className.Contains("sağlıklı", System.StringComparison.OrdinalIgnoreCase) || className.Contains("healthy", System.StringComparison.OrdinalIgnoreCase))
                    return _diseases.FirstOrDefault(d => d.ClassName == "Pepper,_bell___healthy");
            }
            else if (className.Contains("patates", System.StringComparison.OrdinalIgnoreCase))
            {
                if (className.Contains("erken", System.StringComparison.OrdinalIgnoreCase) || className.Contains("early", System.StringComparison.OrdinalIgnoreCase))
                    return _diseases.FirstOrDefault(d => d.ClassName == "Potato___Early_blight");
                if (className.Contains("gec", System.StringComparison.OrdinalIgnoreCase) || className.Contains("late", System.StringComparison.OrdinalIgnoreCase) || className.Contains("mildiyö", System.StringComparison.OrdinalIgnoreCase) || className.Contains("mildiyo", System.StringComparison.OrdinalIgnoreCase))
                    return _diseases.FirstOrDefault(d => d.ClassName == "Potato___Late_blight");
                if (className.Contains("uyuz", System.StringComparison.OrdinalIgnoreCase) || className.Contains("scab", System.StringComparison.OrdinalIgnoreCase))
                    return _diseases.FirstOrDefault(d => d.ClassName == "common_scab_patato_yeni");
                if (className.Contains("çürüklük", System.StringComparison.OrdinalIgnoreCase) || className.Contains("curukluk", System.StringComparison.OrdinalIgnoreCase) || className.Contains("rot", System.StringComparison.OrdinalIgnoreCase))
                    return _diseases.FirstOrDefault(d => d.ClassName == "dry_rot_patato_yeni");
                if (className.Contains("kangren", System.StringComparison.OrdinalIgnoreCase) || className.Contains("gangrene", System.StringComparison.OrdinalIgnoreCase))
                    return _diseases.FirstOrDefault(d => d.ClassName == "gangrene_patato_yeni");
                if (className.Contains("kesik", System.StringComparison.OrdinalIgnoreCase) || className.Contains("yara", System.StringComparison.OrdinalIgnoreCase) || className.Contains("cut", System.StringComparison.OrdinalIgnoreCase))
                    return _diseases.FirstOrDefault(d => d.ClassName == "cut_patato_yeni");
                if (className.Contains("saglikli", System.StringComparison.OrdinalIgnoreCase) || className.Contains("sağlıklı", System.StringComparison.OrdinalIgnoreCase) || className.Contains("healthy", System.StringComparison.OrdinalIgnoreCase))
                    return _diseases.FirstOrDefault(d => d.ClassName == "Potato___healthy");
            }

            return null;
        }

        public DiseaseInfo GetDiseaseByTrName(string trName) => 
            _diseases.FirstOrDefault(d => d.TurkishName == trName);
    }
}
