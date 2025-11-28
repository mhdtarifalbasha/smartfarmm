using SmartFarm.Models;

namespace SmartFarm.Services.Interfaces
{
    public interface IPlantService
    {
        Task<IEnumerable<Plant>> GetUserPlant(int userId);
        Task<Plant> AddPlantAsync(Plant plant);
    }
}
