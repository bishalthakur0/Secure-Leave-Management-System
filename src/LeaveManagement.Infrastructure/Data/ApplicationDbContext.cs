using Microsoft.EntityFrameworkCore;
using LeaveManagement.Core.Entities;

namespace LeaveManagement.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<LeaveType> LeaveTypes { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Configure User entity
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PasswordHash).IsRequired();
                
                // Configure relationship with Role
                entity.HasOne(e => e.Role)
                    .WithMany(r => r.Users)
                    .HasForeignKey(e => e.RoleId);
            });
            
            // Configure Role entity
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(e => e.RoleId);
                entity.Property(e => e.RoleName).IsRequired().HasMaxLength(50);
            });
            
            // Configure LeaveType entity
            modelBuilder.Entity<LeaveType>(entity =>
            {
                entity.HasKey(e => e.TypeId);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Description).HasMaxLength(200);
            });
            
            // Configure LeaveRequest entity
            modelBuilder.Entity<LeaveRequest>(entity =>
            {
                entity.HasKey(e => e.LeaveId);
                entity.Property(e => e.Reason).HasMaxLength(500);
                entity.Property(e => e.ManagerComment).HasMaxLength(500);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
                
                // Configure relationship with User
                entity.HasOne(e => e.User)
                    .WithMany(u => u.LeaveRequests)
                    .HasForeignKey(e => e.UserId);
                
                // Configure relationship with LeaveType
                entity.HasOne(e => e.LeaveType)
                    .WithMany(lt => lt.LeaveRequests)
                    .HasForeignKey(e => e.TypeId);
            });
            
            // Seed initial data
            SeedData(modelBuilder);
        }
        
        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Roles
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "Admin" },
                new Role { RoleId = 2, RoleName = "Manager" },
                new Role { RoleId = 3, RoleName = "Employee" }
            );
            
            // Seed LeaveTypes
            modelBuilder.Entity<LeaveType>().HasData(
                new LeaveType { TypeId = 1, Name = "Sick Leave", Description = "Leave due to illness or medical appointments" },
                new LeaveType { TypeId = 2, Name = "Vacation", Description = "Annual leave for vacation" },
                new LeaveType { TypeId = 3, Name = "Personal Leave", Description = "Leave for personal reasons" },
                new LeaveType { TypeId = 4, Name = "Bereavement", Description = "Leave due to death of a family member" }
            );
            
            // Seed Admin User (password: Admin@123)
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    Name = "Admin User",
                    Email = "admin@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAELYHFJQGrUGzXSZGCQQtMNSJ4S+dYPNKYnNlXq+Uj9rDj6VjpSGnN5/XdnMZ6pFbdA==", // This is a placeholder hash, in real app use proper hashing
                    RoleId = 1
                }
            );
        }
    }
}