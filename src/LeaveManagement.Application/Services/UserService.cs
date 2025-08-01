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
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;

        public UserService(IUserRepository userRepository, IRoleRepository roleRepository)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _roleRepository = roleRepository ?? throw new ArgumentNullException(nameof(roleRepository));
        }

        public async Task<UserDto> GetUserByIdAsync(int userId)
        {
            var user = await _userRepository.GetUserWithRoleAsync(userId);
            if (user == null)
            {
                return null;
            }

            return MapUserToDto(user);
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return users.Select(MapUserToDto);
        }

        public async Task<UserDto> CreateUserAsync(CreateUserRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            // Check if email already exists
            var existingUser = await _userRepository.GetUserByEmailAsync(request.Email);
            if (existingUser != null)
            {
                throw new InvalidOperationException($"User with email {request.Email} already exists");
            }

            // Get role
            var role = await _roleRepository.GetRoleByNameAsync(request.Role);
            if (role == null)
            {
                throw new InvalidOperationException($"Role {request.Role} does not exist");
            }

            // Create new user
            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                RoleId = role.RoleId
            };

            await _userRepository.AddAsync(user);
            
            // Fetch the user with role to return complete data
            var createdUser = await _userRepository.GetUserWithRoleAsync(user.UserId);
            return MapUserToDto(createdUser);
        }

        public async Task<UserDto> UpdateUserAsync(int userId, UpdateUserRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return null;
            }

            // Check if email is being changed and if it already exists
            if (!string.IsNullOrEmpty(request.Email) && request.Email != user.Email)
            {
                var existingUser = await _userRepository.GetUserByEmailAsync(request.Email);
                if (existingUser != null && existingUser.UserId != userId)
                {
                    throw new InvalidOperationException($"User with email {request.Email} already exists");
                }
                user.Email = request.Email;
            }

            // Update role if provided
            if (!string.IsNullOrEmpty(request.Role))
            {
                var role = await _roleRepository.GetRoleByNameAsync(request.Role);
                if (role == null)
                {
                    throw new InvalidOperationException($"Role {request.Role} does not exist");
                }
                user.RoleId = role.RoleId;
            }

            // Update other properties
            if (!string.IsNullOrEmpty(request.Name))
            {
                user.Name = request.Name;
            }

            // Update password if provided
            if (!string.IsNullOrEmpty(request.Password))
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
            }

            await _userRepository.UpdateAsync(user);
            
            // Fetch the updated user with role
            var updatedUser = await _userRepository.GetUserWithRoleAsync(userId);
            return MapUserToDto(updatedUser);
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return false;
            }

            await _userRepository.DeleteAsync(user);
            return true;
        }

        public async Task<IEnumerable<UserDto>> GetUsersByRoleAsync(string roleName)
        {
            var role = await _roleRepository.GetRoleByNameAsync(roleName);
            if (role == null)
            {
                throw new InvalidOperationException($"Role {roleName} does not exist");
            }

            var users = await _userRepository.GetUsersByRoleAsync(role.RoleId);
            return users.Select(MapUserToDto);
        }

        private UserDto MapUserToDto(User user)
        {
            if (user == null) return null;

            return new UserDto
            {
                UserId = user.UserId,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role?.RoleName
            };
        }
    }
}