using System.Collections.Generic;
using System.Threading.Tasks;
using LeaveManagement.Core.Entities;

namespace LeaveManagement.Core.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetUserByEmailAsync(string email);
        Task<IReadOnlyList<User>> GetUsersByRoleAsync(int roleId);
        Task<User> GetUserWithRoleAsync(int userId);
    }
}