using System.Threading.Tasks;
using LeaveManagement.Application.Models;

namespace LeaveManagement.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<bool> ValidateTokenAsync(string token);
    }
}