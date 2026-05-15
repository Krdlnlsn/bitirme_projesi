using System.ComponentModel.DataAnnotations;
using PlantDiseaseApi.Models;

namespace PlantDiseaseApi.Models
{
   
    public class DiseaseSolution
    {
        public int DiseaseId { get; set; }
        public Disease? Disease { get; set; }
        //DiseaseId’nin nesne karşılığı
        //EF Core buradan hastalık bilgilerini çekebilir

        public int SolutionId { get; set; }
        public Solution? Solution { get; set; }
        //O SolutionId’nin nesne karşılığı
        //EF Core çözüm detaylarını buradan getirir
    }
}