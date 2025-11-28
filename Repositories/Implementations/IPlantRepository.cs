using SmartFarm.Models;
using SmartFarm.Repositories.Implementations;

namespace SmartFarm.Repositories.Interfaces;

public interface IPlantRepository : IGenericRepository<Plant>
{
    Task<IEnumerable<Plant>> GetUserPlants(int userId);
}