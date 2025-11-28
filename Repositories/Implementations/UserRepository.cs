using Microsoft.EntityFrameworkCore;
using SmartFarm.Data;
using SmartFarm.Models;
using SmartFarm.Repositories.Interfaces;

namespace SmartFarm.Repositories.Implementations
{
    public class UserRepository:GenericRepository<User>,IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context) { }
        public async Task<User?>GetByEmailAsync(string email)
        {
           return await _dbSet.FirstOrDefaultAsync(x => x.Email == email);
        }
    }
}
