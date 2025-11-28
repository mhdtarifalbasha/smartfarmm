using SmartFarm.Models;
using SmartFarm.Repositories.Implementations;

namespace SmartFarm.Repositories.Interfaces
{
    public interface IUserRepository:IGenericRepository<User>
    {
        Task<User> GetByEmailAsync(string email);
    }
}
