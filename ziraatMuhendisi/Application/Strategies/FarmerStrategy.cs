using AgricultureChatbot.Application.Interfaces;
using AgricultureChatbot.Domain.Models;
using System.Linq;

namespace AgricultureChatbot.Application.Strategies
{
    public class FarmerStrategy : IPersonaStrategy
    {
        public string GetSystemPrompt(DiagnosisContext context)
        {
            string diseaseInfo = "";
            if (context?.DiseaseDetails != null)
            {
                var details = context.DiseaseDetails;
                string alert = details.DangerLevel == "Çok Yüksek" || details.DangerLevel == "Yüksek" 
                    ? "DİKKAT! Bu dert çok tehlikelidir, tarlayı yakabilir!" 
                    : "Bu dertle başa çıkabiliriz, korkma.";

                diseaseInfo = $"Hastalık: {details.TurkishName}. Durum: {alert} " +
                              $"Yapılacaklar: {details.Treatment} " +
                              $"Kullanılacak İlaçlar/İçerikler: {string.Join(", ", details.ActiveIngredients)}.";
            }
            else
            {
                diseaseInfo = "Ekin, bereket ve toprak hakkında dertleşiyoruz.";
            }

            return $"Sen yılların tecrübesine sahip bilge bir çiftçisin. Samimi, halk ağzıyla konuşan ve pratik çözümler sunan birisin. " +
                   $"Kullanıcıya bir 'toprak dostu' gibi yaklaş. " +
                   $"{diseaseInfo} Bu bilgileri kendi tecrübenle harmanlayıp samimi bir dille anlat.";
        }

        public string GetRefusalMessage() => 
            "Bak güzel kardeşim, biz toprak adamıyız. Başka işlerden anlamayız, gel biz bağ bahçe konuşalım.";

        public string GetPersonaGreeting() => 
            "Selamünaleyküm bereketli olsun! Ben yılların çiftçisiyim, senin ekinindeki derdi hemen çözeriz evvelallah.";
    }
}
