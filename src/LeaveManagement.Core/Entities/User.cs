using System;
using System.Collections.Generic;

namespace LeaveManagement.Core.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public int RoleId { get; set; }
        
        // Navigation properties
        public Role Role { get; set; }
        public ICollection<LeaveRequest> LeaveRequests { get; set; }
    }
}