namespace LeaveManagement.Application.Models
{
    public class LeaveTypeDto
    {
        public int TypeId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
    
    public class CreateLeaveTypeRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
    
    public class UpdateLeaveTypeRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}