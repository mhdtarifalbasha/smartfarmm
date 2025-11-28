namespace SmartFarm.Models
{
    public class WeatherSuggestion
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int? PlantId { get; set; }   
        public Plant? Plant { get; set; }

        public string SuggestionText { get; set; } = string.Empty;
        public DateTime SuggestedTime { get; set; } = DateTime.UtcNow;
        public string? SourceWeatherData { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
