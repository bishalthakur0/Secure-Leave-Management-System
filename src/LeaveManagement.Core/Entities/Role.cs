using System;
using System.Collections.Generic;

namespace LeaveManagement.Core.Entities
{
    public class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        
        // Navigation properties
        public ICollection<User> Users { get; set; }
    }
}