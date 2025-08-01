using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LeaveManagement.Application.Interfaces;
using LeaveManagement.Application.Models;
using LeaveManagement.Core.Entities;
using LeaveManagement.Core.Interfaces;

namespace LeaveManagement.Application.Services
{
    public class LeaveRequestService : ILeaveRequestService
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly IUserRepository _userRepository;
        private readonly ILeaveTypeRepository _leaveTypeRepository;

        public LeaveRequestService(
            ILeaveRequestRepository leaveRequestRepository,
            IUserRepository userRepository,
            ILeaveTypeRepository leaveTypeRepository)
        {
            _leaveRequestRepository = leaveRequestRepository ?? throw new ArgumentNullException(nameof(leaveRequestRepository));
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _leaveTypeRepository = leaveTypeRepository ?? throw new ArgumentNullException(nameof(leaveTypeRepository));
        }

        public async Task<LeaveRequestDto> GetLeaveRequestByIdAsync(int leaveId)
        {
            var leaveRequest = await _leaveRequestRepository.GetLeaveRequestWithDetailsAsync(leaveId);
            return MapToDto(leaveRequest);
        }

        public async Task<IEnumerable<LeaveRequestDto>> GetLeaveRequestsByUserIdAsync(int userId)
        {
            var leaveRequests = await _leaveRequestRepository.GetLeaveRequestsByUserIdAsync(userId);
            return leaveRequests.Select(MapToDto);
        }

        public async Task<IEnumerable<LeaveRequestDto>> GetLeaveRequestsForManagerAsync(int managerId)
        {
            var leaveRequests = await _leaveRequestRepository.GetLeaveRequestsByManagerAsync(managerId);
            return leaveRequests.Select(MapToDto);
        }

        public async Task<LeaveRequestDto> CreateLeaveRequestAsync(CreateLeaveRequestRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            // Validate user exists
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null)
            {
                throw new InvalidOperationException($"User with ID {request.UserId} does not exist");
            }

            // Validate leave type exists
            var leaveType = await _leaveTypeRepository.GetByIdAsync(request.LeaveTypeId);
            if (leaveType == null)
            {
                throw new InvalidOperationException($"Leave type with ID {request.LeaveTypeId} does not exist");
            }

            // Validate dates
            if (request.StartDate > request.EndDate)
            {
                throw new InvalidOperationException("Start date cannot be after end date");
            }

            if (request.StartDate < DateTime.Today)
            {
                throw new InvalidOperationException("Cannot create leave request for past dates");
            }

            var leaveRequest = new LeaveRequest
            {
                UserId = request.UserId,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                TypeId = request.LeaveTypeId,
                Reason = request.Reason,
                Status = LeaveStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _leaveRequestRepository.AddAsync(leaveRequest);

            // Get the complete leave request with details for the response
            var createdLeaveRequest = await _leaveRequestRepository.GetLeaveRequestWithDetailsAsync(leaveRequest.LeaveId);
            return MapToDto(createdLeaveRequest);
        }

        public async Task<LeaveRequestDto> UpdateLeaveRequestStatusAsync(int leaveId, UpdateLeaveStatusRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            var leaveRequest = await _leaveRequestRepository.GetByIdAsync(leaveId);
            if (leaveRequest == null)
            {
                return null;
            }

            leaveRequest.Status = request.Status;
            leaveRequest.ManagerComment = request.ManagerComment;
            leaveRequest.UpdatedAt = DateTime.UtcNow;

            await _leaveRequestRepository.UpdateAsync(leaveRequest);

            // Get the complete leave request with details for the response
            var updatedLeaveRequest = await _leaveRequestRepository.GetLeaveRequestWithDetailsAsync(leaveId);
            return MapToDto(updatedLeaveRequest);
        }

        public async Task<bool> DeleteLeaveRequestAsync(int leaveId)
        {
            var leaveRequest = await _leaveRequestRepository.GetByIdAsync(leaveId);
            if (leaveRequest == null)
            {
                return false;
            }

            // Only allow deletion of pending requests
            if (leaveRequest.Status != LeaveStatus.Pending)
            {
                throw new InvalidOperationException("Only pending leave requests can be deleted");
            }

            await _leaveRequestRepository.DeleteAsync(leaveRequest);
            return true;
        }

        public async Task<IEnumerable<LeaveRequestDto>> GetLeaveRequestsForDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            if (startDate > endDate)
            {
                throw new ArgumentException("Start date cannot be after end date");
            }

            var leaveRequests = await _leaveRequestRepository.GetLeaveRequestsForDateRangeAsync(startDate, endDate);
            return leaveRequests.Select(MapToDto);
        }

        private LeaveRequestDto MapToDto(LeaveRequest leaveRequest)
        {
            if (leaveRequest == null) return null;

            return new LeaveRequestDto
            {
                LeaveId = leaveRequest.LeaveId,
                UserId = leaveRequest.UserId,
                UserName = leaveRequest.User?.Name,
                StartDate = leaveRequest.StartDate,
                EndDate = leaveRequest.EndDate,
                LeaveType = leaveRequest.LeaveType?.Name,
                Reason = leaveRequest.Reason,
                Status = leaveRequest.Status.ToString(),
                ManagerComment = leaveRequest.ManagerComment,
                CreatedAt = leaveRequest.CreatedAt,
                UpdatedAt = leaveRequest.UpdatedAt,
                DurationInDays = (leaveRequest.EndDate - leaveRequest.StartDate).Days + 1
            };
        }
    }
}