using System;
using LeaveManagement.Core.Entities;

namespace LeaveManagement.Application.Models
{
    public class LeaveRequestDto
    {
        public int LeaveId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string LeaveType { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public string ManagerComment { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int DurationInDays { get; set; }
    }
    
    public class CreateLeaveRequestRequest
    {
        public int UserId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int LeaveTypeId { get; set; }
        public string Reason { get; set; }
    }
    
    public class UpdateLeaveStatusRequest
    {
        public LeaveStatus Status { get; set; }
        public string ManagerComment { get; set; }
    }
}