namespace PlantDiseaseApi.DTOs
{
    public class SolutionDto
    {
        public int Id { get; set; }
        public string? Title { get; set; } 
        public string Description { get; set; } = string.Empty;
        //null olabilir
        public string ReferenceUrl { get; set; } = string.Empty;
    }
}