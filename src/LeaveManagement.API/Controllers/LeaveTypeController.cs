using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LeaveManagement.Application.Interfaces;
using LeaveManagement.Application.Models;

namespace LeaveManagement.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class LeaveTypeController : ControllerBase
    {
        private readonly ILeaveTypeService _leaveTypeService;

        public LeaveTypeController(ILeaveTypeService leaveTypeService)
        {
            _leaveTypeService = leaveTypeService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LeaveTypeDto>> GetLeaveTypeById(int id)
        {
            var leaveType = await _leaveTypeService.GetLeaveTypeByIdAsync(id);

            if (leaveType == null)
            {
                return NotFound();
            }

            return Ok(leaveType);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LeaveTypeDto>>> GetAllLeaveTypes()
        {
            var leaveTypes = await _leaveTypeService.GetAllLeaveTypesAsync();
            return Ok(leaveTypes);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<LeaveTypeDto>> CreateLeaveType([FromBody] CreateLeaveTypeRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var createdLeaveType = await _leaveTypeService.CreateLeaveTypeAsync(request);
                return CreatedAtAction(nameof(GetLeaveTypeById), new { id = createdLeaveType.TypeId }, createdLeaveType);
            }
            catch (System.InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<LeaveTypeDto>> UpdateLeaveType(int id, [FromBody] UpdateLeaveTypeRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var updatedLeaveType = await _leaveTypeService.UpdateLeaveTypeAsync(id, request);

                if (updatedLeaveType == null)
                {
                    return NotFound();
                }

                return Ok(updatedLeaveType);
            }
            catch (System.InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLeaveType(int id)
        {
            var result = await _leaveTypeService.DeleteLeaveTypeAsync(id);

            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}