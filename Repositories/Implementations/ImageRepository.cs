using Microsoft.EntityFrameworkCore;
using SmartFarm.Data;
using SmartFarm.Models;
using SmartFarm.Repositories.Interfaces;
namespace SmartFarm.Repositories.Implementations
{
    public class ImageRepository:GenericRepository<ImageUpload>,IImageRepository
    {
        public ImageRepository(AppDbContext context) : base(context) { }

        public async Task<ImageUpload?> GetImageWithPlant(int id)
        {
            return await _dbSet
                .Include(x => x.Plant)
                .FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
