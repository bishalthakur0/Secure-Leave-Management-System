using System;

namespace LeaveManagement.Core.Entities
{
    public class LeaveRequest
    {
        public int LeaveId { get; set; }
        public int UserId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TypeId { get; set; }
        public string Reason { get; set; }
        public LeaveStatus Status { get; set; }
        public string ManagerComment { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation properties
        public User User { get; set; }
        public LeaveType LeaveType { get; set; }
    }
    
    public enum LeaveStatus
    {
        Pending,
        Approved,
        Rejected
    }
}