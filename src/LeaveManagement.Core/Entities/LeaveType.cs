using System;
using System.Collections.Generic;

namespace LeaveManagement.Core.Entities
{
    public class LeaveType
    {
        public int TypeId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        
        // Navigation properties
        public ICollection<LeaveRequest> LeaveRequests { get; set; }
    }
}