using System.Collections.Generic;
using System.Threading.Tasks;
using LeaveManagement.Application.Models;

namespace LeaveManagement.Application.Interfaces
{
    public interface IUserService
    {
        Task<UserDto> GetUserByIdAsync(int userId);
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<UserDto> CreateUserAsync(CreateUserRequest request);
        Task<UserDto> UpdateUserAsync(int userId, UpdateUserRequest request);
        Task<bool> DeleteUserAsync(int userId);
        Task<IEnumerable<UserDto>> GetUsersByRoleAsync(string roleName);
    }
}