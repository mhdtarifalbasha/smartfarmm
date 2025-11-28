namespace SmartFarm.Models
{
    public class Plant
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public DateTime? PlantedDate { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public ICollection<ImageUpload>? Images { get; set; }
    }
}
