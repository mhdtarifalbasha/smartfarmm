using SmartFarm.Services.Interfaces;
using SmartFarm.Repositories.Interfaces;
using SmartFarm.Models;

namespace SmartFarm.Services.Implementations
{
    public class PlantService:IPlantService
    {
        private readonly IPlantRepository  _plantRepo;
        public PlantService(IPlantRepository plantRepo) 
        {
            _plantRepo = plantRepo;
        }

        public async Task<Plant> AddPlantAsync(Plant plant)
        {
           await _plantRepo.AddAsync(plant);
            await _plantRepo.SaveChangesAsync();
            return plant;
        }

        public async Task<IEnumerable<Plant>> GetUserPlant(int userId)
        {
            return await _plantRepo.GetUserPlants(userId);
        }
    }
}
