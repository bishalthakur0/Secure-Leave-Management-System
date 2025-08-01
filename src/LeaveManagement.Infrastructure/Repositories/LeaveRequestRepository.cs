using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LeaveManagement.Core.Entities;
using LeaveManagement.Core.Interfaces;
using LeaveManagement.Infrastructure.Data;

namespace LeaveManagement.Infrastructure.Repositories
{
    public class LeaveRequestRepository : Repository<LeaveRequest>, ILeaveRequestRepository
    {
        public LeaveRequestRepository(ApplicationDbContext context) : base(context)
        {
        }
        
        public async Task<IReadOnlyList<LeaveRequest>> GetLeaveRequestsByUserIdAsync(int userId)
        {
            return await _context.LeaveRequests
                .Include(lr => lr.LeaveType)
                .Where(lr => lr.UserId == userId)
                .OrderByDescending(lr => lr.CreatedAt)
                .ToListAsync();
        }
        
        public async Task<IReadOnlyList<LeaveRequest>> GetLeaveRequestsByStatusAsync(LeaveStatus status)
        {
            return await _context.LeaveRequests
                .Include(lr => lr.User)
                .Include(lr => lr.LeaveType)
                .Where(lr => lr.Status == status)
                .OrderByDescending(lr => lr.CreatedAt)
                .ToListAsync();
        }
        
        public async Task<IReadOnlyList<LeaveRequest>> GetLeaveRequestsByManagerAsync(int managerId)
        {
            // Get all employees under this manager (assuming they have the same RoleId)
            var employeeIds = await _context.Users
                .Where(u => u.RoleId == 3) // Employee role
                .Select(u => u.UserId)
                .ToListAsync();
                
            return await _context.LeaveRequests
                .Include(lr => lr.User)
                .Include(lr => lr.LeaveType)
                .Where(lr => employeeIds.Contains(lr.UserId))
                .OrderByDescending(lr => lr.CreatedAt)
                .ToListAsync();
        }
        
        public async Task<LeaveRequest> GetLeaveRequestWithDetailsAsync(int leaveId)
        {
            return await _context.LeaveRequests
                .Include(lr => lr.User)
                .Include(lr => lr.LeaveType)
                .FirstOrDefaultAsync(lr => lr.LeaveId == leaveId);
        }
        
        public async Task<IReadOnlyList<LeaveRequest>> GetLeaveRequestsForDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.LeaveRequests
                .Include(lr => lr.User)
                .Include(lr => lr.LeaveType)
                .Where(lr => 
                    (lr.StartDate <= endDate && lr.EndDate >= startDate) && 
                    lr.Status == LeaveStatus.Approved)
                .OrderBy(lr => lr.StartDate)
                .ToListAsync();
        }
    }
}