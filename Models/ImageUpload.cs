namespace SmartFarm.Models
{
    public class ImageUpload
    {
        public int Id { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        public int PlantId { get; set; }
        public Plant Plant { get; set; } = null!;
    }
}
