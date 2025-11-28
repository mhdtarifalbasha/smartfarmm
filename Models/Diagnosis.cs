namespace SmartFarm.Models
{
    public class Diagnosis
    {
        public int Id { get; set; }

        public int ImageId { get; set; }
        public ImageUpload Image { get; set; } = null!;

        public string PredictedDisease { get; set; } = string.Empty;
        public float Confidence { get; set; }
        public string? Recommendations { get; set; }  //json 
        public string AiSource { get; set; } = "plant.id";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
