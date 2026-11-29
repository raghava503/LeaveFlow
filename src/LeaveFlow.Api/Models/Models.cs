namespace LeaveFlow.Api.Models;

public enum Role { Employee, Manager }
public enum LeaveStatus { Pending, Approved, Rejected, Cancelled }

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string FullName { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public Role Role { get; set; } = Role.Employee;
}

public class LeaveType
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int AnnualDays { get; set; }
}

public class LeaveRequest
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int LeaveTypeId { get; set; }
    public LeaveType LeaveType { get; set; } = null!;

    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string Reason { get; set; } = "";
    public LeaveStatus Status { get; set; } = LeaveStatus.Pending;

    public int? ReviewedById { get; set; }
    public User? ReviewedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}