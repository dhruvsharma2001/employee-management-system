using EMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EMS.Infrastructure.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(e =>
        {
            e.HasKey(x => x.EmployeeId);
            e.Property(x => x.EmployeeCode).IsRequired().HasMaxLength(20);
            e.HasIndex(x => x.EmployeeCode).IsUnique();
            e.Property(x => x.FirstName).IsRequired().HasMaxLength(100);
            e.Property(x => x.LastName).IsRequired().HasMaxLength(100);
            e.Property(x => x.Email).IsRequired().HasMaxLength(200);
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.Department).IsRequired().HasMaxLength(100);
            e.Property(x => x.Designation).IsRequired().HasMaxLength(100);
            e.Property(x => x.CreatedBy).HasMaxLength(100);
            e.Property(x => x.ModifiedBy).HasMaxLength(100);
        });

        modelBuilder.Entity<User>(u =>
        {
            u.HasKey(x => x.UserId);
            u.Property(x => x.Username).IsRequired().HasMaxLength(100);
            u.HasIndex(x => x.Username).IsUnique();
            u.Property(x => x.PasswordHash).IsRequired();
            u.Property(x => x.Role).IsRequired().HasMaxLength(20);
        });

        // Seed default admin user (password: Admin@123)
        modelBuilder.Entity<User>().HasData(new User
        {
            UserId = 1,
            Username = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Role = "Admin",
            IsActive = true
        });

        // Seed a regular user (password: User@123)
        modelBuilder.Entity<User>().HasData(new User
        {
            UserId = 2,
            Username = "user",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123"),
            Role = "User",
            IsActive = true
        });
    }
}
