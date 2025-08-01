using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LeaveManagement.Application.Models;

namespace LeaveManagement.Application.Interfaces
{
    public interface ILeaveRequestService
    {
        Task<LeaveRequestDto> GetLeaveRequestByIdAsync(int leaveId);
        Task<IEnumerable<LeaveRequestDto>> GetLeaveRequestsByUserIdAsync(int userId);
        Task<IEnumerable<LeaveRequestDto>> GetLeaveRequestsForManagerAsync(int managerId);
        Task<LeaveRequestDto> CreateLeaveRequestAsync(CreateLeaveRequestRequest request);
        Task<LeaveRequestDto> UpdateLeaveRequestStatusAsync(int leaveId, UpdateLeaveStatusRequest request);
        Task<bool> DeleteLeaveRequestAsync(int leaveId);
        Task<IEnumerable<LeaveRequestDto>> GetLeaveRequestsForDateRangeAsync(DateTime startDate, DateTime endDate);
    }
}