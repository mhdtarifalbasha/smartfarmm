using SmartFarm.Models;
using SmartFarm.Repositories.Implementations;

namespace SmartFarm.Repositories.Interfaces
{
    public interface IImageRepository:IGenericRepository<ImageUpload>
    {
        Task<ImageUpload> GetImageWithPlant(int id);
    }
}
