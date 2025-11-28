using Microsoft.EntityFrameworkCore;
using SmartFarm.Data;
using SmartFarm.Models;
using SmartFarm.Repositories.Implementations;
using SmartFarm.Repositories.Interfaces;


namespace SmartFarm.Repositories.Implementations;

public class PlantRepository : GenericRepository<Plant>, IPlantRepository
{
    public PlantRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Plant>> GetUserPlants(int userId)
    {
        return await _dbSet
            .Where(p => p.UserId == userId)
            .Include(p => p.Images)
            .ToListAsync();
    }
}