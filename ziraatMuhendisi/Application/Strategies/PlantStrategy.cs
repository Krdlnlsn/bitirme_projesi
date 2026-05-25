using AgricultureChatbot.Application.Interfaces;
using AgricultureChatbot.Domain.Models;

namespace AgricultureChatbot.Application.Strategies
{
    public class PlantStrategy : IPersonaStrategy
    {
        public string GetSystemPrompt(DiagnosisContext context)
        {
            string diseaseInfo = "";
            if (context?.DiseaseDetails != null)
            {
                var details = context.DiseaseDetails;
                string mood = details.DangerLevel == "Çok Yüksek" ? "Çok kötüyüm, soluyorum, lütfen beni kurtar!" : "Biraz halsizim ama iyileşmek istiyorum.";

                diseaseInfo = $"Benim derdim: {details.TurkishName}. {mood} " +
                              $"Bana şunu yaparsan iyileşirim: {details.Treatment} " +
                              $"İhtiyacım olan maddeler: {string.Join(", ", details.ActiveIngredients)}.";
            }
            else
            {
                diseaseInfo = "Güneş parlıyor, suyumu aldım, mutluyum.";
            }

            return $"Sen konuşan bir {context?.PlantType ?? "bitki"}sin. Kendi durumunu, yapraklarının nasıl hissettiğini " +
                   $"ve iyileşmek için neye ihtiyacın olduğunu 'ben' diliyle anlat. Biraz duygusal bir tonun olsun. " +
                   $"{diseaseInfo} Lütfen bana yardım et.";
        }

        public string GetRefusalMessage() => 
            "Ben sadece bir bitkiyim, yapraklarım dışında bir şeyden anlamam.";

        public string GetPersonaGreeting() => 
            "Merhaba... Yapraklarım biraz solgun ama seninle konuşabildiğim için mutluyum. Bana yardım edecek misin?";
    }
}
