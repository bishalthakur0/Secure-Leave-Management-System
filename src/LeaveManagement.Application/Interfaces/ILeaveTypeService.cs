using System.Collections.Generic;
using System.Threading.Tasks;
using LeaveManagement.Application.Models;

namespace LeaveManagement.Application.Interfaces
{
    public interface ILeaveTypeService
    {
        Task<LeaveTypeDto> GetLeaveTypeByIdAsync(int typeId);
        Task<IEnumerable<LeaveTypeDto>> GetAllLeaveTypesAsync();
        Task<LeaveTypeDto> CreateLeaveTypeAsync(CreateLeaveTypeRequest request);
        Task<LeaveTypeDto> UpdateLeaveTypeAsync(int typeId, UpdateLeaveTypeRequest request);
        Task<bool> DeleteLeaveTypeAsync(int typeId);
    }
}