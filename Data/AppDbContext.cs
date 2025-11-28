using Microsoft.EntityFrameworkCore;
using SmartFarm.Models;
namespace SmartFarm.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Plant> Plants => Set<Plant>();
        public DbSet<ImageUpload> Images => Set<ImageUpload>();
        public DbSet<Diagnosis> Diagnoses => Set<Diagnosis>();
        public DbSet<WeatherSuggestion> WeatherSuggestions => Set<WeatherSuggestion>();

    }
}
