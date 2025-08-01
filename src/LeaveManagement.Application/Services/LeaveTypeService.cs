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
    public class LeaveTypeService : ILeaveTypeService
    {
        private readonly ILeaveTypeRepository _leaveTypeRepository;

        public LeaveTypeService(ILeaveTypeRepository leaveTypeRepository)
        {
            _leaveTypeRepository = leaveTypeRepository ?? throw new ArgumentNullException(nameof(leaveTypeRepository));
        }

        public async Task<LeaveTypeDto> GetLeaveTypeByIdAsync(int typeId)
        {
            var leaveType = await _leaveTypeRepository.GetByIdAsync(typeId);
            return MapToDto(leaveType);
        }

        public async Task<IEnumerable<LeaveTypeDto>> GetAllLeaveTypesAsync()
        {
            var leaveTypes = await _leaveTypeRepository.GetAllAsync();
            return leaveTypes.Select(MapToDto);
        }

        public async Task<LeaveTypeDto> CreateLeaveTypeAsync(CreateLeaveTypeRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            // Check if leave type with the same name already exists
            var existingLeaveType = await _leaveTypeRepository.GetLeaveTypeByNameAsync(request.Name);
            if (existingLeaveType != null)
            {
                throw new InvalidOperationException($"Leave type with name '{request.Name}' already exists");
            }

            var leaveType = new LeaveType
            {
                Name = request.Name,
                Description = request.Description
            };

            await _leaveTypeRepository.AddAsync(leaveType);
            return MapToDto(leaveType);
        }

        public async Task<LeaveTypeDto> UpdateLeaveTypeAsync(int typeId, UpdateLeaveTypeRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            var leaveType = await _leaveTypeRepository.GetByIdAsync(typeId);
            if (leaveType == null)
            {
                return null;
            }

            // Check if name is being changed and if it already exists
            if (!string.IsNullOrEmpty(request.Name) && request.Name != leaveType.Name)
            {
                var existingLeaveType = await _leaveTypeRepository.GetLeaveTypeByNameAsync(request.Name);
                if (existingLeaveType != null && existingLeaveType.TypeId != typeId)
                {
                    throw new InvalidOperationException($"Leave type with name '{request.Name}' already exists");
                }
                leaveType.Name = request.Name;
            }

            // Update description if provided
            if (!string.IsNullOrEmpty(request.Description))
            {
                leaveType.Description = request.Description;
            }

            await _leaveTypeRepository.UpdateAsync(leaveType);
            return MapToDto(leaveType);
        }

        public async Task<bool> DeleteLeaveTypeAsync(int typeId)
        {
            var leaveType = await _leaveTypeRepository.GetByIdAsync(typeId);
            if (leaveType == null)
            {
                return false;
            }

            await _leaveTypeRepository.DeleteAsync(leaveType);
            return true;
        }

        private LeaveTypeDto MapToDto(LeaveType leaveType)
        {
            if (leaveType == null) return null;

            return new LeaveTypeDto
            {
                TypeId = leaveType.TypeId,
                Name = leaveType.Name,
                Description = leaveType.Description
            };
        }
    }
}