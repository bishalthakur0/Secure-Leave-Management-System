using System.Threading.Tasks;
using LeaveManagement.Core.Entities;

namespace LeaveManagement.Core.Interfaces
{
    public interface IRoleRepository : IRepository<Role>
    {
        Task<Role> GetRoleByNameAsync(string roleName);
    }
}