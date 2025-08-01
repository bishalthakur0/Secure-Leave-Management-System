using System;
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
    public class LeaveRequestController : ControllerBase
    {
        private readonly ILeaveRequestService _leaveRequestService;

        public LeaveRequestController(ILeaveRequestService leaveRequestService)
        {
            _leaveRequestService = leaveRequestService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LeaveRequestDto>> GetLeaveRequestById(int id)
        {
            var leaveRequest = await _leaveRequestService.GetLeaveRequestByIdAsync(id);

            if (leaveRequest == null)
            {
                return NotFound();
            }

            return Ok(leaveRequest);
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<LeaveRequestDto>>> GetLeaveRequestsByUserId(int userId)
        {
            var leaveRequests = await _leaveRequestService.GetLeaveRequestsByUserIdAsync(userId);
            return Ok(leaveRequests);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpGet("manager/{managerId}")]
        public async Task<ActionResult<IEnumerable<LeaveRequestDto>>> GetLeaveRequestsForManager(int managerId)
        {
            var leaveRequests = await _leaveRequestService.GetLeaveRequestsForManagerAsync(managerId);
            return Ok(leaveRequests);
        }

        [HttpPost]
        public async Task<ActionResult<LeaveRequestDto>> CreateLeaveRequest([FromBody] CreateLeaveRequestRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var createdLeaveRequest = await _leaveRequestService.CreateLeaveRequestAsync(request);
                return CreatedAtAction(nameof(GetLeaveRequestById), new { id = createdLeaveRequest.LeaveId }, createdLeaveRequest);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPut("{id}/status")]
        public async Task<ActionResult<LeaveRequestDto>> UpdateLeaveRequestStatus(int id, [FromBody] UpdateLeaveStatusRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var updatedLeaveRequest = await _leaveRequestService.UpdateLeaveRequestStatusAsync(id, request);

                if (updatedLeaveRequest == null)
                {
                    return NotFound();
                }

                return Ok(updatedLeaveRequest);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLeaveRequest(int id)
        {
            try
            {
                var result = await _leaveRequestService.DeleteLeaveRequestAsync(id);

                if (!result)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpGet("date-range")]
        public async Task<ActionResult<IEnumerable<LeaveRequestDto>>> GetLeaveRequestsForDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            try
            {
                var leaveRequests = await _leaveRequestService.GetLeaveRequestsForDateRangeAsync(startDate, endDate);
                return Ok(leaveRequests);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}