using LeaveFlow.Api.Models;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;

namespace LeaveFlow.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>(e =>
        {
            e.Property(u => u.Email).IsRequired().HasMaxLength(200);
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.FullName).IsRequired().HasMaxLength(100);
            e.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
        });

        b.Entity<LeaveType>(e =>
        {
            e.Property(t => t.Name).IsRequired().HasMaxLength(50);
            e.HasIndex(t => t.Name).IsUnique();
            e.HasData(
                new LeaveType { Id = 1, Name = "Casual", AnnualDays = 12 },
                new LeaveType { Id = 2, Name = "Sick", AnnualDays = 10 },
                new LeaveType { Id = 3, Name = "Earned", AnnualDays = 15 });
        });

        b.Entity<LeaveRequest>(e =>
        {
            e.Property(r => r.Reason).IsRequired().HasMaxLength(500);
            e.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne(r => r.User).WithMany()
                .HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(r => r.ReviewedBy).WithMany()
                .HasForeignKey(r => r.ReviewedById).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(r => new { r.UserId, r.StartDate });
        });
    }
}