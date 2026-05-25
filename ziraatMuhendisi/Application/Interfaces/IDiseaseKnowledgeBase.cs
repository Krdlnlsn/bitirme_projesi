using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using AgricultureChatbot.Domain.Models;

namespace AgricultureChatbot.Application.Interfaces
{
    public interface IDiseaseKnowledgeBase
    {
        IEnumerable<DiseaseInfo> GetAllDiseases();
        DiseaseInfo GetDiseaseByClassName(string className);
        DiseaseInfo GetDiseaseByTrName(string trName);
    }
}
