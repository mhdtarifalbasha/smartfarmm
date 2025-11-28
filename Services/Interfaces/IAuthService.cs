using SmartFarm.DTOs;
using SmartFarm.Models;

namespace SmartFarm.Services.Interfaces
{
    public interface IAuthService
    {
        Task<User?> RegisterAsync(RegisterDto dto);
        Task<string> LoginAsync(LoginDto dto);
    }
}
