using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LeaveManagement.Core.Entities;
using LeaveManagement.Core.Interfaces;
using LeaveManagement.Infrastructure.Data;

namespace LeaveManagement.Infrastructure.Repositories
{
    public class LeaveTypeRepository : Repository<LeaveType>, ILeaveTypeRepository
    {
        public LeaveTypeRepository(ApplicationDbContext context) : base(context)
        {
        }
        
        public async Task<LeaveType> GetLeaveTypeByNameAsync(string name)
        {
            return await _context.LeaveTypes
                .FirstOrDefaultAsync(lt => lt.Name.ToLower() == name.ToLower());
        }
    }
}