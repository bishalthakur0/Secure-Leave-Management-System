using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LeaveManagement.Core.Entities;

namespace LeaveManagement.Core.Interfaces
{
    public interface ILeaveRequestRepository : IRepository<LeaveRequest>
    {
        Task<IReadOnlyList<LeaveRequest>> GetLeaveRequestsByUserIdAsync(int userId);
        Task<IReadOnlyList<LeaveRequest>> GetLeaveRequestsByStatusAsync(LeaveStatus status);
        Task<IReadOnlyList<LeaveRequest>> GetLeaveRequestsByManagerAsync(int managerId);
        Task<LeaveRequest> GetLeaveRequestWithDetailsAsync(int leaveId);
        Task<IReadOnlyList<LeaveRequest>> GetLeaveRequestsForDateRangeAsync(DateTime startDate, DateTime endDate);
    }
}