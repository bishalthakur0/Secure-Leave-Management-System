using System.Threading.Tasks;
using LeaveManagement.Core.Entities;

namespace LeaveManagement.Core.Interfaces
{
    public interface ILeaveTypeRepository : IRepository<LeaveType>
    {
        Task<LeaveType> GetLeaveTypeByNameAsync(string name);
    }
}